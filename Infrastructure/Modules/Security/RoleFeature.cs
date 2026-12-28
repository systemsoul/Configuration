namespace Configuration.Infrastructure.Modules.Security;

public static class RoleFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Role",
            Enabled = true,
            ContextMenuActions = new List<ContextMenuAction>()
            {
            
                new (){ActionName = "Update"},
           
            }
        };
    }
}
