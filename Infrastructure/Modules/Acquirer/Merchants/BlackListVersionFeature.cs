namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Merchants;

public static class BlackListVersionFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:BlackListVersion",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateName(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "appVersion", Validators = new() { new RequiredValidator() }  },
                    new FormField { Key = "isActive", DefaultValue = true, Validators = null  },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"},
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateName() => new()
    {
        Key = "appVersion",
        Label = "نسخه",
        ComponentType = "text",
        UseDirectiveValue = false,
        FilterType = "string",
        Operator = "eq",
        Placeholder = "جستجو براساس نسخه"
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
            Key = "appVersion",
            DisplayName = "نسخه",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
    };

}
