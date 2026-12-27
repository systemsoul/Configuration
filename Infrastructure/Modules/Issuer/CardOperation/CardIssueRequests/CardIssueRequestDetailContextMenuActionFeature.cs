namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.CardOperation.CardIssueRequests;

public static class CardIssueRequestDetailContextMenuActionFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CardIssueRequestDetailAction",
            Enabled = true,
            ColumnConfigs = Columns(),
            Extensions = new List<FeatureExtension>()
            {
                new FeatureExtension()
                {
                    TargetFeatureKey = "CardIssueRequest",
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
            Key = "customerIdentifier",
            DisplayName = "َشناسه مشتری",
        },
        new ColumnConfig
        {
            Key = "persianName",
            DisplayName = "نام",
        }, new ColumnConfig
        {
            Key = "persianFamily",
            DisplayName = "نام خانوادگی",
        },new ColumnConfig
        {
            Key = "cardNo",
            DisplayName = "شماره کارت",
        },new ColumnConfig
        {
            Key = "newCardNo",
            DisplayName = "شماره کارت جدید",
        },new ColumnConfig
        {
            Key = "amount",
            DisplayName = "مبلغ شارژ",
        },
    };
}