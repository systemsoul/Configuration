namespace Intek_BackofficeConfig.Infrastructure.Modules.Accounting.BasicInfo;

public static class AccountTypeFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "AccountType",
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
                    new FormField { Key = "kind", DefaultValue = null, Validators = null },
                    new FormField { Key = "accountTypeCode", DefaultValue = null, Validators = null },
                    new FormField { Key = "isPartyAccount", DefaultValue = false, Validators = null }
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"}
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateId() => new()
    {
        Key = "id",
        Label = "شناسه",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شناسه"
    };

    private static SearchBoxConfig CreateTitle() => new()
    {
        Key = "title",
        Label = "عنوان",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس عنوان"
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
            DisplayName = "عنوان",
        },
        new ColumnConfig
        {
            Key = "kindTitle",
            DisplayName = "نوع",
        },
        new ColumnConfig
        {
            Key = "kind",
            Visibility = false
        },
        new ColumnConfig
        {
            Key = "accountTypeCode",
            DisplayName = "کد نوع حساب"
        },
        new ColumnConfig
        {
            Key = "isPartyAccount",
            Visibility = false
        }
    };
}
