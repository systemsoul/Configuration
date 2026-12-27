namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.LogService;

public static class ManaLogFeature
{
      public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Issuer:ManaLog",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateCardNo()
            },
            ColumnConfigs = Columns(),
            
            ContextMenuActions = new List<ContextMenuAction>
            {
                new() { ActionName = "Detail" },
                
            }

        };
        
        
     }


    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateCardNo() => new()
    {
        Key = "cardNo",
        Label = "شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = false,
        Operator = "eq",
    };

  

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
        }, new ColumnConfig
        {
            Key = "createdOn",
            DisplayName = "تاریخ ایجاد",
            Pipe = "datetime"
        }, new ColumnConfig
        {
            Key = "errorMessage",
            DisplayName = "پیام خطا",
        },
        new ColumnConfig()
        {
            Key = "data",
            Visibility = false
        }
       
    };
}