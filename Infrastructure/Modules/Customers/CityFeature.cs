namespace Intek_BackofficeConfig.Infrastructure.Modules.Customers;

public static class CityFeature
{
    public static Feature CreateCity()
    {
        return new Feature
        {
            FeatureName = "City",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreatePersianTitle(),
                CreateLatinTitle(),
                CreateProvince()
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "countryId" , Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "provinceId" },
                    new FormField { Key = "title", Validators = new() { new RequiredValidator(), new PatternValidator
                    {
                        Value = @"^[\u0621-\u063A\u0641-\u064A\u067E\u0686\u0698\u06A9\u06AF\u06CC\u200C ]*$",
                        ErrorMessage = "عنوان فقط می‌تواند شامل حروف فارسی، فاصله باشد."
                    } }},
                    new FormField { Key = "latinTitle", Validators = new() { new RequiredValidator() , new PatternValidator
                    {
                        Value = @"^[a-zA-Z ]*$",
                        ErrorMessage = "عنوان لاتین فقط می‌تواند شامل حروف انگلیسی، فاصله باشد."
                    }}}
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
        Label = "نام شهر به فارسی",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس نام شهر به فارسی"
    };
    private static SearchBoxConfig CreateLatinTitle() => new()
    {
        Key = "latinTitle",
        Label = "نام شهر به لاتین",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        
    };
    private static SearchBoxConfig CreateProvince() => new()
    {
        Key = "province.id",
        Label = "استان",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        LookupItems = new LookupItem { SourceKey = "PROVINCE" },
        
            
        
       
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
            DisplayName = "نام شهر به فارسی",
        },
        new ColumnConfig
        {
            Key = "latinTitle",
            DisplayName = "نام شهر به لاتین",
        },
        new ColumnConfig
        {
            Key = "province.title",
            DisplayName = "نام استان",
        },
        new ColumnConfig
        {
            Key = "province.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "province.country.id",
            ExcludeFromTable = true,
        },
    };
}
