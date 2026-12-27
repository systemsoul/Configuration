namespace Intek_BackofficeConfig.Strategies;

/// <summary>سازگار با ثبت DI فعلی؛ ترکیب Refah در کاتالوگ متمرکز است.</summary>
public sealed class RefahConfigStrategy : IClientConfigStrategy
{
    public string ClientName => "Refah";

    public Config Build() => PspConfigurationCatalog.Build(ClientName);
}