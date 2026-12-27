namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.BasicInfo;

public static class EmployerFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Employer",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateEmployerId(),
                CreateEmployerName()
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "persianTitle", Validators = new() { new RequiredValidator() }  },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "AssignBillContract"},
                new(){ActionName = "Update"},
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateEmployerId() => new()
    {
        Key = "id",
        Label = "شناسه",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "جستجو براساس شناسه مشتری"
    };

    private static SearchBoxConfig CreateEmployerName() => new()
    {
        Key = "persianTitle",
        Label = "عنوان",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        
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
    };
}
