namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Merchants;

public static class SettlementDiscountDetailFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:SettlementDiscountDetail",
            Enabled = true,
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "priority", Validators = new() { new RequiredValidator() }  },
                    new FormField { Key = "minSettleAmount", DefaultValue = null, Validators = null  },
                    new FormField { Key = "maxSettleAmount", DefaultValue = null, Validators = null  },
                    new FormField { Key = "percentage", DefaultValue = null, Validators = null  },
                    new FormField { Key = "constAmount", DefaultValue = null, Validators = null  },
                    new FormField { Key = "isActive", DefaultValue = true, Validators = null  },
                    new FormField { Key = "settleByWage", DefaultValue = false, Validators = null  },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new (){ActionName ="SettleDetail" },
                new (){ActionName ="UpdateSettle" },
                new(){ActionName = "DiscountDetail"},
                new(){ActionName = "UpdateDiscount"},
                new(){ActionName = "Update"},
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
            Key = "minSettleAmount",
            DisplayName = "حداقل مبلغ تخفیف",
        },
        new ColumnConfig
        {
            Key = "maxSettleAmount",
            DisplayName = "حداکثر مبلغ تخفیف",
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
