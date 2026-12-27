namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.BasicInfo;

public static class ChargeRepositoryThresholdFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "ChargeRepositoryThreshold",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateOperator(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "persianTitle", Validators = new() { new RequiredValidator() }  },
                    new FormField { Key = "chargePrice", Validators = new() { new RequiredValidator() }  },
                    new FormField { Key = "chargeAvailableCount", Validators = new() { new RequiredValidator() }  },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"},
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateOperator() => new()
    {
        Key = "persianTitle",
        Label = "اپراتور",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "جستجو براساس اپراتور",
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
            Key = "chargePrice",
            DisplayName = "مبلغ شارژ",
        },
        new ColumnConfig
        {
            Key = "chargeAvailableCount",
            DisplayName = "تعداد",
        },
        new ColumnConfig
        {
            Key = "chargeCompany.persianTitle",
            DisplayName = "اپراتور",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
    };
}
