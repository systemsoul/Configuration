namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.CardOperation.CardIssueRequests;

public static class CardIssueRequestFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CardIssueRequest",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreateCardType(),
                CreateCardGroup(),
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
                    new FormGroupConfig("basicInfo", new List<FormElement>
                    {
                        new FormField{ Key = "isSingleUser", DefaultValue = false, Validators =  null },
                        //new FormField{ Key = "priorityType", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        //new FormField{ Key = "cardPrintingContractorId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        //new FormField{ Key = "cardDesignId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "cardTypeId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "cardPatternId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "cardGroupId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "cardSegmentId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "indicatorNumber", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "cardStatus", DefaultValue = 0, Validators =  null },
                        new FormField{ Key = "parentCardNo", DefaultValue = null, Validators =  null },
                        //new FormField{ Key = "discount", DefaultValue = false, Validators =  null },
                        //new FormField{ Key = "installment", DefaultValue = false, Validators =  null },
                        //new FormField{ Key = "offline", DefaultValue = false, Validators =  null },
                    }),
                    new FormGroupConfig("detail", new List<FormElement>
                    {
                        new FormField{ Key = "agencyId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "marketId", DefaultValue = null, Validators = null },
                        new FormField{ Key = "notificationTypeId", DefaultValue = null, Validators = null },
                        new FormField{ Key = "smsFeeAmount", DefaultValue = null, Validators = null },
                        new FormField{ Key = "smsFeeAmountDeductionVia", DefaultValue = null, Validators = null },
                        new FormField{ Key = "issueFeeAmount", DefaultValue = null, Validators = null },
                        new FormField{ Key = "issueFeeAmountDeductionVia", DefaultValue = null, Validators = null },
                        new FormField{ Key = "fromCredit", DefaultValue = false, Validators = null },
                        new FormField{ Key = "shahkarInquiry", DefaultValue = false, Validators = null },
                        new FormField{ Key = "ignoreSecondaryPassword", DefaultValue = false, Validators = null },
                        new FormField{ Key = "description", DefaultValue = null, Validators = new() { new RequiredValidator() } },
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
                new() { ActionName = "Activation" },
                new() { ActionName = "AssignCard" },
                new() { ActionName = "DownloadPrintFile" },
                new() { ActionName = "DownloadErrorFile" },
                new() { ActionName = "FinancialApprove" },
                new() { ActionName = "PrintPassword" },
                new() { ActionName = "Reject" },
                new() { ActionName = "ResetCardPrintFile" },
                new() { ActionName = "ShowError" },
                new() { ActionName = "Update" },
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
        PickerKey = "cardGroup",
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
            Key = "cardPattern.title",
            DisplayName = "الگوی کارت",
        },
        new ColumnConfig
        {
            Key = "cardPattern.id",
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
            Key = "gid",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "status",
            Visibility = false,
        },
        new ColumnConfig { Key = "agency.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "agency.title", ExcludeFromTable = true },
        new ColumnConfig { Key = "market.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "market.title", ExcludeFromTable = true },
        new ColumnConfig { Key = "fee.smsFeeAmount", ExcludeFromTable = true },
        new ColumnConfig { Key = "fee.smsFeeAmountDeductionVia", ExcludeFromTable = true },
        new ColumnConfig { Key = "fee.issueFeeAmount", ExcludeFromTable = true },
        new ColumnConfig { Key = "fee.issueFeeAmountDeductionVia", ExcludeFromTable = true },
        new ColumnConfig { Key = "fee.fromCredit", ExcludeFromTable = true },
        new ColumnConfig { Key = "cardMessage", ExcludeFromTable = true },
        new ColumnConfig { Key = "description", ExcludeFromTable = true },
        new ColumnConfig { Key = "cheques.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "cheques.number", ExcludeFromTable = true },
        new ColumnConfig { Key = "cheques.date", ExcludeFromTable = true },
        new ColumnConfig { Key = "cheques.branchTitle", ExcludeFromTable = true },
        new ColumnConfig { Key = "cheques.branchCode", ExcludeFromTable = true },
        new ColumnConfig { Key = "cheques.accountNumber", ExcludeFromTable = true },
        new ColumnConfig { Key = "cheques.amount", ExcludeFromTable = true },
        new ColumnConfig { Key = "cardIssueRequestDetails.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "cardIssueRequestDetails.cardNo", ExcludeFromTable = true },
        new ColumnConfig { Key = "cardIssueRequestDetails.amount", ExcludeFromTable = true },
        new ColumnConfig { Key = "cardIssueRequestDetails.customerIdentifier", ExcludeFromTable = true },
        new ColumnConfig { Key = "description", ExcludeFromTable = true },
       // new ColumnConfig { Key = "notificationType.id", ExcludeFromTable = true },
        new ColumnConfig { Key = "ignoreSecondaryPassword", ExcludeFromTable = true },
        new ColumnConfig { Key = "shahkarInquiry", ExcludeFromTable = true },
    };
}
