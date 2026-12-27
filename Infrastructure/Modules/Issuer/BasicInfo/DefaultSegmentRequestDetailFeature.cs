namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.BasicInfo;

public static class DefaultSegmentRequestDetailFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "DefaultSegmentRequestDetail",
            Enabled = true,
            ColumnConfigs = Columns(),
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
            Key = "cardNo",
            DisplayName = "شماره کارت",
        },
        new ColumnConfig
        {
            Key = "terminalNumber",
            DisplayName = "شماره پایانه",
        },
        new ColumnConfig
        {
            Key = "acqIIN",
            DisplayName = "بین پذیرنده",
        },
    };
}
