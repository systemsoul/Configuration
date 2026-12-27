namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Merchants;

public static class TerminalMessageAssignmentContextMenuFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:TerminalMessageAssignment",
            Enabled = true,

            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "messageId", Validators = new() { new RequiredValidator() }, },
                    new FormField { Key = "fromPan", Validators = new() { new RequiredValidator() }, },
                    new FormField { Key = "toPan", Validators = new() { new RequiredValidator() }, },
                    new FormField { Key = "fromDate", Validators = new() { new RequiredValidator() }, },
                    new FormField { Key = "toDate", Validators = new() { new RequiredValidator() }, },
                    new FormField { Key = "txnType", Validators = new() { new RequiredValidator() }, },
                    new FormField { Key = "isActive", DefaultValue = true, Validators = null },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new (){ActionName = "Update"}
            }
        };
    }

    // ----- Searchbox Field Builders -----


    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "message.line1",
            DisplayName = "خط 1 پیام",
        }, new ColumnConfig
        {
            Key = "message.id",
            ExcludeFromTable = true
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
            DisplayName = "از تاریخ",
            Sortable = false,
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "endDate",
            DisplayName = "تا تاریخ",
            Sortable = false,
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "txnTypeTitle",
            DisplayName = "نوع تراکنش",
            Sortable = false,
        },new ColumnConfig
        {
            Key = "txnType",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "فعال",
            Sortable = false,
            Pipe = "active-inactive",
        },
    };
}