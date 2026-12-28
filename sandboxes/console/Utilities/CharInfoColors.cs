
using ScrubJay.Memory;

namespace ScrubJay.Sandboxes.ConsoleApp.Utilities;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct CharInfoColors : IEqualityOperators<CharInfoColors, CharInfoColors, bool>, IEquatable<CharInfoColors>
{
    public static bool operator ==(CharInfoColors left, CharInfoColors right) => left.Equals(right);
    public static bool operator !=(CharInfoColors left, CharInfoColors right) => !left.Equals(right);

    private byte _colors;

    public CharInfoColor ForegroundColor
    {
        get => (CharInfoColor)(_colors & 0b00001111);
        set => _colors = (byte)((_colors & 0b11110000) | (((byte)value) & 0b00001111));
    }

    public CharInfoColor BackgroundColor
    {
        get => (CharInfoColor)((_colors & 0b11110000) >> 4);
        set => _colors = (byte)((_colors & 0b00001111) | ((byte)value << 4));
    }

    internal CharInfoColors(byte colors)
    {
        _colors = colors;
    }

    public void Deconstruct(out CharInfoColor foregroundColor, out CharInfoColor backgroundColor)
    {
        foregroundColor = ForegroundColor;
        backgroundColor = BackgroundColor;
    }

    public bool Equals(CharInfoColors other) => _colors == other._colors;

    public override bool Equals([NotNullWhen(true)] object? obj) => obj is CharInfoColors charInfoColors && Equals(charInfoColors);

    public override int GetHashCode() => _colors;

    public override string ToString() => $"{ForegroundColor}/{BackgroundColor}";
}