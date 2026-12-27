//namespace Intek_BackofficeConfig.Infrastructure.Modules.Issuer.CardOperation;

//public static class TestFeature
//{
//    public static Feature Create()
//    {
//        return new Feature
//        {
//            FeatureName = "Test",
//            Enabled = true,
//            FormConfig = new FormConfig
//            {
//                Type = "group",
//                Elements = new()
//                {
//                  new FormGroupConfig("individualCustomerInfo", "اطلاعات مشتری فردی", new List<FormElement>
//                    {
//                        new FormField { Key = "persianFirstName", Label = "نام فارسی", DefaultValue = null, Validators = new() { new RequiredValidator() } },
//                        new FormField { Key = "persianLastName", Label = "نام خانوادگی فارسی", DefaultValue = null, Validators = new() { new RequiredValidator() } },
//                        new FormField { Key = "latinFirstName", Label = "نام لاتین", DefaultValue = null, Validators = new() { new RequiredValidator() } },
//                        new FormField { Key = "latinLastName", Label = "نام خانوادگی لاتین", DefaultValue = null, Validators = new() { new RequiredValidator() } },
//                        new FormField { Key = "fatherName", Label = "نام پدر", DefaultValue = null, Validators = new() { new RequiredValidator() } },
//                        new FormField { Key = "genderType", Label = "جنسیت", DefaultValue = null, Validators = new() { new RequiredValidator() } },
//                        new FormField { Key = "birthDate", Label = "تاریخ تولد", DefaultValue = null, Validators = new() { new RequiredValidator() } },
//                        new FormField { Key = "birthCertificateNumber", Label = "شماره شناسنامه", DefaultValue = null, Validators = null },
//                        new FormField { Key = "birthCertificateSerial", Label = "سریال شناسنامه", DefaultValue = null, Validators = null },
//                        new FormField { Key = "birthCountryId", Label = "کشور تولد", DefaultValue = null, Validators = null },
//                        new FormField { Key = "birthProvinceId", Label = "استان تولد", DefaultValue = null, Validators = null },
//                        new FormField { Key = "birthCityId", Label = "شهر تولد", DefaultValue = null, Validators = null },
//                        new FormField { Key = "passportNumber", Label = "شماره پاسپورت", DefaultValue = null, Validators = null },
//                        new FormField { Key = "passportExpirationDate", Label = "تاریخ انقضای پاسپورت", DefaultValue = null, Validators = null },
//                        new FormField { Key = "nationalCode", Label = "کد ملی", DefaultValue = null, Validators = null }
//                    }),

//                    // individualCustomerAddress Group
//                    new FormGroupConfig("individualCustomerAddress", "آدرس مشتری فردی", new List<FormElement>
//                    {
//                        new FormField { Key = "phoneNumber", Label = "شماره تلفن", DefaultValue = null, Validators = null },
//                        new FormField { Key = "mobileNumber", Label = "شماره موبایل", DefaultValue = null, Validators = new Dictionary<string, object> { ["required"] = true, } },
//                        new FormField { Key = "email", Label = "ایمیل", DefaultValue = null, Validators = null },
//                        new FormField { Key = "postalCode", Label = "کد پستی", DefaultValue = null, Validators = null },
//                        new FormField { Key = "address", Label = "آدرس", DefaultValue = null, Validators = null }
//                    }),

//                    // individualCustomerAdditionalInfo Group
//                    new FormGroupConfig("individualCustomerAdditionalInfo", "اطلاعات اضافی مشتری", new List<FormElement>
//                    {
//                        new FormField { Key = "isActive", Label = "فعال", DefaultValue = false, Validators = null },
//                        new FormField { Key = "description", Label = "توضیحات", DefaultValue = null, Validators = null }
//                    }),

//                    // customerId Group
//                    new FormGroupConfig("customerId", "شناسه مشتری", new List<FormElement>
//                    {
//                        new FormField { Key = "id", Label = "شناسه", DefaultValue = false, Validators = null }
//                    }),

//                   new FormField
//                    {
//                        Key = "username",
//                        Label = "نام کاربری",
//                        DefaultValue = "",
//                        Validators = new Dictionary<string, object>
//                        {
//                            ["required"] = true,
//                            ["minLength"] = 8,
//                            ["maxLength"] = 20,
//                            ["email"] = true
//                        }
//                    }
//                }
//            }
//        };
//    }
//}
