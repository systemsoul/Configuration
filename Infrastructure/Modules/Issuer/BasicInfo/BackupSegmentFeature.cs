namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.BasicInfo;

public static class BackupSegmentFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            Extensions = new List<FeatureExtension>()
            {
                new FeatureExtension
                {
                    TargetFeatureKey = "Segment",
                    Type = FeatureExtensionType.AddContextAction,
                    Payload = new List<object>
                    {
                        new ContextMenuAction
                        {
                            ActionName = "Assign",
                        }
                    }
                }
            },
            FeatureName = "BackupSegment",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "sourceSegmentCode", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "backupSegmentCode", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    new FormField { Key = "txnType", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                    new FormField { Key = "posCondition", DefaultValue = null, Validators = new() { new RequiredValidator() }  },
                    new FormField { Key = "txnFeeId", DefaultValue = null, Validators = null },
                    new FormField { Key = "sourceIIN", DefaultValue = null, Validators = null },
                    new FormField { Key = "channelId", DefaultValue = null, Validators = null },
                    new FormField { Key = "currencyExchangeId", DefaultValue = null, Validators = null },
                    new FormField { Key = "isAggregate", DefaultValue = false,  Validators = null },
                    new FormField { Key = "isActive", DefaultValue = true,  Validators = null },
                    new FormField { Key = "description", DefaultValue = null, Validators = new() { new RequiredValidator() }  },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>
            {
                new() { ActionName = "Update" },
            }
        };
    }


    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateId() => new()
    {
        Key = "id",
        Label = "شناسه",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شناسه"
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
            Key = "backupSegment.title",
            DisplayName = "سگمنت پشتیبان",
        },
        new ColumnConfig
        {
            Key = "backupSegment.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "sourceSegment.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "txnTypeTitle",
            DisplayName = "نوع تراکنش",
        },
        new ColumnConfig
        {
            Key = "posConditioneTitle",
            DisplayName = "نوع پایانه",
        },
        new ColumnConfig
        {
            Key = "txnFee.title",
            DisplayName = "کارمزد تراکنش",
        },
        new ColumnConfig
        {
            Key = "sourceIIN",
            DisplayName = "IIN مبدا",
        },
        new ColumnConfig
        {
            Key = "channelId",
            DisplayName = "کانال",
        },
        new ColumnConfig
        {
            Key = "currencyExchangeId",
            DisplayName = "تبدیل ارز",
        },
        new ColumnConfig
        {
            Key = "isAggregate",
            DisplayName = "تجمیع",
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
            Key = "txnType",
            Visibility = false
        },
        new ColumnConfig
        {
            Key = "posCondition",
            Visibility = false
        },
        new ColumnConfig
        {
            Key = "description",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "txnFee.id",
            ExcludeFromTable = true
        }
    };
}
