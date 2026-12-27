namespace Intek_BackofficeConfig.Infrastructure.Modules.BNPL.BasicInfo;

public static class AssignCreditFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "BNPL:AssignCredit",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateIndicatorId(),
                CreateCardGroup(),
                CreateSegment(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("uploadFile", new List<FormElement>
                    {
                        new FormField { Key = "data", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                    }),
                    new FormGroupConfig("chargeInfo", new List<FormElement>
                    {
                        new FormField { Key = "isIndividual", DefaultValue = false, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "segmentId", DefaultValue = 2, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "cardGroupId", DefaultValue = 0, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "indicator", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "description", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                    }),
                }
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateIndicatorId() => new()
    {
        Key = "indicator",
        Label = "شماره اندیکاتور",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "شماره اندیکاتور"
    };

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroup.id",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
        PickerKey = "cardGroup"
    };

    private static SearchBoxConfig CreateSegment() => new()
    {
        Key = "cardSegment.id",
        Label = "سگمنت",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        DependsOn = "cardGroup.id",
        Placeholder = "سگمنت",
        LookupItems = new LookupItem { SourceKey = "SEGMENTS", }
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
            Key = "cardGroup.id",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "cardGroup.title",
            DisplayName = "نام گروه",
        },
        new ColumnConfig
        {
            Key = "cardSegment.id",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "cardSegment.title",
            DisplayName = "نام سگمنت",
        },
        new ColumnConfig
        {
            Key = "statusTitle",
            DisplayName = "وضعیت",
        },
        new ColumnConfig
        {
            Key = "status",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "indicator",
            DisplayName = "اندیکاتور",
        },
       new ColumnConfig
        {
            Key = "description",
            DisplayName = "توضیحات",
        },
    };
}
