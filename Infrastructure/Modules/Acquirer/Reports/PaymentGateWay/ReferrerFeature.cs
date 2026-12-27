namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Reports.PaymentGateWay;

public static class ReferrerFeature
{
       public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:PaymentGateWay:Referrer",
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
            Key = "token",
            DisplayName = "توکن",
        }, 
        new ColumnConfig
        {
            Key = "ipAddress",
            DisplayName = "IP",
        },
        
        new ColumnConfig
        {
            Key = "refererSite",
            DisplayName = "سایت ارجاع دهنده",
        },
       
        new ColumnConfig
        {
            Key = "createdOn",
            DisplayName = "تاریخ",
            Pipe = "date-time"
        },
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
       
       
       
    };
}