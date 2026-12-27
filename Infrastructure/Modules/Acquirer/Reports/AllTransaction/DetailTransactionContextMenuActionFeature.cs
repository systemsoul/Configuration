namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Reports;

public class DetailTransactionContextMenuActionFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:DetailAllTransactionContextMenuAction",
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
                            ActionName = "RequestDetail",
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
        Key = "responseCodeObject.id",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "responseCodeObject.respPersianTitle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "reverseStatusCode",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "externalReasonCode",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "feeAmount",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "settlementCurrencyCode",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "settlementStatusCode",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "settlementTypeCode",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchantFeeId",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "settlementId",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "smti",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "createdOn",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "journalNo",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "nii",
        Visibility = false
    },   new ColumnConfig
    {
        Key = "panTruncated",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "cardHolderAdditionalInfo",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "reqTime",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "sendTime",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "recvTime",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "respTime",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "authCode",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalSwitchId",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "txnSwitchID",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "fwTxnSwitchId",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "swTxnId",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalCode",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchantAddress",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "sPrCode",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "responseCode",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "acquirerIIN",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "pPrCode",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "issuerIIN",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "localDateTime",
        Visibility = false,
        Pipe = "datetime"
    },
    new ColumnConfig
    {
        Key = "pspBranch.persianTitle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "employer.persianTitle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "settlementDate",
        Visibility = false,
        Pipe = "date"
    },
    new ColumnConfig
    {
        Key = "mcc",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "posCondtionCode",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "sAdditionalData",
        Visibility = false
    },
    // new ColumnConfig
    // {
    //     Key = "srcIP",
    //     Visibility = false
    // },
    // new ColumnConfig
    // {
    //     Key = "destIP",
    //     Visibility = false
    // },
    // new ColumnConfig
    // {
    //     Key = "destPort",
    //     Visibility = false
    // },
    // new ColumnConfig
    // {
    //     Key = "firm",
    //     Visibility = false
    // },
    // new ColumnConfig
    // {
    //     Key = "model",
    //     Visibility = false
    // },
    // new ColumnConfig
    // {
    //     Key = "connType",
    //     Visibility = false
    // },
    // new ColumnConfig
    // {
    //     Key = "appVer",
    //     Visibility = false
    // },
    // new ColumnConfig
    // {
    //     Key = "pc2PosVer",
    //     Visibility = false
    // },
    // new ColumnConfig
    // {
    //     Key = "pc2PosAppName",
    //     Visibility = false
    // },
    // new ColumnConfig
    // {
    //     Key = "callerID",
    //     Visibility = false
    // },
    // new ColumnConfig
    // {
    //     Key = "calledID",
    //     Visibility = false
    // },
    new ColumnConfig
    {
        Key = "businessDate",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "responseTime",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "issuerName",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "settlementTypeTitle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "reverseStatusTitle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "settlementStatusTitle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "responseCodeObject.rspTitle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "externalReasonTitle",
        Visibility = false
    },

    // ---------- فیلدهای جدید که در Query گراف هستند ولی در کلاس نبودند ----------
    new ColumnConfig
    {
        Key = "responseCodeObject.rspTitle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "responseCodeObject.respPersianTitle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "internalReasonCode",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "panTruncated",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "sTerminalNo",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "serverDateTime",
        Visibility = false,
        Pipe = "datetime"
    },
    new ColumnConfig
    {
        Key = "pTerminalNo",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "pTraceNo",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "sTraceNo",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalTitle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "serviceCode",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "rrn",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "pAmount",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "sAmount",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "pmti",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "creditAmount",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "pAdditionalData",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "businessDate",
        Visibility = false,
        Pipe = "date"
    },
    new ColumnConfig
    {
        Key = "txnSide",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchantCode",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "fwSwitchName",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "posCondtionCodeTitle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "pPrName",
        Visibility = false
    },new ColumnConfig
    {
        Key = "panHash.plainPan",
        Visibility = false
    },
};
}