namespace Intek_BackofficeConfig.Infrastructure.Modules.Accounting.Operation.Funds;

public static class ChargeFundFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "ChargeFund",
            Enabled = true,
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "fundId", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "chargeAmount",  DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "description", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                }
            }
        };
    }
}
