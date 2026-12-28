namespace ScrubJay.Sandboxes.ConsoleApp.Utilities;

/// <summary>
/// 
/// </summary>
/// <seealso href="https://learn.microsoft.com/en-us/windows/console/coord-str"/>
[StructLayout(LayoutKind.Sequential, Size = 4)]
public record struct PointI16
{
    public static PointI16 Zero => new PointI16(0, 0);

    public short X;
    public short Y;

    public PointI16(short x, short y)
    {
        X = x;
        Y = y;
    }

    public void Deconstruct(out short x, out short y)
    {
        x = X;
        y = Y;
    }
}

/// <summary>
/// 
/// </summary>
/// <seealso href="https://learn.microsoft.com/en-us/windows/console/coord-str"/>
[StructLayout(LayoutKind.Sequential, Size = 4)]
public record struct SizeI16
{
    public short Width;
    public short Height;

    public bool IsValid => Width > 0 && Height > 0;
    public int Area => Width * Height;

    public SizeI16(short width, short height)
    {
        Width = width;
        Height = height;
    }

    public void Deconstruct(out short width, out short height)
    {
        width = Width;
        height = Height;
    }
}