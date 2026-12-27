namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.CardOperation.CardCharge;

public static class ChargeRequestDetailActionFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "ChargeRequestDetailContextMenuAction",
            Enabled = true,
            ColumnConfigs = Columns(),
            Extensions = new List<FeatureExtension>()
            {
                new FeatureExtension()
                {
                    TargetFeatureKey = "ChargeRequest",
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

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "cardNo",
            DisplayName = "شماره کارت",
        },
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "مبلغ",
            Pipe = "price",
        },
        new ColumnConfig
        {
            Key = "cardChargeRequest.description",
            DisplayName = "شرح واریز",
        },
        new ColumnConfig
        {
            Key = "statusTitle",
            DisplayName = "وضعیت",
        },
        new ColumnConfig
        {
            Key = "status",
            Visibility = false,
        },
    };
}
