namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.BasicInfo;

public static class EmployerBillContractFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "EmployerBillContract",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateCompanyName(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements = new()
                {
                    new FormField{ Key = "bankId", DefaultValue = null, Validators =  new() { new RequiredValidator() }  },
                    new FormField{ Key = "iban", DefaultValue = null, Validators =  new() { new RequiredValidator() }  },
                    new FormField{ Key = "fileNumber", DefaultValue = null, Validators =  new() { new RequiredValidator() } },
                    new FormField{ Key = "fileCodeIBAN", DefaultValue = null, Validators =  new() { new RequiredValidator() } },
                    new FormField{ Key = "contractNumber", DefaultValue = null, Validators =  null },
                    new FormField{ Key = "billSubCompanyId", DefaultValue = null, Validators =  new() { new RequiredValidator() }  },
                    new FormField{ Key = "employerId", DefaultValue = null, Validators =  null },
                    new FormField{ Key = "settlementByEmployer", DefaultValue = true, Validators =  null },
                }
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"},
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateCompanyName() => new()
    {
        Key = "title",
        Label = "شرکت",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "جستجو براساس شرکت"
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
            Key = "billSubCompany.billCompany.persianTitle",
            DisplayName = "شرکت",
        },
        new ColumnConfig
        {
            Key = "billSubCompany.persianTitle",
            DisplayName = "شرکت تابع",
        },
        new ColumnConfig
        {
            Key = "contractNumber",
            DisplayName = "شماره قرارداد",
        },
        new ColumnConfig
        {
            Key = "settlementByEmployer",
            DisplayName = "تسویه با پیمانکار",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "bankId",
            DisplayName = "بانک",
        },
        new ColumnConfig
        {
            Key = "iban",
            DisplayName = "شماره حساب - IBAN",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
        new ColumnConfig
        {
            Key = "fileCodeIBAN",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "fileNumber",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "contractNumber",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "billSubCompany.id",
            ExcludeFromTable = true,
        },
    };
}
