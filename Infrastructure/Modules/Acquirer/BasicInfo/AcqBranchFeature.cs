namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.BasicInfo;

public static class AcqBranchFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:Branch",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreateName(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("basicInfo", new List<FormElement>
                    {
                        new FormField { Key = "managerName", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "persianTitle", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "investAmount", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "registrationNumber", Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "isActive", DefaultValue = true, Validators = new() { new RequiredValidator() } },
                        new FormField { Key = "description", Validators = null },
                    }),
                    new FormGroupConfig("contactInfo", new List<FormElement>
                    {
                        new FormField { Key = "tel1", Validators = null },
                        new FormField { Key = "tel2", Validators = null },
                        new FormField { Key = "tel3", Validators = null },
                        new FormField { Key = "fax", Validators = null },
                        new FormField { Key = "cellPhone", Validators = null },
                        new FormField { Key = "webSite", Validators = null },
                        new FormField { Key = "email", Validators = null },
                        new FormField { Key = "txnContactInfoId", Validators = null },
                        new FormField { Key = "province", Validators = null },
                        new FormField { Key = "cityId", Validators = null },
                        new FormField { Key = "address", Validators = new() { new RequiredValidator() } },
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

    private static SearchBoxConfig CreateId() => new()
    {
        Key = "id",
        Label = "شناسه",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "جستجو براساس شناسه"
    };

    private static SearchBoxConfig CreateName() => new()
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
            Key = "registrationNumber",
            DisplayName = "کد ثبتی",
        },
        new ColumnConfig
        {
            Key = "city.persianTitle",
            DisplayName = "شهر",
        },
        new ColumnConfig
        {
            Key = "tel1",
            DisplayName = "تلفن",
        },
        new ColumnConfig
        {
            Key = "email",
            DisplayName = "ایمیل",
        },
        new ColumnConfig
        {
            Key = "txnContactInfo.groupName",
            DisplayName = "اطلاعات تماس",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
        new ColumnConfig
        {
            Key = "managerName",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "investAmount",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "description",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "tel2",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "tel3",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "fax",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "cellPhone",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "webSite",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "city.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "city.province.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "txnContactInfo.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "address",
            ExcludeFromTable = true,
        },
    };
}
