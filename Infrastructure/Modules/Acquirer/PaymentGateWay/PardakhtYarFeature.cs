namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.PaymentGateWay;

public class PardakhtYarFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:PaymentGateWay:PardakhtYar",
            Enabled = false,
            
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {

                    new FormField { Key = "uploadFile", DefaultValue = null,Validators = new()
                    {
                        new RequiredValidator()
                    }  },
                }
            },
            
        };
    }
}