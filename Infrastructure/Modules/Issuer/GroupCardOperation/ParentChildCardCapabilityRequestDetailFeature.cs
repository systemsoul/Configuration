namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.GroupCardOperation;

public static class ParentChildCardCapabilityRequestDetailFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "ParentChildCardCapabilityRequestDetail",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateCardNo()
            },
            ColumnConfigs = Columns(),
            Extensions = new List<FeatureExtension>()
            {
                new FeatureExtension()
                {
                    TargetFeatureKey = "ParentChildCardCapabilities",
                    Type = FeatureExtensionType.AddContextAction,
                    Payload = new List<object>
                    {
                        new ContextMenuAction
                        {
                            ActionName = "RequestDetail",
                        }
                    }
                }
            }
        };
    }


    // ----- Field Builders -----

    private static SearchBoxConfig CreateCardNo() => new()
    {
        Key = "childCardNo",
        Label = "شماره کارت فرزند",
        ComponentType = "cardNo",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "شماره کارت فرزند"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "childCardNo",
            DisplayName = "شماره کارت فرزند",
        },
        new ColumnConfig
        {
            Key = "abilityTypeTitle",
            DisplayName = "نوع قابلیت",
        },
        new ColumnConfig
        {
            Key = "maxAmount",
            DisplayName = "حداکثر مبلغ برداشت",
        },
        new ColumnConfig
        {
            Key = "maxWithdrawCount",
            DisplayName = "حداکثر تعداد برداشت",
        },
        new ColumnConfig
        {
            Key = "segment.title",
            DisplayName = "سگمنت",
        },
        new ColumnConfig
        {
            Key = "abilityType",
            Visibility = false
        }
    };
}
