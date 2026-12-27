namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Issuance;

/// <summary>
/// گزارش موجودی کارت
/// </summary>
public static class CardBalanceReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CardBalance",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateAsCustomerNo(),
                CreateToCustomerNo(),
                CreateAsCardNo(),
                CreateToCardNo(),
                CreateCardType(),
                CreateCardGroup(),
                CreateSegment(),
                CreateCardPattern(),
                CreateAgency(),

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

    private static SearchBoxConfig CreateAsCardNo() => new()
    {
        Key = "fromPanNumber",
        Label = "از شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = true,
        Operator = "contains",
        Placeholder = "شماره کارت"
    };

    private static SearchBoxConfig CreateToCardNo() => new()
    {
        Key = "toPanNumber",
        Label = "تا شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = true,
        Operator = "contains",
        Placeholder = "شماره کارت"
    };

    private static SearchBoxConfig CreateCardType() => new()
    {
        Key = "cardTypeId",
        Label = "نوع کارت",
        ComponentType = "select",
        UseDirectiveValue = true,
        Operator = "contains",
        Placeholder = "نوع کارت",
        LookupItems = new LookupItem { SourceKey = "CARD_TYPES" }
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroupId",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "contains",
        PickerKey = "cardGroup",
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
        UseDirectiveValue = true,
        Operator = "eq",
        LookupItems = new LookupItem { SourceKey = "CARD_PATTERNS", Multiple = true }
    };

    private static SearchBoxConfig CreateAgency() => new()
    {
        Key = "agencyId",
        Label = "نمایندگی",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "contains",
       PickerKey = "agency"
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
            Key = "cardGroupTitle",
            DisplayName = "گروه کارت",
        },
        new ColumnConfig
        {
            Key = "cardGroupDetailCode",
            DisplayName = "کد تفضیل",
            Type = "number"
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