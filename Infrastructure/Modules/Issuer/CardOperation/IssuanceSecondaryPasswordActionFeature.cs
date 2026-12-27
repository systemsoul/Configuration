namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.CardOperation;

public static class IssuanceSecondaryPasswordActionFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "IssuanceSecondaryPassword",
            Enabled = true,
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                  
                    new FormField { Key = "feeAmount", DefaultValue = 0,  Validators = null },
                }
            }
        };
    }
}
