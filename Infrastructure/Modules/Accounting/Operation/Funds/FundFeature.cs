namespace Intek_BackofficeConfig.Infrastructure.Modules.Accounting.Operation.Funds;

public static class FundFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Fund",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreateTitle(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "title", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "accountId",  DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "userId", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){
                    ActionName = "ChargeFund",}
            }
            
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateId() => new()
    {
        Key = "id",
        Label = "شناسه صندوق",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شناسه صندوق"
    };

    private static SearchBoxConfig CreateTitle() => new()
    {
        Key = "title",
        Label = "نام صندوق",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس نام صندوق"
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
            Key = "title",
            DisplayName = "نام صندوق",
        },
        new ColumnConfig
        {
            Key = "userName",
            DisplayName = "نام کاربری",
        },
        new ColumnConfig
        {
            Key = "glAccount.accountName",
            DisplayName = "نام حساب",
        },
        new ColumnConfig
        {
            Key = "glAccount.accountNumber",
            DisplayName = "شماره حساب",
        },
        new ColumnConfig
        {
            Key = "glAccount.balanceAmount",
            DisplayName = "مبلغ شارژ",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "glAccount.debitAmount",
            DisplayName = "مبلغ بدهی",
            Pipe = "price"
        },
    };
}
