namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.CardOperation;

public static class BlockContextMenuActionFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "BlockContextMenuAction",
            Enabled = true,
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "feeAmount", DefaultValue = null ,Validators = null},
                    new FormField { Key = "description", DefaultValue = null,Validators = new(){new RequiredValidator()} },
                    new FormField { Key = "suspend", DefaultValue = null,  Validators = new(){new RequiredValidator()}},
                  
                }
            }
        };
    }
    
}