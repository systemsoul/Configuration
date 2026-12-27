namespace Intek_BackofficeConfig.Infrastructure.Modules.BNPL.BasicInfo;

public static class CreditFileFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "BNPL:CreditFile",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreatePeriodType(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("basicDetail", new List<FormElement>
                    {
                        new FormField { Key = "isIndividual", DefaultValue = false },
                        new FormField { Key = "segmentId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "cardGroupId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "maxCreditAmountOrganization", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                    }),
                    new FormGroupConfig("billingDetail", new List<FormElement>
                    {
                        new FormField { Key = "periodType", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "period", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "dateBillingAfterPeriod", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "breathingPeriod", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "paymentDeadLine", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "dayOfBilling", DefaultValue = null },
                        new FormField { Key = "dayOfBillingMonth", DefaultValue = null },
                        new FormField { Key = "monthOfBilling", DefaultValue = null },
                        new FormField { Key = "dayOfBillingYear", DefaultValue = null },
                        new FormField { Key = "minAmountBilling", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "installmentFeeAmount", DefaultValue = null, Validators = new() { new RequiredValidator(), new MinValidator { Value = 0 }, new MaxValidator { Value = 100 } } },
                        new FormField { Key = "obligationAmount", DefaultValue = null, Validators = new() { new RequiredValidator(), new MinValidator { Value = 0 }, new MaxValidator { Value = 100 } } },
                        new FormField { Key = "settlementFee", DefaultValue = null, Validators = new() { new RequiredValidator(), new MinValidator { Value = 0 }, new MaxValidator { Value = 100 } } },
                        new FormField { Key = "purchaseFacilitiesAmount", DefaultValue = null, Validators = new() { new RequiredValidator(), new MinValidator { Value = 0 }, new MaxValidator { Value = 100 } } },
                        new FormField { Key = "annualSubscriptionType", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "annualSubscriptionFee", DefaultValue = null },
                        new FormField { Key = "annualSubscriptionFeePercentage", DefaultValue = null },
                        new FormField { Key = "priorityOfOriginalCredit", DefaultValue = null },
                        new FormField { Key = "priorityOfFee", DefaultValue = null },
                        new FormField { Key = "priorityOfObligationAmount", DefaultValue = null },
                        new FormField { Key = "isSingleCycleInstallment", DefaultValue = true },
                        new FormField { Key = "firstInstallmentOnTxnDate", DefaultValue = false },
                    }),
                    new FormGroupConfig("settlementDetail", new List<FormElement>
                    {
                        new FormField { Key = "creditType", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "creditSettlementType", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "minAmountOfEachInstallment", DefaultValue = null },
                        new FormField { Key = "installmentsCountValue", DefaultValue = null },
                        new FormField { Key = "installmentCount", DefaultValue = null },
                    }),
                    new FormGroupConfig("creditDetail", new List<FormElement>
                    {
                        new FormField { Key = "deadlineForUsingCredit", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "creditExpireDue", DefaultValue = null },
                        new FormField { Key = "segmentExpireDate", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "expireDate", DefaultValue = null },
                        new FormField { Key = "expireDue", DefaultValue = null },
                    }),
                    new FormGroupConfig("feeconfiguration", new List<FormElement>
                    {
                        new FormField { Key = "sendInvoicesAsSMS", DefaultValue = false },
                        new FormField { Key = "shippingCostSMS", DefaultValue = null },
                    }),
                    new FormGroupConfig("guarantee", new List<FormElement>
                    {
                        new FormField { Key = "payBillFromSite", DefaultValue = false },
                        new FormField { Key = "payBillFromTop", DefaultValue = false },
                        new FormField { Key = "payBillFromBackOffice", DefaultValue = false },
                        new FormField { Key = "guaranteeTypeOne", DefaultValue = false },
                        new FormField { Key = "guaranteeTypeCompany", DefaultValue = false },
                        new FormField { Key = "guaranteeTypeOrgan", DefaultValue = false },
                        new FormField { Key = "typeOfGuaranteesRequiredCheque", DefaultValue = false },
                        new FormField { Key = "typeOfGuaranteesRequiredSafte", DefaultValue = false },
                        new FormField { Key = "typeOfGuaranteesRequiredHoghogh", DefaultValue = false },
                        new FormField { Key = "typeOfGuaranteesRequiredOther", DefaultValue = false },
                        new FormField { Key = "guaranteeDescription", DefaultValue = null },
                    }),
                }
            },
            ContextMenuActions = new List<ContextMenuAction>
            {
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

    private static SearchBoxConfig CreatePeriodType() => new()
    {
        Key = "creditFile.creditCycle.periodType",
        Label = "نوع دوره",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "نوع دوره را انتخاب کنید"
    };

   private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
{
    new ColumnConfig { Key = "id", DisplayName = "شناسه" },
    new ColumnConfig { Key = "cardGroup.id", Visibility = false},
    new ColumnConfig { Key = "cardGroup.title", DisplayName = "نام گروه" },
    new ColumnConfig { Key = "cardSegment.id", Visibility = false},
    new ColumnConfig { Key = "cardSegment.title", DisplayName = "نام سگمنت" },
    new ColumnConfig { Key = "creditFile.prevRunTime", DisplayName = "تاریخ", Pipe = "datetime" },
    new ColumnConfig { Key = "creditFile.creditCycle.periodTypeTitle", DisplayName = "نوع دوره" },
    new ColumnConfig { Key = "creditFile.creditCycle.period", DisplayName = "تعداد دوره" },
    new ColumnConfig { Key = "creditFile.creditCycle.periodType", Visibility = false },
    new ColumnConfig { Key = "creditFile.installmentFeeAmount", DisplayName = "کارمزد اقساط", Pipe = "percent" },

    // ----- basicDetail -----
    new ColumnConfig { Key = "creditFile.maxCreditAmountOrganization", ExcludeFromTable = true },

    // ----- billingDetail -----
    new ColumnConfig { Key = "creditFile.creditCycle.dateBillingAfterPeriod", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.creditCycle.breathingPeriod", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.creditCycle.paymentDeadLine", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.creditCycle.dayOfBilling", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.creditCycle.dayOfBillingMonth", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.creditCycle.monthOfBilling", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.creditCycle.dayOfBillingYear", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.minAmountBilling", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.obligationAmount", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.settlementFee", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.purchaseFacilitiesAmount", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.annualSubscriptionType", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.annualSubscriptionFee", ExcludeFromTable = true },
    //new ColumnConfig { Key = "creditFile.annualSubscriptionFeePercentage", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.priorityOfOriginalCredit", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.priorityOfFee", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.priorityOfObligationAmount", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.isSingleCycleInstallment", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.firstInstallmentOnTxnDate", ExcludeFromTable = true },

    // ----- settlementDetail -----
    new ColumnConfig { Key = "creditFile.creditType", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.creditSettlementType", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.minAmountOfEachInstallment", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.installmentsCountValue", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.installmentCount", ExcludeFromTable = true },

    // ----- creditDetail -----
    new ColumnConfig { Key = "creditFile.deadlineForUsingCredit", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.creditExpireDue", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.segmentExpireDate", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.expireDate", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.expireDue", ExcludeFromTable = true },

    // ----- feeconfiguration -----
    new ColumnConfig { Key = "creditFile.sendInvoicesAsSMS", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.shippingCostSMS", ExcludeFromTable = true },

    // ----- guarantee -----
    new ColumnConfig { Key = "creditFile.payBillFromSite", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.payBillFromTop", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.payBillFromBackOffice", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.guaranteeTypeOne", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.guaranteeTypeCompany", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.guaranteeTypeOrgan", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.typeOfGuaranteesRequiredCheque", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.typeOfGuaranteesRequiredSafte", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.typeOfGuaranteesRequiredHoghogh", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.typeOfGuaranteesRequiredOther", ExcludeFromTable = true },
    new ColumnConfig { Key = "creditFile.guaranteeDescription", ExcludeFromTable = true },
};
}
