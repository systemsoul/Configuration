namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.BasicInfo;

public static class MarketFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Market",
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
                    new FormField { Key = "title", DefaultValue = null, Validators = new() { new RequiredValidator(),new PatternValidator
                    {
                        Value =
                            @"^[a-zA-Z\u0621-\u063A\u0641-\u064A\u067E\u0686\u0698\u06A9\u06AF\u06CC0-9\u0660-\u0669\u06F0-\u06F9 _\-\u200C]*$",
                        ErrorMessage = "فقط حروف فارسی و انگلیسی، عدد، خط تیره، آندرلاین مجاز است"
                    }, }},
                }
            },
            ContextMenuActions = new List<ContextMenuAction>
            {
                new() { ActionName = "Update" },
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateId() => new()
    {
        Key = "id",
        Label = "شناسه مارکت",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شناسه مارکت"
    };

    private static SearchBoxConfig CreateTitle() => new()
    {
        Key = "title",
        Label = "عنوان مارکت",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس عنوان مارکت"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه مارکت",
        },
        new ColumnConfig
        {
            Key = "title",
            DisplayName = "عنوان مارکت",
        },
    };
}
