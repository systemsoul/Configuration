namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.CardOperation;

public static class AdvancedSearchFeature
{
    public static Feature CreateAdvancedSearchBase()
    {
        return new Feature
        {
            FeatureName = "AdvancedSearch",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateCardNo(),
                CreateCardType(),
                CreateCardGroup(),
                CreateCardPattern(),
                CreateProductCode(),
                CreateServiceCode(),
                CreateSuspendIdentifier(),
                CreateAgency(),
                CreateMarket(),
                CreateCustomer(),
                CreateExpireFrom(),
                CreateExpireTo(),
                CreateIsActive(),
                CreateIsHot(),
            },
            ColumnConfigs = BaseColumns(),
            ContextMenuActions = new List<ContextMenuAction>
            {
                new() { ActionName = "PrimaryPassword"},
                new() { ActionName = "Block"},
                new() { ActionName = "ShowError"},
                new() { ActionName = "UnBlock"},
                new() { ActionName = "ShowMainAccount"},
                new() { ActionName = "ActiveCard"},
                new() { ActionName = "SecondaryPassword"},
            }
        };
    }

    // ----- Field Builders -----

    private static SearchBoxConfig CreateCardNo() => new()
    {
        Key = "cardNo",
        Label = "شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شماره کارت",
        RequireOneOfGroup = "cardFilter"
    };

    private static SearchBoxConfig CreateCardType() => new()
    {
        Key = "cardType.id",
        Label = "نوع کارت",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "نوع کارت",
        LookupItems = new LookupItem { SourceKey = "CARD_TYPES" }
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroup.id",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
        PickerKey = "cardGroup",
        RequireOneOfGroup  = "cardGroupFilter"
    };

    private static SearchBoxConfig CreateCardPattern() => new()
    {
        Key = "cardPattern.id",
        Label = "الگوی کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
        PickerKey = "cardPattern"
    };

    private static SearchBoxConfig CreateProductCode() => new()
    {
        Key = "productCode",
        Label = "کد محصول",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq"
    };

    private static SearchBoxConfig CreateServiceCode() => new()
    {
        Key = "serviceCode",
        Label = "کد خدمت",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq"
    };

    private static SearchBoxConfig CreateSuspendIdentifier() => new()
    {
        Key = "suspendIdentifier",
        Label = "دلیل انسداد",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "دلیل انسداد",
        LookupItems = new LookupItem { SourceKey = "SUSPEND_ENUM" }
    };

    private static SearchBoxConfig CreateAgency() => new()
    {
        Key = "agency.id",
        Label = "نمایندگی",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
       PickerKey = "agency"
    };

    private static SearchBoxConfig CreateMarket() => new()
    {
        Key = "market.id",
        Label = "گروه پایانه (مارکت)",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
        PickerKey = "market"
    };

    private static SearchBoxConfig CreateCustomer() => new()
    {
        Key = "partyId",
        Label = "مشتری",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
        RequireOneOfGroup = "customerFilter",
       
        PickerKey = "customer"
    };

    private static SearchBoxConfig CreateExpireFrom() => new()
    {
        Key = "expireDate",
        ControlName = "fromExpireDate",
        Label = "از تاریخ انقضا",
        ComponentType = "date",
        UseDirectiveValue = false,
        Operator = "gte",
        RequireOneOfGroup = "DateRangeFilter",
        IsDateRange = true
    };

    private static SearchBoxConfig CreateExpireTo() => new()
    {
        Key = "expireDate",
        ControlName = "toExpireDate",
        Label = "تا تاریخ انقضا",
        ComponentType = "date",
        UseDirectiveValue = false,
        Operator = "lte",
        RequireOneOfGroup = "DateRangeFilter",
        IsDateRange = true
    };

    private static SearchBoxConfig CreateIsActive() => CreateToggle("isActive", "وضعیت");

    private static SearchBoxConfig CreateIsHot() => CreateToggle("isHot", "مسدود", "بله", "خیر");

    public static SearchBoxConfig CreateIsMana() => CreateToggle("isMana", "مانا", "بله", "خیر");

    private static SearchBoxConfig CreateToggle(string key, string label, string? firstText = null, string? secondText = null)
    {
        return new SearchBoxConfig
        {
            Key = key,
            Label = label,
            ComponentType = "button-toggle",
            UseDirectiveValue = false,
            Operator = "eq",
            ButtonToggleItems = new ButtonToggleItem
            {
                Items = new List<ButtonToggle>
                {
                    new ButtonToggle { Text = firstText ?? "فعال", Value = true, Checked = false },
                    new ButtonToggle { Text = secondText ?? "غیر فعال", Value = false, Checked = false },
                    new ButtonToggle { Text = "همه", Value = null, Checked = true }
                }
            }
        };
    }


    private static List<ColumnConfig> BaseColumns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
            Sort = 1
        },
        new ColumnConfig
        {
            Key = "cardNo",
            DisplayName = "شماره کارت",
            Sort = 2
        },
        new ColumnConfig
        {
            Key = "balanceAmount",
            DisplayName = "موجودی",
            Pipe = "price",
            Sort = 3
        },
        new ColumnConfig
        {
            Key = "mainAccountID",
            DisplayName = "شماره حساب اصلی",
            Sort = 4
        },
        new ColumnConfig
        {
            Key = "expireDate",
            DisplayName = "تاریخ انقضا",
            Pipe = "date",
            Sort = 5
        },
        new ColumnConfig
        {
            Key = "parentStatus",
            DisplayName = "کارت مادر",
            Pipe = "neutral-yes-no",
            Sort = 6
        },
        new ColumnConfig
        {
            Key = "parentCardNo",
            DisplayName = "شماره کارت مادر",
            Sort = 7
        },
        new ColumnConfig
        {
            Key = "serviceCode",
            DisplayName = "کد خدمت",
            Sort = 8
        },
        new ColumnConfig
        {
            Key = "isHot",
            DisplayName = "مسدود",
            Pipe = "reverse-yes-no",
            Sort = 9
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive",
            Sort = 10
        },
        new ColumnConfig
        {
            Key = "isExpired",
            DisplayName = "منقضی",
            Pipe = "reverse-yes-no",
            Sort = 11
        },
        new ColumnConfig
        {
            Key = "cardType.title",
            DisplayName = "نوع کارت",
            Sort = 12
        },
        new ColumnConfig
        {
            Key = "cardGroup.title",
            DisplayName = "گروه کارت",
            Sort = 13
        },
        new ColumnConfig
        {
            Key = "cardPattern.title",
            DisplayName = "الگوی کارت",
            Sort = 14
        },
        new ColumnConfig
        {
            Key = "market.title",
            DisplayName = "مارکت",
            Sort = 16
        },
        new ColumnConfig
        {
            Key = "createdon",
            DisplayName = "تاریخ صدور",
            Pipe = "date",
            Sort = 17
        },
        new ColumnConfig
        {
            Key = "partyId",
            DisplayName = "شماره مشتری",
            Sort = 18
        },
        new ColumnConfig
        {
            Key = "persianName",
            DisplayName = "نام",
            Sort = 19
        },
        new ColumnConfig
        {
            Key = "persianFamily",
            DisplayName = "نام خانوادگی",
            Sort = 20
        },
        new ColumnConfig
        {
            Key = "nationalCode",
            DisplayName = "کد ملی",
            Sort = 21
        },
        new ColumnConfig
        {
            Key = "fatherName",
            DisplayName = "نام پدر",
            Sort = 22
        },
        new ColumnConfig
        {
            Key = "mobileNumber",
            DisplayName = "شماره موبایل",
            Sort = 23
        },
    };

    public static ColumnConfig CreateColumn(string key, string displayName, int? sort = null, string? pipe = null, bool? visibility = true) => new ColumnConfig()
    {
        Key = key,
        DisplayName = displayName,
        Sort = sort,
        Pipe = pipe,
        Visibility = visibility 
    };

    public static ColumnConfig AddAgencyColumn()
    {
       return CreateColumn("agency.title", "نمایندگی", 15);
    }

    public static ColumnConfig AddIsManaColumn()
    {
        return CreateColumn("isMana", "مانا", 25, "yes-no");
    }

    public static ColumnConfig AddSMSMobile()
    {
        return CreateColumn("smsMobile", "شماره موبایل اس ام اس", 24);
    }
}
