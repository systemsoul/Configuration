namespace Intek_BackofficeConfig.Infrastructure.Modules.Loyalty;

public static class AssignTerminalToPartnerFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Loyalty:AssignTerminalToPartner",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateTerminalNumber(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "partnerId", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "terminalNumber", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                }
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateTerminalNumber() => new()
    {
        Key = "terminalNumber",
        Label = "شماره پایانه",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس شماره پایانه"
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
            Key = "terminalNumber",
            DisplayName = "شماره پایانه",
        },
    };
}
