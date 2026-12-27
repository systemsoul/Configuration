namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Merchants;

public static class TerminalFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:Terminal",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateTerminalName(),

                CreateTerminalNumber(),
                CreateMerchantNumber(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("terminalInfo", new List<FormElement>
                    {
                        new FormField { Key = "termUid", Validators = null },
                        new FormField { Key = "merchantNumber", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "switchId", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "terminalGroupId", Validators = null },
                        new FormField { Key = "persianTitle", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "providerId", Validators = null },
                        new FormField { Key = "terminalType", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "voucherPoolId", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "iban", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "fitId", Validators = null },
                        new FormField { Key = "branchId", Validators = null },
                        new FormField { Key = "employerId", Validators = null },
                        new FormField
                            { Key = "marketType", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "taxUniqueCode", Validators = null },
                        new FormField { Key = "projectId", Validators = null },
                        new FormField { Key = "description", Validators = null },
                        new FormField { Key = "isActive", DefaultValue = false, Validators = null },
                        new FormField { Key = "isPcPosOnly", DefaultValue = false, Validators = null },
                        new FormField { Key = "minBillAmmount",  Validators = new() { new RequiredValidator()  } },
                        new FormField { Key = "maxBillAmmount", Validators = new() {
                            new CompareFieldValidator
                            {
                                Field = "minBillAmmount",
                                Operator = "greaterThanOrEqual",
                                ErrorMessage = "حداکثر مبلغ شارژ نمی‌تواند کمتر از حداقل مبلغ باشد"
                            }
                        }},
                        new FormField { Key = "txnContactInfoId", Validators = null },
                    }),
                    new FormGroupConfig("permission", new List<FormElement>
                    {
                        new FormField
                            { Key = "shaparakRequestPriority", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "yaranePurchase", Validators = null },
                        new FormField { Key = "tmsTryCount", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "allowCancelTxn", DefaultValue = false, Validators = null },
                        new FormField { Key = "autoSettle", DefaultValue = false, Validators = null },
                        new FormField
                        {
                            Key = "activeTotalMenu", DefaultValue = false,
                            Validators = new() { new RequiredValidator() }
                        },
                        new FormField
                            { Key = "shiftFlag", DefaultValue = false, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "purchaseFlag", DefaultValue = false, Validators = null },
                        new FormField { Key = "purchaseOrder", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "balanceFlag", DefaultValue = false, Validators = null },
                        new FormField { Key = "balanceOrder", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "showClubSettle", DefaultValue = false, Validators = null },
                        new FormField
                        {
                            Key = "walletTopupCharge", DefaultValue = false,
                            Validators = new() { new RequiredValidator() }
                        },
                        new FormField { Key = "walletSingleCharge", DefaultValue = false, Validators = null },
                        new FormField { Key = "walletGroupCharge", DefaultValue = false, Validators = null },
                        new FormField { Key = "voucherFlag", DefaultValue = false, Validators = null },
                        new FormField { Key = "voucherOrder", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "topUpFlag", DefaultValue = false, Validators = null },
                        new FormField { Key = "topUpOrder", Validators = null },
                        new FormField { Key = "walletCharge", DefaultValue = false, Validators = null },
                        new FormField { Key = "allowChargeBack", DefaultValue = false, Validators = null },
                        new FormField { Key = "connectToScale", DefaultValue = false, Validators = null },
                        new FormField { Key = "showTaxInRec", DefaultValue = false, Validators = null },
                        new FormField { Key = "chargeGroupFlag", DefaultValue = false, Validators = null },
                        new FormField { Key = "chargeGroupOrder", Validators = null },
                        new FormField { Key = "billFlag", DefaultValue = false, Validators = null },
                        new FormField { Key = "billOrder", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "allowReverseTxn", DefaultValue = false, Validators = null },
                        new FormField { Key = "allowBlockAccount", DefaultValue = false, Validators = null },
                        new FormField { Key = "pinPadEnabled", DefaultValue = false, Validators = null },
                        new FormField { Key = "autoPurchaseEnabled", DefaultValue = false, Validators = null },
                        new FormField { Key = "walletEnabled", DefaultValue = false, Validators = null },
                        new FormField { Key = "userRequest", DefaultValue = false, Validators = null },
                        new FormField { Key = "qrCapability", DefaultValue = false, Validators = null },
                        new FormField { Key = "thirdPartyFlag", DefaultValue = false, Validators = null },
                        new FormField { Key = "thirdPartyOrder", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "purchaseWithId", DefaultValue = false, Validators = null },
                        new FormField { Key = "purchaseWithIDOrder", Validators = null },
                        new FormField { Key = "purchaseWithIDFlag", DefaultValue = false, Validators = null }
                    }),
                    new FormGroupConfig("contactInfo", new List<FormElement>
                    {
                        new FormField { Key = "address", Validators = null },
                        new FormField { Key = "telNumber", Validators = null },
                        new FormField { Key = "zipCode", Validators = null },
                    }),

                    new FormGroupConfig("internetTerminalInfo", new List<FormElement>
                    {
                        new FormField { Key = "allowSendPaymentTxn", DefaultValue = false, Validators = null },
                        new FormField { Key = "disableIPG", DefaultValue = false, Validators = null },
                        new FormField { Key = "ipgJustToken", DefaultValue = false, Validators = null },
                        new FormField { Key = "ipAddress1", Validators = new() { new PatternValidator { Value = @"^[0-9.]+$", ErrorMessage = "فقط عدد و نقطه مجاز است" } } },
                        new FormField { Key = "ipAddress2", Validators = new() { new PatternValidator { Value = @"^[0-9.]+$", ErrorMessage = "فقط عدد و نقطه مجاز است" } } },
                        new FormField { Key = "ipAddress3", Validators = new() { new PatternValidator { Value = @"^[0-9.]+$", ErrorMessage = "فقط عدد و نقطه مجاز است" } } },
                        new FormField { Key = "ipAddress4", Validators = new() { new PatternValidator { Value = @"^[0-9.]+$", ErrorMessage = "فقط عدد و نقطه مجاز است" } } },
                        new FormField { Key = "webSiteUrl", Validators = new() { new PatternValidator { Value = @"^[a-zA-Z0-9._~:/?#\[\]@!$&'()*+,;=%-]+$", ErrorMessage = "فقط حروف انگلیسی، عدد و کاراکترهای مجاز آدرس وب مجاز است" } } },
                        new FormField { Key = "webSitePort", Validators = null },
                        new FormField { Key = "callBackUrl", Validators = new() { new PatternValidator { Value = @"^[a-zA-Z0-9._~:/?#\[\]@!$&'()*+,;=%-]+$", ErrorMessage = "فقط حروف انگلیسی، عدد و کاراکترهای مجاز آدرس وب مجاز است" } } },
                        new FormField { Key = "callBackPort", Validators = null },
                    }),
                    new FormGroupConfig("QrConfig", new List<FormElement>
                    {
                        new FormField { Key = "walletType", Validators = null },
                        new FormField { Key = "txnConfirmType", Validators = null },
                        new FormField { Key = "txnReceiveType", Validators = null },
                        new FormField { Key = "qrOperation", Validators = null },
                        new FormField { Key = "activePassword", DefaultValue = false, Validators = null },
                        new FormField { Key = "waitTime", Validators = null },
                    }),
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"},
                new(){ActionName = "AssignSettlement"},
                new(){ActionName = "ResetPassword"},
                new(){ActionName = "MultiAccount"},
                new(){ActionName = "MessageAssignment"},
                //new(){ActionName = "LogoAssignment"},
                new(){ActionName = "RequestDetail"},
                new(){ActionName = "ChangeTerminal"},
                new(){ActionName = "ChangeAccount"},
                new(){ActionName = "ChangeState"},
                new(){ActionName = "BindTerminal"},
                new(){ActionName = "ChangeKey"},
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateTerminalNumber() => new()
    {
        Key = "number",
        Label = "شماره پایانه",
        ComponentType = "number",
        UseDirectiveValue = false,
        FilterType = "number",
        Operator = "eq",
    };

    private static SearchBoxConfig CreateTerminalName() => new()
    {
        Key = "persianTitle",
        Label = "نام پایانه",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
    };


    private static SearchBoxConfig CreateMerchantNumber() => new()
    {
        Key = "merchant.number",
        Label = "شماره پذیرنده",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
    };

  private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
    
        new ColumnConfig
        {
            Key = "number",
            DisplayName = "شماره پایانه",
        },
        new ColumnConfig
        {
            Key = "persianTitle",
            DisplayName = "نام پایانه",
        },
        new ColumnConfig
        {
            Key = "settlementType",
            DisplayName = "تعداد روز تسویه",
            Sortable = false,
        }, new ColumnConfig
        {
            Key = "termUId",
            DisplayName = "شناسه یکتا",
            Sortable = false,
        },

        new ColumnConfig
        {
            Key = "acqBin",
            DisplayName = "بین پذیرنده",
        },
        new ColumnConfig
        {
            Key = "bankAccount.accountNumber",
            DisplayName = "شماره حساب",
            Sortable = false,
        },
        new ColumnConfig
        {
            Key = "employer.persianTitle",
            DisplayName = "کارفرما",
            Sortable = false,
        },
        new ColumnConfig
        {
            Key = "iban",
            DisplayName = "شماره شبا (IBAN)",
        },
        new ColumnConfig
        {
            Key = "isHot",
            DisplayName = "وضعیت",
            Pipe = "reverse-activeInactive",
        },
        new ColumnConfig
        {
            Key = "isMultiAccount",
            DisplayName = "چند حسابی",
            Pipe = "yes-no",
        },
        new ColumnConfig
        {
            Key = "lastSyncStatusCodeTitle",
            DisplayName = "وضعیت سینک پایانه",
            Sortable = false,
        },
        new ColumnConfig
        {
            Key = "merchant.id",
            DisplayName = "شناسه پذیرنده",
            Sortable = false,
        },new ColumnConfig
        {
            Key = "merchant.number",
            DisplayName = "شماره پذیرنده",
            Sortable = false,
        },new ColumnConfig
        {
            Key = "merchant.persianName",
            DisplayName = "نام پذیرنده",
            Sortable = false,
        },
     
        new ColumnConfig
        {
            Key = "project.persianTitle",
            DisplayName = "پروژه",
            Sortable = false,
        },
        new ColumnConfig
        {
            Key = "switchId",
            DisplayName = "کد سوییچ",
        },
        new ColumnConfig
        {
            Key = "terminalCapability.currentSerialNumber",
            DisplayName = "شماره سریال",
            Sortable = false,
        },
        new ColumnConfig
        {
            Key = "terminalGroup.persianTitle",
            DisplayName = "گروه پایانه",
            Sortable = false,
        },
        new ColumnConfig
        {
            Key = "terminalPSPBranch.persianTitle",
            DisplayName = "شعبه",
            Sortable = false,
        },
        new ColumnConfig
        {
            Key = "terminalType",
            DisplayName = "نوع پایانه",
        },
        new ColumnConfig
        {
            Key = "txnGroup.persianTitle",
            DisplayName = "گروه تراکنشی پایانه",
        },
        new ColumnConfig { Key = "bankAccount.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalGroup.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "merchant.persianName", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.providerId", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.voucherPoolId", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.txnContactInfo.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.purchaseWithIDFlag", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.purchaseWithIDOrder", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.purchaseFlag", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.purchaseOrder", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.balanceFlag", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.balanceOrder", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.thirdPartyFlag", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.thirdPartyOrder", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.billFlag", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.billOrder", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.chargeGroupFlag", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.chargeGroupOrder", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.topUpFlag", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.topUpOrder", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.voucherFlag", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.voucherOrder", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapability.shiftFlag", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalPSPBranch.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "employer.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "fitId", ExcludeFromTable = true },
        new ColumnConfig { Key = "marketType", ExcludeFromTable = true },
        new ColumnConfig { Key = "project.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "taxUniqueCode", ExcludeFromTable = true },
        new ColumnConfig { Key = "description", ExcludeFromTable = true },
        new ColumnConfig { Key = "minBillAmmount", ExcludeFromTable = true },
        new ColumnConfig { Key = "maxBillAmmount", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.shaparakRequestPriority", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.allowCancelTxn", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.isPcPosOnly", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.nfcMana", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.nfcRightel", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.isMultiAccount", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.tmsTryCount", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.showTaxInRec", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.activeTotalMenu", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.connectToScale", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.qrCapability", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.walletCharge", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.walletEnabled", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.walletTopupCharge", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.walletSingleCharge", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.showClubSettle", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.autoPurchaseEnabled", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.purchaseWithId", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.walletGroupCharge", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.allowReverseTxn", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.allowChargeBack", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.allowBlockAccount", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.pinPadEnabled", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalCapabilities.userRequest", ExcludeFromTable = true },
        new ColumnConfig { Key = "yaranePurchase", ExcludeFromTable = true },
        new ColumnConfig { Key = "autoSettle", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalIPGInfo.disableIPG", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalIPGInfo.ipgJustToken", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalIPGInfo.ipAddress1", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalIPGInfo.ipAddress2", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalIPGInfo.ipAddress3", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalIPGInfo.ipAddress4", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalIPGInfo.webSiteUrl", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalIPGInfo.webSitePort", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalIPGInfo.callBackUrl", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalIPGInfo.callBackPort", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalIPGInfo.allowSendPaymentTxn", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalInformations.zipCode", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalInformations.telNumber", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalInformations.address", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalQrConfig.activePassword", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalQrConfig.walletType", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalQrConfig.qrOperation", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalQrConfig.txnReceiveType", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalQrConfig.txnConfirmType", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalQrConfig.waitTime", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalTypeCode", ExcludeFromTable = true },
        new ColumnConfig { Key = "marketType", ExcludeFromTable = true },
        new ColumnConfig { Key = "shaparakRequestPriority", ExcludeFromTable = true },
    };
}
