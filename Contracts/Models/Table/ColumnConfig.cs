namespace Intek_BackofficeConfig.Contracts.Models.Table;

public sealed class ColumnConfig
{
    public string Key { get; init; } = default!;

    public string Type { get; init; } = "string";

    public string? DisplayName { get; init; }

    public bool Sortable { get; init; } = false;

    public string? Pipe { get; init; } = null;

    public string? Direction { get; init; }

    public bool? Visibility { get; init; } = true;

    public int? Sort { get; init; } = null;

    public bool? ExcludeFromTable { get; init; } = false;
}
