namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Monitoring.Message;

public static class MonitoringMessageFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:Monitoring:Message",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateName(),
            },
            ColumnConfigs = Columns(),
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new() { ActionName = "Assign" },
                new() { ActionName = "Update" },
            },
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "title", Validators = new() { new RequiredValidator() }, },
                    new FormField { Key = "isActive", DefaultValue = true, Validators = null },
                    new FormField { Key = "persianHeader", Validators = new() { new RequiredValidator() }, },
                    new FormField
                        { Key = "latinHeader", DefaultValue = null, Validators = new() { new RequiredValidator() }, },
                    new FormField
                    {
                        Key = "persianTemplateBody", DefaultValue = null,
                        Validators = new() { new RequiredValidator() },
                    },
                    new FormField
                    {
                        Key = "latinTemplateBody", DefaultValue = null, Validators = new() { new RequiredValidator() },
                    },
                }
            },
        };
    }

    // ----- Searchbox Field Builders -----


    private static SearchBoxConfig CreateName() => new()
    {
        Key = "title",
        Label = "عنوان",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
    };

    // private static SearchBoxConfig CreateId() => new()
    // {
    //     Key = "id",
    //     Label = "شناسه",
    //     ComponentType = "number",
    //     UseDirectiveValue = true,
    //     Operator = "eq",
    // };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "title",
            DisplayName = "عنوان",
        },
        new ColumnConfig
        {
            Key = "persianHeader",
            DisplayName = "سرفصل فارسی",
        },
        new ColumnConfig
        {
            Key = "latinHeader",
            DisplayName = "سرفصل انگلیسی",
        },
        new ColumnConfig
        {
            Key = "persianTemplateBody",
            DisplayName = "متن فارسی",
        },
        new ColumnConfig
        {
            Key = "latinTemplateBody",
            DisplayName = "متن لاتین",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
    };
}