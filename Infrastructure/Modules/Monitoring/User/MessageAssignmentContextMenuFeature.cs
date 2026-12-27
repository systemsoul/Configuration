namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Monitoring.User;

public static class MonitoringMessageAssignmentContextMenuFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:Monitoring:User:MessageAssignment",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateName(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "message", Validators = new() { new RequiredValidator() }, },
                    new FormField { Key = "englishUser",Validators = null, },
                    new FormField { Key = "isActive",DefaultValue = true,Validators = null, },
                    
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"},
            }
        };
    }

    // ----- Searchbox Field Builders -----

  

    private static SearchBoxConfig CreateName() => new()
    {
        Key = "persianTitle",
        Label = "عنوان",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
   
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
            Key = "persianTitle",
            DisplayName = "نام",
        },
        new ColumnConfig
        {
            Key = "phoneNumber",
            DisplayName = "شماره همراه",
        },
        new ColumnConfig
        {
            Key = "email",
            DisplayName = "سرفصل انگلیسی",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-active"
        },
        
    };  
}