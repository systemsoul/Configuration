namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.PaymentGateWay;

public class InternetUserFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:PaymentGateWay:InternetUserFeature",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>()
            {
                CreateName()
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {

                    new FormField { Key = "userName", DefaultValue = null,Validators = new()
                    {
                        new RequiredValidator()
                    }  },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new (){ActionName = "ChangePassword"}
            }
            
        };
    }

    private static SearchBoxConfig CreateName() => new()
    {
        Key = "userName",
        Label = "نام کاربری",
        ComponentType = "text",
        UseDirectiveValue = false,
        
      
    };


    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "userName",
            DisplayName = "نام کاربری",
        },
        new ColumnConfig
        {
            Key = "password",
            DisplayName = "رمز عبور",
        }
    };
}