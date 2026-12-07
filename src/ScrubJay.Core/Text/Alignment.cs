#pragma warning disable CA1008, CA1069

namespace ScrubJay.Text;

/// <summary>
/// Indicates the alignment of text within a space.
/// </summary>
[PublicAPI]
[Flags]
public enum Alignment
{
    Left = 0,
    Right = 1 << 0,
    Center = 1 << 1,

    CenterLeft = Center | Left,
    CenterRight = Center | Right,
}