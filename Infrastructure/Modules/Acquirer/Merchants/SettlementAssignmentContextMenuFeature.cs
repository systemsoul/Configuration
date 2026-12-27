namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Merchants;

public class SettlementAssignmentContextMenuFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:SettlementAssignment",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                // CreateFitName()
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("basicInfo", new List<FormElement>
                    {
                        new FormField
                        {
                            Key = "settlementId",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator()
                            }
                        },
                        new FormField
                        {
                            Key = "cardGroupId",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "fromPan",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "toPan",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "fromDate",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "toDate",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "minAmount",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "maxAmount",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField { Key = "isActive", DefaultValue = true, Validators = null },
                    }),

                    new FormGroupConfig("time", new List<FormElement>
                    {
                        new FormField
                        {
                            Key = "fromDayOfWeek",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "toDayOfWeek",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "fromHour",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "toHour",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "priority",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "pcToPos",
                            DefaultValue = true,
                            Validators = null
                        },
                    })
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"},
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateFitName() => new()
    {
        Key = "fitName",
        Label = "نام",
        ComponentType = "text",
        UseDirectiveValue = false,
        FilterType = "string",
        Operator = "contains",
    };


    private static List<ColumnConfig> Columns() => new()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "settlement.id",
            DisplayName = "شناسه تسهیم",
        },
        new ColumnConfig
        {
            Key = "settlement.title",
            DisplayName = "مدل تسهیم / تخفیف",
        },
        new ColumnConfig
        {
            Key = "terminal.persianTitle",
            DisplayName = "پایانه",
        },

        new ColumnConfig
        {
            Key = "fromDate",
            DisplayName = "از تاریخ",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "toDate",
            DisplayName = "تا تاریخ",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "fromPan",
            DisplayName = "از کارت",
        },
        new ColumnConfig
        {
            Key = "toPan",
            DisplayName = "تا کارت",
        },
        new ColumnConfig
        {
            Key = "cardGroup.persianTitle",
            DisplayName = "گروه کارت",
        },
        new ColumnConfig
        {
            Key = "minAmount",
            DisplayName = "از مبلغ"
        },
        new ColumnConfig
        {
            Key = "maxAmount",
            DisplayName = "تا مبلغ"
        },
        new ColumnConfig
        {
            Key = "fromDayOfWeek",
            DisplayName = "از روز هفته"
        },
        new ColumnConfig
        {
            Key = "toDayOfWeek",
            DisplayName = "تا روز هفته"
        },
        new ColumnConfig
        {
            Key = "fromHour",
            DisplayName = "از ساعت"
        },
        new ColumnConfig
        {
            Key = "toHour",
            DisplayName = "تا ساعت"
        },
        new ColumnConfig
        {
            Key = "priority",
            DisplayName = "الویت"
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "فعال",
            Pipe = "active-inactive"
        },
    };
}