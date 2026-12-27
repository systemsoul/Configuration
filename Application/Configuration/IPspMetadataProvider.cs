using Intek_BackofficeConfig.Domain;

namespace Intek_BackofficeConfig.Application.Configuration;

/// <summary>
/// Provides PSP/service metadata without exposing an infrastructure registry
/// to the application layer.
/// </summary>
public interface IPspMetadataProvider
{
    bool TryGetPsp(string code, out Psp? psp);

    bool TryGetService(string pspCode, string code, out Service? service);

    string ResolveServiceKey(string pspCode, string moduleName);
}
