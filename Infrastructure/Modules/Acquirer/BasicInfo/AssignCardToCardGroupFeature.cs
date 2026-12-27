namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.BasicInfo;

public static class AssignCardToCardGroupFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:AssignCardToCardGroup",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreatePan(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "panNumber", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "isActive", DefaultValue = true, Validators = new() { new RequiredValidator() } },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"},
                new(){ActionName = "Delete"},
            }
        };
    }

    // ----- Field Builders -----
    private static SearchBoxConfig CreatePan() => new()
    {
        Key = "pan",
        Label = "شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = true,
        Operator = "eq",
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
            Key = "pan",
            DisplayName = "شماره کارت",
            Pipe = "ltr-number"
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        }
    };

}
