namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Merchants;

public static class BankAccountFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:BankAccount",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateAccountNumber(),
                CreateIban()
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("bank", new List<FormElement>
                    {
                        new FormField
                        {
                            Key = "bankId",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator()
                            }
                        },
                        new FormField
                        {
                            Key = "iban",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator()
                            }
                        },
                        new FormField
                        {
                            Key = "branchNumber",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "isPublicIBAN",
                            DefaultValue = false,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "fileCodeIBAN",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "merchantId",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator()
                            }
                        },
                    }),

                    new FormGroupConfig("account", new List<FormElement>
                    {
                        new FormField
                        {
                            Key = "accountNumber",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator(),
                                new MaxLengthValidator { Value = 19 }
                            }
                        },
                        new FormField
                        {
                            Key = "accountOwner",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator()
                            }
                        },
                        new FormField
                        {
                            Key = "latinAccountOwner",
                            DefaultValue = null,
                            Validators = null
                        },
                    })
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"},
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateAccountNumber() => new()
    {
        Key = "accountNumber",
        Label = "شماره حساب",
        ComponentType = "text",
        UseDirectiveValue = false,
        FilterType = "string",
        Operator = "eq",
        Placeholder = "جستجو براساس شماره حساب"
    };

    private static SearchBoxConfig CreateIban() => new()
    {
        Key = "iban",
        Label = "شماره شبا",
        ComponentType = "text",
        UseDirectiveValue = false,
        FilterType = "string",
        Operator = "eq",
        Placeholder = "جستجو براساس شماره شبا"
    };

    private static List<ColumnConfig> Columns() => new()
    {
        new ColumnConfig
        {
            Key = "accountNumber",
            DisplayName = "شماره حساب",
        },
        new ColumnConfig
        {
            Key = "accountOwner",
            DisplayName = "نام صاحب حساب",
        },
        new ColumnConfig
        {
            Key = "acqBinValue",
            DisplayName = "بین پذیرنده",
        },
        new ColumnConfig
        {
            Key = "bank.persianTitle",
            DisplayName = "بانک",
        },
        new ColumnConfig
        {
            Key = "bank.id",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "branchNumber",
            DisplayName = "شماره شعبه",
        },
        new ColumnConfig
        {
            Key = "customer.id",
            DisplayName = "شماره مشتری",
        },
        new ColumnConfig
        {
            Key = "iban",
            DisplayName = "(IBAN) شماره شبا",
        },
        new ColumnConfig
        {
            Key = "isPublicIBAN",
            DisplayName = "شبا عمومی",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "فعال",
            Pipe = "active-inactive"
        },
        new ColumnConfig
        {
            Key = "latinAccountOwner",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "fileCodeIBAN",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "mainBranchNumber",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "currency",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "merchant.number",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "merchant.switchCode",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "merchant.persianName",
            ExcludeFromTable = true
        }
    };
}