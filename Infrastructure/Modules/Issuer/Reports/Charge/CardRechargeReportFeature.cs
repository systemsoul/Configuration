namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Charge;

/// <summary>
/// گزارش شارژ کارت
/// </summary>
public static class CardRechargeReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CardRecharge",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromDate(),
                CreateToDate(),
                CreateCardNo(),
                CreateCardType(),
                CreateCardGroup(),
                CreateCardPattern(),
                CreateIndicatorId(),
                CreateAgency(),
                CreateSegment(),
               CreateChargeModule()
            },
            ColumnConfigs = Columns()
        };
    }

    // ----- Field Builders -----

    private static SearchBoxConfig CreateFromDate() => new()
    {
        Key = "fromDate",
        Label = "از تاریخ",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "از تاریخ",
        Operator = "gte",
        RequireOneOfGroup = "DateRangeFilter",
        IsDateRange = true
    };

    private static SearchBoxConfig CreateToDate() => new()
    {
        Key = "toDate",
        Label = "تا تاریخ",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "تا تاریخ",
        Operator = "lte",
        RequireOneOfGroup = "DateRangeFilter",
        IsDateRange = true,
        DateRangeStartControlName = "fromDate",
        
    };

    private static SearchBoxConfig CreateCardNo() => new()
    {
        Key = "cardNo",
        Label = "شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = false,
        FilterType = "string",
        Operator = "eq",
        Placeholder = "شماره کارت",
        RequireOneOfGroup = "CardFilter",
    };

    private static SearchBoxConfig CreateCardType() => new()
    {
        Key = "cardTypeId",
        Label = "نوع کارت",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "نوع کارت",
        LookupItems = new LookupItem { SourceKey = "CARD_TYPES" }
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroupId",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
       PickerKey = "cardGroup"
    };

    private static SearchBoxConfig CreateCardPattern() => new()
    {
        Key = "cardPatternId",
        Label = "الگوی کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
       PickerKey = "cardPattern"
    };

    private static SearchBoxConfig CreateIndicatorId() => new()
    {
        Key = "indicatorId",
        Label = "شماره اندیکاتور",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "شماره اندیکاتور"
    };

    private static SearchBoxConfig CreateAgency() => new()
    {
        Key = "agencyId",
        Label = "نمایندگی",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
        PickerKey = "agency"
    };

    private static SearchBoxConfig CreateSegment() => new()
    {
        Key = "segmentId",
        Label = "سگمنت",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        DependsOn = "cardGroupId",
        Placeholder = "سگمنت",
        LookupItems = new LookupItem { SourceKey = "SEGMENTS" }
    };
    private static SearchBoxConfig CreateChargeModule() => new()
    {
        Key = "chargeModule",
        Label = "ابزار شارژ",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
       
        LookupItems = new LookupItem { SourceKey = "CHARGE_MODULE" }
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "persianName",
            DisplayName = "نام",
        },
        new ColumnConfig
        {
            Key = "persianFamily",
            DisplayName = "نام خانوادگی",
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
            Key = "cardPatternTitle",
            DisplayName = "الگوی کارت",
        },
        new ColumnConfig
        {
            Key = "segmentTitle",
            DisplayName = "سگمنت",
        },
        new ColumnConfig
        {
            Key = "cardGroupTitle",
            DisplayName = "گروه مشتری",
        },
        new ColumnConfig
        {
            Key = "detailCode",
            DisplayName = "کد تفضیل",
            Type = "number"
        },
        new ColumnConfig
        {
            Key = "cardTypeTitle",
            DisplayName = "نوع کارت",
        },
        new ColumnConfig
        {
            Key = "documentDate",
            DisplayName = "تاریخ سند",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "cardNo",
            DisplayName = "شماره کارت",
        },
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "شارژ ( واحد )",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "indicatorId",
            DisplayName = "شماره اندیکاتور",
        },
        new ColumnConfig
        {
            Key = "chargeModuleTitle",
            DisplayName = "ابزار شارژ",
        },
        new ColumnConfig
        {
            Key = "agencyTitle",
            DisplayName = "نمایندگی"
        }  ,
        new ColumnConfig
        {
            Key = "chargeModule",
            Visibility = false,
        }
    };
}