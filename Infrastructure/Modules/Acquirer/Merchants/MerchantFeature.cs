namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Merchants;

public static class MerchantFeature
{
    private const string webSitePattern =
        @"^(?=.{1,253}$)(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?\.)+[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?$";
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:Merchant",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateMerchantNumber(),
                CreateName(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("merchantInfo", new List<FormElement>
                    {
                        new FormField { Key = "customerNumber", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "switchId", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "persianName", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "latinName", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "shopTypeId", Validators = null },
                        new FormField { Key = "pspBranchId", Validators = null },
                        new FormField { Key = "bankId", Validators = null },
                        new FormField { Key = "employerId", Validators = null },
                        new FormField { Key = "termialGroupId", Validators = null },
                        new FormField { Key = "mccId", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "taxPayerCode", Validators = null },
                        new FormField { Key = "protectionZone", Validators = null },
                        new FormField { Key = "isActive", DefaultValue = true, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "description", Validators = null },
                    }),
                    new FormGroupConfig("contactInfo", new List<FormElement>
                    {
                        new FormField { Key = "tel1", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "fax", Validators = new List<Validator>()
                        {
                           new PatternValidator()
                            {
                                Value = @"^[0-9]+$",
                                ErrorMessage = "فقط وارد کردن عدد مجاز است"
                            },
                            new AllowedLengthsValidator { Values = new() { 8, 11 } }
                        } },
                        new FormField { Key = "cellPhone", Validators = new List<Validator>(){new MobileValidator()} },
                        new FormField { Key = "email", Validators = new() { new RequiredValidator(), new EmailValidator() } },
                        new FormField { Key = "zipCode", Validators = new() { new RequiredValidator() }  },
                        new FormField { Key = "provinceId", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "cityId", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "addressFa", Validators = null },
                        new FormField { Key = "addressEn", Validators = null },
                        new FormField { Key = "emergencyNumber", Validators = null },
                        new FormField { Key = "website", Validators = new() { new RequiredValidator(),new PatternValidator
                        {
                            Value = webSitePattern,
                            ErrorMessage = "نام دامنه وب‌سایت معتبر نیست."
                        } } },
                    }),
                    new FormGroupConfig("settleInfo", new List<FormElement>
                    {
                        new FormField { Key = "minTransactionAmmount", Validators = null },
                        new FormField { Key = "maxTransactionAmmount", Validators = null },
                        new FormField { Key = "minAmountReceipt", Validators = null },
                        new FormField { Key = "maxAmountReceipt", Validators = null },
                        new FormField { Key = "minAmountAvailableReceipt", Validators = null },
                        new FormField { Key = "maxAmountAvailableReceipt", Validators = null },
                        new FormField { Key = "minAmountNoReceipt", Validators = null },
                        new FormField { Key = "maxAmountNoReceipt", Validators = null },
                    }),
                    new FormGroupConfig("certificateInfo", new List<FormElement>
                    {
                        new FormField { Key = "businessLicenseNumber", Validators = null },
                        new FormField { Key = "businessCertificateIssueDate", Validators = null },
                        new FormField { Key = "rentalContractNumber", Validators = null },
                        new FormField { Key = "rentalExpireDate", Validators = null },
                        new FormField { Key = "ownerShipTypeId", Validators = null },
                        new FormField { Key = "businessCertificateExpireDate", Validators = null },
                    })
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"}
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateMerchantNumber() => new()
    {
        Key = "number",
        Label = "شماره پذیرنده",
        ComponentType = "text",
        UseDirectiveValue = false,
        FilterType = "string",
        Operator = "eq",
        Placeholder = "جستجو براساس شماره پذیرنده"
    };

    private static SearchBoxConfig CreateName() => new()
    {
        Key = "persianName",
        Label = "نام پذیرنده",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس نام پذیرنده"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "number",
            DisplayName = "شماره پذیرنده",
        },
        new ColumnConfig
        {
            Key = "persianName",
            DisplayName = "نام پذیرنده",
        },
        new ColumnConfig
        {
            Key = "latinName",
            DisplayName = "نام پذیرنده به لاتین",
        },
        new ColumnConfig
        {
            Key = "customer.id",
            DisplayName = "شماره مشتری",
        },
        new ColumnConfig
        {
            Key = "mcc.persianTitle",
            DisplayName = "صنف",
        },
        new ColumnConfig
        {
            Key = "switchCode",
            DisplayName = "سوییچ",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
        new ColumnConfig
        {
            Key = "city.province.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "city.province.persianTitle",
            DisplayName = "استان",
        },
        new ColumnConfig
        {
            Key = "city.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "city.persianTitle",
            DisplayName = "شهر",
        },
        new ColumnConfig
        {
            Key = "tel1",
            DisplayName = "تلفن",
        },
         new ColumnConfig { Key = "shopTypeId", ExcludeFromTable = true },
        new ColumnConfig { Key = "iban", ExcludeFromTable = true },
        new ColumnConfig { Key = "isPardakhtYar", ExcludeFromTable = true },
        new ColumnConfig { Key = "customer.persianTitle", ExcludeFromTable = true },
        new ColumnConfig { Key = "bank.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "bank.persianTitle", ExcludeFromTable = true },
        new ColumnConfig { Key = "emergencyNumber", ExcludeFromTable = true },
        new ColumnConfig { Key = "pspBranch.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "pspBranch.persianTitle", ExcludeFromTable = true },
        new ColumnConfig { Key = "employer.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "employer.persianTitle", ExcludeFromTable = true },
        new ColumnConfig { Key = "city.latinTitle", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalGroup.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "terminalGroup.persianTitle", ExcludeFromTable = true },
        new ColumnConfig { Key = "mcc.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "mcc.basicNumber", ExcludeFromTable = true },
        new ColumnConfig { Key = "mcc.supplementaryNumber", ExcludeFromTable = true },
        new ColumnConfig { Key = "addressFa", ExcludeFromTable = true },
        new ColumnConfig { Key = "addressEn", ExcludeFromTable = true },
        new ColumnConfig { Key = "zipCode", ExcludeFromTable = true },
        new ColumnConfig { Key = "fax", ExcludeFromTable = true },
        new ColumnConfig { Key = "cellPhone", ExcludeFromTable = true },
        new ColumnConfig { Key = "website", ExcludeFromTable = true },
        new ColumnConfig { Key = "email", ExcludeFromTable = true },
        new ColumnConfig { Key = "minTransactionAmmount", ExcludeFromTable = true },
        new ColumnConfig { Key = "maxTransactionAmmount", ExcludeFromTable = true },
        new ColumnConfig { Key = "minAmountReceipt", ExcludeFromTable = true },
        new ColumnConfig { Key = "maxAmountReceipt", ExcludeFromTable = true },
        new ColumnConfig { Key = "minAmountAvailableReceipt", ExcludeFromTable = true },
        new ColumnConfig { Key = "maxAmountAvailableReceipt", ExcludeFromTable = true },
        new ColumnConfig { Key = "minAmountNoReceipt", ExcludeFromTable = true },
        new ColumnConfig { Key = "maxAmountNoReceipt", ExcludeFromTable = true },
        new ColumnConfig { Key = "businessLicenseNumber", ExcludeFromTable = true },
        new ColumnConfig { Key = "businessCertificateIssueDate", ExcludeFromTable = true },
        new ColumnConfig { Key = "businessCertificateExpireDate", ExcludeFromTable = true },
        new ColumnConfig { Key = "ownerShipTypeId", ExcludeFromTable = true },
        new ColumnConfig { Key = "rentalContractNumber", ExcludeFromTable = true },
        new ColumnConfig { Key = "rentalExpireDate", ExcludeFromTable = true },
        new ColumnConfig { Key = "marketOrder.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "marketOrder.persianTitle", ExcludeFromTable = true },
        new ColumnConfig { Key = "protectionZone", ExcludeFromTable = true },
        new ColumnConfig { Key = "taxPayerCode", ExcludeFromTable = true },
    };
}
