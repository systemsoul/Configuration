namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.CardOperation.GiftCardRequests;

public static class GiftRequestFinancialApproveActionFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "GiftRequestFinancialApprove",
            Enabled = true,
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
                            ActionName = "FinancialApprove",
                        }
                    }
                }
            },
            FormConfig = new()
            {
                Type = "simple",
                Elements = new List<FormElement>
                {
                    new FormField { Key = "segment", DefaultValue = null, ReadOnly = true},
                    new FormField { Key = "fromCredit",  DefaultValue = null, ReadOnly = true},
                    new FormField { Key = "sumAmount", DefaultValue = null, ReadOnly = true},
                    new FormField { Key = "itemCount", DefaultValue = null, ReadOnly = true},
                    new FormField { Key = "errorCount", DefaultValue = null, ReadOnly = true},
                    new FormField { Key = "description", DefaultValue = null,},
                    new FormField { Key = "reference", DefaultValue = null, ReadOnly = true},
                }
            },
            ColumnConfigs = Columns()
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
