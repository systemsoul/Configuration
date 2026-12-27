namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.PaymentGateWay;

public class AssignUserContextMenuFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:PaymentGateWay:AssignUser",
            Enabled = true,

            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "title", DefaultValue = null, Validators = null },
                    new FormField
                    {
                        Key = "userType", DefaultValue = null, Validators = new()
                        {
                            new RequiredValidator()
                        }
                    },
                    new FormField
                    {
                        Key = "userType", DefaultValue = null, Validators = new()
                        {
                            new RequiredValidator()
                        }
                    },
                    new FormField
                    {
                        Key = "accessType", DefaultValue = null, Validators = new()
                        {
                            new RequiredValidator()
                        }
                    },
                    new FormField
                    {
                        Key = "userId", DefaultValue = null, Validators = new()
                        {
                            new RequiredValidator()
                        }
                    },
                    new FormField
                    {
                        Key = "isActive", DefaultValue = true, Validators = null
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
            Key = "title",
            DisplayName = "نام کاربری",
        },
        new ColumnConfig
        {
            Key = "user.id",
            DisplayName = "شناسه کاربری",
        },
        new ColumnConfig
        {
            Key = "userTypeTitle",
            DisplayName = "نوع کاربر",
        },
        new ColumnConfig
        {
            Key = "userType",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "accessTypeTitle",
            DisplayName = "سطح دسترسی",
        },
        new ColumnConfig
        {
            Key = "accessType",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "فعال",
            Pipe = "yes-no"
        },
    };
}