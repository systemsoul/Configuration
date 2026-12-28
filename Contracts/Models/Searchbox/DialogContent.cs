using System.Collections.Generic;

namespace Configuration.Contracts.Models.Searchbox;

public sealed class DialogContent
{
    public string Title { get; init; } = default!;

    public string ComponentId { get; init; } = default!;

    public List<string>? DisplayField { get; init; }
}