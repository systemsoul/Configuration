namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.CardOperation;

public static class IssuancePrimaryPasswordActionFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "IssuancePrimaryPassword",
            Enabled = true,
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                   // new FormField { Key = "cardId", DefaultValue = null ,Validators = new() { new RequiredValidator() }},
                    //new FormField { Key = "description", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                  //  new FormField { Key = "IndicatorNumber", DefaultValue = null,  Validators = null },
                  //  new FormField { Key = "feeId", DefaultValue = null,  Validators = null },
                    new FormField { Key = "feeAmount", DefaultValue = 0,  Validators = null },
                }
            }
        };
    }
}
