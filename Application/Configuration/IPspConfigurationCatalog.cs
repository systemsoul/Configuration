using Configuration.Contracts.Models;

namespace Configuration.Application.Configuration;

/// <summary>
/// Application port for reading a PSP's configuration composition.
/// </summary>
public interface IPspConfigurationCatalog
{
    IReadOnlyList<PspDefinition> All { get; }

    PspDefinition Get(string clientCode);

    Config Build(string clientCode);
}
