namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Merchants;

public static class FitDetailFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:FitDetail",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateTitle(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "persianTitle", Validators = new() { new RequiredValidator() }  },
                    new FormField { Key = "latinTitle", Validators = new() { new RequiredValidator() }  },
                    new FormField { Key = "iin", Validators = new() { new RequiredValidator() }  },
                    new FormField { Key = "purchaseSupport", DefaultValue = false, Validators = null  },
                    new FormField { Key = "balanceSupport", DefaultValue = false, Validators = null  },
                    new FormField { Key = "thirdPartySupport", DefaultValue = false, Validators = null  },
                    new FormField { Key = "transferSupport", DefaultValue = false, Validators = null  },
                    new FormField { Key = "depositSupport", DefaultValue = false, Validators = null  },
                    new FormField { Key = "withdrawSupport", DefaultValue = false, Validators = null  },
                    new FormField { Key = "billSupport", DefaultValue = false, Validators = null  },
                    new FormField { Key = "pinChargeSupport", DefaultValue = false, Validators = null  },
                    new FormField { Key = "a1Support", DefaultValue = false, Validators = null  },
                    new FormField { Key = "a2Support", DefaultValue = false, Validators = null  },
                    new FormField { Key = "a3Support", DefaultValue = false, Validators = null  },
                    new FormField { Key = "a4Support", DefaultValue = false, Validators = null  },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
            new(){ActionName = "UpdateFITDetail"},
        }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateTitle() => new()
    {
        Key = "persianTitle",
        Label = "عنوان",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "جستجو براساس عنوان"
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
            Key = "persianTitle",
            DisplayName = "عنوان",
        },
        new ColumnConfig
        {
            Key = "latinTitle",
            DisplayName = "عنوان لاتین",
        },
        new ColumnConfig
        {
            Key = "iin",
            DisplayName = "IIN",
        },
        new ColumnConfig
        {
            Key = "purchaseSupport",
            DisplayName = "خرید",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "balanceSupport",
            DisplayName = "مانده گیری",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "thirdPartySupport",
            DisplayName = "سوم شخص",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "transferSupport",
            DisplayName = "انتقال وجه",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "depositSupport",
            DisplayName = "سپرده",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "withdrawSupport",
            DisplayName = "برداشت",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "a1Support",
            DisplayName = "Support 1",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "a2Support",
            DisplayName = "Support 2",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "a3Support",
            DisplayName = "Support 3",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "a4Support",
            DisplayName = "Support 4",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "billSupport",
            DisplayName = "قبض",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "pinChargeSupport",
            DisplayName = "شارژ پین",
            Pipe = "yes-no"
        }
    };
}
