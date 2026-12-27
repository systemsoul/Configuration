namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.CardOperation.GiftCardRequests;

public static class GiftCardRequestContextMenuActionFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "GiftCardRequestDetailAction",
            Enabled = true,
            ColumnConfigs = Columns(),
            Extensions = new List<FeatureExtension>()
            {
                new FeatureExtension()
                {
                    TargetFeatureKey = "GiftCardRequest",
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
        },
    };
}