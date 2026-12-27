using Intek_BackofficeConfig.Application.Configuration;
using Intek_BackofficeConfig.Contracts.Models;
using Intek_BackofficeConfig.Contracts.Models.Form;
using ApiConfig = Intek_BackofficeConfig.Contracts.Models.Config;
using ApiFeature = Intek_BackofficeConfig.Contracts.Models.Feature;
using ApiModule = Intek_BackofficeConfig.Contracts.Models.Module;
using Domain = Intek_BackofficeConfig.Domain;

namespace Intek_BackofficeConfig.Infrastructure.Configuration;

/// <summary>
/// پیاده‌سازی Configuration Resolver.
/// ترکیب‌کننده پیکربندی‌های پایه و افزونه‌های فیچرها و سازنده گراف دامنه.
/// </summary>
public sealed class ConfigurationResolver : IConfigurationResolver
{
    private readonly IPspMetadataProvider _metadata;

    public ConfigurationResolver(IPspMetadataProvider metadata)
    {
        _metadata = metadata ?? throw new ArgumentNullException(nameof(metadata));
    }

    public ResolvedConfiguration Resolve(ApiConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        ApplyExtensions(config.Modules);
        var psp = BuildDomain(config);

        return new ResolvedConfiguration(psp, config);
    }

    public void ApplyExtensions(IEnumerable<ApiModule> modules)
    {
        ArgumentNullException.ThrowIfNull(modules);

        ApplyExtensions(modules
            .Where(module => module.Features is not null)
            .SelectMany(module => module.Features!));
    }

    public void ApplyExtensions(IEnumerable<ApiFeature> features)
    {
        ArgumentNullException.ThrowIfNull(features);
        var featureList = features.ToList();

        foreach (var source in featureList)
        {
            foreach (var extension in source.Extensions ?? Enumerable.Empty<FeatureExtension>())
            {
                ApplyExtension(featureList, extension);
            }

            // FeatureAffect تنها برای سازگاری با کدهای خارجی نگه داشته شده است.
            foreach (var affect in source.Affects ?? Enumerable.Empty<FeatureAffect>())
            {
                ApplyExtension(featureList, ToExtension(source, affect));
            }
        }
    }

    private static void ApplyExtension(IList<ApiFeature> features, FeatureExtension extension)
    {
        var target = features.FirstOrDefault(feature =>
            string.Equals(feature.FeatureName, extension.TargetFeatureKey, StringComparison.OrdinalIgnoreCase));

        if (target is null)
        {
            // رفتار FeatureComposer فعلی: اگر مقصد در این PSP وجود نداشته باشد، نادیده گرفته می‌شود.
            return;
        }

        switch (extension.Type)
        {
            case FeatureExtensionType.AddField:
                var elements = extension.Payload?.OfType<FormElement>().ToList();
                if (elements is null || elements.Count == 0)
                {
                    break;
                }

                target.FormConfig ??= new FormConfig();
                target.FormConfig.Elements ??= new List<FormElement>();
                target.FormConfig.Elements.AddRange(elements);
                break;

            case FeatureExtensionType.AddContextAction:
                var actions = extension.Payload?.OfType<ContextMenuAction>().ToList();
                if (actions is null || actions.Count == 0)
                {
                    break;
                }

                target.ContextMenuActions ??= new List<ContextMenuAction>();
                target.ContextMenuActions.AddRange(actions);
                break;

            case FeatureExtensionType.ModifyValidator:
                ModifyValidators(target, extension.Payload);
                break;
        }
    }

    private static FeatureExtension ToExtension(ApiFeature source, FeatureAffect affect)
    {
        var type = affect.Type switch
        {
            AffectType.AddField => FeatureExtensionType.AddField,
            AffectType.AddContextAction => FeatureExtensionType.AddContextAction,
            AffectType.ModifyValidator => FeatureExtensionType.ModifyValidator,
            _ => throw new ArgumentOutOfRangeException(nameof(affect), affect.Type, "Unknown feature affect type.")
        };

        return new FeatureExtension
        {
            SourceFeatureKey = source.FeatureName,
            TargetFeatureKey = affect.TargetFeature,
            Type = type,
            Payload = affect.Payload,
        };
    }

    private static void ModifyValidators(ApiFeature target, IList<object>? payload)
    {
        var form = target.FormConfig;
        if (form?.Elements is null || payload is null)
        {
            return;
        }

        foreach (var change in payload.OfType<FormElement>())
        {
            var element = FindElement(form.Elements, change.Key);
            if (element is not null)
            {
                element.Validators = change.Validators;
            }
        }
    }

    private static FormElement? FindElement(IEnumerable<FormElement> elements, string? key)
    {
        foreach (var element in elements)
        {
            if (string.Equals(element.Key, key, StringComparison.OrdinalIgnoreCase))
            {
                return element;
            }

            if (element is FormGroupConfig group)
            {
                var nested = FindElement(group.Children, key);
                if (nested is not null)
                {
                    return nested;
                }
            }
        }

        return null;
    }

    private Domain.Psp BuildDomain(ApiConfig config)
    {
        _metadata.TryGetPsp(config.ClientName, out var metadata);
        var psp = metadata is null
            ? new Domain.Psp { Code = config.ClientName, Name = config.ClientName, Logo = string.Empty }
            : new Domain.Psp
            {
                Id = metadata.Id,
                Code = metadata.Code,
                Name = metadata.Name,
                Logo = metadata.Logo,
            };

        var services = new Dictionary<string, Domain.Service>(StringComparer.OrdinalIgnoreCase);
        var pspServices = new Dictionary<string, Domain.PspService>(StringComparer.OrdinalIgnoreCase);
        var pspServiceId = 1;
        var moduleId = 1;
        var featureId = 1;

        foreach (var apiModule in config.Modules)
        {
            var serviceCode = _metadata.ResolveServiceKey(config.ClientName, apiModule.ModuleName);
            if (!services.TryGetValue(serviceCode, out var service))
            {
                _metadata.TryGetService(config.ClientName, serviceCode, out var serviceMetadata);
                service = serviceMetadata is null
                    ? new Domain.Service { Id = services.Count + 1, Code = serviceCode, Name = serviceCode }
                    : new Domain.Service
                    {
                        Id = serviceMetadata.Id,
                        Code = serviceMetadata.Code,
                        Name = serviceMetadata.Name,
                    };
                services.Add(serviceCode, service);
            }

            if (!pspServices.TryGetValue(serviceCode, out var pspService))
            {
                pspService = new Domain.PspService
                {
                    Id = pspServiceId++,
                    Psp = psp,
                    Service = service,
                    IsEnabled = false,
                };
                pspServices.Add(serviceCode, pspService);
                psp.PspServices.Add(pspService);
                service.PspServices.Add(pspService);
            }

            pspService.IsEnabled |= apiModule.Enabled;

            var module = new Domain.Module
            {
                Id = moduleId++,
                Name = apiModule.ModuleName,
                PspService = pspService,
                IsEnabled = apiModule.Enabled,
            };
            pspService.Modules.Add(module);

            foreach (var apiFeature in apiModule.Features)
            {
                var feature = new Domain.Feature
                {
                    Id = featureId++,
                    Key = apiFeature.FeatureName,
                    Name = apiFeature.FeatureName,
                    IsEnabled = apiFeature.Enabled,
                    Module = module,
                    Configuration = apiFeature,
                };
                module.Features.Add(feature);
            }
        }

        return psp;
    }
}
