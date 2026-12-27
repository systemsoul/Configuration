namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.BasicInfo;

public static class BackOfficeFeeFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "BackOfficeFee",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreateTxnType(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "txnType", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "posCondition", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "currency", DefaultValue = null,  Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "acqIIN", DefaultValue = null,  Validators = null },
                    new FormField { Key = "segmentCode", DefaultValue = null, Validators = null },
                    new FormField { Key = "switchAmount", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "cardHolderAmount", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "cardHolderPercent", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "isActive", DefaultValue = true,  Validators = null },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>
            {
                new() { ActionName = "update" },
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
        Placeholder = "شناسه"
    };

    private static SearchBoxConfig CreateTxnType() => new()
    {
        Key = "txnType.id",
        Label = "نوع تراکنش",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "نوع تراکنش را انتخاب کنید",
        LookupItems = new LookupItem { SourceKey = "TXN_TYPES" },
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
            Key = "txnType.id",
            Visibility = false,
            Type = "number"
        },
        new ColumnConfig
        {
            Key = "txnType.title",
            DisplayName = "نوع تراکنش",
        },
        new ColumnConfig
        {
            Key = "posCondition",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "currency",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "posConditionTitle",
            DisplayName = "نوع پایانه",
        },
        new ColumnConfig
        {
            Key = "currencyTitle",
            DisplayName = "واحد پول",
        },
        new ColumnConfig
        {
            Key = "acqIIN",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "segment.id",
            DisplayName = "سگمنت",
        },
        new ColumnConfig
        {
            Key = "segment.title",
            DisplayName = "سگمنت",
        },
        new ColumnConfig
        {
            Key = "switchAmount",
            DisplayName = "کارمزد سوییچ",
        },
        new ColumnConfig
        {
            Key = "cardHolderAmount",
            DisplayName = "مبلغ کارمزد دارنده کارت",
        },
        new ColumnConfig
        {
            Key = "cardHolderPercent",
            DisplayName = "درصد کارمزد دارنده کارت",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
    };
}
