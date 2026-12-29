using System.Collections;
using System.Globalization;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Intek_BackofficeConfig.Application.Configuration;
using Intek_BackofficeConfig.Contracts.Models.Form;
using Intek_BackofficeConfig.Contracts.Strategies;
using Intek_BackofficeConfig.Infrastructure.Configurations;
using Intek_BackofficeConfig.Infrastructure.Caching;
using Intek_BackofficeConfig.Infrastructure.Persistence;
using LegacyAction = Intek_BackofficeConfig.Contracts.Models.Form.ContextMenuAction;
using LegacyConfig = Intek_BackofficeConfig.Contracts.Models.Config;
using LegacyFeature = Intek_BackofficeConfig.Contracts.Models.Feature;
using LegacyFormField = Intek_BackofficeConfig.Contracts.Models.Form.FormField;
using LegacyFormGroup = Intek_BackofficeConfig.Contracts.Models.Form.FormGroupConfig;
using LegacyModule = Intek_BackofficeConfig.Contracts.Models.Module;
using LegacySearchField = Intek_BackofficeConfig.Contracts.Models.Searchbox.SearchBoxConfig;
using DomainContextMenuConfig = Intek_BackofficeConfig.Domain.Entities.ContextMenuConfig;
using DomainFeature = Intek_BackofficeConfig.Domain.Entities.Feature;
using DomainFeatureExtension = Intek_BackofficeConfig.Domain.Entities.FeatureExtension;
using DomainFormConfig = Intek_BackofficeConfig.Domain.Entities.FormConfig;
using DomainFormField = Intek_BackofficeConfig.Domain.Entities.FormField;
using DomainFormGroup = Intek_BackofficeConfig.Domain.Entities.FormGroup;
using DomainFormLayoutType = Intek_BackofficeConfig.Domain.Entities.FormLayoutType;
using DomainGridConfig = Intek_BackofficeConfig.Domain.Entities.GridConfig;
using DomainLookupSource = Intek_BackofficeConfig.Domain.Entities.LookupSource;
using DomainModule = Intek_BackofficeConfig.Domain.Entities.Module;
using DomainPsp = Intek_BackofficeConfig.Domain.Entities.Psp;
using DomainPspSeedState = Intek_BackofficeConfig.Domain.Entities.PspSeedState;
using DomainPspService = Intek_BackofficeConfig.Domain.Entities.PspService;
using DomainSearchBoxConfig = Intek_BackofficeConfig.Domain.Entities.SearchBoxConfig;
using DomainService = Intek_BackofficeConfig.Domain.Entities.Service;
using DomainValidatorParameterDataType = Intek_BackofficeConfig.Domain.Entities.ValidatorParameterDataType;
using DomainValidatorParameterDefinition = Intek_BackofficeConfig.Domain.Entities.ValidatorParameterDefinition;
using DomainValidatorType = Intek_BackofficeConfig.Domain.Entities.ValidatorType;

namespace Intek_BackofficeConfig.Infrastructure.Persistence.Seeding;

public interface IConfigurationSeeder
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}

internal sealed class ConfigurationSeeder : IConfigurationSeeder
{
    private readonly ConfigurationDbContext _db;
    private readonly IReadOnlyDictionary<string, IClientConfigStrategy> _strategies;
    private readonly ConfigurationSeedOptions _options;
    private readonly IConfigurationCache _cache;
    private readonly Dictionary<string, DomainValidatorType> _validatorTypes = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, DomainLookupSource> _lookupSources = new(StringComparer.OrdinalIgnoreCase);
    private LegacyConfigurationMapper _mapper = null!;
    private Catalog _catalog = new();

