namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.PaymentGateWay;

public class AssignIPContextMenuFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:PaymentGateWay:AssignIP",
            Enabled = true,

            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "isActive", DefaultValue = true, Validators = null },
                    new FormField
                    {
                        Key = "ipAddress", DefaultValue = null, Validators = new()
                        {
                            new RequiredValidator()
                        }
                    },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new() { ActionName = "Update" },
            }
        };
    }

 

    private static List<ColumnConfig> Columns() => new()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "ipAddress",
            DisplayName = "IP",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "فعال",
            Pipe = "yes-no"
        },
    };
}