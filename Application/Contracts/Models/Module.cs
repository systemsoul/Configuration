namespace Intek_BackofficeConfig.Contracts.Models;

public sealed class Module
{
    public string ModuleName { get; init; } = default!;
    public bool Enabled { get; init; }
    public IList<Feature> Features { get; init; } = new List<Feature>();
   
}
