namespace Intek_BackofficeConfig.Infrastructure.Modules.Accounting.Operation.Documents;

public static class DocumentFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Document",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateDocumentId(),
                CreateDocumentType(),
                CreateAccountNumber(),
                CreateRRN()
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new List<FormElement>()
                {
                    new FormGroupConfig("uploadFile", new List<FormElement>
                    {
                        new FormField { Key = "uploaderDetail", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    }),
                    new FormGroupConfig("documentDetail", new List<FormElement>
                    {
                        new FormField{ Key = "title", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "documentDate", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "documentTypeId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "description", DefaultValue = null, Validators = null  }
                    }),
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ ActionName = "Amendment" },
                new(){ ActionName = "ReturnDocument" },
                new(){ ActionName = "DocumentDetail" },
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateDocumentId() => new()
    {
        Key = "id",
        Label = "شناسه سند",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شناسه سند"
    };

    private static SearchBoxConfig CreateDocumentType() => new()
    {
        Key = "documentTypeObject.id",
        Label = "نوع سند",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "جستجو براساس نوع سند"
    };

    private static SearchBoxConfig CreateAccountNumber() => new()
    {
        Key = "documentDetails.glAccount.accountNumber",
        Label = "شماره حساب",
        ComponentType = "number",
        FilterType = "string",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "جستجو براساس شماره حساب",
        CollectionOperator = "some",
        CollectionField = "documentDetails"
    };

    private static SearchBoxConfig CreateRRN() => new()
    {
        Key = "rrn",
        Label = "شماره مرجع تراکنش",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "جستجو براساس شماره مرجع تراکنش"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه سند",
        },
        new ColumnConfig
        {
            Key = "title",
            DisplayName = "عنوان سند",
        },
        new ColumnConfig
        {
            Key = "documentDate",
            DisplayName = "تاریخ سند",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "documentTypeObject.title",
            DisplayName = "نوع سند",
        },
        new ColumnConfig
        {
            Key = "rrn",
            DisplayName = "شناسه مرجع تراکنش",
        },
        new ColumnConfig
        {
            Key = "refDocumentId",
            DisplayName = "شناسه مرجع سند",
        },
    };
}
