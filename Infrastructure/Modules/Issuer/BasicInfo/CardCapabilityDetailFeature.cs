namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.BasicInfo;

public static class CardCapabilityDetailFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CardCapabilityDetail",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                //CreateId(),
                //CreateTitle(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("terminalInfo", new List<FormElement>
                    {
                        new FormField { Key = "cardCapabilityId", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                        new FormField { Key = "terminalNo", DefaultValue = null },
                        new FormField { Key = "iin", DefaultValue = null },
                        new FormField { Key = "issuerIIN", DefaultValue = null },
                        new FormField { Key = "terminalTypeId", DefaultValue = null },
                        new FormField { Key = "txnTypeId", DefaultValue = null },
                        new FormField { Key = "terminalGroupId", DefaultValue = null },
                    }),
                    new FormGroupConfig("cardInfo", new List<FormElement>
                    {
                        new FormField { Key = "cardNo", DefaultValue = null },
                        new FormField { Key = "cardGroupId", DefaultValue = null },
                        new FormField { Key = "cardTypeId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "cardPatternId", DefaultValue = null },
                        new FormField { Key = "segmentId", DefaultValue = null },

                    }),
                    new FormGroupConfig("final", new List<FormElement>
                    {
                        new FormField { Key = "minAmount", DefaultValue = 0, Validators = new() { new RequiredValidator() }  },
                        new FormField { Key = "maxAmount", DefaultValue = 0, Validators = new() { new RequiredValidator() }  },
                        new FormField { Key = "maxDailyAmount", DefaultValue = 0, Validators = new() { new RequiredValidator() }  },
                        new FormField { Key = "maxDailyCount", DefaultValue = 0, Validators = new() { new RequiredValidator() }  },
                        new FormField { Key = "priority", DefaultValue = 0, Validators = new() { new RequiredValidator() }  },
                        new FormField { Key = "isActive", DefaultValue = true, Validators = new() { new RequiredValidator() }  },
                        new FormField { Key = "isAllowed", DefaultValue = false, Validators = new() { new RequiredValidator() }  },
                        new FormField { Key = "isAllowedParent", DefaultValue = false, Validators = new() { new RequiredValidator() }  },
                    })
                }
            },
            ContextMenuActions = new List<ContextMenuAction>
            {
                new() { ActionName = "Detail" },
                new() { ActionName = "Update" },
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
            Key = "txnType.txnTypeIdentifier",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "txnType.title",
            DisplayName = "نوع تراکنش",
        },
        new ColumnConfig
        {
            Key = "terminalTypeTitle",
            DisplayName = "نوع پایانه",
        },
        new ColumnConfig
        {
            Key = "cardType.id",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "cardType.title",
            DisplayName = "نوع کارت",
        },
        new ColumnConfig
        {
            Key = "cardPattern.id",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "cardPattern.title",
            DisplayName = "الگوی کارت",
        },
        new ColumnConfig
        {
            Key = "cardGroup.id",
            Visibility = false,
        },
        new ColumnConfig
        {
            Key = "cardGroup.title",
            DisplayName = "گروه کارت",
        },
        new ColumnConfig
        {
            Key = "minAmount",
            DisplayName = "کف مبلغ تراکنش",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "maxAmount",
            DisplayName = "سقف مبلغ تراکنش",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "maxDailyAmount",
            DisplayName = "سقف مبلغ روزانه",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "maxDailyCount",
            DisplayName = "سقف تعداد روزانه",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "cardSegment.id",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "cardSegment.title",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "currency",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "terminalGroup.id",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
        new ColumnConfig
        {
            Key = "isAllowed",
            DisplayName = "مجاز",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "priority",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "isAllowedParent",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "terminalNo",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "iin",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "issuerIIN",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "terminalType",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "card.id",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "card.cardNo",
            ExcludeFromTable = true
        },
    };

}
