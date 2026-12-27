namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.BasicInfo;

public static class AgencyFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Agency",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreateTitle(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField
                    {
                        Key = "name", DefaultValue = null, Validators = new()
                        {
                            new RequiredValidator(), new PatternValidator
                            {
                                Value =
                                    @"^[a-zA-Z\u0621-\u063A\u0641-\u064A\u067E\u0686\u0698\u06A9\u06AF\u06CC0-9\u0660-\u0669\u06F0-\u06F9 _\-\u200C]*$",
                                ErrorMessage = "فقط حروف فارسی و انگلیسی، عدد، خط تیره، آندرلاین مجاز است"
                            },
                        }
                    },
                    new FormField
                    {
                        Key = "code", DefaultValue = null,
                        Validators = new() { new RequiredValidator(), new ExactLengthValidator { Value = 2 } }
                    },
                    new FormField { Key = "tel", DefaultValue = null, Validators = new() { new RequiredValidator(),
                        new AllowedLengthsValidator { Values = new() { 8, 11 } }} },
                    new FormField
                    {
                        Key = "managerName", DefaultValue = null, Validators = new()
                        {
                            new RequiredValidator(), new PatternValidator
                            {
                                Value =
                                    @"^[a-zA-Z\u0621-\u063A\u0641-\u064A\u067E\u0686\u0698\u06A9\u06AF\u06CC\u200C ]+$",
                                ErrorMessage = "فقط حروف فارسی و انگلیسی مجاز است"
                            }
                        }
                    },
                    new FormField
                    {
                        Key = "fax", DefaultValue = null, Validators = new()
                        {
                            new RequiredValidator(), new PatternValidator()
                            {
                                Value = @"^[0-9]+$",
                                ErrorMessage = "فقط وارد کردن عدد مجاز است"
                            },
                            new AllowedLengthsValidator { Values = new() { 8, 11 } }
                        }
                    },
                    new FormField
                    {
                        Key = "email", DefaultValue = null,
                        Validators = new() { new RequiredValidator(), new EmailValidator() }
                    },
                    new FormField
                    {
                        Key = "address", DefaultValue = null, Validators = new()
                        {
                            new RequiredValidator(), new PatternValidator
                            {
                                Value =
                                    @"^[a-zA-Z\u0621-\u063A\u0641-\u064A\u067E\u0686\u0698\u06A9\u06AF\u06CC0-9\u0660-\u0669\u06F0-\u06F9 _\-\u200C]*$",
                                ErrorMessage = "فقط حروف فارسی و انگلیسی، عدد، خط تیره، آندرلاین مجاز است"
                            }
                        }
                    },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>
            {
                new() { ActionName = "update" },
            }
        };
    }


    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateId() => new()
    {
        Key = "id",
        Label = "شناسه نمایندگی",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شناسه نمایندگی"
    };

    private static SearchBoxConfig CreateTitle() => new()
    {
        Key = "name",
        Label = "نام نمایندگی",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس نام نمایندگی"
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
            DisplayName = "نام",
        },
        new ColumnConfig
        {
            Key = "code",
            DisplayName = "کد",
        },
        new ColumnConfig
        {
            Key = "managerName",
            DisplayName = "نام مدیر",
        },
        new ColumnConfig
        {
            Key = "tel",
            DisplayName = "تلفن",
        },
        new ColumnConfig
        {
            Key = "fax",
            DisplayName = "دورنما",
        },
        new ColumnConfig
        {
            Key = "email",
            DisplayName = "ایمیل",
        },
        new ColumnConfig
        {
            Key = "address",
            DisplayName = "آدرس",
        },
    };
}