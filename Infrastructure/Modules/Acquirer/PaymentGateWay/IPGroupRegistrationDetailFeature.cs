namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.PaymentGateWay;

public class IPGroupRegistrationDetailFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:PaymentGateWay:IPGroupRegistrationDetail",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>()
            {
                CreateTerminalNumber()
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField
                    {
                        Key = "ipAddress", DefaultValue = null, Validators = new()
                        {
                            new RequiredValidator()
                        }
                    },
                    new FormField
                    {
                        Key = "isActive", DefaultValue = null, Validators = null
                    },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new ContextMenuAction(){ActionName = "Update"}
            }
        };
    }

    private static SearchBoxConfig CreateTerminalNumber() => new()
    {
        Key = "virtualMerchant.terminalNumber",
        Label = "شماره پایانه",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq"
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
            Key = "ipAddress",
            DisplayName = "IP Address",
        },
        new ColumnConfig

        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
        new ColumnConfig

        {
            Key = "virtualMerchant.terminalNumber",
            DisplayName = "شماره پایانه",
        },
    };
}