namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.BasicInfo;

public static class MessageAssignToBankFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "MessageAssignToBank",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "fromPan", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "toPan", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "startDate", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "endDate", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "txnType", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "messageId", Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "isActive", DefaultValue = true, Validators = new() { new RequiredValidator() } },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"},
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateId() => new()
    {
        Key = "id",
        Label = "شناسه",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "جستجو براساس شناسه"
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
            Key = "fromPan",
            DisplayName = "از کارت",
        },
        new ColumnConfig
        {
            Key = "toPan",
            DisplayName = "تا کارت",
        },
        new ColumnConfig
        {
            Key = "startDate",
            DisplayName = "تاریخ شروع",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "endDate",
            DisplayName = "تاریخ پایان",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "txnType",
            DisplayName = "نوع تراکنش",
        },
        new ColumnConfig
        {
            Key = "message.id",
            DisplayName = "شناسه پیام",
        },
        new ColumnConfig
        {
            Key = "message.line1",
            DisplayName = "خط 1 پیام",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
    };
}
