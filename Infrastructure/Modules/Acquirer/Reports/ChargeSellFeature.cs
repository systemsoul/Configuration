namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Reports;

public static class ChargeSellFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:ChargeSell",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromCreatedOnDate(),
                CreateToCreatedOnDate(),
                CreateOperator(),
                CreatePan(),
                CreateTerminalNo(),
                CreateRRN(),
                CreateAggregateRRN(),
                CreateAmount(),
                CreateSerialNo(),
                CreateRepositoryId(),
            },
            ColumnConfigs = Columns(),
        };
    }

    // ----- Field Builders -----

    private static SearchBoxConfig CreateFromCreatedOnDate() => new()
    {
        Key = "createdOn",
        ControlName = "fromCreatedOnDate",
        Label = "از تاریخ",
        ComponentType = "date",
        UseDirectiveValue = false,
        Operator = "gte",
        FilterType = "DateTime",
    };

    private static SearchBoxConfig CreateToCreatedOnDate() => new()
    {
        Key = "createdOn",
        ControlName = "toCreatedOnDate",
        Label = "تا تاریخ",
        ComponentType = "date",
        UseDirectiveValue = false,
        Operator = "lte",
        FilterType = "DateTime"
    };

    private static SearchBoxConfig CreateOperator() => new()
    {
        Key = "companyId",
        Label = "اپراتور",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq"
    };   
    
    private static SearchBoxConfig CreatePan() => new()
    {
        Key = "pan",
        Label = "شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = true,
        Operator = "eq",
    };

    private static SearchBoxConfig CreateTerminalNo() => new()
    {
        Key = "termId",
        Label = "پایانه",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq"
    };

    private static SearchBoxConfig CreateRRN() => new()
    {
        Key = "rrn",
        Label = "شماره مرجع (RRN)",
        ComponentType = "number",
        UseDirectiveValue = false,
        FilterType = "string",
        Operator = "eq"
    };

    private static SearchBoxConfig CreateAggregateRRN() => new()
    {
        Key = "aggregateRRN",
        Label = "شماره مرجع داخلی",
        ComponentType = "number",
        UseDirectiveValue = false,
        FilterType = "number",
        Operator = "eq"
    };

    private static SearchBoxConfig CreateAmount() => new()
    {
        Key = "amount",
        Label = "مبلغ",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq"
    };

    private static SearchBoxConfig CreateSerialNo() => new()
    {
        Key = "serialNo",
        Label = "سریال شارژ",
        ComponentType = "number",
        UseDirectiveValue = false,
        FilterType = "string",
        Operator = "eq"
    };

    private static SearchBoxConfig CreateRepositoryId() => new()
    {
        Key = "repositoryId",
        Label = "مخزن",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "termId",
            DisplayName = "شماره پایانه",
        },
        new ColumnConfig
        {
            Key = "companyName",
            DisplayName = "نام شرکت",
        },
        new ColumnConfig
        {
            Key = "repTitle",
            DisplayName = "اپراتور",
        },
        new ColumnConfig
        {
            Key = "pan",
            DisplayName = "شماره کارت",
            Pipe = "ltr-number"

        },
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "مبلغ",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "serialNo",
            DisplayName = "سریال",
        },
        new ColumnConfig
        {
            Key = "pin",
            DisplayName = "کد",
        },
        new ColumnConfig
        {
            Key = "rrn",
            DisplayName = "شماره مرجع",
        },
        new ColumnConfig
        {
            Key = "aggregateRRN",
            DisplayName = "شماره مرجع داخلی",
        },
        new ColumnConfig
        {
            Key = "createdOn",
            DisplayName = "تاریخ تراکنش",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "addedOn",
            DisplayName = "تاریخ ورود شارژ به مخزن",
            Pipe = "date"
        },
    };
}
