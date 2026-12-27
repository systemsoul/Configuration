namespace Intek_BackofficeConfig.Strategies;

/// <summary>سازگار با ثبت DI فعلی؛ ترکیب PEC در کاتالوگ متمرکز است.</summary>
public sealed class PecConfigStrategy : IClientConfigStrategy
{
    public string ClientName => "PEC";

    public Config Build() => PspConfigurationCatalog.Build(ClientName);
}
