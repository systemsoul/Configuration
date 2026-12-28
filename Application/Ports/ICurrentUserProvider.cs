namespace Configuration.Application.Ports;

public interface ICurrentUserProvider
{
    string? GetUserId();
}