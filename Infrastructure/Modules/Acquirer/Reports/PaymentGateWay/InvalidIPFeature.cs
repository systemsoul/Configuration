namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Reports.PaymentGateWay;

public static class InvalidIPFeature
{
        public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:PaymentGateWay:InvalidIP",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromCreateDate(),
                CreateToCreateDate(),
                CreateVirtualMerchantName(),
                CreateVirtualMerchantNumber(),
            
            },
            ColumnConfigs = Columns(),
        };
    }

    // ----- Field Builders -----

    private static SearchBoxConfig CreateFromCreateDate() => new()
    {
        Key = "fromDate",
        Label = "از تاریخ",
        ComponentType = "date",
        UseDirectiveValue = true,
    };

    private static SearchBoxConfig CreateToCreateDate() => new()
    {
        Key = "toDate",
        Label = "تاریخ پایان",
        ComponentType = "date",
        UseDirectiveValue = true,
    };

    private static SearchBoxConfig CreateVirtualMerchantName() => new()
    {
        Key = "virtualMerchant.merchantPersianName",
        Label = "نام پذیرنده مجازی",
        ComponentType = "text",
        FilterType = "string",
        UseDirectiveValue = false,
        Operator = "contains",
    };

    private static SearchBoxConfig CreateVirtualMerchantNumber() => new()
    {
        Key = "virtualMerchant.merchantNumber",
        Label = "شماره پذیرنده مجازی",
        ComponentType = "number",
        FilterType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
    };

  
    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "virtualMerchant.merchantPersianName",
            DisplayName = "نام پذیرنده مجازی",
        },
        new ColumnConfig
        {
            Key = "virtualMerchant.merchantNumber",
            DisplayName = "شماره پذیرنده مجازی",
        },
        
        new ColumnConfig
        {
            Key = "basicService.persianServiceName",
            DisplayName = "نام سرویس",
        },
        new ColumnConfig
        {
            Key = "ipAddress",
            DisplayName = "IP Address",
        },
        new ColumnConfig
        {
            Key = "createdOn",
            DisplayName = "تاریخ",
            Pipe = "date-time"
        },
        new ColumnConfig
        {
            Key = "userName",
            DisplayName = "نام کاربری",
        },
        new ColumnConfig
        {
            Key = "password",
            DisplayName = "رمز عبور",
        },
       
    };
}