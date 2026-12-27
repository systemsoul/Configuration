namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.PaymentGateWay;

public static class VirtualMerchantFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:VirtualMerchant",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateMerchantName(),
                CreateMerchantNumber(),
                CreateTerminalNumber()
            },
            ColumnConfigs = Columns(),
              FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("virtualMerchantInfo", new List<FormElement>
                    {
                        new FormField
                        {
                            Key = "merchantName",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator()
                            }
                        },
                        new FormField
                        {
                            Key = "terminalNumber",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator()
                            }
                        },
                        new FormField
                        {
                            Key = "managerEmailAddress",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "website",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "virtualMerchantMessageId",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "paymentType",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator()
                            }
                        }, new FormField
                        {
                            Key = "securityModelId",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator()
                            }
                        }, new FormField
                        {
                            Key = "isActive",
                            DefaultValue = true,
                            Validators = null
                        }, new FormField
                        {
                            Key = "isHot",
                            DefaultValue = true,
                            Validators = null
                        }, new FormField
                        {
                            Key = "reversalEnabled",
                            DefaultValue = true,
                            Validators = null
                        },new FormField
                        {
                            Key = "refundEnabled",
                            DefaultValue = true,
                            Validators = null
                        },
                    }),

                    new FormGroupConfig("profile", new List<FormElement>
                    {
                        new FormField
                        {
                            Key = "maxDailyCardTxn",
                            DefaultValue = 0,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "maxTxnAmount",
                            DefaultValue = 0,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "email",
                            DefaultValue = null,
                            Validators = null
                        },new FormField
                        {
                            Key = "cellNo",
                            DefaultValue = null,
                            Validators = null
                        },new FormField
                        {
                            Key = "emailReportEnabled",
                            DefaultValue = true,
                            Validators = null
                        },new FormField
                        {
                            Key = "cellReportEnabled",
                            DefaultValue = true,
                            Validators = null
                        },new FormField
                        {
                            Key = "terminalEnabled",
                            DefaultValue = true,
                            Validators = null
                        },
                    })
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "AssignIP"},
                new(){ActionName = "AssignUser"},
                new(){ActionName = "ChangeManaInquiry"},
                new(){ActionName = "ChangeStrongInquiry"},
                new(){ActionName = "Update"},
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateMerchantName() => new()
    {
        Key = "merchantPersianName",
        Label = "نام پذیرنده",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
    };
    private static SearchBoxConfig CreateMerchantNumber() => new()
    {
        Key = "merchantNumber",
        Label = "شماره پذیرنده",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
    };
    private static SearchBoxConfig CreateTerminalNumber() => new()
    {
        Key = "terminalNumber",
        Label = "شماره پایانه",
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
            Key = "terminalNumber",
            DisplayName = "شماره پایانه",
        },new ColumnConfig
        {
            Key = "managerEmailAddress",
            DisplayName = "ایمیل مدیر",
        },new ColumnConfig
        {
            Key = "merchantNumber",
            DisplayName = "شماره پذیرنده",
        },new ColumnConfig
        {
            Key = "merchantPersianName",
            DisplayName = "نام پذیرنده",
        },new ColumnConfig
        {
            Key = "merchantLatinName",
            DisplayName = "نام لاتین پذیرنده",
        },new ColumnConfig
        {
            Key = "paymentType",
            DisplayName = "نوع پرداخت",
        },new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "فعال",
            Pipe = "active-inactive"
        },new ColumnConfig
        {
            Key = "isHot",
            DisplayName = "قطع",
            Pipe = "yes-no"
        },new ColumnConfig
        {
            Key = "securityModelId",
            DisplayName = "نوع امنیت",
        },new ColumnConfig
        {
            Key = "isManaBroker",
            DisplayName = "استعلام مانا",
            Pipe = "yes-no"
        },new ColumnConfig
        {
            Key = "isStrongPSP",
            DisplayName = "استعلام قوی",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "website",
            ExcludeFromTable = true
        },new ColumnConfig
        {
            Key = "virtualMerchantProfile.maxTxnAmount",
            ExcludeFromTable = true
        },new ColumnConfig
        {
            Key = "virtualMerchantProfile.email",
            ExcludeFromTable = true
        },new ColumnConfig
        {
            Key = "virtualMerchantProfile.cellNo",
            ExcludeFromTable = true
        },new ColumnConfig
        {
            Key = "virtualMerchantProfile.emailReportEnabled",
            ExcludeFromTable = true
        },new ColumnConfig
        {
            Key = "virtualMerchantProfile.cellReportEnabled",
            ExcludeFromTable = true
        },new ColumnConfig
        {
            Key = "virtualMerchantProfile.terminalEnabled",
            ExcludeFromTable = true
        },new ColumnConfig
        {
            Key = "virtualMerchantProfile.maxDailyCardTxn",
            ExcludeFromTable = true
        },new ColumnConfig
        {
            Key = "message.id",
            ExcludeFromTable = true
        },new ColumnConfig
        {
            Key = "message.message",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "refundEnabled",
            ExcludeFromTable = true
        },new ColumnConfig
        {
            Key = "reversalEnabled",
            ExcludeFromTable = true
        }
    };
}