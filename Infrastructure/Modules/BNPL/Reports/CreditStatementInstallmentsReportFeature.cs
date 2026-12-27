namespace Intek_BackofficeConfig.Infrastructure.Modules.BNPL.Reports;

public static class CreditStatementInstallmentsReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CreditStatementInstallments",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                 CreatePartyId(),
                 CreateBillId(),
                 CreateBillNumber(),
                 CreateCardGroup(),
                 CreateSegment(),
                // CreateCardPattern(),
                 CreateIsActive()
            },
            ColumnConfigs = Columns()
        };
    }

    // ----- Field Builders -----

    private static SearchBoxConfig CreatePartyId() => new()
    {
        Key = "partyId",
        Label = "شناسه مشتری",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        FilterType = "number",
        Placeholder = "جستجو براساس شناسه مشتری"
    };

    private static SearchBoxConfig CreateBillId() => new()
    {
        Key = "billId",
        Label = "صورت حساب در برگیرنده",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "صورت حساب در برگیرنده",
    };

    private static SearchBoxConfig CreateBillNumber() => new()
    {
        Key = "billNumber",
        Label = "شماره صورت حساب",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "شماره صورت حساب",
    };

  

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroupId",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
        PickerKey = "cardGroup"
    };

    private static SearchBoxConfig CreateSegment() => new()
    {
        Key = "segmentId",
        Label = "سگمنت",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        DependsOn = "cardGroupId",
        Placeholder = "سگمنت",
        LookupItems = new LookupItem { SourceKey = "SEGMENTS"}
    };

    // private static SearchBoxConfig CreateCardPattern() => new()
    // {
    //     Key = "cardPatternId",
    //     Label = "الگوی کارت",
    //     ComponentType = "data-picker",
    //     UseDirectiveValue = false,
    //     Operator = "eq",
    //     PickerKey = "cardPattern"
    // };

    private static SearchBoxConfig CreateIsActive() => CreateToggle("isActive", "فعال", "بله", "خیر");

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
    {new ColumnConfig
        {
            Key = "partyId",
            DisplayName = "شناسه مشتری",
        },
        new ColumnConfig
        {
            Key = "billId",
            DisplayName = "صورت حساب در برگیرنده",
        },  
        new ColumnConfig
        {
            Key = "billNumber",
            DisplayName = "شماره صورت حساب",
        },
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "مبلغ اصل بدهی قسط",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "totalAmount",
            DisplayName = "مبلغ اصل بدهی صورتحساب دربرگیرنده",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "billAmount",
            DisplayName = "مبلغ اصل بدهی صورتحساب",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "paiedAmount",
            DisplayName = "مبلغ پرداخت شده از مبلغ اصل بدهی قسط",
            Pipe = "price"
        },
        // new ColumnConfig
        // {
        //     Key = "cardNo",
        //     DisplayName = "شماره کارت",
        // },
        new ColumnConfig
        {
            Key = "persianName",
            DisplayName = "نام",
        },
        new ColumnConfig
        {
            Key = "persianFamily",
            DisplayName = "نام خانوادگی",
        },
        new ColumnConfig
        {
            Key = "cardGroupTitle",
            DisplayName = "گروه کارت",
        },
         new ColumnConfig
        {
            Key = "segmentId",
            DisplayName = "کد سگمنت",
        },
        new ColumnConfig
        {
            Key = "segmentTitle",
            DisplayName = "عنوان سگمنت",
        },
        new ColumnConfig
        {
            Key = "detailCode",
            DisplayName = "کد تفصیل",
        },
        new ColumnConfig
        {
            Key = "cardGroupExternalId",
            DisplayName = "شناسه خارجی گروه کارت",
        },
        new ColumnConfig
        {
            Key = "cardPattern",
            DisplayName = "الگوی کارت",
        },
       
        new ColumnConfig
        {
            Key = "issueDate",
            DisplayName = "تاریخ صدور",
            Pipe = "date"
        },
        
        new ColumnConfig
        {
            Key = "installmentCount",
            DisplayName = "تعداد اقساط",
        },
        new ColumnConfig
        {
            Key = "sumTotalAmount",
            DisplayName = "مبلغ قابل پرداخت در صورتحساب دربرگیرنده",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "creditAmount",
            DisplayName = "مبلغ اضافه وصول",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "subscriptionAmount",
            DisplayName = "مبلغ آبونمان",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "penaltyAmount",
            DisplayName = "مبلغ جریمه تاخیر",
            Pipe = "price"
        },
       
        new ColumnConfig
        {
            Key = "totalFeeAmount",
            DisplayName = "مبلغ کارمزد تسهیلات روزشمار صورتحساب دربرگیرنده",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "totalInstallmentAmount",
            DisplayName = "مبلغ کارمزد تسهیلات سالانه صورتحساب دربرگیرنده",
            Pipe = "price"
        },
       
        new ColumnConfig
        {
            Key = "billFeeAmount",
            DisplayName = "مبلغ سود تسهیلات روزشمار صورتحساب",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "billInstallmentAmount",
            DisplayName = "مبلغ کارمزد تسهیلات سالیانه صورتحساب",
            Pipe = "price"
        },
      
        new ColumnConfig
        {
            Key = "feeAmount",
            DisplayName = "مبلغ کارمزد تسهیلات روزشمار قسط",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "installmentFeeAmount",
            DisplayName = "مبلغ کارمزد تسهیلات سالانه قسط",
            Pipe = "price"
        },
       
        new ColumnConfig
        {
            Key = "paiedFeeAmount",
            DisplayName = "مبلغ پرداخت شده از مبلغ کارمزد تسهیلات روزشماره قسط",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "paiedInstallmentFeeAmount",
            DisplayName = "مبلغ پرداخت شده از مبلغ کارمزد تسهیلات سالانه قسط",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "remainedAmount",
            DisplayName = "مبلغ باقی مانده از مبلغ اصل بدهی قسط",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "remainedFeeAmount",
            DisplayName = "مبلغ باقی مانده از مبلغ کارمزد تسهیلات روزشمار قسط",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "remainedInstallmentFeeAmount",
            DisplayName = "مبلغ باقی مانده از مبلغ کارمزد تسهیلات سالانه قسط",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "فعال",
            Pipe = "yes-no"
        },
    };
}
