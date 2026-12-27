namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.BasicInfo;

public static class AcqCustomerFeature
{
    private const string PersianNamePattern =
        @"^[\u0621-\u063A\u0641-\u064A\u067E\u0686\u0698\u06A9\u06AF\u06CC\u200C ]+$";
    // شماره تلفن ثابت ایران
    private const string PhoneNumberPattern =
        @"^0[1-8][0-9]{9}$";
    // کد فراگیر اتباع خارجی - دقیقاً ۱۲ رقم
    private const string ForeignPervasiveCodePattern =
        @"^[0-9۰-۹٠-٩]{12}$";
    public static Feature CreateAcqCustomer()
    {
        
        return new Feature
        {
            FeatureName = "Acquirer:Customer",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateCustomerId(),
                CreateCustomerName(),
                CreateCustomerFamily(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("basicInfo", new List<FormElement>
                    {
                        new FormField{ Key = "nationalCountryId", DefaultValue = null, Validators =  new List<Validator>(){new RequiredValidator()} },
                        new FormField{ Key = "isActive", DefaultValue = true, Validators = null },
                        new FormField{ Key = "nationalCode", DefaultValue = null,  Validators = new List<Validator>()
                        {
                            new ExactLengthValidator
                            {
                                Value = 10,
                                ErrorMessage = "کد ملی باید ۱۰ رقم باشد."
                            }
                        } },
                        new FormField{ Key = "foreignPervasiveCode", DefaultValue = null, Validators = new List<Validator>
                        {
                            new ExactLengthValidator
                            {
                                Value = 12,
                                ErrorMessage = "کد فراگیر باید 12 رقم باشد."
                            }
                        } },
                        new FormField{ Key = "genderId", DefaultValue = null, Validators = new List<Validator>(){new RequiredValidator()} },
                        new FormField{ Key = "persianFirstName", DefaultValue = null, Validators =  new List<Validator>(){new RequiredValidator(), new PatternValidator
                        {
                            Value = PersianNamePattern,
                            ErrorMessage = "نام مشتری فقط می‌تواند شامل حروف فارسی، فاصله باشد."
                        },}},
                        new FormField{ Key = "persianLastName", DefaultValue = null, Validators =  new List<Validator>(){new RequiredValidator(), new PatternValidator
                        {
                            Value = PersianNamePattern,
                            ErrorMessage = "نام خانوادگی فقط می‌تواند شامل حروف فارسی، فاصله باشد."
                        },} },
                        new FormField{ Key = "fatherName", DefaultValue = null, Validators = new List<Validator>(){ new PatternValidator
                        {
                            Value = PersianNamePattern,
                            ErrorMessage = "نام پدر فقط می‌تواند شامل حروف فارسی، فاصله باشد."
                        },} },
                        new FormField{ Key = "birthDate", DefaultValue = null, Validators = null },
                        new FormField{ Key = "birthCertificateNumber", DefaultValue = null, Validators = null },
                    }),
                    new FormGroupConfig("contactInfo", new List<FormElement>
                    {
                        new FormField{ Key = "provinceId", DefaultValue = null, Validators =  null },
                        new FormField{ Key = "cityId", DefaultValue = null, Validators =  null },
                        new FormField{ Key = "mobile", DefaultValue = null, Validators =   new List<Validator>(){new RequiredValidator(),new MobileValidator()} },
                        new FormField{ Key = "phoneNumber", DefaultValue = null, Validators = new List<Validator>()
                        {
                            new AllowedLengthsValidator { Values = new() { 8, 11 } } ,
                        } },
                        new FormField{ Key = "email", DefaultValue = null, Validators =  new List<Validator>()
                        {
                            new EmailValidator()
                        } },
                        new FormField{ Key = "webSite", DefaultValue = null, Validators =  null },
                        new FormField{ Key = "fax", DefaultValue = null, Validators =  null },
                        new FormField{ Key = "description", DefaultValue = null, Validators =  null },
                        new FormField{ Key = "countryCode", DefaultValue = null, Validators =  null },
                        new FormField{ Key = "passportNumber", DefaultValue = null, Validators =  null },
                        new FormField{ Key = "passportExpirationDate", DefaultValue = null, Validators =  null },
                    }),
                    new FormGroupConfig("contract", new List<FormElement>
                    {
                        new FormField{ Key = "contractNumber", DefaultValue = null, Validators =  null },
                        new FormField{ Key = "contractDate", DefaultValue = null, Validators =  null },
                        new FormField{ Key = "expirationDate", DefaultValue = null, Validators =  null },
                        new FormField{ Key = "serviceStartDate", DefaultValue = null, Validators =  null },
                    })
                }
            }
        };
    }

    // ----- Searchbox Field Builders -----

    private static SearchBoxConfig CreateCustomerId() => new()
    {
        Key = "id",
        Label = "شناسه مشتری",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "جستجو براساس شناسه مشتری"
    };

    private static SearchBoxConfig CreateCustomerName() => new()
    {
        Key = "persianFirstName",
        Label = "نام مشتری",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
    };

    private static SearchBoxConfig CreateCustomerFamily() => new()
    {
        Key = "persianLastName",
        Label = "نام خانوادگی مشتری",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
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
            Key = "persianFirstName",
            DisplayName = "نام مشتری",
        },
        new ColumnConfig
        {
            Key = "persianLastName",
            DisplayName = "نام خانوادگی مشتری",
        },
        new ColumnConfig
        {
            Key = "baseInfo.nationalCodeNumber",
            DisplayName = "کد ملی",
        },
        // new ColumnConfig
        // {
        //     Key = "fatherName",
        //     DisplayName = "نام پدر",
        // },
    };
}
