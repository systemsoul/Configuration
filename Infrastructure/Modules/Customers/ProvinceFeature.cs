namespace Intek_BackofficeConfig.Infrastructure.Modules.Customers;

public static class ProvinceFeature
{
    public static Feature CreateProvince()
    {
        return new Feature
        {
            FeatureName = "Province",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreatePersianTitle(),
                CreateLatinTitle(),
                CreateCountry()
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Elements =
                {
                    new FormField { Key = "countryId"},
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
        Label = "نام استان به فارسی",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
       
    };

    private static SearchBoxConfig CreateLatinTitle() => new()
    {
        Key = "latinTitle",
        Label = "نام استان به لاتین",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        
    };

    private static SearchBoxConfig CreateCountry() => new()
    {
        Key = "country.id",
        Label = "کشور",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        LookupItems = new LookupItem { SourceKey = "COUNTRY" },
        
            
        
       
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
            DisplayName = "نام استان به فارسی",
        },
        new ColumnConfig
        {
            Key = "latinTitle",
            DisplayName = "نام استان به لاتین",
        },
        new ColumnConfig
        {
            Key = "country.title",
            DisplayName = "نام کشور",
        },
        new ColumnConfig
        {
            Key = "country.id",
            Visibility = false,
        }
    };
}
