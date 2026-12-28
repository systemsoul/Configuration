using Configuration.Contracts.Models;

namespace Configuration.Application.Ports;

public interface IConfigCustomizationService
{
    void Customize(IEnumerable<Module> modules);
}