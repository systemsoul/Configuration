namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Reports.RefundTxn;

public static class RefundTxnFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:RefundTxn",
            Enabled = true,
            ColumnConfigs = Columns(),
        };
    }

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "swTxnID",
            DisplayName = "شناسه تراکنش",
        },new ColumnConfig
        {
            Key = "mainTxnAmount",
            DisplayName = "مبلغ تراکنش اصلی",
        },new ColumnConfig
        {
            Key = "mainTxnAmountCurrency",
            DisplayName = "واحد پول تراکنش اصلی",
        },new ColumnConfig
        {
            Key = "refundAmount",
            DisplayName = "مبلغ بازپرداخت",
        },new ColumnConfig
        {
            Key = "refundAmountCurrency",
            DisplayName = "واحد پول بازپرداخت",
        },new ColumnConfig
        {
            Key = "remainingAmount",
            DisplayName = "مبلغ باقی مانده",
        },new ColumnConfig
        {
            Key = "isReversed",
            DisplayName = "ّبرگشت خورده است",
            Pipe = "yes-no"
        },new ColumnConfig
        {
            Key = "createdOn",
            DisplayName = "تاریخ ایجاد",
            Pipe = "date-time"
        },
    };

}