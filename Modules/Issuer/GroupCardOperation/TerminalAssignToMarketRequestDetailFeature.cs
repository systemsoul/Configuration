namespace Intek_BackofficeConfig.Modules.Issuer.GroupCardOperation;

public static class TerminalAssignToMarketRequestDetailFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "TerminalAssignToMarketRequestDetail",
            Enabled = true,
            ColumnConfigs = Columns(),
            Affects = new List<FeatureAffect>()
            {
                new FeatureAffect()
                {
                    TargetFeature = "TerminalAssignToMarket",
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

    // ----- Field Builders -----

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "terminalNumber",
            DisplayName = "پایانه",
        },
    };
}