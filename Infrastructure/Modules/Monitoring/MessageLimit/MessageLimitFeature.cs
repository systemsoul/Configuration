namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Monitoring.MessageLimit;

public static class MonitoringMessageLimitFeature
{
     public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:Monitoring:MessageLimit",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                
                CreateTxnType(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "txnType", Validators = new() { new RequiredValidator() }, },
                    new FormField { Key = "txnMinAmount", Validators = new() { new RequiredValidator() }, },
                    new FormField { Key = "isActive", DefaultValue = true,Validators =null, },
                   
                    
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Assign"},
                new(){ActionName = "Update"},
            }
        };
    }

    // ----- Searchbox Field Builders -----

  

    private static SearchBoxConfig CreateTxnType() => new()
    {
        Key = "txnType",
        Label = "نوع تراکنش",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        LookupItems = new LookupItem { SourceKey = "TXN_TYPES" }
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "txnType",
            DisplayName = "نوع تراکنش",
        },
        new ColumnConfig
        {
            Key = "txnMinAmount",
            DisplayName = "حداقل مبلغ",
        },
        new ColumnConfig
        {
            Key = "email",
            DisplayName = "سرفصل انگلیسی",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-active"
        },
        
    }; 
}