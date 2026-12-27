namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Reports;

public static class SwTxnDataFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:SwTxnData",
            Enabled = true,
           
            ColumnConfigs = Columns(),
        };
    }

   
    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
          new ColumnConfig
        {
            Key = "iban",
            DisplayName = "iban",
            
        },
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "مبلغ",

        }
       
    };
}
