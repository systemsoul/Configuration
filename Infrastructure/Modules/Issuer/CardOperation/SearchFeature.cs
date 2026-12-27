namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.CardOperation;

public static class SearchFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Search",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateCardNo(),
                CreateCustomer()
            },
            ColumnConfigs = Columns(),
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
        Operator = "contains",
        Placeholder = "شماره کارت"
    };

    private static SearchBoxConfig CreateCustomer() => new()
    {
        Key = "partyId",
        Label = "مشتری",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
        PickerKey = "customer"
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
            Key = "cardNo",
            DisplayName = "شماره کارت",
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
            Pipe = "yes-no",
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
            DisplayName = "قطع",
            Pipe = "yes-no",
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
            Pipe = "yes-no",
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
        new ColumnConfig
        {
            Key = "smsMobile",
            DisplayName = "شماره موبایل اس ام اس",
            Sort = 24
        },
    };
}
