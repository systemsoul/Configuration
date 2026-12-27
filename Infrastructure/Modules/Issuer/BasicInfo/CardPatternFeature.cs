namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.BasicInfo;

public static class CardPatternFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CardPattern",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreateTitle(),
                CreateIIN(),
                CreateProductCode(),
                CreateFromSerialNo(),
                CreateToSerialNo(),
                CreateCardType()
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("info", new List<FormElement>
                    {
                        new FormField { Key = "title",  DefaultValue = null, Validators = new() { new RequiredValidator(),      new PatternValidator
                            {
                                Value = @"^[a-zA-Z\u0621-\u063A\u0641-\u064A\u067E\u0686\u0698\u06A9\u06AF\u06CC0-9\u0660-\u0669\u06F0-\u06F9 _\-\u200C]*$",
                                ErrorMessage = "فقط حروف فارسی و انگلیسی، عدد، خط تیره، آندرلاین مجاز است"
                            },
                            new MinLengthValidator() { Value = 3},
                            new MaxLengthValidator() { Value = 70}, }},
                        new FormField { Key = "iin", DefaultValue = null, Validators = new() { new RequiredValidator() },ReadOnly = true},
                        new FormField { Key = "productCode", DefaultValue = null, Validators = new() { new RequiredValidator(),new ExactLengthValidator { Value = 2 } }},
                        new FormField { Key = "cardTypeId", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                        //new FormField { Key = "featureId", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                        //new FormField { Key = "headingId",  DefaultValue = null, Validators = new() { new RequiredValidator() }},
                        new FormField { Key = "isVirtual", DefaultValue = false, Validators = new() { new RequiredValidator() }},
                        new FormField { Key = "currency", DefaultValue = null, Validators = null},
                    }),
                    new FormGroupConfig("detail", new List<FormElement>
                    {
                         new FormField { Key = "creditTerm", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                         new FormField { Key = "fromSerialNo",  DefaultValue = null, Validators = new() { new RequiredValidator() }},
                         new FormField { Key = "toSerialNo",  DefaultValue = null, Validators = new() { new RequiredValidator() } },
                         new FormField { Key = "serialCount", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                         new FormField { Key = "maxPrimaryPinTryCount", DefaultValue = null, Validators = new() { new RequiredValidator(), new PatternValidator
                         {
                             Value = @"^[1-9]\d*$",
                             ErrorMessage = "مقدار باید عدد صحیح مثبت ، بزرگ‌تر از صفر باشد"
                         } }},
                         new FormField { Key = "maxSecondaryPinTryCount", DefaultValue = null, Validators = new() { new RequiredValidator(), new PatternValidator
                         {
                             Value = @"^[1-9]\d*$",
                             ErrorMessage = "مقدار باید عدد صحیح مثبت ، بزرگ‌تر از صفر باشد"
                         } }},
                         new FormField { Key = "failedPrimaryPinTryHotDuration", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                         new FormField { Key = "failedSecondaryPinTryHotDuration", DefaultValue = null, Validators = new() { new RequiredValidator() }},
                    })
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
        Label = "شناسه الگوی کارت",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شناسه الگوی کارت"
    };

    private static SearchBoxConfig CreateTitle() => new()
    {
        Key = "title",
        Label = "عنوان",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس نام عنوان"
    };

    private static SearchBoxConfig CreateIIN() => new()
    {
        Key = "iin",
        Label = "IIN",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس IIN"
    };

    private static SearchBoxConfig CreateProductCode() => new()
    {
        Key = "productCode",
        Label = "کد محصول",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "کد محصول"
    };

    private static SearchBoxConfig CreateFromSerialNo() => new()
    {
        Key = "fromSerialNo",
        Label = "از سریال",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "gte",
        Placeholder = "از سریال",
        FilterType = "number"
    };

    private static SearchBoxConfig CreateToSerialNo() => new()
    {
        Key = "toSerialNo",
        Label = "تا سریال",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "lte",
        Placeholder = "تا سریال",
        FilterType = "number"
    };

    private static SearchBoxConfig CreateCardType() => new()
    {
        Key = "cardType.id",
        Label = "نوع کارت",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "نوع کارت",
        LookupItems = new LookupItem { SourceKey = "CARD_TYPES" }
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
            Key = "title",
            DisplayName = "عنوان",
        },
        new ColumnConfig
        {
            Key = "iin",
            DisplayName = "IIN",
        },
        new ColumnConfig
        {
            Key = "productCode",
            DisplayName = "کد محصول",
        },
        new ColumnConfig
        {
            Key = "cardType.title",
            DisplayName = "نوع کارت",
        },
        new ColumnConfig
        {
            Key = "cardType.id",
            Visibility = false
        },
        new ColumnConfig
        {
            Key = "creditTerm",
            DisplayName = "مدت اعتبار (روز)",
        },
        new ColumnConfig
        {
            Key = "fromSerialNo",
            DisplayName = "از سریال",
        },
        new ColumnConfig
        {
            Key = "toSerialNo",
            DisplayName = "تا سریال",
        },
        new ColumnConfig
        {
            Key = "maxPrimaryPinTryCount",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "maxSecondaryPinTryCount",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "failedPrimaryPinTryHotDuration",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "failedSecondaryPinTryHotDuration",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "isVirtual",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "currency",
            ExcludeFromTable = true
        },
    };
}
