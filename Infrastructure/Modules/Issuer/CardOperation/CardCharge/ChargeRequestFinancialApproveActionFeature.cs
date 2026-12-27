namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.CardOperation.CardCharge;

public static class ChargeRequestFinancialApproveActionFeature
// این فیچر اشتباهه برای pec نوشته شده
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "ChargeRequestFinancialApprove",
            Enabled = true,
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
                            ActionName = "FinancialApprove",
                        }
                    }
                }
            },
            ColumnConfigs = Columns(),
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
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "cardChargeRequest.description",
            DisplayName = "شرح واریز",
        },
    };
}
