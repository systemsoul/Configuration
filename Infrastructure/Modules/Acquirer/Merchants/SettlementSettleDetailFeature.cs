namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Merchants;

public static class SettlementSettleDetailFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:SettlementSettle",
            Enabled = true,
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "priority", Validators = new() { new RequiredValidator() }  },
                    new FormField { Key = "iban", Validators = new() { new RequiredValidator() }  },
                    new FormField { Key = "minSettleAmount", DefaultValue = null, Validators = null  },
                    new FormField { Key = "maxSettleAmount", DefaultValue = null, Validators = null  },
                    new FormField { Key = "percentage", DefaultValue = null, Validators = null  },
                    new FormField { Key = "constAmount", DefaultValue = null, Validators = null  },
                    new FormField { Key = "isActive", DefaultValue = true, Validators = null  },
                    new FormField { Key = "settleByWage", DefaultValue = false, Validators = null  },
                }
            }
        };
    }


    // ----- Searchbox Field Builders -----
    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "bankAccount.iban",
            DisplayName = "شماره شبا (IBAN)",
        },
        new ColumnConfig
        {
            Key = "bankAccount.accountOwner",
            DisplayName = "نام صاحب حساب",
        },
        new ColumnConfig
        {
            Key = "bankAccount.accountNumber",
            DisplayName = "شماره حساب",
        },
        new ColumnConfig
        {
            Key = "bankAccount.bank.persianTitle",
            DisplayName = "بانک",
        },
        new ColumnConfig
        {
            Key = "minSettleAmount",
            DisplayName = "حداقل مبلغ تسهیم",
        },
        new ColumnConfig
        {
            Key = "maxSettleAmount",
            DisplayName = "حداکثر مبلغ تسهیم",
        },
        new ColumnConfig
        {
            Key = "percentage",
            DisplayName = "درصد",
            Pipe = "percent"
        },
        new ColumnConfig
        {
            Key = "constAmount",
            DisplayName = "مبلغ ثابت",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "settleByWage",
            DisplayName = "با کارمزد",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "bankAccount.isPublicIBAN",
            DisplayName = "شبا عمومی",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
        new ColumnConfig
        {
            Key = "createdOn",
            DisplayName = "تاریخ",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "createdBy",
            DisplayName = "ایجاد توسط",
        },
        new ColumnConfig
        {
            Key = "modifiedOn",
            DisplayName = "تاریخ ویرایش",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "modifiedBy",
            DisplayName = "ویرایش توسط",
        },
        new ColumnConfig
        {
            Key = "priority",
            ExcludeFromTable = true,
        }
    };
}
