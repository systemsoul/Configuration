namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.CardOperation.CardCharge;

public static class ChargeRequestFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "ChargeRequest",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreateCardType(),
                CreateCardGroup(),
                CreateSegment(),
                CreateStatus()
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                     new FormGroupConfig("uploadFile", new List<FormElement>
                     {
                          new FormField { Key = "uploaderDetail", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                     }),
                     new FormGroupConfig("chargeInfo", new List<FormElement>
                     {
                         //new FormField{ Key = "cardDepositeType", DefaultValue = null, Validators = null },
                         new FormField{ Key = "cardTypeId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                         new FormField{ Key = "cardGroupId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                         new FormField{ Key = "cardSegmentId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                         new FormField{ Key = "indicatorNumber", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                         new FormField{ Key = "description", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                         new FormField{ Key = "customMessage", DefaultValue = null, Validators = null},
                        // new FormField{ Key = "documentDescription", DefaultValue = null, Validators =  null },
                        // new FormField{ Key = "discount", DefaultValue = false, Validators =  null },
                         //new FormField{ Key = "installment", DefaultValue = false, Validators =  null },
                        // new FormField{ Key = "offline", DefaultValue = false, Validators =  null },
                         new FormField{ Key = "fromCredit", DefaultValue = false, Validators = null },
                         
                     }),
                     new FormGroupConfig("chequeInfo", new List<FormElement>
                     {
                         new FormField{ Key = "totalPrice", DefaultValue = 0, Validators =  null, ReadOnly = true },
                         new FormField{ Key = "chequeNumber", DefaultValue = null, Validators = null },
                         new FormField{ Key = "chequeDate", DefaultValue = null, Validators = null },
                         new FormField{ Key = "chequeBank", DefaultValue = null, Validators = null },
                         new FormField{ Key = "branchName", DefaultValue = null, Validators = null },
                         new FormField{ Key = "branchCode", DefaultValue = null, Validators = null },
                         new FormField{ Key = "accountNumber", DefaultValue = null, Validators = null },
                         new FormField{ Key = "price", DefaultValue = 0, Validators = null },
                         new FormField{ Key = "file", DefaultValue = null, Validators = null }, 
                         new FormField{ Key = "cheques", DefaultValue = null, Validators = null },
                     }),
                }
            },
            ContextMenuActions = new List<ContextMenuAction>
            {
                new() { ActionName = "CardHolderOperation" },
                new() { ActionName = "Reject" },
                new() { ActionName = "Update" },
                new() { ActionName = "ShowError" },
            }
        };
    }

    // ----- Field Builders -----

    private static SearchBoxConfig CreateId() => new()
    {
        Key = "id",
        Label = "شناسه درخواست",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شناسه درخواست"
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
        LookupItems = new LookupItem { SourceKey = "SEGMENTS" }
    };

    private static SearchBoxConfig CreateStatus() => new()
    {
        Key = "status",
        Label = "وضعیت",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        LookupItems = new LookupItem { SourceKey = "STATUS_TYPES" }
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه درخواست",
        },
        new ColumnConfig
        {
            Key = "cardType.title",
            DisplayName = "نوع کارت",
        },
        new ColumnConfig
        {
            Key = "cardType.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "cardGroup.title",
            DisplayName = "گروه کارت",
        },
        new ColumnConfig
        {
            Key = "cardGroup.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "cardSegment.title",
            DisplayName = "نوع سگمنت",
        },
        new ColumnConfig
        {
            Key = "cardSegment.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "createdOn",
            DisplayName = "تاریخ ایجاد",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "indicatorNumber",
            DisplayName = "شماره اندیکاتور",
        },
        new ColumnConfig
        {
            Key = "statusTitle",
            DisplayName = "وضعیت",
        },
        new ColumnConfig
        {
            Key = "gref",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "status",
            Visibility = false,
        },  new ColumnConfig
        {
            Key = "status",
            ExcludeFromTable =  true,
        }, new ColumnConfig{
            Key = "fromCredit",
            ExcludeFromTable =  true,
        },new ColumnConfig{
            Key = "customMessage",
            ExcludeFromTable =  true,
        },new ColumnConfig{
            Key = "description",
            ExcludeFromTable =  true,
        },
    };
}
