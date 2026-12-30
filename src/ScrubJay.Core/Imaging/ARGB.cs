namespace ScrubJay.Imaging;

/// <seealso cref="System.Drawing.Color"/>
[StructLayout(LayoutKind.Explicit, Size = 4, Pack = 0)]
public readonly struct ARGB : IAlphaRGBColor<ARGB>
{
    public static bool operator ==(ARGB left, ARGB right) => left.Value == right.Value;
    public static bool operator !=(ARGB left, ARGB right) => left.Value != right.Value;

    public static ARGB FromRGB(byte red, byte green, byte blue)
        => new(alpha: 0, red: red, green: green, blue: blue);

    public static ARGB FromARGB(byte alpha, byte red, byte green, byte blue)
        => new(alpha: alpha, red: red, green: green, blue: blue);

    [FieldOffset(0)]
    public readonly byte B;
    [FieldOffset(1)]
    public readonly byte G;
    [FieldOffset(2)]
    public readonly byte R;
    [FieldOffset(3)]
    public readonly byte A;

    [FieldOffset(0)]
    internal readonly uint Value;

    byte IRGBColor.Blue => B;
    byte IRGBColor.Green => G;
    byte IRGBColor.Red => R;
    byte IAlphaRGBColor.Alpha => A;


    public ARGB(byte alpha, byte red, byte green, byte blue)
    {
        B = blue;
        G = green;
        R = red;
        A = alpha;
    }

    public ARGB(uint value)
    {
        Value = value;
    }

    public uint AsU32() => Value;

    public int AsI32() => (int)Value;

    public bool Equals(ARGB other) => other.Value == Value;

    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        if (obj is IAlphaRGBColor argb)
            return argb.AsU32() == Value;
        if (obj is IRGBColor rgb)
            return rgb.Red == R && rgb.Green == G && rgb.Blue == B;
        return false;
    }

    public override int GetHashCode() => (int)Value;

    public string ToString(string? format, IFormatProvider? provider = null)
    {
        return format switch
        {
            "x" => $"0x{Value:x8}",
            "X" => $"0x{Value:X8}",
            "v" or "V" => Value.ToString(),
            _ => ToString(),
        };
    }

    public override string ToString() => $"[A:{A}, R:{R}, G:{G}, B:{B}]";
}