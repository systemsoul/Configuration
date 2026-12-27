namespace Intek_BackofficeConfig.Infrastructure.Modules.BNPL.Reports;

public static class CreditAccountStatmentReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CreditAccountStatment",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                 CreatePartyId(),
                 CreateCardGroup(),
                 CreateSegment(),
                 CreateBillId(),
             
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
        LookupItems = new LookupItem { SourceKey = "SEGMENTS",  }
    };
  

    private static SearchBoxConfig CreateBillId() => new()
    {
        Key = "billId",
        Label = "شماره صورت حساب",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "شماره صورت حساب",
        RequireOneOfGroup = "group"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {new ColumnConfig
        {
            Key = "partyId",
            DisplayName = "شناسه مشتری",
        },
        new ColumnConfig
        {
            Key = "cardGroupId",
            DisplayName = "گروه کارت",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "cardGroupTitle",
            DisplayName = "گروه کارت",
        },
        new ColumnConfig
        {
            Key = "segmentTitle",
            DisplayName = "سگمنت",
        },
        new ColumnConfig
        {
            Key = "remainedInstallmentFeeAmount",
            DisplayName = "سود اقساط (باقی مانده)",
        },
        new ColumnConfig
        {
            Key = "remainedInstallmentFeeAmount",
            DisplayName = "سود اقساط (باقی مانده)",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "remainedFeeAmount",
            DisplayName = "سود تسهیلات روزشمار و مالیات بر ارزش افزوده (باقی مانده)",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "remainedAmount",
            DisplayName = "اصل بدهی (باقی مانده)",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "paiedInstallmentFeeAmount",
            DisplayName = "سود اقساط (پرداخت شده)",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "paiedFeeAmount",
            DisplayName = "سود تسهیلات روزشمار و مالیات بر ارزش افزوده (پرداخت شده)",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "paiedAmount",
            DisplayName = "اصل بدهی (پرداخت شده)",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "subscriptionAmount",
            DisplayName = "آبونمان",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "penaltyAmount",
            DisplayName = "جرائم دیرکرد",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "credit",
            DisplayName = "بستانکاری",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "installmentFeeAmount",
            DisplayName = "سود اقساط",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "feeAmount",
            DisplayName = "سود تسهیلات روزشمار و مالیات بر ارزش افزوده",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "اصل بدهی",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "installmentId",
            DisplayName = "شماره قسط",
        },
        new ColumnConfig
        {
            Key = "installmentCount",
            DisplayName = "تعداد کل اقساط",
        },
        new ColumnConfig
        {
            Key = "installmentAccessDate",
            DisplayName = "تاریخ سر رسید",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "billNumber",
            DisplayName = "شماره صورتحساب",
        }
    };
}
