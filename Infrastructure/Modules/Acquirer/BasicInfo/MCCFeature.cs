namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.BasicInfo;

public static class MCCFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "MCC",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateMCCId(),
                CreateMCCTitle(),
                CreateBasicNumber(),
                CreateSupplementaryNumber(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "persianTitle", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "basicNumber", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "supplementaryNumber", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "isActive",DefaultValue = true,Validators = new() { new RequiredValidator() } },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"},
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateMCCId() => new()
    {
        Key = "id",
        Label = "شناسه صنف",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "جستجو براساس شناسه صنف"
    };

    private static SearchBoxConfig CreateMCCTitle() => new()
    {
        Key = "persianTitle",
        Label = "عنوان صنف",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس عنوان صنف"
    };

    private static SearchBoxConfig CreateBasicNumber() => new()
    {
        Key = "basicNumber",
        Label = "کد پایه",
        ComponentType = "number",
        FilterType = "string",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "جستجو براساس کد پایه"
    };

  private static SearchBoxConfig CreateSupplementaryNumber() => new()
    {
        Key = "supplementaryNumber",
        Label = "کد تکمیلی",
        ComponentType = "text",
        FilterType = "string",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس کد تکمیلی"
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
            Key = "persianTitle",
            DisplayName = "عنوان",
        },
        new ColumnConfig
        {
            Key = "basicNumber",
            DisplayName = "کد پایه",
        },
        new ColumnConfig
        {
            Key = "supplementaryNumber",
            DisplayName = "کد تکمیلی",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
    };
}
