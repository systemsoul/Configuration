namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Monitoring.Message;

public static class MonitoringUserAssignmentContextMenuFeature
{
        public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:Monitoring:Message:UserAssignment",
            Enabled = true,

            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "user", Validators = new() { new RequiredValidator() }, },
                    new FormField { Key = "englishUser",DefaultValue = true, Validators = null, },
                    new FormField { Key = "isActive",DefaultValue = true,Validators = null, },
                    
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new (){ActionName = "Update"}
            }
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
            Key = "user",
            DisplayName = "کاربر",
        },  new ColumnConfig
        {
            Key = "englishUser",
            DisplayName = "انگلیسی",
        }, 
          new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "yes-no",
        },
        
    };
}