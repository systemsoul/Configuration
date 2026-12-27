namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Reports;

public class RelatedTransactionContextMenuActionFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:RelatedTransactionContextMenuAction",
            Enabled = true,
            Extensions = new List<FeatureExtension>()
            {
                new FeatureExtension()
                {
                    TargetFeatureKey = "Acquirer:AllTransactions",
                    Type = FeatureExtensionType.AddContextAction,
                    Payload = new List<object>
                    {
                        new ContextMenuAction
                        {
                            ActionName = "RelatedTxn",
                        }
                    }
                }
            },
            ColumnConfigs = Columns()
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
            Key = "txnSide",
            DisplayName = "سمت",
        },
        new ColumnConfig
        {
            Key = "pmti",
            DisplayName = "ماهیت",
        },
        new ColumnConfig
        {
            Key = "pPrName",
            DisplayName = "نوع",
        },
        new ColumnConfig
        {
            Key = "serverDateTime",
            DisplayName = "زمان سرور",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "rrn",
            DisplayName = "شماره مرجع پیگیری (RRN)",
        },
        new ColumnConfig
        {
            Key = "pTerminalNo",
            DisplayName = "پایانه سمت 1",
        },
        new ColumnConfig
        {
            Key = "pAmount",
            DisplayName = "مبلغ اصلی",
        },
        new ColumnConfig
        {
            Key = "sAmount",
            DisplayName = "مبلغ با تخفیف",
        },
        new ColumnConfig
        {
            Key = "creditAmount",
            DisplayName = "مبلغ اعتبار",
        },
        new ColumnConfig
        {
            Key = "responseCodeObject.respPersianTitle",
            DisplayName = "عنوان کد پاسخ",
        },
        new ColumnConfig
        {
            Key = "terminalTitle",
            DisplayName = "پذیرنده",
        },
        new ColumnConfig
        {
            Key = "pTraceNo",
            DisplayName = "سریال تراکنش",
        },
        new ColumnConfig
        {
            Key = "sTraceNo",
            DisplayName = "کد رهگیری",
        },
        new ColumnConfig
        {
            Key = "panTruncated",
            DisplayName = "اختصاری کارت",
            Pipe = "ltr-number"
        },
        new ColumnConfig
        {
            Key = "merchantCode",
            DisplayName = "شماره پذیرنده",
        },
        new ColumnConfig
        {
            Key = "internalReasonCode",
            DisplayName = "کد علت داخلی",
        },
        new ColumnConfig
        {
            Key = "fwSwitchName",
            DisplayName = "سوییچ بعدی",
        },
        new ColumnConfig
        {
            Key = "sTerminalNo",
            DisplayName = "پایانه سمت 2",
        },
        new ColumnConfig
        {
            Key = "posCondtionCodeTitle",
            DisplayName = "نوع پایانه",
        },
        new ColumnConfig
        {
            Key = "serviceCode",
            DisplayName = "خدمت پرداخت",
        },
        new ColumnConfig
        {
            Key = "pAdditionalData",
            DisplayName = "داده دریافتی",
        },
        new ColumnConfig
        {
            Key = "businessDate",
            DisplayName = "روز مالی",
            Pipe = "date"
        }
    };
}
