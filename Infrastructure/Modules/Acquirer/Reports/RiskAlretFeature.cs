namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Reports;

public static class RiskAlretFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:RiskAlert",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromCreateOnDate(),
                CreateToCreateOnDate(),
                CreatePosSerial(),
                CreateLowRiskLevel(),
                CreateHighRiskLevel(),
                CreateTerminalNo()
            },
            ColumnConfigs = Columns(),
        };
    }

    // ----- Field Builders -----

    private static SearchBoxConfig CreateFromCreateOnDate() => new()
    {
        Key = "createdOn",
        ControlName = "fromCreateOnDate",
        Label = "از تاریخ (روز ایجاد)",
        ComponentType = "date",
        UseDirectiveValue = false,
        Operator = "gte",
        RequireOneOfGroup = "BusinessDateRangeFilter",
        IsDateRange = true,
        FilterType = "DateTime",
        Required = true
    };  

    private static SearchBoxConfig CreateToCreateOnDate() => new()
    {
        Key = "createdOn",
        ControlName = "toCreateOnDate",
        Label = "تا تاریخ (روز ایجاد)",
        ComponentType = "date",
        UseDirectiveValue = false,
        Operator = "lte",
        RequireOneOfGroup = "BusinessDateRangeFilter",
        IsDateRange = true,
        FilterType = "DateTime",
        Required = true
    };

    private static SearchBoxConfig CreatePosSerial() => new()
    {
        Key = "posSerial",
        Label = "سریال پوز",
        ComponentType = "text",
        FilterType = "string",
        UseDirectiveValue = false,
        Operator = "eq",
    };

    private static SearchBoxConfig CreateLowRiskLevel() => new()
    {
        Key = "riskLevel",
        ControlName = "lowRiskLevel",
        Label = "کمترین سطح ریسک",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "gte",
        FilterType = "number"
    };

    private static SearchBoxConfig CreateHighRiskLevel() => new()
    {
        Key = "riskLevel",
        ControlName = "highRiskLevel",
        Label = "بیشترین سطح ریسک",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "lte",
        FilterType = "number"

    };

    private static SearchBoxConfig CreateTerminalNo() => new()
    {
        Key = "terminalCode",
        Label = "شماره پایانه",
        ComponentType = "number",
        FilterType = "string",
        UseDirectiveValue = false,
        Operator = "eq",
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
            Key = "terminalCode",
            DisplayName = "شماره پایانه",
        },
        new ColumnConfig
        {
            Key = "traceNo",
            DisplayName = "کد رهگیری",
        },
        new ColumnConfig
        {
            Key = "appVersion",
            DisplayName = "نسخه برنامه",
        },
        new ColumnConfig
        {
            Key = "createdOn",
            DisplayName = "تاریخ ایجاد",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "localDatetime",
            DisplayName = "تاریخ محلی",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "message",
            DisplayName = "پیام",
        },
        new ColumnConfig
        {
            Key = "mti",
            DisplayName = "کد ماهیت تراکنش اولیه",
        },
        new ColumnConfig
        {
            Key = "posSerial",
            DisplayName = "سریال پوز",
        },
        new ColumnConfig
        {
            Key = "prCode",
            DisplayName = "کد پردازش",
        },
        new ColumnConfig
        {
            Key = "refId",
            DisplayName = "شناسه مرجع",
        },
        new ColumnConfig
        {
            Key = "riskLevel",
            DisplayName = "سطح ریسک",
        },
        new ColumnConfig
        {
            Key = "rrn",
            DisplayName = "شناسه مرجع",
        },
    };
}
