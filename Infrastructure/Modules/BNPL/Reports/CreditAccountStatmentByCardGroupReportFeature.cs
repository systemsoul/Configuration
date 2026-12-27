namespace Intek_BackofficeConfig.Infrastructure.Modules.BNPL.Reports;

public static class CreditAccountStatmentByCardGroupReportFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CreditAccountStatmentByCardGroup",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                 CreateCardGroup(),
            },
            ColumnConfigs = Columns()
        };
    }

    // ----- Field Builders -----

    private static SearchBoxConfig CreateCardGroup() => new()
    {
        Key = "cardGroupId",
        Label = "گروه کارت",
        ComponentType = "data-picker",
        UseDirectiveValue = false,
        Operator = "eq",
        PickerKey = "cardGroup"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {   
        new ColumnConfig
        {
            Key = "cardGroupTitle",
            DisplayName = "گروه کارت",
        },
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "اصل بدهی",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "remainedAmount",
            DisplayName = "اصل بدهی (باقی مانده)",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "paiedAmount",
            DisplayName = "اصل بدهی (پرداخت شده)",
            Pipe = "price"
        },
    };
}
