namespace Intek_BackofficeConfig.Modules.Issuer.GroupCardOperation;

public static class ChangeContactRequestDetailFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "ChangeContactRequestDetail",
            Enabled = true,
            Affects = new List<FeatureAffect>()
            {
                new FeatureAffect
                {
                    TargetFeature = "ChangeContact",
                    Type = AffectType.AddContextAction,
                    Payload = new List<object>
                    {
                        new ContextMenuAction
                        {
                            ActionName = "RequestDetail",
                        }
                    }
                }
            },
            ColumnConfigs = Columns(),
            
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
            Key = "cardNo",
            DisplayName = "شماره کارت",
        },
        new ColumnConfig
        {
            Key = "mobile",
            DisplayName = "شماره موبایل",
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
