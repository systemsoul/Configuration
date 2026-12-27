namespace Intek_BackofficeConfig.Strategies;

/// <summary>سازگار با ثبت DI فعلی؛ ترکیب IranKish در کاتالوگ متمرکز است.</summary>
public sealed class IranKishConfigStrategy : IClientConfigStrategy
{
    public string ClientName => "IRANKISH";

    public Config Build() => PspConfigurationCatalog.Build(ClientName);
}