namespace ScrubJay.Sandboxes.ConsoleApp.Utilities;

/// <summary>
/// Defines the coordinates of the upper left and lower right corners of a rectangle.
/// </summary>
/// <remarks>
/// This structure is used by console functions to specify rectangular areas of console screen buffers, where the coordinates specify the rows and columns of screen-buffer character cells.
/// </remarks>
/// <seealso href="https://learn.microsoft.com/en-us/windows/console/small-rect-str"/>
[StructLayout(LayoutKind.Sequential, Size = 8)]
public record struct RectI16
{
    /// <summary>
    /// The x-coordinate of the upper left corner of the rectangle.
    /// </summary>
    public short Left;
    
    /// <summary>
    /// The y-coordinate of the upper left corner of the rectangle.
    /// </summary>
    public short Top;
    
    /// <summary>
    /// The x-coordinate of the lower right corner of the rectangle.
    /// </summary>
    public short Right;
    
    /// <summary>
    /// The y-coordinate of the lower right corner of the rectangle.
    /// </summary>
    public short Bottom;

    public int Width => checked((short)(Right - Left));

    public int Height => checked((short)(Bottom - Top));

    public RectI16(short left, short top, short right, short bottom)
    {
        Left = left;
        Top = top;
        Right = right;
        Bottom = bottom;
    }

    public RectI16(PointI16 position, SizeI16 size)
    {
        Left = position.X;
        Top = position.Y;
        Right = checked((short)(Left + size.Width));
        Bottom = checked((short)(Top + size.Height));
    }

    public void Deconstruct(out short left, out short top, out short right, out short bottom)
    {
        left = Left;
        top = Top;
        right = Right;
        bottom = Bottom;
    }
}