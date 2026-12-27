using Intek_BackofficeConfig.Contracts.Models;

namespace Intek_BackofficeConfig.Application.Ports;

public interface IConfigCustomizationService
{
    void Customize(IEnumerable<Module> modules);
}