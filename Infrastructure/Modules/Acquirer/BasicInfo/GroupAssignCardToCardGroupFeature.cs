namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.BasicInfo;

public static class GroupAssignCardToCardGroupFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:GroupAssignCardToCardGroup",
            Enabled = true,
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "uploaderDetail", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "Cards", DefaultValue = null, Validators = null },
                }
            }
        };
    }
}
