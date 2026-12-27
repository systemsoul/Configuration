namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.CardOperation;

public static class FinancialApproveDetailFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "FinancialApproveDetail",
            Enabled = true,
            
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
            Key = "customerIdentifier",
            DisplayName = "شناسه مشتری",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "مبلغ شارژ",
        },
    };
}
