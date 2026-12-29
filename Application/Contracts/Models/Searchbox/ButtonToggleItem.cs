namespace Intek_BackofficeConfig.Contracts.Models.Searchbox;

public sealed class ButtonToggleItem
{
    public IList<ButtonToggle> Items { get; init; } = new List<ButtonToggle>();
}

