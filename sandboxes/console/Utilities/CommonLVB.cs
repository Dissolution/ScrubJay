#pragma warning disable CA1008, CA1027, CA1028, CA1515

namespace ScrubJay.Sandboxes.ConsoleApp.Utilities;

[PublicAPI]
public enum CommonLVB : byte
{
    /// <summary>
    /// Leading byte.
    /// </summary>
    LeadingByte = 0b00000001,
    /// <summary>
    /// Trailing byte.
    /// </summary>
    TrailingByte = 0b00000010,
    /// <summary>
    /// Top horizontal.
    /// </summary>
    GridHorizontal = 0b00000100, // overline
    /// <summary>
    /// Left vertical.
    /// </summary>
    GridLVertical = 0b00001000, // leftline
    /// <summary>
    /// Right vertical.
    /// </summary>
    GridRVertical = 0b00010000, // rightline
    /// <summary>
    /// Reverse foreground and background attribute.
    /// </summary>
    ReverseVideo = 0b001000000,
    /// <summary>
    /// Underscore.
    /// </summary>
    Underscore = 0b010000000,   // underline
}