namespace Intek_BackofficeConfig.Contracts.Strategies;

public interface IClientConfigStrategy
{
    string ClientName { get; }
    Config Build();
}
