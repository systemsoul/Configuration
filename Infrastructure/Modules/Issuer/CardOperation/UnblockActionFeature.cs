namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.CardOperation;

public static class UnblockActionFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "UnblockAction",
            Enabled = true,
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                   // new FormField { Key = "cardId", DefaultValue = null ,Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "description", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    // new FormField { Key = "indicatorNumber", DefaultValue = null,  Validators = null },
                    // new FormField { Key = "feeId", DefaultValue = null,  Validators = null },
                    new FormField { Key = "feeAmount", DefaultValue = 0,  Validators = null },
                    // new FormField { Key = "suspendEnum", DefaultValue = null,  Validators = null },
                    // new FormField { Key = "suspendText", DefaultValue = null,  Validators = null },
                }
            }
        };
    }
}
