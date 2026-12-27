namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.PaymentGateWay;

public class IPGroupRegistrationFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:PaymentGateWay:IPGroupRegistration",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>()
            {
                CreateTerminalNumber()
            },
            ColumnConfigs = Columns(),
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
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new ContextMenuAction(){ActionName = "RequestDetail"}
            }
            
        };
    }

    private static SearchBoxConfig CreateTerminalNumber() => new()
    {
        Key = "virtualMerchant.terminalNumber",
        Label = "شماره پایانه",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq"
        
      
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "virtualMerchant.id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "virtualMerchant.merchantPersianName",
            DisplayName = "نام پذیرنده مجازی",
        }, new ColumnConfig
        {
            Key = "virtualMerchant.terminalNumber",
            DisplayName = "َشماره پایانه",
        },
       
    };
}