namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.CardOperation.RenewalRequests;

public static class RenewalRequestDetailActionFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "RenewalRequestDetailAction",
            Enabled = true,
            ColumnConfigs = Columns(),
            Extensions = new List<FeatureExtension>()
            {
                new FeatureExtension()
                {
                    TargetFeatureKey = "RenewalRequest",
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
            Key = "cardNo",
            DisplayName = "شماره کارت جدید",
        },
    };
}
