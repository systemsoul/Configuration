namespace Intek_BackofficeConfig.Infrastructure.Modules.Accounting.Operation.Accounts;

public static class AccountFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Account",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateAccountId(),
                CreateAccountNumber(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new List<FormElement>()
                {
                    new FormGroupConfig("accountInfo", new List<FormElement>
                    {
                        new FormField{ Key = "customerId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "accountTypeId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "accountName", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "accountNature", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "accountHeadingId", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "expireDate", DefaultValue = null, Validators = new() { new RequiredValidator() } },
                    }),
                    new FormGroupConfig("accountStatus", new List<FormElement>
                    {
                        new FormField{ Key = "accountState", DefaultValue = null, Validators = null },
                        new FormField{ Key = "isFreezed", DefaultValue = false, Validators = null },
                        new FormField{ Key = "freezeAmount", DefaultValue = 0, Validators = new() { new RequiredValidator() } },
                        new FormField{ Key = "debitAmount", DefaultValue = 0, Validators = new() { new RequiredValidator() } },
                    }),
                    new FormGroupConfig("accountDetail", new List<FormElement>
                    {
                        new FormField{ Key = "iban", DefaultValue = null, Validators =null  },
                        new FormField{ Key = "swiftCode", DefaultValue = null, Validators = null },
                       // new FormField{ Key = "accountFeature", DefaultValue = null, Validators = new List<Validator>(){new RequiredValidator()} },
                        new FormField{ Key = "isControlAccount", DefaultValue = false, Validators = null },
                        new FormField{ Key = "isInternal", DefaultValue = false, Validators = null },
                    })
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new ContextMenuAction(){ActionName = "ShowDocument"},
                new ContextMenuAction(){ActionName = "Update"}
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateAccountId() => new()
    {
        Key = "id",
        Label = "شناسه حساب",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شناسه حساب"
    };

    private static SearchBoxConfig CreateAccountNumber() => new()
    {
        Key = "accountNumber",
        Label = "شماره حساب",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شماره حساب"
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه حساب",
        },
        new ColumnConfig
        {
            Key = "accountName",
            DisplayName = "عنوان حساب",
        },
        new ColumnConfig
        {
            Key = "accountNumber",
            DisplayName = "شماره حساب",
        },
        new ColumnConfig
        {
            Key = "accountState",
            DisplayName = "وضعیت حساب (فعال/غیرفعال)",
            Pipe = "active-inactive"
        },
        new ColumnConfig
        {
            Key = "customerId",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "accountType.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "headerType.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "accountNature",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "tarditionalAccountNumber",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "currency",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "expireDate",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "accountState",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "isFreezed",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "freezeAmount",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "debitAmount",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "iban",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "isControlAccount",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "accountFeature",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "isInternal",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "swiftCode",
            ExcludeFromTable = true,
        },
    };
}
