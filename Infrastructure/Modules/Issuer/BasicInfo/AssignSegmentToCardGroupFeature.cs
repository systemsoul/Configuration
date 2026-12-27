namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.BasicInfo;

public class AssignSegmentToCardGroupFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "AssignSegmentToCardGroup",
            Enabled = true,
            Extensions = new List<FeatureExtension>()
            {
                new FeatureExtension
                {
                    TargetFeatureKey = "CardGroup",
                    Type = FeatureExtensionType.AddContextAction,
                    Payload = new List<object>
                    {
                        new ContextMenuAction
                        {
                            ActionName = "Assign",
                        }
                    }
                }
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "segmentId", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "minAmount",  DefaultValue = null,},
                    new FormField { Key = "maxAmount",  DefaultValue = null,},
                    new FormField { Key = "minChargeAmount",  DefaultValue = null,},
                    new FormField { Key = "maxChargeAmount",  DefaultValue = null,},
                }
            },
            ContextMenuActions = new List<ContextMenuAction>
            {
                new() { ActionName = "Delete" },
                new() { ActionName = "Update" },
            }

        };
    }

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "segment.id",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "segment.title",
            DisplayName = "سگمنت",
        },

        new ColumnConfig
        {
            Key = "minAmount",
            DisplayName = "حداقل اعتبار",
        },
        new ColumnConfig
        {
            Key = "maxAmount",
            DisplayName = "حداکثر اعتبار",
        },
        new ColumnConfig
        {
            Key = "minChargeAmount",
            DisplayName = "حداقل اعتبار شارژ",
        },
        new ColumnConfig
        {
            Key = "maxChargeAmount",
            DisplayName = "حداکثر اعتبار شارژ",
        },
    };
}
