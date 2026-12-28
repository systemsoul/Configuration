using Intek_BackofficeConfig.Contracts.Models.Form;

namespace Intek_BackofficeConfig.Modules;

public class FeatureComposer
{
    public static void ApplyAffects(IList<Feature> features)
    {
        foreach (var feature in features.Where(f => f.Affects?.Any() == true))
        {
            foreach (var affect in feature.Affects!)
            {
                var target = features.FirstOrDefault(f => f.FeatureName == affect.TargetFeature);
                if (target is null) continue;

                switch (affect.Type)
                {
                    case AffectType.AddField:
                        var newFields = affect.Payload?.OfType<FormField>() ?? [];
                        target.FormConfig?.Elements?.AddRange(newFields);
                        break;

                    case AffectType.AddContextAction:
                        var newActions = affect.Payload?.OfType<ContextMenuAction>() ?? [];
                        target.ContextMenuActions?.AddRange(newActions);
                        break;
                }
            }
        }
    }
}