namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Monitoring.Message;

public static class UserTemplateMessageFeature
{
       public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Monitoring:UserTemplateMessage",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                
                CreateTemplateMessageId(),
                CreateUserId()
            },
            ColumnConfigs = Columns(),
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"},
                new(){ActionName = "Delete"},
            },
           
        };
    }

    // ----- Searchbox Field Builders -----

  

    private static SearchBoxConfig CreateTemplateMessageId() => new()
    {
        Key = "templateMessageId",
        Label = "شناسه پیام",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
   
    };private static SearchBoxConfig CreateUserId() => new()
    {
        Key = "userId",
        Label = "شناسه کاربر",
        ComponentType = "number",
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
            Key = "templateMessage.title",
            DisplayName = "عنوان پیام",
        }, new ColumnConfig
        {
            Key = "templateMessage.id",
            Visibility = false,
        },
      
        new ColumnConfig
        {
            Key = "user.name",
            DisplayName = "نام کاربر",
        },new ColumnConfig
        {
            Key = "user.id",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
        
      
    }; 
}