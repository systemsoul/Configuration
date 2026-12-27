namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.PaymentGateWay;

public class 
    PaymentGetWayMessageFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:PaymentGateWay:Message",
            Enabled = true,
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "id",DefaultValue = null, Validators = null  },
                    new FormField { Key = "isActive", DefaultValue = true,Validators = null  },
                    new FormField { Key = "message", DefaultValue = null,Validators = new()
                    {
                        new RequiredValidator()
                    }  },
                }
            },
            
        };
    }

  

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "message",
            DisplayName = "پیام",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        }
    };
}