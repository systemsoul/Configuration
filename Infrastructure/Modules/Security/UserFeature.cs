namespace Intek_BackofficeConfig.Infrastructure.Modules.Security;

public class UserFeature
{
    public static Feature Create()
        {
            return new Feature
            {
                FeatureName = "Security:User",
                Enabled = true,
                FormConfig = new FormConfig
                {
                    Type = "simple",
                    Elements =
                    {
                        new FormField { Key = "userName",  DefaultValue = null, Validators = new() { new RequiredValidator() }},
                        new FormField { Key = "email", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                        new FormField { Key = "phoneNumber", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                        new FormField { Key = "isActive", DefaultValue = true, Validators = new() { new RequiredValidator() }},
                    }
                },
                ContextMenuActions = new List<ContextMenuAction>()
                {
                    new (){ActionName = "AdminChangePassword"},
                    new (){ActionName = "Update"},
                    new (){ActionName = "AssignRole"},
                    new (){ActionName = "DeleteRole"},
                }
            };
        }
    
}