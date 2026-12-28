using ScrubJay.Text.Building;

namespace ScrubJay.Sandboxes.ConsoleApp.Utilities;

/// <summary>
/// Specifies a Unicode or ANSI character and its attributes. This structure is used by console functions to read from and write to a console screen buffer.
/// </summary>
/// <seealso href="https://learn.microsoft.com/en-us/windows/console/char-info-str"/>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public struct CharInfo : IEqualityOperators<CharInfo, CharInfo, bool>, IEquatable<CharInfo>
{
    public static bool operator ==(CharInfo left, CharInfo right) => left.Equals(right);
    public static bool operator !=(CharInfo left, CharInfo right) => !left.Equals(right);

    /// <summary>
    /// Unicode character of a screen buffer character cell.
    /// </summary>
    [FieldOffset(0)]
    public char UnicodeChar;

    /// <summary>
    /// ANSI character of a screen buffer character cell.
    /// </summary>
    [FieldOffset(0)]
    public byte AsciiChar;

    /// <summary>
    /// The character attributes.
    /// </summary>
    [FieldOffset(2)]
    public CharInfoAttributes Attributes;

    [FieldOffset(2)]
    public CharInfoColors Colors;
    
    [FieldOffset(3)]
    public CommonLVB LVB;

    public bool IsValidAscii
    {
        get
        {
            return (((ushort)UnicodeChar) & 0b11111111_10000000) == 0;
        }
    }

    public CharInfoColor ForeColor
    {
        get => Colors.ForegroundColor;
        set => Colors.ForegroundColor = value;
    }

    public CharInfoColor BackColor
    {
        get => Colors.BackgroundColor;
        set => Colors.BackgroundColor = value;
    }

    public CharInfo()
    {
    }

    public CharInfo(char unicodeChar)
    {
        UnicodeChar = unicodeChar;
    }

    public CharInfo(byte asciiChar)
    {
        AsciiChar = asciiChar;
    }

    public CharInfo(char ch, CharInfoColor forecolor, CharInfoColor backcolor)
    {
        UnicodeChar = ch;
        Colors.ForegroundColor = forecolor;
        Colors.BackgroundColor = backcolor;
    }

    public bool Equals(CharInfo other) => UnicodeChar == other.UnicodeChar && Attributes == other.Attributes;

    public override bool Equals([NotNullWhen(true)] object? obj) => obj is CharInfo charInfo && Equals(charInfo);

    public override int GetHashCode() => Unsafe.BitCast<CharInfo, int>(this);

    public override string ToString()
    {
        using var text = TextBuilder.Rent;
        
        if (IsValidAscii)
        {
            text.Append('\'')
                .Append((char)AsciiChar)
                .Append('\'');
        }
        else
        {
            text.Append('"')
                .Append(UnicodeChar)
                .Append('"');
        }

        text.Append(' ');

        text.Append(Attributes);

        return text.ToString();
    }
}