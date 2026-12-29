using Microsoft.EntityFrameworkCore;
using Intek_BackofficeConfig.Domain.Entities;
using Intek_BackofficeConfig.Infrastructure.Persistence;
using Intek_BackofficeConfig.Infrastructure.Caching;
using Feature = Intek_BackofficeConfig.Domain.Entities.Feature;
using FormConfig = Intek_BackofficeConfig.Domain.Entities.FormConfig;
using SearchBoxConfig = Intek_BackofficeConfig.Domain.Entities.SearchBoxConfig;

namespace Intek_BackofficeConfig.Application.Configuration;

public interface IConfigurationResolver
{
    Task<FeatureConfigurationDto> ResolveAsync(
        ResolveFeatureConfigurationRequest request,
        CancellationToken cancellationToken = default);
}

public sealed class ConfigurationResolver : IConfigurationResolver
{
    private readonly ConfigurationDbContext _db;
    private readonly IFeatureActivationChecker _activationChecker;
    private readonly IConfigurationComposer _composer;
    private readonly IConfigurationCache _cache;

    public ConfigurationResolver(
        ConfigurationDbContext db,
        IFeatureActivationChecker activationChecker,
        IConfigurationComposer composer,
        IConfigurationCache cache)
    {
        _db = db;
        _activationChecker = activationChecker;
        _composer = composer;
        _cache = cache;
    }

    public async Task<FeatureConfigurationDto> ResolveAsync(
        ResolveFeatureConfigurationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.IsNullOrWhiteSpace(request.FeatureCode) && request.FeatureId is null)
            throw new ArgumentException("FeatureCode or FeatureId is required.", nameof(request));

        var cacheKey = BuildRequestCacheKey(request);
        if (cacheKey is not null && _cache.TryGet(cacheKey, out var cached) && cached is not null)
            return cached;

        IQueryable<Feature> query = _db.Features
            .AsNoTracking()
            .Include(x => x.Module)
            .ThenInclude(x => x.PspService)
            .ThenInclude(x => x.Psp);

        if (request.FeatureId is long featureId)
            query = query.Where(x => x.Id == featureId);
        else
            query = query.Where(x => x.Code == request.FeatureCode);

        if (!string.IsNullOrWhiteSpace(request.ModuleCode))
            query = query.Where(x => x.Module.Code == request.ModuleCode);
        if (!string.IsNullOrWhiteSpace(request.PspCode))
            query = query.Where(x => x.Module.PspService.Psp.Code == request.PspCode);

        // Taking two is enough to detect ambiguity without loading a large
        // result set when the caller omitted the optional scope.
        var matches = await query.Take(2).ToListAsync(cancellationToken);
        if (matches.Count == 0)
        {
            if (!string.IsNullOrWhiteSpace(request.PspCode)
                && !await _db.Psps.AsNoTracking().AnyAsync(
                    x => x.Code == request.PspCode, cancellationToken))
            {
                throw new PspNotFoundException(request.PspCode);
            }

            var missingCode = !string.IsNullOrWhiteSpace(request.FeatureCode)
                ? request.FeatureCode
                : $"id {request.FeatureId}";
            throw new FeatureNotFoundException(missingCode);
        }
        if (matches.Count > 1)
            throw new AmbiguousFeatureConfigurationException(request.FeatureCode);

        var feature = matches[0];
        if (!_activationChecker.IsFeatureActive(feature))
            throw new FeatureNotActiveException(feature.Code);

