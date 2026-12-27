namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Reports.Form9;

public static class Form9Feature
{
    public static Feature Create()
    {
        return new Feature()
        {
            FeatureName = "Acquirer:Form9",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateBatchDate(),
               
            },
            ColumnConfigs = Columns(),
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new ContextMenuAction(){ActionName = "Regenerate"}
            }

        };
    }
        // ----- Field Builders -----

    private static SearchBoxConfig CreateBatchDate() => new()
    {
        Key = "BatchDate",
        Label = "تاریخ",
        ComponentType = "date",
        UseDirectiveValue = false,
        FilterType = "DateTime",
    };

   


    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "iD",
       Visibility = false
        },
        new ColumnConfig
        {
            Key = "BatchDate",
            DisplayName = "تاریخ ",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "completedOnBin1",
            DisplayName = "تاریخ اتمام bin1",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "completedOnBin2",
            DisplayName = "تاریخ اتمام bin2",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "lastIndexBin1_Inq",
            DisplayName = "تعداد تراکنش bin1",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "lastIndexBin2_Inq",
            DisplayName = "تعداد تراکنش bin2",
            Pipe = "price"
        },  new ColumnConfig
        {
            Key = "statusId",
            Visibility = false
            
        },  new ColumnConfig
        {
            Key = "statusTitle",
           DisplayName = "وضعیت",
           Pipe = "active-inactive"
            
        },
       
    };
}
    
