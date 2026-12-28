namespace Intek_BackofficeConfig.Modules.Issuer.CardOperation.RenewalRequests;

public static class RenewalRequestDetailActionFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "RenewalRequestDetailAction",
            Enabled = true,
            ColumnConfigs = Columns(),
            Affects = new List<FeatureAffect>()
            {
                new FeatureAffect()
                {
                    TargetFeature = "RenewalRequest",
                    Type = AffectType.AddContextAction,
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
