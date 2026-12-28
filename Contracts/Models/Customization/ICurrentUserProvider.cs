namespace Intek_BackofficeConfig.Contracts.Models.Customization;

public interface ICurrentUserProvider
{
    string? GetUserId();
}