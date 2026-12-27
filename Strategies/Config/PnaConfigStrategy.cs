namespace Intek_BackofficeConfig.Strategies;

/// <summary>سازگار با ثبت DI فعلی؛ ترکیب PNA در کاتالوگ متمرکز است.</summary>
public sealed class PnaConfigStrategy : IClientConfigStrategy
{
    public string ClientName => "PNA";

    public Config Build() => PspConfigurationCatalog.Build(ClientName);
}
