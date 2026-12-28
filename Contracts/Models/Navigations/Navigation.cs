namespace Intek_BackofficeConfig.Contracts.Models.Navigations;

public class Navigation
{
    public string? ClientName { get; init; } = default!;
    
    public List<NavigationModule>  Modules { get; init; }
}