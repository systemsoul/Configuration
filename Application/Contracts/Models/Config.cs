

namespace Intek_BackofficeConfig.Contracts.Models;

public sealed class Config
{
    public string ClientName { get; init; } = default!;
    public List<Module> Modules { get; init; } = new List<Module>();
    
}