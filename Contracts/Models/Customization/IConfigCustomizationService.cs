namespace Intek_BackofficeConfig.Contracts.Models.Customization;

public interface IConfigCustomizationService
{
    void Customize(IEnumerable<Module> modules);
}