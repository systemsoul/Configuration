namespace Intek_BackofficeConfig.Infrastructure.Modules.Accounting.Operation.Documents;

public static class DocumentAmendmentFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "AmendmentDocument",
            Enabled = true,
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new List<FormElement>()
                {
                    new FormGroupConfig("documentDetail", new List<FormElement>
                    {
                        new FormField{ Key = "title", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "documentDate", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "documentTypeId", ReadOnly = true, DefaultValue = null, Validators = new() { new RequiredValidator() } },
                    }),
                    new FormGroupConfig("documentList", new List<FormElement>
                    {
                        new FormField{ Key = "accountNumber", DefaultValue = null, Validators = null },
                        new FormField{ Key = "amount", DefaultValue = null, Validators = null },
                        new FormField{ Key = "dataList", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                    })
                }
            }
        };
    }

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "مبلغ",
        },
        new ColumnConfig
        {
            Key = "glAccount.accountNumber",
            DisplayName = "شماره حساب",
        },
    };
}
