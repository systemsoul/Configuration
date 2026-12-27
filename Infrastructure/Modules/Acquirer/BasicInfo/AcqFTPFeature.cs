namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.BasicInfo;

public static class AcqFTPFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:FTP",
            Enabled = true,
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig()
            {
                Type = "simple",
                Elements =
                {
                    new FormField()

                        { Key = "formKey", Validators = new List<Validator>() { new RequiredValidator() } },
                    new FormField()

                        { Key = "protocol", Validators = new List<Validator>() { new RequiredValidator() } },
                    new FormField()

                        { Key = "port", Validators = new List<Validator>() { new RequiredValidator() } },
                    new FormField()

                        { Key = "filePath", Validators = new List<Validator>() { new RequiredValidator() } },

                    new FormField
                        { Key = "FTPAddress", Validators = new List<Validator>() { new RequiredValidator() } },
                    new FormField
                        { Key = "FTPUserName", Validators = new List<Validator>() { new RequiredValidator() } },
                    new FormField
                    {
                        Key = "FTPPassword",
                        Validators = new List<Validator>() { new RequiredValidator() }
                    },
                    new FormField
                    {
                        Key = "FTPConfirmPassword",
                        Validators = new List<Validator>()
                        {
                            new RequiredValidator(),
                            new MatchFieldValidator
                                { Field = "FTPPassword", ErrorMessage = "رمز عبور و تکرار آن یکسان نیستند" }
                        }
                    },
                    new FormField
                        { Key = "FTPFaraAddress", Validators = new List<Validator>() { new RequiredValidator() } },
                }
            }
        };
    }

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "protocol",
            DisplayName = "پروتکل",
        },
        new ColumnConfig
        {
            Key = "port",
            DisplayName = "پورت",
        },
        new ColumnConfig
        {
            Key = "filePath",
            DisplayName = "مسیر فایل",
        },
        new ColumnConfig
        {
            Key = "FTPUserName",
            DisplayName = "نام کاربری",
        },
        new ColumnConfig
        {
            Key = "FTPPassword",
            DisplayName = "رمز عبور",
        },
        new ColumnConfig
        {
            Key = "FTPFaraAddress",
            DisplayName = "آدرس فارا",
        },new ColumnConfig
        {
            Key = "formKey",
            DisplayName = "نوع فرم",
        },
    };
}