namespace Intek_BackofficeConfig.Application.Ports;

public interface ICurrentUserProvider
{
    string? GetUserId();
}