    public ConfigurationSeeder(
        ConfigurationDbContext db,
        IEnumerable<IClientConfigStrategy> strategies,
        IOptions<ConfigurationSeedOptions> options,
        IConfigurationCache cache)
    {
        _db = db;
        _strategies = strategies.ToDictionary(x => x.ClientName, x => x, StringComparer.OrdinalIgnoreCase);
        _options = options.Value;
        _cache = cache;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (!_options.Enabled)
            return;
        if (string.IsNullOrWhiteSpace(_options.Version))
            throw new ConfigurationException("A non-empty seed version is required.");

        // The legacy strategies are seed inputs only. The old FeatureComposer is
        // deliberately not used for runtime composition.
        var configs = _strategies.Values
            .OrderBy(x => x.ClientName, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                x => x.ClientName,
                x => x.Build() ?? throw new ConfigurationException(
                    $"Configuration strategy '{x.ClientName}' returned null."),
                StringComparer.OrdinalIgnoreCase);

        foreach (var pair in configs)
        {
            if (string.IsNullOrWhiteSpace(pair.Value.ClientName)
                || !string.Equals(pair.Key, pair.Value.ClientName, StringComparison.OrdinalIgnoreCase))
            {
                throw new ConfigurationException(
                    $"Strategy '{pair.Key}' returned a configuration for a different ClientName.");
            }
        }

        _catalog = BuildCatalog(configs.Values);

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        await EnsureValidatorTypesAsync(cancellationToken);
        await EnsureLookupSourcesAsync(configs.Values, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);

        _mapper = new LegacyConfigurationMapper(_validatorTypes, _lookupSources);
        var affectedPsps = new List<string>();

        foreach (var pair in configs.OrderBy(x => x.Key, StringComparer.OrdinalIgnoreCase))
        {
            if (await IsSeedAppliedAsync(pair.Key, cancellationToken))
                continue;

            affectedPsps.Add(pair.Key);
            var psp = await EnsurePspAsync(pair.Key, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);

            // Every PSP receives the union structure. Source records from this
            // PSP's strategy supply only its configuration and activation values.
            var structure = await EnsureStructureAsync(psp, pair.Value, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);

            await EnsureBaseConfigurationsAsync(structure, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);

            await EnsureExtensionsAsync(structure, cancellationToken);

            _db.PspSeedStates.Add(new DomainPspSeedState
            {
                Psp = psp,
                PspId = psp.Id,
                Version = _options.Version,
                AppliedAtUtc = DateTime.UtcNow
            });
            await _db.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        // Invalidate only after commit so readers cannot cache uncommitted data.
        foreach (var pspCode in affectedPsps)
            _cache.InvalidatePsp(pspCode);
    }

    private async Task<bool> IsSeedAppliedAsync(string pspCode, CancellationToken cancellationToken)
    {
        return await _db.PspSeedStates.AsNoTracking().AnyAsync(
            x => x.Psp.Code == pspCode && x.Version == _options.Version,
            cancellationToken);
    }

    private async Task<DomainPsp> EnsurePspAsync(string code, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ConfigurationException("A PSP seed code is required.");
        code = code.Trim();

        var psp = await _db.Psps.SingleOrDefaultAsync(x => x.Code == code, cancellationToken);
        if (psp is not null)
            return psp;

        psp = new DomainPsp
        {
            Code = code,
            Name = code,
            Abbreviation = code
        };
        _db.Psps.Add(psp);
        return psp;
    }

    private async Task<PspStructure> EnsureStructureAsync(
        DomainPsp psp,
        LegacyConfig config,
        CancellationToken cancellationToken)
    {
        var result = new PspStructure { Psp = psp };
        var sourceModules = new Dictionary<string, LegacyModule>(StringComparer.OrdinalIgnoreCase);
        foreach (var sourceModule in config.Modules ?? new List<LegacyModule>())
        {
            if (sourceModule is null || string.IsNullOrWhiteSpace(sourceModule.ModuleName))
                throw new ConfigurationException($"PSP '{psp.Code}' contains a module without a code.");
            sourceModules[sourceModule.ModuleName.Trim()] = sourceModule;
        }

        foreach (var catalogModule in _catalog.Modules.Values.OrderBy(x => x.Code, StringComparer.OrdinalIgnoreCase))
        {
            sourceModules.TryGetValue(catalogModule.Code, out var sourceModule);
            var moduleEnabled = sourceModule?.Enabled ?? false;

            var service = await EnsureServiceAsync(catalogModule.Code, cancellationToken);
            var pspService = await EnsurePspServiceAsync(psp, service, moduleEnabled, cancellationToken);
            var module = await EnsureModuleAsync(
                pspService,
                catalogModule.Code,
                sourceModule?.ModuleName ?? catalogModule.Code,
                moduleEnabled,
                cancellationToken);

            var moduleStructure = new ModuleStructure
            {
                Source = sourceModule,
                Entity = module
            };
            result.Modules[catalogModule.Code] = moduleStructure;

            var sourceFeatures = new Dictionary<string, LegacyFeature>(StringComparer.OrdinalIgnoreCase);
            if (sourceModule?.Features is not null)
            {
                foreach (var sourceFeature in sourceModule.Features)
                {
                    if (sourceFeature is null || string.IsNullOrWhiteSpace(sourceFeature.FeatureName))
                        throw new ConfigurationException(
                            $"Module '{catalogModule.Code}' for PSP '{psp.Code}' contains a feature without a code.");
                    sourceFeatures[sourceFeature.FeatureName.Trim()] = sourceFeature;
                }
            }

            foreach (var catalogFeature in catalogModule.Features.Values.OrderBy(x => x.Code, StringComparer.OrdinalIgnoreCase))
            {
                sourceFeatures.TryGetValue(catalogFeature.Code, out var sourceFeature);
                var feature = await EnsureFeatureAsync(
                    module,
                    catalogFeature.Code,
                    sourceFeature?.Enabled ?? false,
                    cancellationToken);

                moduleStructure.Features[catalogFeature.Code] = new FeatureStructure
                {
                    Source = sourceFeature,
                    Entity = feature
                };
            }
        }

        return result;
    }

    private async Task<DomainService> EnsureServiceAsync(string code, CancellationToken cancellationToken)
    {
        var service = await _db.Services.SingleOrDefaultAsync(x => x.Code == code, cancellationToken);
        if (service is not null)
            return service;

        service = new DomainService { Code = code, Name = code };
        _db.Services.Add(service);
        return service;
    }

    private async Task<DomainPspService> EnsurePspServiceAsync(
        DomainPsp psp,
        DomainService service,
        bool isEnabled,
        CancellationToken cancellationToken)
    {
        DomainPspService? pspService = null;
        if (psp.Id != 0 && service.Id != 0)
        {
            pspService = await _db.PspServices.SingleOrDefaultAsync(
                x => x.PspId == psp.Id && x.ServiceId == service.Id,
                cancellationToken);
        }

        if (pspService is null && (psp.Id == 0 || service.Id == 0))
        {
            pspService = psp.Services.FirstOrDefault(x =>
                x.Service == service || (service.Id != 0 && x.ServiceId == service.Id));
        }

        if (pspService is null)
        {
            pspService = new DomainPspService
            {
                Psp = psp,
                PspId = psp.Id,
                Service = service,
                ServiceId = service.Id,
                IsEnabled = isEnabled
            };
            _db.PspServices.Add(pspService);
        }

        // Keep navigation available for ownership checks before SaveChanges.
        pspService.Psp = psp;
        pspService.PspId = psp.Id;
        pspService.Service = service;
        pspService.ServiceId = service.Id;
        return pspService;
    }

    private async Task<DomainModule> EnsureModuleAsync(
        DomainPspService pspService,
        string code,
        string name,
        bool isEnabled,
        CancellationToken cancellationToken)
    {
        DomainModule? module = null;
        if (pspService.Id != 0)
        {
            module = await _db.Modules.SingleOrDefaultAsync(
                x => x.PspServiceId == pspService.Id && x.Code == code,
                cancellationToken);
        }
        else
        {
            module = pspService.Modules.FirstOrDefault(x => x.Code == code);
        }

        if (module is null)
        {
            module = new DomainModule
            {
                PspService = pspService,
                PspServiceId = pspService.Id,
                Code = code,
                Name = name,
                IsEnabled = isEnabled
            };
            _db.Modules.Add(module);
        }

        module.PspService = pspService;
        module.PspServiceId = pspService.Id;
        return module;
    }

    private async Task<DomainFeature> EnsureFeatureAsync(
        DomainModule module,
        string code,
        bool isEnabled,
        CancellationToken cancellationToken)
    {
        DomainFeature? feature = null;
        if (module.Id != 0)
        {
            feature = await _db.Features.SingleOrDefaultAsync(
                x => x.ModuleId == module.Id && x.Code == code,
                cancellationToken);
        }
        else
        {
            feature = module.Features.FirstOrDefault(x => x.Code == code);
        }

        if (feature is null)
        {
            feature = new DomainFeature
            {
                Module = module,
                ModuleId = module.Id,
                Code = code,
                Name = code,
                IsEnabled = isEnabled
            };
            _db.Features.Add(feature);
        }

        feature.Module = module;
        feature.ModuleId = module.Id;
        return feature;
    }

    private async Task EnsureBaseConfigurationsAsync(
        PspStructure structure,
        CancellationToken cancellationToken)
    {
        foreach (var feature in structure.Features.OrderBy(x => x.Entity.Code, StringComparer.OrdinalIgnoreCase))
        {
            feature.FormConfig = await _db.FormConfigs
                .Include(x => x.Groups)
                .Include(x => x.Fields)
                .SingleOrDefaultAsync(x => x.FeatureId == feature.Entity.Id, cancellationToken);
            if (feature.FormConfig is null && feature.Source?.FormConfig is not null)
            {
                feature.FormConfig = _mapper.MapForm(feature.Source.FormConfig, feature.Entity);
                feature.Entity.FormConfig = feature.FormConfig;
                _db.FormConfigs.Add(feature.FormConfig);
            }

            feature.GridConfig = await _db.GridConfigs
                .Include(x => x.Columns)
                .SingleOrDefaultAsync(x => x.FeatureId == feature.Entity.Id, cancellationToken);
            if (feature.GridConfig is null && feature.Source is not null)
            {
                feature.GridConfig = _mapper.MapGrid(feature.Source, feature.Entity);
                if (feature.GridConfig is not null)
                {
                    feature.Entity.GridConfig = feature.GridConfig;
                    _db.GridConfigs.Add(feature.GridConfig);
                }
            }

            feature.SearchConfig = await _db.SearchBoxConfigs
                .Include(x => x.Fields)
                .SingleOrDefaultAsync(x => x.FeatureId == feature.Entity.Id, cancellationToken);
            if (feature.SearchConfig is null && feature.Source is not null)
            {
                feature.SearchConfig = _mapper.MapSearch(feature.Source, feature.Entity);
                if (feature.SearchConfig is not null)
                {
                    feature.Entity.SearchBoxConfig = feature.SearchConfig;
                    _db.SearchBoxConfigs.Add(feature.SearchConfig);
                }
            }

            feature.MenuConfig = await _db.ContextMenuConfigs
                .Include(x => x.Actions)
                .SingleOrDefaultAsync(x => x.FeatureId == feature.Entity.Id, cancellationToken);
            if (feature.MenuConfig is null && feature.Source is not null)
            {
                feature.MenuConfig = _mapper.MapContextMenu(feature.Source, feature.Entity);
                if (feature.MenuConfig is not null)
                {
                    feature.Entity.ContextMenuConfig = feature.MenuConfig;
                    _db.ContextMenuConfigs.Add(feature.MenuConfig);
                }
            }
        }
    }

    private async Task EnsureExtensionsAsync(
        PspStructure structure,
        CancellationToken cancellationToken)
    {
        foreach (var catalogExtension in _catalog.Extensions.OrderBy(x => x.Source.Module.Code, StringComparer.OrdinalIgnoreCase)
                     .ThenBy(x => x.Source.Code, StringComparer.OrdinalIgnoreCase)
                     .ThenBy(x => x.Target.Module.Code, StringComparer.OrdinalIgnoreCase)
                     .ThenBy(x => x.Target.Code, StringComparer.OrdinalIgnoreCase))
        {
            var affects = catalogExtension.Affects
                .Where(x => string.Equals(x.PspCode, structure.Psp.Code, StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => x.Order)
                .ThenBy(x => x.Signature, StringComparer.Ordinal)
                .ToList();
            if (affects.Count == 0)
                continue; // The union structure is shared; extension payloads are not.

            var source = GetRequiredFeature(structure, catalogExtension.Source);
            var target = GetRequiredFeature(structure, catalogExtension.Target);
            if (source.Entity.Id == target.Entity.Id)
                throw new ConfigurationException(
                    $"Extension Source and Target cannot be the same Feature '{source.Entity.Code}'.");
            if (source.Entity.Module.PspService.PspId != target.Entity.Module.PspService.PspId)
                throw new ConfigurationException(
                    $"Extension '{source.Entity.Code}' and target '{target.Entity.Code}' belong to different PSPs.");

            var existing = await _db.FeatureExtensions.SingleOrDefaultAsync(
                x => x.SourceFeatureId == source.Entity.Id && x.TargetFeatureId == target.Entity.Id,
                cancellationToken);
            if (existing is not null)
                continue; // Never overwrite PSP-customized extension configuration.

            var extension = new DomainFeatureExtension
            {
                SourceFeature = source.Entity,
                SourceFeatureId = source.Entity.Id,
                TargetFeature = target.Entity,
                TargetFeatureId = target.Entity.Id,
                IsEnabled = true,
                DisplayOrder = affects.Min(x => x.Order)
            };
            _db.FeatureExtensions.Add(extension);

            foreach (var catalogAffect in affects)
            {
                switch (catalogAffect.Affect.Type)
                {
                    case AffectType.AddField:
                        AddFormContribution(target, extension, catalogAffect.Affect.Payload);
                        break;
                    case AffectType.AddContextAction:
                        AddMenuContribution(target, extension, catalogAffect.Affect.Payload);
                        break;
                    default:
                        throw new ConfigurationException(
                            $"Unsupported affect type '{catalogAffect.Affect.Type}'.");
                }
            }
        }
    }

    private static FeatureStructure GetRequiredFeature(PspStructure structure, CatalogFeature feature)
    {
        if (!structure.Modules.TryGetValue(feature.Module.Code, out var module)
            || !module.Features.TryGetValue(feature.Code, out var result))
        {
            throw new ConfigurationException(
                $"The union structure is missing '{feature.Module.Code}:{feature.Code}'.");
        }
        return result;
    }

    private void AddFormContribution(
        FeatureStructure target,
        DomainFeatureExtension extension,
        IList<object>? payload)
    {
        if (payload is null)
            return;

        var form = EnsureForm(target, payload.OfType<LegacyFormGroup>().Any());
        var order = extension.FormGroups.Count + extension.FormFields.Count;
        foreach (var item in payload)
        {
            switch (item)
            {
                case LegacyFormGroup group:
                    var mappedGroup = _mapper.MapGroup(group, form, extension, order++);
                    form.Groups.Add(mappedGroup);
                    extension.FormGroups.Add(mappedGroup);
                    break;
                case LegacyFormField field:
                    var mappedField = _mapper.MapField(field, form, null, extension, order++);
                    form.Fields.Add(mappedField);
                    extension.FormFields.Add(mappedField);
                    break;
                default:
                    throw new ConfigurationException(
                        $"Unsupported AddField payload '{item?.GetType().Name}' for Feature '{target.Entity.Code}'.");
            }
        }

        EnsureUnique(form.Groups.Select(x => x.Code), $"FormGroup in '{target.Entity.Code}'");
        EnsureUnique(form.Fields.Select(x => x.Key), $"FormField in '{target.Entity.Code}'");
        LegacyConfigurationMapper.ValidateFormLayout(form);
    }

    private void AddMenuContribution(
        FeatureStructure target,
        DomainFeatureExtension extension,
        IList<object>? payload)
    {
        if (payload is null)
            return;

        var menu = EnsureMenu(target);
        var order = extension.ContextMenuActions.Count;
        foreach (var item in payload)
        {
            if (item is not LegacyAction action)
                throw new ConfigurationException(
                    $"Unsupported AddContextAction payload '{item?.GetType().Name}' for Feature '{target.Entity.Code}'.");
            var mapped = _mapper.MapAction(action, menu, extension, order++);
            menu.Actions.Add(mapped);
            extension.ContextMenuActions.Add(mapped);
        }

        EnsureUnique(menu.Actions.Select(x => x.ActionCode), $"ContextMenuAction in '{target.Entity.Code}'");
    }

    private DomainFormConfig EnsureForm(FeatureStructure target, bool grouped)
    {
        if (target.FormConfig is not null)
            return target.FormConfig;

        var layout = grouped || string.Equals(
            target.Source?.FormConfig?.Type,
            "group",
            StringComparison.OrdinalIgnoreCase)
            ? DomainFormLayoutType.Grouped
            : DomainFormLayoutType.Simple;
        var form = new DomainFormConfig
        {
            Feature = target.Entity,
            FeatureId = target.Entity.Id,
            LayoutType = layout,
            IsEnabled = true
        };
        target.FormConfig = form;
        target.Entity.FormConfig = form;
        _db.FormConfigs.Add(form);
        return form;
    }

    private DomainContextMenuConfig EnsureMenu(FeatureStructure target)
    {
        if (target.MenuConfig is not null)
            return target.MenuConfig;

        var menu = new DomainContextMenuConfig
        {
            Feature = target.Entity,
            FeatureId = target.Entity.Id,
            IsEnabled = true
        };
        target.MenuConfig = menu;
        target.Entity.ContextMenuConfig = menu;
        _db.ContextMenuConfigs.Add(menu);
        return menu;
    }

    private static Catalog BuildCatalog(IEnumerable<LegacyConfig> configs)
    {
        var catalog = new Catalog();
        var definitions = new List<CatalogSourceDefinition>();

        foreach (var config in configs.OrderBy(x => x.ClientName, StringComparer.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(config.ClientName))
                throw new ConfigurationException("A configuration strategy returned an empty ClientName.");
            var pspCode = config.ClientName.Trim();
            var moduleCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var sourceModule in config.Modules ?? new List<LegacyModule>())
            {
                if (sourceModule is null || string.IsNullOrWhiteSpace(sourceModule.ModuleName))
                    throw new ConfigurationException($"PSP '{pspCode}' contains a module without a code.");
                var moduleCode = sourceModule.ModuleName.Trim();
                if (!moduleCodes.Add(moduleCode))
                    throw new ConfigurationException($"PSP '{pspCode}' contains duplicate Module '{moduleCode}'.");

                var catalogModule = catalog.GetModule(moduleCode);
                var featureCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var sourceFeature in sourceModule.Features ?? new List<LegacyFeature>())
                {
                    if (sourceFeature is null || string.IsNullOrWhiteSpace(sourceFeature.FeatureName))
                        throw new ConfigurationException(
                            $"Module '{moduleCode}' for PSP '{pspCode}' contains a feature without a code.");
                    var featureCode = sourceFeature.FeatureName.Trim();
                    if (!featureCodes.Add(featureCode))
                        throw new ConfigurationException(
                            $"Duplicate Feature code '{featureCode}' in Module '{moduleCode}' for PSP '{pspCode}'.");

                    var catalogFeature = catalog.GetFeature(catalogModule, featureCode);
                    definitions.Add(new CatalogSourceDefinition(pspCode, catalogModule, catalogFeature, sourceFeature));
                }
            }
        }

        foreach (var definition in definitions.OrderBy(x => x.PspCode, StringComparer.OrdinalIgnoreCase)
                     .ThenBy(x => x.Module.Code, StringComparer.OrdinalIgnoreCase)
                     .ThenBy(x => x.Feature.Code, StringComparer.OrdinalIgnoreCase))
        {
            var affects = definition.Source.Affects ?? new List<FeatureAffect>();
            for (var index = 0; index < affects.Count; index++)
            {
                var affect = affects[index]
                             ?? throw new ConfigurationException(
                                 $"Feature '{definition.Feature.Code}' contains a null affect.");
                if (affect.Type == AffectType.ModifyValidator)
                    throw new ConfigurationException(
                        $"ModifyValidator extensions are not supported; move the validator to the target FormField explicitly.");

                var target = ResolveCatalogTarget(catalog, definition.Feature, affect.TargetFeature);
                if (ReferenceEquals(target, definition.Feature))
                    throw new ConfigurationException(
                        $"Extension Source and Target cannot be the same Feature '{definition.Feature.Code}'.");

                var extension = catalog.GetExtension(definition.Feature, target);
                var signature = LegacySignature(affect);
                if (extension.Affects.Any(x =>
                        string.Equals(x.PspCode, definition.PspCode, StringComparison.OrdinalIgnoreCase)
                        && x.Signature == signature))
                    continue; // The same factory is used more than once by one PSP.
                extension.Affects.Add(new CatalogAffect(definition.PspCode, affect, signature, index));
            }
        }

        return catalog;
    }

