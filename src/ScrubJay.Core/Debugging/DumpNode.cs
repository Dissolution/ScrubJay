using ScrubJay.Collections;

namespace ScrubJay.Debugging;

public sealed record class DumpNode
{
    public DumpNode? Parent { get; init; }
    public View<DumpNode> Children { get; init; }

    public string? Name { get; init; }
    public Type? Type { get; init; }
    public string? Display { get; init; }
}