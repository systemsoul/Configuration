namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Merchants;

public static class FitFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:FIT",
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
                    new FormField { Key = "fitName", Validators = new() { new RequiredValidator() }  },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"},
                new(){ActionName = "Detail"},
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateName() => new()
    {
        Key = "fitName",
        Label = "عنوان",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "eq",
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
            Key = "fitName",
            DisplayName = "عنوان",
        }
    };
}