    private static CatalogFeature ResolveCatalogTarget(
        Catalog catalog,
        CatalogFeature source,
        string targetCode)
    {
        if (string.IsNullOrWhiteSpace(targetCode))
            throw new ConfigurationException($"Feature '{source.Code}' has an empty extension target.");

        // The legacy composer resolved affects within the source module's
        // feature list. Preserve that scope before considering global names.
        var local = source.Module.Features.Values
            .Where(x => string.Equals(x.Code, targetCode, StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (local.Count == 1)
            return local[0];
        if (local.Count > 1)
        {
            throw new ConfigurationException(
                $"Extension target '{targetCode}' from '{source.Module.Code}:{source.Code}' is ambiguous.");
        }

        var all = catalog.Modules.Values.SelectMany(x => x.Features.Values).ToList();
        var exact = all.Where(x => string.Equals(x.Code, targetCode, StringComparison.OrdinalIgnoreCase)).ToList();
        var qualified = all.Where(x => string.Equals(
            $"{x.Module.Code}:{x.Code}", targetCode, StringComparison.OrdinalIgnoreCase)).ToList();
        // FeatureName values are already stored verbatim. Prefer that exact
        // legacy identity; only use Module:Feature shorthand when no raw match
        // exists (for example Issuer:CardIssueRequest).
        var candidates = exact.Count > 0 ? exact : qualified;
        if (candidates.Count != 1)
        {
            throw new ConfigurationException(
                $"Extension target '{targetCode}' from '{source.Module.Code}:{source.Code}' must identify exactly one Feature. " +
                "Use ModuleCode:FeatureCode when the code is not unique.");
        }
        return candidates[0];
    }

    private static string LegacySignature(object? value)
    {
        if (value is null)
            return "null";

        var type = value.GetType();
        if (type.IsPrimitive || type.IsEnum || value is string or decimal or DateTime or DateTimeOffset or Guid or TimeSpan)
            return Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
        if (value is System.Text.Json.JsonElement json)
            return json.GetRawText();
        if (value is IEnumerable sequence && value is not string)
            return "[" + string.Join(",", sequence.Cast<object?>().Select(LegacySignature)) + "]";

        var properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(x => x.CanRead && x.GetIndexParameters().Length == 0 && x.Name != "Affects")
            .OrderBy(x => x.Name, StringComparer.Ordinal);
        return type.Name + "{" + string.Join(",", properties.Select(
            x => x.Name + "=" + LegacySignature(x.GetValue(value)))) + "}";
    }

    private async Task EnsureValidatorTypesAsync(CancellationToken cancellationToken)
    {
        foreach (var definition in ValidatorDefinitions())
        {
            var type = await _db.ValidatorTypes.Include(x => x.Parameters)
                .SingleOrDefaultAsync(x => x.Code == definition.Code, cancellationToken);
            if (type is null)
            {
                type = new DomainValidatorType
                {
                    Code = definition.Code,
                    Name = definition.Name,
                    IsEnabled = true
                };
                _db.ValidatorTypes.Add(type);
            }

            foreach (var parameter in definition.Parameters)
            {
                if (type.Parameters.Any(x => x.Key == parameter.Key))
                    continue;
                type.Parameters.Add(new DomainValidatorParameterDefinition
                {
                    ValidatorType = type,
                    Key = parameter.Key,
                    DataType = parameter.DataType,
                    IsRequired = parameter.Required,
                    AllowMultiple = parameter.Multiple
                });
            }
            _validatorTypes[type.Code] = type;
        }
    }

    private async Task EnsureLookupSourcesAsync(
        IEnumerable<LegacyConfig> configs,
        CancellationToken cancellationToken)
    {
        var codes = configs
            .SelectMany(x => x.Modules ?? new List<LegacyModule>())
            .SelectMany(x => x.Features ?? new List<LegacyFeature>())
            .SelectMany(x => x.SearchBoxConfigs ?? Enumerable.Empty<LegacySearchField>())
            .Select(x => x.LookupItems?.SourceKey)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x, StringComparer.OrdinalIgnoreCase);

        foreach (var code in codes)
        {
            if (_lookupSources.ContainsKey(code))
                continue;
            var source = await _db.LookupSources.SingleOrDefaultAsync(
                x => x.Code == code, cancellationToken);
            if (source is null)
            {
                source = new DomainLookupSource { Code = code, Name = code, IsEnabled = true };
                _db.LookupSources.Add(source);
            }
            _lookupSources[code] = source;
        }
    }

    private static IEnumerable<ValidatorSeed> ValidatorDefinitions()
    {
        yield return new ValidatorSeed("required", "Required", Array.Empty<ParameterSeed>());
        yield return new ValidatorSeed("pattern", "Pattern",
            new[] { new ParameterSeed("value", DomainValidatorParameterDataType.String, true, false) });
        yield return new ValidatorSeed("exactLength", "Exact length",
            new[] { new ParameterSeed("value", DomainValidatorParameterDataType.Integer, true, false) });
        yield return new ValidatorSeed("allowedLengths", "Allowed lengths",
            new[] { new ParameterSeed("values", DomainValidatorParameterDataType.Integer, true, true) });
        yield return new ValidatorSeed("email", "Email", Array.Empty<ParameterSeed>());
        yield return new ValidatorSeed("minLength", "Minimum length",
            new[] { new ParameterSeed("value", DomainValidatorParameterDataType.Integer, true, false) });
        yield return new ValidatorSeed("maxLength", "Maximum length",
            new[] { new ParameterSeed("value", DomainValidatorParameterDataType.Integer, true, false) });
        yield return new ValidatorSeed("min", "Minimum",
            new[] { new ParameterSeed("value", DomainValidatorParameterDataType.Integer, true, false) });
        yield return new ValidatorSeed("max", "Maximum",
            new[] { new ParameterSeed("value", DomainValidatorParameterDataType.Integer, true, false) });
        yield return new ValidatorSeed("postalCode", "Postal code", Array.Empty<ParameterSeed>());
        yield return new ValidatorSeed("mobile", "Mobile", Array.Empty<ParameterSeed>());
        yield return new ValidatorSeed("match", "Match field",
            new[] { new ParameterSeed("value", DomainValidatorParameterDataType.String, true, false) });
        yield return new ValidatorSeed("compare", "Compare fields",
            new[]
            {
                new ParameterSeed("field", DomainValidatorParameterDataType.String, true, false),
                new ParameterSeed("operator", DomainValidatorParameterDataType.String, true, false)
            });
    }

    private static void EnsureUnique(IEnumerable<string> keys, string owner)
    {
        var materialized = keys.ToList();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in materialized)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ConfigurationException($"A required key is missing in {owner}.");
            if (!seen.Add(key))
                throw new ConfigurationException($"Duplicate key '{key}' in {owner}.");
        }
    }

    private sealed class Catalog
    {
        private readonly Dictionary<(CatalogFeature Source, CatalogFeature Target), CatalogExtension> _extensions = new();

        public Dictionary<string, CatalogModule> Modules { get; } = new(StringComparer.OrdinalIgnoreCase);
        public IReadOnlyCollection<CatalogExtension> Extensions => _extensions.Values;

        public CatalogModule GetModule(string code)
        {
            if (!Modules.TryGetValue(code, out var module))
            {
                module = new CatalogModule { Code = code };
                Modules[code] = module;
            }
            return module;
        }

        public CatalogFeature GetFeature(CatalogModule module, string code)
        {
            if (!module.Features.TryGetValue(code, out var feature))
            {
                feature = new CatalogFeature { Module = module, Code = code };
                module.Features[code] = feature;
            }
            return feature;
        }

        public CatalogExtension GetExtension(CatalogFeature source, CatalogFeature target)
        {
            var key = (source, target);
            if (!_extensions.TryGetValue(key, out var extension))
            {
                extension = new CatalogExtension { Source = source, Target = target };
                _extensions[key] = extension;
            }
            return extension;
        }
    }

    private sealed class CatalogModule
    {
        public string Code { get; init; } = null!;
        public Dictionary<string, CatalogFeature> Features { get; } = new(StringComparer.OrdinalIgnoreCase);
    }

    private sealed class CatalogFeature
    {
        public CatalogModule Module { get; init; } = null!;
        public string Code { get; init; } = null!;
    }

    private sealed class CatalogExtension
    {
        public CatalogFeature Source { get; init; } = null!;
        public CatalogFeature Target { get; init; } = null!;
        public List<CatalogAffect> Affects { get; } = new();
    }

    private sealed record CatalogSourceDefinition(
        string PspCode,
        CatalogModule Module,
        CatalogFeature Feature,
        LegacyFeature Source);

    private sealed record CatalogAffect(string PspCode, FeatureAffect Affect, string Signature, int Order);

    private sealed class PspStructure
    {
        public DomainPsp Psp { get; init; } = null!;
        public Dictionary<string, ModuleStructure> Modules { get; } = new(StringComparer.OrdinalIgnoreCase);
        public IEnumerable<FeatureStructure> Features => Modules.Values.SelectMany(x => x.Features.Values);
    }

    private sealed class ModuleStructure
    {
        public LegacyModule? Source { get; init; }
        public DomainModule Entity { get; init; } = null!;
        public Dictionary<string, FeatureStructure> Features { get; } = new(StringComparer.OrdinalIgnoreCase);
    }

    private sealed class FeatureStructure
    {
        public LegacyFeature? Source { get; init; }
        public DomainFeature Entity { get; init; } = null!;
        public DomainFormConfig? FormConfig { get; set; }
        public DomainGridConfig? GridConfig { get; set; }
        public DomainSearchBoxConfig? SearchConfig { get; set; }
        public DomainContextMenuConfig? MenuConfig { get; set; }
    }

    private sealed record ValidatorSeed(
        string Code,
        string Name,
        IReadOnlyList<ParameterSeed> Parameters);

    private sealed record ParameterSeed(
        string Key,
        DomainValidatorParameterDataType DataType,
        bool Required,
        bool Multiple);
}
