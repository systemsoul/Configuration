namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Monitoring.User;

public static class MonitoringUserFeature
{
     public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:Monitoring:User",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                
                CreateName(),
                CreatePhoneNumber()
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "name", Validators = new() { new RequiredValidator() }, },
                    new FormField { Key = "mobileNumber", Validators = new() { new RequiredValidator(),  new MobileValidator() }, },
                    new FormField { Key = "email",Validators = new () { new EmailValidator() }, },
                    new FormField { Key = "isActive",DefaultValue = true,Validators = null, },
                    
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Assign"},
                new(){ActionName = "Update"},
            }
        };
    }

    // ----- Searchbox Field Builders -----

  

    private static SearchBoxConfig CreateName() => new()
    {
        Key = "persianTitle",
        Label = "نام",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
   
    };   private static SearchBoxConfig CreatePhoneNumber() => new()
    {
        Key = "mobile",
        Label = "شماره همراه",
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
            Key = "name",
            DisplayName = "نام",
        },
        new ColumnConfig
        {
            Key = "mobileNumber",
            DisplayName = "شماره همراه",
        },
        new ColumnConfig
        {
            Key = "email",
            DisplayName = "ایمیل",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
        
    }; 
}