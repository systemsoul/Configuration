namespace Intek_BackofficeConfig.Infrastructure.Modules.Customers;

public static class LegalCustomerFeature
{
    private const string PostalCodePattern = @"^[0-9]{10}$";
    private const string MobilePattern = @"^09[0-9]{9}$";
    private const string PersianNamePattern =
        @"^[\u0621-\u063A\u0641-\u064A\u067E\u0686\u0698\u06A9\u06AF\u06CC\u200C ]+$";

    private const string LatinNamePattern =
        @"^[a-zA-Z ]+$";

    private const string PersianLatinTitlePattern =
        @"^[\u0621-\u063A\u0641-\u064A\u067E\u0686\u0698\u06A9\u06AF\u06CCa-zA-Z0-9\u200C _\-]*$";

    private const string PhoneNumberPattern =
        @"^0[1-8][0-9]{9}$";

    private const string NumericPattern =
        @"^[0-9]+$";

    private const string AddressPattern =
        @"^[\u0621-\u063A\u0641-\u064A\u067E\u0686\u0698\u06A9\u06AF\u06CCa-zA-Z0-9\u0660-\u0669\u06F0-\u06F9\u200C ،,.\-_/()#]*$";
    public static Feature CreateLegalCustomer()
    {
        return new Feature
        {
            FeatureName = "LegalCustomer",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateCustomerId(),
                CreateCompanyPersianTitle(),
                CreateCompanyCodeNumber(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                  new FormGroupConfig("legalCustomerInfo", new List<FormElement>
{
    new FormField
    {
        Key = "companyPersianTitle",
        DefaultValue = null,
        Validators = new()
        {
            new RequiredValidator(),
            new PatternValidator
            {
                Value = PersianNamePattern,
                ErrorMessage = "نام شرکت فقط می‌تواند شامل حروف فارسی، فاصله باشد."
            },
           
        }
    },
    new FormField
    {
        Key = "companyLatinTitle",
        DefaultValue = null,
        Validators = new()
        {
            new RequiredValidator(),
            new PatternValidator
            {
                Value = LatinNamePattern,
                ErrorMessage = "نام لاتین شرکت فقط می‌تواند شامل حروف انگلیسی، فاصله باشد."
            },
            
        }
    },
    new FormField
    {
        Key = "shortTitle",
        DefaultValue = null,
        Validators = new()
        {
            new PatternValidator
            {
                Value = PersianLatinTitlePattern,
                ErrorMessage = "عنوان کوتاه فقط می‌تواند شامل حروف فارسی، حروف انگلیسی، اعداد، فاصله، خط تیره و آندرلاین باشد."
            },
            new MaxLengthValidator
            {
                Value = 2,
              
            }
            
        }
    },
    new FormField
    {
        Key = "companyNatureCode",
        DefaultValue = null,
        Validators = new()
        {
            new RequiredValidator()
        }
    },
    new FormField
    {
        Key = "economicNumber",
        DefaultValue = null,
        Validators = new()
        {
            new RequiredValidator(),
         
        }
    },
    new FormField
    {
        Key = "companyCodeNumber",
        DefaultValue = null,
        Validators = new()
        {
            new RequiredValidator(),
           
        }
    }
}),
new FormGroupConfig("legalCustomerAddress", new List<FormElement>
{
    new FormField
    {
        Key = "phoneNumber",
        DefaultValue = null,
        Validators = new()
        {
            new RequiredValidator(),
            new PatternValidator
            {
                Value = MobilePattern,
                ErrorMessage = "شماره موبایل باید با 09 شروع شود و دقیقاً 11 رقم باشد."
            }
           
        }
    },
    new FormField
    {
        Key = "email",
        DefaultValue = null,
        Validators = new()
        {
            new RequiredValidator(),
            new EmailValidator(),
        }
    },
    new FormField
    {
        Key = "postalCode",
        DefaultValue = null,
        Validators = new()
        {
            new RequiredValidator(),
            new PatternValidator
            {
                Value = PostalCodePattern,
                ErrorMessage = "کد پستی باید دقیقاً 10 رقم باشد."
            }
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
           
        }
    }
}),
new FormGroupConfig("legalCustomerAdditionalInfo", new List<FormElement>
{
    new FormField
    {
        Key = "managerName",
        DefaultValue = null,
        Validators = new()
        {
            new PatternValidator
            {
                Value = PersianNamePattern,
                ErrorMessage = "نام مدیر فقط می‌تواند شامل حروف فارسی، فاصله باشد."
            },
            
        }
    },
    new FormField
    {
        Key = "responsibleName",
        DefaultValue = null,
        Validators = new()
        {
            new PatternValidator
            {
                Value = PersianNamePattern,
                ErrorMessage = "نام مسئول فقط می‌تواند شامل حروف فارسی، فاصله باشد."
            },
           
        }
    },
    new FormField
    {
        Key = "establishmentCountryId",
        DefaultValue = null,
        Validators = null
    },
    new FormField
    {
        Key = "establishmentProvinceId",
        DefaultValue = null,
        Validators = null
    },
    new FormField
    {
        Key = "establishmentCityId",
        DefaultValue = null,
        Validators = null
    },
    new FormField
    {
        Key = "establishmentDate",
        DefaultValue = null,
        Validators = null
    },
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
        Validators = null
    }
}),
                }
                
            },
            ContextMenuActions = new List<ContextMenuAction>()
            {
                new(){ActionName = "Update"}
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
        Placeholder = "جستجو براساس شناسه مشتری",
    };

    private static SearchBoxConfig CreateCompanyPersianTitle() => new()
    {
        Key = "companyPersianTitle",
        Label = "نام شرکت",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس نام شرکت"
    };

    private static SearchBoxConfig CreateCompanyCodeNumber() => new()
    {
        Key = "companyCodeNumber",
        Label = "شناسه شرکت",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "eq",
        FilterType = "string",
        Placeholder = "جستجو براساس شناسه شرکت"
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
            Key = "companyPersianTitle",
            DisplayName = "نام شرکت",
        },
        new ColumnConfig
        {
            Key = "companyLatinTitle",
            DisplayName = "نام لاتین شرکت",
        },
        new ColumnConfig
        {
            Key = "managerName",
            DisplayName = "نام مدیر",
        },
        new ColumnConfig
        {
            Key = "responsibleName",
            DisplayName = "نام مسئول",
        },
        new ColumnConfig
        {
            Key = "economicNumber",
            DisplayName = "شناسه اقتصادی شرکت",
        },
        new ColumnConfig
        {
            Key = "companyCodeNumber",
            DisplayName = "شناسه ملی شرکت",
        },
        new ColumnConfig
        {
            Key = "shortTitle",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "bankCustomerNo",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "registerDate",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "establishmentCityId",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "establishmentDate",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "nationalCountryId",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "registrationPlaceCityId",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "titleTypeCode",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "companyNatureCode",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "legalCustomerContactInfos.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "legalCustomerContactInfos.phoneNumber",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "legalCustomerContactInfos.email",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "legalCustomerContactInfos.workPartCity",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "legalCustomerContactInfos.postalCode",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "legalCustomerContactInfos.address",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "isActive",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "description",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "establishmentCity.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "establishmentCity.province.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "establishmentCity.province.country.id",
            ExcludeFromTable = true,
        },
    };
}