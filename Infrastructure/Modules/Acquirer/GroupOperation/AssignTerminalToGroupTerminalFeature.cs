namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.GroupOperation;

public static class AssignTerminalToGroupTerminalFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:AssignTerminalToGroupTerminal",
            Enabled = true,
         
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("basicInfo", new List<FormElement>
                    {
                        new FormField { Key = "switchId", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "terminalGroupId", Validators = new() { new RequiredValidator() } },
                    }),
                    new FormGroupConfig("uploadFile", new List<FormElement>
                    {
                        new FormField { Key = "uploaderDetail", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    }),
                }
            },
          
        };
    }


 
}