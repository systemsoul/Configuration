namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.BasicInfo;

public static class DefaultSegmentFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "DefaultSegment",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreateTxnType(),
                CreateCardGroup(),
                CreateCardPattern(),
                CreateIsActive()
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("segmentInfo", new List<FormElement>
                    {
                        new FormField { Key = "segmentId", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                        new FormField { Key = "txnTypeId", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                        new FormField { Key = "indicatorNumber", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                        new FormField { Key = "fromDate", DefaultValue = null,  Validators = null },
                        new FormField { Key = "toDate", DefaultValue = null,  Validators = null },
                        new FormField { Key = "fromAmount", DefaultValue = null,  Validators = null },
                        new FormField { Key = "toAmount", DefaultValue = null,  Validators = null },
                        new FormField { Key = "description", DefaultValue = null,  Validators = null },
                        new FormField { Key = "isActive", DefaultValue = true,  Validators = null },
                    }),
                    // new FormGroupConfig("cardAcceptor", new List<FormElement>
                    // {
                    //     new FormField { Key = "acqIIN", DefaultValue = null,  Validators = null },
                    //     new FormField { Key = "terminalNumber", DefaultValue = null,  Validators = null },
                    //     new FormField { Key = "mccCode", DefaultValue = null,  Validators = null },
                    // }),
                    new FormGroupConfig("uploadFile", new List<FormElement>
                    {
                        new FormField { Key = "uploaderDetail", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    }),
                    new FormGroupConfig("cardInfo", new List<FormElement>
                    {
                        new FormField { Key = "toggleType", DefaultValue = 1,  Validators = null },
                        new FormField { Key = "cardNo", DefaultValue = null,  Validators = null },
                        new FormField { Key = "cardPatternId", DefaultValue = null,  Validators = null },
                        new FormField { Key = "cardGroupId", DefaultValue = null,  Validators = null },
                    }),
                }
            },
            ContextMenuActions = new List<ContextMenuAction>
            {
                new() { ActionName = "RequestDetail" },
                new() { ActionName = "Update" },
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
        Key = "txnTypeId",
        Label = "نوع تراکنش",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "نوع تراکنش را انتخاب کنید",
        LookupItems = new LookupItem { SourceKey = "TXN_TYPES" },
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroup.id",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
       PickerKey = "cardGroup",
        RequireOneOfGroup = "cardGroupFilter"
    };

    private static SearchBoxConfig CreateCardPattern() => new()
    {
        Key = "cardPattern.id",
        Label = "الگوی کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
       PickerKey = "cardPattern",
    };


    private static SearchBoxConfig CreateIsActive() => CreateToggle("isActive", "وضعیت");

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

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "cardSegment.id",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "cardSegment.title",
            DisplayName = "سگمنت پیشفرض",
        },
        new ColumnConfig
        {
            Key = "txnTypeId",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "requestId",
            Visibility= false,
        },
        new ColumnConfig
        {
            Key = "txnTypeTitle",
            DisplayName = "نوع تراکنش",
        },
        new ColumnConfig
        {
            Key = "cardGroup.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "cardGroup.title",
            DisplayName = "گروه کارت",
        },
        new ColumnConfig
        {
            Key = "cardPattern.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "cardPattern.title",
            DisplayName = "الگوی کارت",
        },
        new ColumnConfig
        {
            Key = "mccCode",
            DisplayName = "کد صنف",
        },
        new ColumnConfig
        {
            Key = "indicatorId",
            DisplayName = "شماره اندیکاتور",
        },
        new ColumnConfig
        {
            Key = "fromAmount",
            DisplayName = "از مبلغ",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "toAmount",
            DisplayName = "تا مبلغ",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "fromDate",
            DisplayName = "از تاریخ",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "toDate",
            DisplayName = "تا تاریخ",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
    };
}
