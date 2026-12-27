namespace Intek_BackofficeConfig.Infrastructure.Modules.Accounting.Operation.Documents;

public static class DocumentDetailActionFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Accounting:DocumentDetailAction",
            Enabled = true,
            ColumnConfigs = Columns(),
        };
    }

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه جزئیات سند",
        },
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "مبلغ",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "documentDetailDate",
            DisplayName = "تاریخ سند",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "glAccount.accountNumber",
            DisplayName = "شماره حساب",
        },
        new ColumnConfig
        {
            Key = "glAccount.id",
            DisplayName = "شناسه حساب",
        }
    };
}
