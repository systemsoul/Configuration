namespace Intek_BackofficeConfig.Contracts.Models.Searchbox;

public sealed class ButtonToggle
{
    public string Text { get; init; } = default!;

    public object? Value { get; init; }

    public bool Checked { get; init; }

    public bool? Disabled { get; init; }
}