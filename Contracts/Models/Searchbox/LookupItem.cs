namespace Configuration.Contracts.Models.Searchbox;

public sealed class LookupItem
{
    public string SourceKey { get; init; } = default!;

    public bool Multiple { get; init; } = false;
}