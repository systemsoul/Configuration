namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.Reports.Other;

/// <summary>
/// گزارش تاریخچه کارت
/// </summary>
public class CardActivityReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CardActivity",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromDate(),
                CreateToDate(),
                CreateCardNo(),
                CreateAgency(),
                CreateCardType(),
                CreateCardGroup(),
                CreateCardPattern(),
                CreateUserName()
            },
            ColumnConfigs = Columns()
        };
    }

    // ----- Field Builders -----

    // private static SearchBoxConfig CreateFromDate() => new()
    // {
    //     Key = "fromDate",
    //     Label = "از تاریخ",
    //     ComponentType = "date",
    //     UseDirectiveValue = true,
    //     Placeholder = "از تاریخ",
    //     RequireOneOfGroup = "DateRangeFilter",
    //     IsDateRange = true
    // };
    //
    // private static SearchBoxConfig CreateToDate() => new()
    // {
    //     Key = "toDate",
    //     Label = "تا تاریخ",
    //     ComponentType = "date",
    //     UseDirectiveValue = true,
    //     Placeholder = "تا تاریخ",
    //     RequireOneOfGroup = "DateRangeFilter",
    //     IsDateRange = true
    // };
    //
    // private static SearchBoxConfig CreateCardNo() => new()
    // {
    //     Key = "cardNo",
    //     Label = "شماره کارت",
    //     ComponentType = "cardNo",
    //     UseDirectiveValue = true,
    //     Operator = "contains",
    //     Placeholder = "شماره کارت"
    // };
    private static SearchBoxConfig CreateFromDate() => new()
    {
        Key = "fromDate",
        ControlName = "fromDate",
        Label = "از تاریخ",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "از تاریخ",
        RequireOneOfGroup = "DateOrCardFilter",
        IsDateRange = true,
        Required = true
    };

    private static SearchBoxConfig CreateToDate() => new()
    {
        Key = "toDate",
        ControlName = "toDate",
        Label = "تا تاریخ",
        ComponentType = "date",
        UseDirectiveValue = true,
        Placeholder = "تا تاریخ",
        RequireOneOfGroup = "DateOrCardFilter",
        IsDateRange = true,
        Required = true,
        DateRangeStartControlName = "fromDate",
    };

    private static SearchBoxConfig CreateCardNo() => new()
    {
        Key = "cardNo",
        Label = "شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = true,
        Operator = "eq",
        Placeholder = "شماره کارت",
        RequireOneOfGroup = "DateOrCardFilter"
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
        Operator = "contains",
        Placeholder = "نوع کارت",
        LookupItems = new LookupItem { SourceKey = "CARD_TYPES", Multiple = true }
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "groupId",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
        FilterType =  "number",
        PickerKey = "cardGroup"
    };

    private static SearchBoxConfig CreateCardPattern() => new()
    {
        Key = "patternId",
        Label = "الگوی کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = true,
        Operator = "eq",
      PickerKey = "cardPattern"
    };

    private static SearchBoxConfig CreateUserName() => new()
    {
        Key = "username",
        Label = "نام کاربری",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "نام کاربری"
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
            Key = "eventTitle",
            DisplayName = "عنوان رخداد",
        },
        new ColumnConfig
        {
            Key = "createdDate",
            DisplayName = "تاریخ رخداد",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "cardNo",
            DisplayName = "شماره کارت",
        },
        new ColumnConfig
        {
            Key = "cardTypeTitle",
            DisplayName = "نوع کارت",
        },
        new ColumnConfig
        {
            Key = "cardGroupTitle",
            DisplayName = "گروه کارت",
        },
        new ColumnConfig
        {
            Key = "cardPatternTitle",
            DisplayName = "الگوی کارت",
        },
        new ColumnConfig
        {
            Key = "agencyTitle",
            DisplayName = "نمایندگی",
        },
        new ColumnConfig
        {
            Key = "userName",
            DisplayName = "نام کاربر",
        },
    };
}