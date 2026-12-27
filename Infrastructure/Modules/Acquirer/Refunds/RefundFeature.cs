namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Refunds;

public static class RefundFeature
{
     public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:Refund",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateCardAcceptorId()
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("basicInfo", new List<FormElement>
                    {
                        new FormField { Key = "merchantNumber", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "switchId", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "cellNumber", Validators = null},
                        new FormField { Key = "noPinMaxAmount", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "pinType", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "fixedPinHash", Validators = null },
                        new FormField { Key = "maxDaysAllowedForRefund", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "maxFialedPinCount", Validators = new() { new RequiredValidator() } },
                    }),
                    new FormGroupConfig("permissions", new List<FormElement>
                    {
                        new FormField { Key = "isAllowed",DefaultValue = true,Validators = null },
                        new FormField { Key = "partialRefundAllowed",DefaultValue = true,Validators = null },
                        new FormField { Key = "transactionListingAllowed",DefaultValue = true,Validators = null },
                        new FormField { Key = "cardDataRequired",DefaultValue = true,Validators = null },
                        new FormField { Key = "posConditionMatchRequired",DefaultValue = true,Validators = null },
                        new FormField { Key = "sameTerminalRequired",DefaultValue = true,Validators = null },
                        new FormField { Key = "isFixedPinValid",DefaultValue = true,Validators = null },
             
                    })
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"},
            }
        };
    }

    // ----- Searchbox Field Builders -----

 
    private static SearchBoxConfig CreateCardAcceptorId() => new()
    {
        Key = "cardAcceptorId",
        Label = "شناسه پذیرنده",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "cardAcceptorId",
            DisplayName = "شناسه پذیرنده",
        },new ColumnConfig
        {
            Key = "merchant.number",
            DisplayName = "شماره پذیرنده",
        },
        new ColumnConfig
        {
            Key = "noPinMaxAmount",
            DisplayName = "حداکثر مبلغ تراکنش بدون رمز",
        },
        new ColumnConfig
        {
            Key = "cellNumber",
            DisplayName = "تلفن همراه",
        },
        new ColumnConfig
        {
            Key = "isAllowed",
            DisplayName = "مجاز",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "partialRefundAllowed",
            DisplayName = "امکان بازپرداخت جزئی",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "transactionListingAllowed",
            DisplayName = "امکان مشاهده فهرست تراکنش ها",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "cardDataRequired",
            DisplayName = "نیاز به اطلاعات کارت",
            Pipe = "yes-no",
        },
        new ColumnConfig
        {
            Key = "posConditionMatchRequired",
            DisplayName = "الزام تطابق شرایط پایانه فروش",
            Pipe = "yes-no",
        },
        new ColumnConfig
        {
            Key = "sameTerminalRequired",
            DisplayName = "الزام استفاده از همان پایانه",
            Pipe = "yes-no",
        },
        new ColumnConfig
        {
            Key = "pinType",
            Visibility = false,
            
        },  new ColumnConfig
        {
            Key = "pinTypeTitle",
           DisplayName = "عنوان نوع رمز"
            
        },
        new ColumnConfig
        {
            Key = "fixedPinHash",
            DisplayName = "هش رمز ثابت"
        },
        new ColumnConfig
        {
            Key = "curentFailedRetryCount",
            DisplayName = "تعداد تلاش ناموفق فعلی رمز"
        },
        new ColumnConfig
        {
            Key = "isFixedPinValid",
            DisplayName = "رمز ثابت معتبر است",
            Pipe = "yes-no",
        },
        new ColumnConfig
        {
            Key = "maxFialedPinCount",
            DisplayName = "حداکثر تعداد تلاش ناموفق رمز"
        },  new ColumnConfig
        {
            Key = "maxDaysAllowedForRefund",
            DisplayName = "حداکثر روز مجاز برای پازپرداخت"
        },
        new ColumnConfig
        {
            Key = "otpValidUntil",
            DisplayName = "اعتبار رمز یک بار مصرف فعلی تا",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "currentOTP",
           DisplayName = "رمز یک بار مصرف فعلی"
        },  new ColumnConfig
        {
            Key = "createdOn",
           DisplayName = "تاریخ ایجاد",
           Pipe = "datetime"
        }, new ColumnConfig
        {
            Key = "merchant.switchCode",
          ExcludeFromTable = true
        }, new ColumnConfig
        {
            Key = "merchant.number",
            ExcludeFromTable = true
        }, new ColumnConfig
        {
            Key = "merchant.persianName",
            ExcludeFromTable = true
        },
      
    };
}
//merchant {\n      switchCode\n      number\n      persianName