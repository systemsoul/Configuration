namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.BasicInfo;

public static class CardGroupFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "CardGroup",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateId(),
                CreateTitle(),
                CreateDetailCode(),
                CreateOrganizationNationalId(),
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "group",
                Elements = new()
                {
                    new FormGroupConfig("info", new List<FormElement>
                    {
                        new FormField { Key = "title", DefaultValue = null, Validators = new()
                        {
                            new RequiredValidator(),
                            new PatternValidator
                            {
                                Value = @"^[a-zA-Z\u0621-\u063A\u0641-\u064A\u067E\u0686\u0698\u06A9\u06AF\u06CC0-9\u0660-\u0669\u06F0-\u06F9 _\-\u200C]*$",
                                ErrorMessage = "فقط حروف فارسی و انگلیسی، عدد، خط تیره، آندرلاین مجاز است"
                            },
                            new MinLengthValidator() { Value = 3},
                            new MaxLengthValidator() { Value = 70},
                            // new PatternValidator() { Value = "^[آ-ی ]+$" , ErrorMessage = "فقط حروف فارسی مجاز می باشد"}
                        }},
                        new FormField { Key = "agencyId", DefaultValue = null, Validators = null},
                        new FormField { Key = "detailCode", DefaultValue = null,  Validators = new()
                        {
                            new MinLengthValidator { Value = 10 },
                            new MaxLengthValidator { Value = 10 }
                        }},
                        new FormField { Key = "economicNumber", DefaultValue = null, Validators = null},
                        new FormField { Key = "serviceCode", DefaultValue = null, Validators = new()
                        {
                            new MinLengthValidator { Value = 3 },
                            new MaxLengthValidator { Value = 3 }
                        }},
                        new FormField { Key = "parentID", DefaultValue = null, Validators = null},
                    }),
                    new FormGroupConfig("economicInfo", new List<FormElement>
                    {
                        new FormField { Key = "freezeAmount", DefaultValue = null, Validators = null},
                        new FormField { Key = "minAmount", DefaultValue = null, Validators = null},
                        new FormField { Key = "maxAmount", DefaultValue = null, Validators = new List<Validator>()
                        {
                           
                            {
                                new CompareFieldValidator
                                {
                                    Field = "minAmount",
                                    Operator = "greaterThanOrEqual",
                                    ErrorMessage = "حداکثر مبلغ نمی‌تواند کمتر از حداقل مبلغ باشد"
                                }
                            }
                        }},
                        new FormField { Key = "minChargeAmount", DefaultValue = null, Validators = null},
                        new FormField { Key = "maxChargeAmount", DefaultValue = null, Validators = new()
                        {
                            new CompareFieldValidator
                            {
                                Field = "minChargeAmount",
                                Operator = "greaterThanOrEqual",
                                ErrorMessage = "حداکثر مبلغ شارژ نمی‌تواند کمتر از حداقل مبلغ باشد"
                            }
                        }},
                        new FormField { Key = "percentDividend", DefaultValue = null, Validators = new()
                        {
                            
                            new PatternValidator()
                            {
                                Value = "^(100(\\.0{1,6})?|[0-9]{1,2}(\\.[0-9]{1,6})?)$",
                                ErrorMessage = "درصد باید بین صفر تا صد باشد و حداکثر ۶ رقم اعشار داشته باشد"
                            }
                        }},
                        new FormField { Key = "maxAmountPerYear", DefaultValue = null, Validators = null},
                    }),
                    new FormGroupConfig("orgInfo", new List<FormElement>
                    {
                        new FormField { Key = "persianName", DefaultValue = null, Validators = new List<Validator>()
                        {
                            new PatternValidator
                            {
                                Value = @"^[a-zA-Z\u0621-\u063A\u0641-\u064A\u067E\u0686\u0698\u06A9\u06AF\u06CC\u200C ]+$",
                                ErrorMessage = "فقط حروف فارسی و انگلیسی مجاز است"
                            }
                        }},
                        new FormField { Key = "persianFamily", DefaultValue = null, Validators = new List<Validator>()
                        {
                            new PatternValidator
                            {
                                Value = @"^[a-zA-Z\u0621-\u063A\u0641-\u064A\u067E\u0686\u0698\u06A9\u06AF\u06CC\u200C ]+$",
                                ErrorMessage = "فقط حروف فارسی و انگلیسی مجاز است"
                            }
                        }},
                        new FormField { Key = "gender", DefaultValue = null, Validators =null},
                        new FormField { Key = "nationalCode", DefaultValue = null, Validators =  new List<Validator>()
                        {
                            new PatternValidator
                            {
                                Value = @"^\d{10}$",
                                ErrorMessage = "کد ملی باید دقیقاً ۱۰ رقم عددی باشد"
                            }
                        }},
                        new FormField { Key = "orgNationalID", DefaultValue = null, Validators = null},
                        new FormField { Key = "orgRegisterNumber", DefaultValue = null, Validators = null},
                        new FormField { Key = "orgRegisterDate", DefaultValue = null, Validators = null},
                        new FormField { Key = "isActive", DefaultValue = true, Validators = null},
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
        Label = "شناسه",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
        Placeholder = "شناسه"
    };

    private static SearchBoxConfig CreateTitle() => new()
    {
        Key = "title",
        Label = "عنوان",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس عنوان"
    };

    private static SearchBoxConfig CreateDetailCode() => new()
    {
        Key = "detailCode",
        Label = "کد تفضیل",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس کد تفضیل"
    };

    private static SearchBoxConfig CreateOrganizationNationalId() => new()
    {
        Key = "orgNationalID",
        Label = "شناسه ملی سازمان",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس شناسه ملی سازمان"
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
        new ColumnConfig()
        {
            Key = "agency.id",
            ExcludeFromTable = true,
        },
        new ColumnConfig
        {
            Key = "agency.title",
            DisplayName = "نمایندگی"
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
        new ColumnConfig
        {
            Key = "currency" ,
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "orgNationalID",
            DisplayName = "شناسه ملی سازمان",
        },
        new ColumnConfig
        {
            Key = "cardGroupFinancial.economicNumber" ,
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "cardGroupFinancial.freezeAmount" ,
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "cardGroupFinancial.minAmount",
            DisplayName = "حداقل اعتبار شتابی",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "cardGroupFinancial.maxAmount",
            DisplayName = "حداکثر اعتبار شتابی",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "cardGroupFinancial.minChargeAmount",
            DisplayName = "حداقل اعتبار شارژ شتابی",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "cardGroupFinancial.maxChargeAmount",
            DisplayName = "حداکثر اعتبار شارژ شتابی",
            Pipe = "price"
        },
        new ColumnConfig
        {
            Key = "cardGroupFinancial.percentDividend" ,
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "cardGroupManager.persianName" ,
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "cardGroupManager.persianFamily" ,
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "cardGroupManager.nationalCode" ,
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "cardGroupManager.gender" ,
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "cardGroupManager.latinName" ,
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "cardGroupManager.latinFamily" ,
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "cardGroupManager.isMainManager" ,
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "serviceCode",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "parentID",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "orgRegisterNumber",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "orgRegisterDate",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "detailCode",
            ExcludeFromTable = true
        },
        new ColumnConfig
        {
            Key = "cardGroupFinancial.maxAmountPerYear",
            ExcludeFromTable = true
        }
    };
}
