namespace Intek_BackofficeConfig.Infrastructure.Modules.BNPL.Reports;

public static class CreditCardBalanceReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CreditCardBalance",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                 CreateAsCustomerNo(),
                 CreateToCustomerNo(),
                 CreateAgency(),
                 CreateCardType(),
                 CreateCardGroup(),
                 CreateSegment(),
                 CreateCardPattern(),
            },
            ColumnConfigs = Columns()
        };
    }

    // ----- Field Builders -----

 

    private static SearchBoxConfig CreateAsCustomerNo() => new()
    {
        Key = "fromCustomerNo",
        Label = "از شماره مشتری",
        ComponentType = "text",
        UseDirectiveValue = true,
        Operator = "contains",
        Placeholder = "شماره مشتری"
    };

    private static SearchBoxConfig CreateToCustomerNo() => new()
    {
        Key = "toCustomerNo",
        Label = "تا شماره مشتری",
        ComponentType = "text",
        UseDirectiveValue = true,
        Operator = "contains",
        Placeholder = "شماره مشتری"
    };

    
    private static SearchBoxConfig CreateAgency() => new()
    {
        Key = "agencyId",
        Label = "نمایندگی",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
        FilterType = "number",
        PickerKey = "agency"
    };

    private static SearchBoxConfig CreateCardType() => new()
    {
        Key = "cardTypeId",
        Label = "نوع کارت",
        ComponentType = "select",
        UseDirectiveValue = true,
        Operator = "eq",
        Placeholder = "نوع کارت"
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroupId",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "contains",
        PickerKey = "cardGroup"
    };

    private static SearchBoxConfig CreateSegment() => new()
    {
        Key = "segments",
        Label = "سگمنت",
        ComponentType = "select",
        UseDirectiveValue = true,
        Operator = "eq",
        DependsOn = "cardGroupId",
        Placeholder = "سگمنت",
        LookupItems = new LookupItem { SourceKey = "SEGMENTS", Multiple = true }
    };

    private static SearchBoxConfig CreateCardPattern() => new()
    {
        Key = "patterns",
        Label = "الگوی کارت",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        LookupItems = new LookupItem { SourceKey = "CARD_PATTERNS", Multiple = true }
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "name",
            DisplayName = "نام",
        },
        new ColumnConfig
        {
            Key = "family",
            DisplayName = "نام خانوادگی",
        },
        new ColumnConfig
        {
            Key = "cardNo",
            DisplayName = "شماره کارت",
        },
        new ColumnConfig
        {
            Key = "cardGroupTitle",
            DisplayName = "گروه کارت",
        },
        new ColumnConfig
        {
            Key = "segmentTitle",
            DisplayName = "سگمنت",
        },
        new ColumnConfig
        {
            Key = "balanceAmount",
            DisplayName = "موجودی ( ریال )",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "debit",
            DisplayName = "بدهی ( ریال )",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "cardIssueDate",
            DisplayName = "تاریخ صدور",
            Pipe = "date"
        },
   new ColumnConfig
        {
            Key = "cardExpireDate",
            DisplayName = "تاریخ انقضا",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "agencyTitle",
            DisplayName = "نمایندگی",
        },
        new ColumnConfig
        {
            Key = "productCode",
            DisplayName = "کد محصول",
        },
        new ColumnConfig
        {
            Key = "cardTypeTitle",
            DisplayName = "نوع کارت",
        },
        new ColumnConfig
        {
            Key = "cardPatternTitle",
            DisplayName = "الگو",
        },
        
        new ColumnConfig
        {
            Key = "accountState",
            DisplayName = "وضعیت سگمنت",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "fatherName",
            DisplayName = "نام پدر",
        },
        new ColumnConfig
        {
            Key = "nationalCode",
            DisplayName = "کد ملی",
        },
        new ColumnConfig
        {
            Key = "cardIsActive",
            DisplayName = "وضعیت کارت",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "cardIsHot",
            DisplayName = "وضعیت انسداد",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "suspendTitle",
            DisplayName = "دلیل انسداد",
        },
        new ColumnConfig
        {
            Key = "suspendDescription",
            DisplayName = "توضیحات انسداد",
        },
    };
}
