namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Merchants;

public static class MultiAccountFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:MultiAccount",
            Enabled = true,
          
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "accountId", Validators = new() { new RequiredValidator() }  },
                    new FormField { Key = "isActive", DefaultValue = true, Validators = null },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new ContextMenuAction(){ActionName = "Update"},
            }
        };
    }

    // ----- Searchbox Field Builders -----


    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "bankAccount.customer.id",
            DisplayName = "شناسه مشتری"
        },
        new ColumnConfig
        {
            Key = "bankAccount.customer.persianTitle",
            DisplayName = "نام مشتری"
        },
     
        new ColumnConfig
        {
            Key = "bankAccount.accountNumber",
            DisplayName = "شماره حساب"
        },
        new ColumnConfig
        {
            Key = "bankAccount.iban",
            DisplayName = "شماره شبا"
        },
        new ColumnConfig
        {
            Key = "bankAccount.id",
            Visibility = false
        },
        new ColumnConfig
        {
            Key = "bankAccount.accountOwner",
            DisplayName = "مالک حساب"
        },
        new ColumnConfig
        {
            Key = "bankAccount.bank.persianTitle",
            DisplayName = "نام بانک"
        },   
        new ColumnConfig
                  {
                      Key = "bankAccount.isActive",
                      DisplayName = "وضعیت حساب",
                      Pipe = "active-inactive"
                  },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت چند حسابی",
            Pipe = "active-inactive"
        },

        new ColumnConfig
        {
            Key = "bankAccount.bank.id",
            ExcludeFromTable = true,
        },
       
    };
}