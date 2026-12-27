namespace Intek_BackofficeConfig.Infrastructure.Modules.Customers;

public static class CountryFeature
{
    public static Feature CreateCountry()
    {
        return new Feature
        {
            FeatureName = "Country",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreatePersianTitle(),
                CreateLatinTitle(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField
                    {
                        Key = "title",
                        DefaultValue = null,
                        Validators = new()
                        {
                            new RequiredValidator(),
                            new PatternValidator
                            {
                                Value = @"^[\u0621-\u063A\u0641-\u064A\u067E\u0686\u0698\u06A9\u06AF\u06CC\u200C ]*$",
                                ErrorMessage = "عنوان فقط می‌تواند شامل حروف فارسی، فاصله باشد."
                            }
                        }
                    },
                    new FormField
                    {
                        Key = "latinTitle",
                        DefaultValue = null,
                        Validators = new List<Validator>()
                        {
                            new RequiredValidator(),
                            new PatternValidator
                            {
                                Value = @"^[a-zA-Z ]*$",
                                ErrorMessage = "عنوان لاتین فقط می‌تواند شامل حروف انگلیسی، فاصله باشد."
                            }
                        }
                    },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"}
            }
        };
    }


    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreatePersianTitle() => new()
    {
        Key = "title",
        Label = "نام کشور به فارسی",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس نام کشور به فارسی"
    };

    private static SearchBoxConfig CreateLatinTitle() => new()
    {
        Key = "latinTitle",
        Label = "نام کشور به لاتین",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس نام کشور به لاتین"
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
            DisplayName = "نام کشور به فارسی",
        },
        new ColumnConfig
        {
            Key = "latinTitle",
            DisplayName = "نام کشور به لاتین",
        },
    };
}