        var aggregate = await LoadAggregateAsync(feature, cancellationToken);
        var composed = _composer.Compose(aggregate);
        var result = ConfigurationDtoMapper.ToDto(composed);
        var canonicalKey = ConfigurationCache.BuildKey(
            result.PspCode,
            result.ModuleCode,
            result.FeatureCode);
        _cache.Set(canonicalKey, result);
        if (cacheKey is not null && !cacheKey.Equals(canonicalKey, StringComparison.OrdinalIgnoreCase))
            _cache.Set(cacheKey, result);
        return result;
    }

    private static string? BuildRequestCacheKey(ResolveFeatureConfigurationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.PspCode)
            || string.IsNullOrWhiteSpace(request.ModuleCode)
            || string.IsNullOrWhiteSpace(request.FeatureCode))
            return null;
        return ConfigurationCache.BuildKey(
            request.PspCode,
            request.ModuleCode,
            request.FeatureCode);
    }

    private async Task<FeatureConfigurationAggregate> LoadAggregateAsync(
        Feature feature,
        CancellationToken cancellationToken)
    {
        // A DbContext does not support concurrent queries. Keep these loads
        // sequential; AsSplitQuery avoids Cartesian products for object graphs.
        var form = await LoadFormAsync(feature.Id, cancellationToken);
        var grid = await _db.GridConfigs.AsNoTracking()
            .Include(x => x.Columns)
            .SingleOrDefaultAsync(x => x.FeatureId == feature.Id, cancellationToken);
        var search = await LoadSearchAsync(feature.Id, cancellationToken);
        var menu = await _db.ContextMenuConfigs.AsNoTracking()
            .Include(x => x.Actions)
            .SingleOrDefaultAsync(x => x.FeatureId == feature.Id, cancellationToken);
        var extensions = await LoadExtensionsAsync(feature.Id, cancellationToken);

        return new FeatureConfigurationAggregate
        {
            Feature = feature,
            FormConfig = form,
            GridConfig = grid,
            SearchBoxConfig = search,
            ContextMenuConfig = menu,
            Extensions = extensions
        };
    }

    private async Task<FormConfig?> LoadFormAsync(long featureId, CancellationToken cancellationToken)
    {
        return await _db.FormConfigs.AsNoTracking()
            .Where(x => x.FeatureId == featureId)
            .Include(x => x.Groups)
            .Include(x => x.Fields).ThenInclude(x => x.Validators).ThenInclude(x => x.ValidatorType)
            .Include(x => x.Fields).ThenInclude(x => x.Validators).ThenInclude(x => x.Parameters).ThenInclude(x => x.ParameterDefinition)
            .Include(x => x.Fields).ThenInclude(x => x.Lookup).ThenInclude(x => x.LookupSource)
            .Include(x => x.Fields).ThenInclude(x => x.DataPicker)
            .AsSplitQuery()
            .SingleOrDefaultAsync(cancellationToken);
    }

    private async Task<SearchBoxConfig?> LoadSearchAsync(
        long featureId,
        CancellationToken cancellationToken)
    {
        return await _db.SearchBoxConfigs.AsNoTracking()
            .Where(x => x.FeatureId == featureId)
            .Include(x => x.Fields).ThenInclude(x => x.LookupSource)
            .Include(x => x.Fields).ThenInclude(x => x.Options)
            .AsSplitQuery()
            .SingleOrDefaultAsync(cancellationToken);
    }

    private async Task<List<FeatureExtension>> LoadExtensionsAsync(
        long featureId,
        CancellationToken cancellationToken)
    {
        var extensions = await _db.FeatureExtensions.AsNoTracking()
            .Where(x => x.TargetFeatureId == featureId)
            .Include(x => x.SourceFeature).ThenInclude(x => x.Module).ThenInclude(x => x.PspService)
            .Include(x => x.TargetFeature).ThenInclude(x => x.Module).ThenInclude(x => x.PspService)
            .ToListAsync(cancellationToken);

        var active = extensions.Where(_activationChecker.IsExtensionActive).ToList();
        if (active.Count == 0)
            return active;

        var extensionIds = active.Select(x => (long?)x.Id).ToArray();
        var groups = await _db.FormGroups.AsNoTracking()
            .Where(x => extensionIds.Contains(x.FeatureExtensionId))
            .ToListAsync(cancellationToken);
        var fields = await _db.FormFields.AsNoTracking()
            .Where(x => extensionIds.Contains(x.FeatureExtensionId))
            .Include(x => x.Validators).ThenInclude(x => x.ValidatorType)
            .Include(x => x.Validators).ThenInclude(x => x.Parameters).ThenInclude(x => x.ParameterDefinition)
            .Include(x => x.Lookup).ThenInclude(x => x.LookupSource)
            .Include(x => x.DataPicker)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
        var columns = await _db.GridColumns.AsNoTracking()
            .Where(x => extensionIds.Contains(x.FeatureExtensionId))
            .ToListAsync(cancellationToken);
        var searchFields = await _db.SearchFields.AsNoTracking()
            .Where(x => extensionIds.Contains(x.FeatureExtensionId))
            .Include(x => x.LookupSource)
            .Include(x => x.Options)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
        var actions = await _db.ContextMenuActions.AsNoTracking()
            .Where(x => extensionIds.Contains(x.FeatureExtensionId))
            .ToListAsync(cancellationToken);

        foreach (var extension in active)
        {
            extension.FormGroups = groups.Where(x => x.FeatureExtensionId == extension.Id).ToList();
            extension.FormFields = fields.Where(x => x.FeatureExtensionId == extension.Id).ToList();
            extension.GridColumns = columns.Where(x => x.FeatureExtensionId == extension.Id).ToList();
            extension.SearchFields = searchFields.Where(x => x.FeatureExtensionId == extension.Id).ToList();
            extension.ContextMenuActions = actions.Where(x => x.FeatureExtensionId == extension.Id).ToList();
        }

        return active;
    }
}
