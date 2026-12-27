namespace Intek_BackofficeConfig.Strategies;

/// <summary>سازگار با ثبت DI فعلی؛ ترکیب BNPLPna در کاتالوگ متمرکز است.</summary>
public sealed class BNPLPnaConfigStrategy : IClientConfigStrategy
{
    public string ClientName => "BNPLPna";

    public Config Build() => PspConfigurationCatalog.Build(ClientName);
}