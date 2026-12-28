namespace Intek_BackofficeConfig.Contracts.Models.Navigations;

public sealed class NavigationElement
{
    public string Title { get; init; } = default!;
    public string? Icon { get; init; }
    public string? Route { get; init; }
    
    public string Key  {get; init;}

    public string? Permission { get; set; }
    public List<string>? Permissions { get; init; }
    public List<NavigationElement>? Children { get; init; }
}