namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.GroupCardOperation;

public static class ChangeCardChargeEnableFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "ChangeCardChargeEnable",
            Enabled = true,
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("uploadFile", new List<FormElement>
                    {
                        new FormField { Key = "uploaderDetail", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    }),
                    new FormGroupConfig("detail", new List<FormElement>
                    {
                        new FormField { Key = "cardGroupId", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                        new FormField { Key = "isChargeAllowed", DefaultValue = true, Validators = null},
                    }),
                }
            }
        };
    }
}
