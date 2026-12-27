using Intek_BackofficeConfig.Application.Ports;
using Intek_BackofficeConfig.Contracts.Models.Customization;
using Microsoft.AspNetCore.Http;

namespace Intek_BackofficeConfig.Infrastructure.Services;

public sealed class CurrentUserProvider : ICurrentUserProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? GetUserId()
    {
        var user = _httpContextAccessor.HttpContext?.User;

        if (user?.Identity?.IsAuthenticated != true)
            return null;

        return user.FindFirst("id")?.Value
               ?? user.FindFirst("sub")?.Value;
    }
}