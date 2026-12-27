
namespace Intek_BackofficeConfig.Infrastructure.Modules.Customers;

public static class IndividualCustomerFeature
{
    // فقط حروف فارسی، فاصله و نیم‌فاصله
    private const string PersianNamePattern =
        @"^[\u0621-\u063A\u0641-\u064A\u067E\u0686\u0698\u06A9\u06AF\u06CC\u200C ]+$";

    // فقط حروف انگلیسی و فاصله
    private const string LatinNamePattern =
        @"^[a-zA-Z ]+$";

    // شماره تلفن ثابت ایران
    private const string PhoneNumberPattern =
        @"^0[1-8][0-9]{9}$";

    // آدرس شامل حروف فارسی و انگلیسی، اعداد و علائم متداول
    private const string AddressPattern =
        @"^[\u0621-\u063A\u0641-\u064A\u067E\u0686\u0698\u06A9\u06AF\u06CCa-zA-Z0-9\u0660-\u0669\u06F0-\u06F9\u200C ،,.\-_/()#]*$";
    
    private const string PostalCodePattern = @"^[0-9]{10}$";

    public static Feature CreateIndividualCustomer()
    {
        return new Feature
        {
            FeatureName = "IndividualCustomer",
            Enabled = true,

            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateCustomerId(),
                CreatePersianFirstName(),
                CreatePersianLastName(),
                CreateNationalCode()
            },

            ColumnConfigs = Columns(),

            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    // اطلاعات هویتی
                    new FormGroupConfig("individualCustomerInfo", new List<FormElement>
                    {
                        new FormField
                        {
                            Key = "persianFirstName",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator(),
                                new PatternValidator
                                {
                                    Value = PersianNamePattern,
                                    ErrorMessage = "نام فقط می‌تواند شامل حروف فارسی، فاصله باشد."
                                },
                                new MaxLengthValidator { Value = 100 }
                            }
                        },
                        new FormField
                        {
                            Key = "persianLastName",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator(),
                                new PatternValidator
                                {
                                    Value = PersianNamePattern,
                                    ErrorMessage = "نام خانوادگی فقط می‌تواند شامل حروف فارسی، فاصله باشد."
                                },
                                new MaxLengthValidator { Value = 100 }
                            }
                        },
                        new FormField
                        {
                            Key = "latinFirstName",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator(),
                                new PatternValidator
                                {
                                    Value = LatinNamePattern,
                                    ErrorMessage = "نام لاتین فقط می‌تواند شامل حروف انگلیسی، فاصله باشد."
                                },
                                new MaxLengthValidator { Value = 100 }
                            }
                        },
                        new FormField
                        {
                            Key = "latinLastName",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator(),
                                new PatternValidator
                                {
                                    Value = LatinNamePattern,
                                    ErrorMessage = "نام خانوادگی لاتین فقط می‌تواند شامل، حروف انگلیسی، فاصله باشد."
                                },
                                new MaxLengthValidator { Value = 100 }
                            }
                        },
                        new FormField
                        {
                            Key = "fatherName",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator(),
                                new PatternValidator
                                {
                                    Value = PersianNamePattern,
                                    ErrorMessage = "نام پدر فقط می‌تواند شامل، حروف فارسی، فاصله باشد."
                                },
                                
                            }
                        },
                        new FormField
                        {
                            Key = "genderType",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator()
                            }
                        },
                        new FormField
                        {
                            Key = "birthDate",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator()
                            }
                        },
                        new FormField
                        {
                            Key = "birthCertificateNumber",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new MaxLengthValidator { Value = 20 }
                            }
                        },
                        new FormField
                        {
                            Key = "birthCertificateSerial",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new MaxLengthValidator { Value = 20 }
                            }
                        },
                        new FormField
                        {
                            Key = "birthCountryId",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "birthProvinceId",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "birthCityId",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "passportNumber",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new MaxLengthValidator { Value = 20 }
                            }
                        },
                        new FormField
                        {
                            Key = "passportExpirationDate",
                            DefaultValue = null,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "nationalCode",
                            DefaultValue = null,
                            Validators = new List<Validator>()
                            {
                                new ExactLengthValidator
                                {
                                    Value = 10,
                                    ErrorMessage = "کد ملی باید ۱۰ رقم باشد."
                                }
                            }
                        }
                    }),

                    // اطلاعات تماس و آدرس
                    new FormGroupConfig("individualCustomerAddress", new List<FormElement>
                    {
                        new FormField
                        {
                            Key = "phoneNumber",
                            DefaultValue = null,
                            Validators = new()
                            {
                               
                                new AllowedLengthsValidator { Values = new() { 8, 11 } } ,
                            }
                        },
                        new FormField
                        {
                            Key = "email",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new EmailValidator(),
                                new MaxLengthValidator { Value = 254 }
                            }
                        },
                        new FormField
                        {
                            Key = "postalCode",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new PatternValidator
                                {
                                    Value = PostalCodePattern,
                                    ErrorMessage = "کد پستی باید دقیقاً ۱۰ رقم باشد."
                                },
                            }
                        },
                        new FormField
                        {
                            Key = "mobileNumber",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new RequiredValidator(),
                                new MobileValidator()
                            }
                        },
                        new FormField
                        {
                            Key = "address",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new PatternValidator
                                {
                                    Value = AddressPattern,
                                    ErrorMessage = "آدرس فقط می‌تواند شامل حروف فارسی، حروف انگلیسی، اعداد، فاصله، ویرگول، نقطه، خط تیره، اسلش، آندرلاین و پرانتز باشد."
                                },
                                new MaxLengthValidator { Value = 500 }
                            }
                        }
                    }),

                    // اطلاعات تکمیلی
                    new FormGroupConfig("individualCustomerAdditionalInfo", new List<FormElement>
                    {
                        new FormField
                        {
                            Key = "isActive",
                            DefaultValue = true,
                            Validators = null
                        },
                        new FormField
                        {
                            Key = "description",
                            DefaultValue = null,
                            Validators = new()
                            {
                                new MaxLengthValidator { Value = 1000 }
                            }
                        }
                    })
                }
            },

            ContextMenuActions = new List<ContextMenuAction>
            {
                new() { ActionName = "Update" }
            }
        };
    }

    // ---------------- SearchBox Field Builders ----------------

    private static SearchBoxConfig CreateCustomerId() => new()
    {
        Key = "id",
        Label = "شناسه مشتری",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "جستجو براساس شناسه مشتری"
    };

    private static SearchBoxConfig CreatePersianFirstName() => new()
    {
        Key = "persianFirstName",
        Label = "نام مشتری",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس نام مشتری"
    };

    private static SearchBoxConfig CreatePersianLastName() => new()
    {
        Key = "persianLastName",
        Label = "نام خانوادگی مشتری",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس نام خانوادگی مشتری"
    };

    private static SearchBoxConfig CreateNationalCode() => new()
    {
        Key = "nationalCode",
        Label = "کد ملی",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس کد ملی"
    };

    // ---------------- Table Columns ----------------

    private static List<ColumnConfig> Columns() => new()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه"
        },
        new ColumnConfig
        {
            Key = "persianFirstName",
            DisplayName = "نام"
        },
        new ColumnConfig
        {
            Key = "persianLastName",
            DisplayName = "نام خانوادگی"
        },
        new ColumnConfig
        {
            Key = "latinFirstName",
            DisplayName = "نام لاتین"
        },
        new ColumnConfig
        {
            Key = "latinLastName",
            DisplayName = "نام خانوادگی لاتین"
        },
        new ColumnConfig
        {
            Key = "nationalCode",
            DisplayName = "کد ملی"
        },
        new ColumnConfig
        {
            Key = "genderTypeTitle",
            DisplayName = "جنسیت"
        },
        new ColumnConfig
        {
            Key = "genderType",
            Visibility = false
        },
        new ColumnConfig
        {
            Key = "fatherName",
            DisplayName = "نام پدر"
        },
        new ColumnConfig
        {
            Key = "birthDate",
            DisplayName = "تاریخ تولد",
            Pipe = "date"
        },
        new ColumnConfig
        {
            Key = "birthCertificateNumber",
            DisplayName = "شماره شناسنامه"
        },
        new ColumnConfig
        {
            Key = "birthCertificateSerial",
            DisplayName = "شماره سری شناسنامه"
        },
        new ColumnConfig
        {
            Key = "countryId",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "provinceId",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "birthCityId",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "passportNumber",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "passportExpirationDate",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "individualCustomerContactInfos.id",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "individualCustomerContactInfos.phoneNumber",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "individualCustomerContactInfos.mobileNumber",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "individualCustomerContactInfos.postalCode",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "individualCustomerContactInfos.address",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "individualCustomerContactInfos.email",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "isActive",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "description",
            ExcludeFromTable = true
        }
    };
}
