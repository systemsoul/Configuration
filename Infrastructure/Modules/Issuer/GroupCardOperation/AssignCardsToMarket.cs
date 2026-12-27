namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.GroupCardOperation;

public static class AssignCardsToMarket
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "AssignCardsToMarket",
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("uploadFile", new List<FormElement>
                    {
                        new FormField
                        {
                            Key = "uploaderDetail",
                            DefaultValue = null,
                            Validators = new() { new RequiredValidator() }
                        },
                    }),
                    new FormGroupConfig("basicInfo", new List<FormElement>
                    {
                        new FormField
                        {
                            Key = "marketId",
                            DefaultValue = null,
                            Validators = new() { new RequiredValidator() },
                        },
                    }),
                },
            },
        };
    }
}