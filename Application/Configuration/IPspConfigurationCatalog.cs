using Intek_BackofficeConfig.Contracts.Models;

namespace Intek_BackofficeConfig.Application.Configuration;

/// <summary>
/// Application port for reading a PSP's configuration composition.
/// </summary>
public interface IPspConfigurationCatalog
{
    IReadOnlyList<PspDefinition> All { get; }

    PspDefinition Get(string clientCode);

    Config Build(string clientCode);
}
