namespace Intek_BackofficeConfig.Infrastructure.Modules.BNPL.Reports;

public static class InstallmentPaymentPlanFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "InstallmentPaymentPlanFeature",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateCustomerId(),
                CreateNationalCode(),
                // CreateCreditFileId(),
                // CreateRepaymentPlanNumber(),
            },
            ColumnConfigs = Columns()
        };
    }

    // ----- Search Box Builders -----

    private static SearchBoxConfig CreateCustomerId() => new()
    {
        Key = "customerId",
        Label = "شناسه مشتری",
        ComponentType = "number",
        UseDirectiveValue = true,
        Operator = "eq",
        FilterType = "number",
        RequireOneOfGroup = "group"
    };

    private static SearchBoxConfig CreateNationalCode() => new()
    {
        Key = "nationalCode",
        Label = "کد ملی",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "eq",
        FilterType = "string",
        RequireOneOfGroup = "group"
    };

    

    private static SearchBoxConfig CreateRepaymentPlanNumber() => new()
    {
        Key = "repaymentPlanNumber",
        Label = "شماره طرح بازپرداخت",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        FilterType = "number",
    };

    // ----- Columns -----

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "dueDate",
            DisplayName = "تاریخ سررسید",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "مبلغ قسط",
            Pipe = "price"
        },
        // new ColumnConfig
        // {
        //     Key = "feeAmount",
        //     DisplayName = "مبلغ کارمزد",
        //     Pipe = "price"
        // },
        // new ColumnConfig
        // {
        //     Key = "creditBillId",
        //     DisplayName = "شماره صورت حساب",
        // },
        // new ColumnConfig
        // {
        //     Key = "repaymentPlanNumber",
        //     DisplayName = "شماره طرح بازپرداخت",
        // },
        // new ColumnConfig
        // {
        //     Key = "installmentRowId",
        //     DisplayName = "شناسه ردیف قسط",
        // },
        // new ColumnConfig
        // {
        //     Key = "installmentNumber",
        //     DisplayName = "شماره قسط",
        // },
        // new ColumnConfig
        // {
        //     Key = "principalAmount",
        //     DisplayName = "مبلغ اصل تسهیلات",
        //     Pipe = "price"
        // },
        //
        // new ColumnConfig
        // {
        //     Key = "installmentFeeAmount",
        //     DisplayName = "مبلغ کارمزد تسهیلات سالانه قسط",
        //     Pipe = "price"
        // },
        //
        // new ColumnConfig
        // {
        //     Key = "paidPrincipalAmount",
        //     DisplayName = "مبلغ پرداخت شده از اصل",
        //     Pipe = "price"
        // },
        // new ColumnConfig
        // {
        //     Key = "remainedPrincipalAmount",
        //     DisplayName = "مبلغ باقی‌مانده از اصل",
        //     Pipe = "price"
        // },
        //
        // new ColumnConfig
        // {
        //     Key = "lastPaymentDate",
        //     DisplayName = "تاریخ آخرین پرداخت",
        //     Pipe = "date"
        // },
    };
}