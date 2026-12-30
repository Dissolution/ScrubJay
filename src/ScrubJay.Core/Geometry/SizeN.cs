using System.Drawing;
using System.Globalization;
using ScrubJay.Text;
using ScrubJay.Text.Building;
using ScrubJay.Text.Parsing;

namespace ScrubJay.Geometry;

[PublicAPI]
[StructLayout(LayoutKind.Sequential, Pack = 0)]
public struct Size<N> :
    INumberBase<Size<N>>,
    ITryNumberParsable<Size<N>>,
    ITryUtf8NumberParsable<Size<N>>
    where N : INumberBase<N>
{
#region static

#region operators

    public static explicit operator ValueTuple<N, N>(Size<N> size) => (size.Width, size.Height);
    public static explicit operator Size<N>(ValueTuple<N, N> tuple) => new(tuple.Item1, tuple.Item2);

    public static Size<N> operator +(Size<N> size) => new Size<N>(+size.Width, +size.Height);
    public static Size<N> operator -(Size<N> size) => new Size<N>(-size.Width, -size.Height);

    public static Size<N> operator ++(Size<N> size) => new Size<N>(size.Width + N.One, size.Height + N.One);
    public static Size<N> operator --(Size<N> size) => new Size<N>(size.Width - N.One, size.Height - N.One);


    public static bool operator ==(Size<N> left, Size<N> right) => left.Width == right.Width && left.Height == right.Height;
    public static bool operator !=(Size<N> left, Size<N> right) => left.Width != right.Width || left.Height != right.Height;

    public static Size<N> operator +(Size<N> size, N offset)
        => new(size.Width + offset, size.Height + offset);

    public static Size<N> operator +(Size<N> size, Size<N> offsetSize)
        => new(size.Width + offsetSize.Width, size.Height + offsetSize.Height);

    public static Size<N> operator -(Size<N> size, N offset)
        => new(size.Width - offset, size.Height - offset);

    public static Size<N> operator -(Size<N> size, Size<N> offsetSize)
        => new(size.Width - offsetSize.Width, size.Height - offsetSize.Height);

    public static Size<N> operator *(Size<N> size, N offset)
        => new Size<N>(size.Width * offset, size.Height * offset);

    public static Size<N> operator *(Size<N> size, Size<N> offsetSize)
        => new Size<N>(size.Width * offsetSize.Width, size.Height * offsetSize.Height);

    public static Size<N> operator /(Size<N> size, N offset)
        => new Size<N>(size.Width / offset, size.Height / offset);

    public static Size<N> operator /(Size<N> size, Size<N> offsetSize)
        => new Size<N>(size.Width / offsetSize.Width, size.Height / offsetSize.Height);

#endregion

#region (Try)Parse

    public static Size<N> Parse(string str, IFormatProvider? provider = null)
        => TryParse(str, provider).OkOrThrow();

    public static Size<N> Parse(string str, NumberStyles numberStyle, IFormatProvider? provider = null)
        => TryParse(str, numberStyle, provider).OkOrThrow();

    public static bool TryParse([NotNullWhen(true)] string? str, IFormatProvider? provider, out Size<N> size)
        => TryParse(str.AsSpan(), provider).IsOk(out size);

    public static bool TryParse([NotNullWhen(true)] string? str, NumberStyles numberStyle, IFormatProvider? provider, out Size<N> size)
        => TryParse(str.AsSpan(), numberStyle, provider).IsOk(out size);

    public static Result<Size<N>, Exception> TryParse(text txt, IFormatProvider? provider = default)
    {
        TextParser parser = new(txt);

        parser.Match('[');
        parser.ParsePartial<N>(provider, out var width);
        parser.Match('x');
        parser.ParsePartial<N>(provider, out var height);
        parser.Match(']');
        parser.MustBeAtEnd();

        return parser.CreateResult(new Size<N>(width, height));
    }

    public static Size<N> Parse(text txt, NumberStyles numberStyle, IFormatProvider? provider = null)
        => TryParse(txt, numberStyle, provider).OkOrThrow();

    public static bool TryParse(text txt, NumberStyles numberStyle, IFormatProvider? provider, out Size<N> size)
        => TryParse(txt, numberStyle, provider).IsOk(out size);

    public static Result<Size<N>, Exception> TryParse(text txt, NumberStyles numberStyle, IFormatProvider? provider = null)
    {
        TextParser parser = new(txt);

        parser.Match('[');
        parser.ParsePartial<N>(numberStyle, provider, out var width);
        parser.Match('x');
        parser.ParsePartial<N>(numberStyle, provider, out var height);
        parser.Match(']');
        parser.MustBeAtEnd();

        return parser.CreateResult(new Size<N>(width, height));
    }

    public static Size<N> Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider = null)
        => TryParse(utf8Text, provider).OkOrThrow();

    public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out Size<N> size)
        => TryParse(utf8Text, provider).IsOk(out size);

    public static Result<Size<N>, Exception> TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider = default)
    {
        ByteParser parser = new(utf8Text);

        parser.MatchAscii('[');
        parser.ParsePartial<N>(provider, out var width);
        parser.MatchAscii('x');
        parser.ParsePartial<N>(provider, out var height);
        parser.MatchAscii(']');
        parser.MustBeAtEnd();

        return parser.CreateResult(new Size<N>(width, height));
    }

    public static Size<N> Parse(ReadOnlySpan<byte> utf8Text, NumberStyles numberStyle, IFormatProvider? provider = null)
        => TryParse(utf8Text, numberStyle, provider).OkOrThrow();

    public static bool TryParse(ReadOnlySpan<byte> utf8Text, NumberStyles numberStyle, IFormatProvider? provider, out Size<N> size)
        => TryParse(utf8Text, numberStyle, provider).IsOk(out size);

    public static Result<Size<N>, Exception> TryParse(ReadOnlySpan<byte> utf8Text, NumberStyles numberStyle, IFormatProvider? provider = default)
    {
        ByteParser parser = new(utf8Text);

        parser.MatchAscii('[');
        parser.ParsePartial<N>(numberStyle, provider, out var width);
        parser.MatchAscii('x');
        parser.ParsePartial<N>(numberStyle, provider, out var height);
        parser.MatchAscii(']');
        parser.MustBeAtEnd();

        return parser.CreateResult(new Size<N>(width, height));
    }

#endregion

#region TryConvert(To|From)*

    public static bool TryConvertFromChecked<TOther>(TOther value, out Size<N> size)
        where TOther : INumberBase<TOther>
    {
        size = default;
        return false;
    }

    public static bool TryConvertFromSaturating<TOther>(TOther value, out Size<N> size)
        where TOther : INumberBase<TOther>
    {
        size = default;
        return false;
    }

    public static bool TryConvertFromTruncating<TOther>(TOther value, out Size<N> size)
        where TOther : INumberBase<TOther>
    {
        size = default;
        return false;
    }

    public static bool TryConvertToChecked<TOther>(Size<N> size, [MaybeNullWhen(false)] out TOther result)
        where TOther : INumberBase<TOther>
    {
        result = default;
        return false;
    }

    public static bool TryConvertToSaturating<TOther>(Size<N> size, [MaybeNullWhen(false)] out TOther result)
        where TOther : INumberBase<TOther>
    {
        result = default;
        return false;
    }

    public static bool TryConvertToTruncating<TOther>(Size<N> size, [MaybeNullWhen(false)] out TOther result)
        where TOther : INumberBase<TOther>
    {
        result = default;
        return false;
    }

#endregion

#region other INumberBase*

    public static Size<N> One => new Size<N>(N.One, N.One);

    public static Size<N> Zero => new Size<N>(N.Zero, N.Zero);

    public static Size<N> AdditiveIdentity => Zero;

    public static Size<N> MultiplicativeIdentity => One;

    public static int Radix => N.Radix;


    public static bool IsCanonical(Size<N> size) => N.IsCanonical(size.Width) && N.IsCanonical(size.Height);

    public static bool IsComplexNumber(Size<N> size) => N.IsComplexNumber(size.Width) || N.IsComplexNumber(size.Height);

    public static bool IsEvenInteger(Size<N> size) => N.IsEvenInteger(size.Width) && N.IsEvenInteger(size.Height);

    public static bool IsFinite(Size<N> size) => N.IsFinite(size.Width) && N.IsFinite(size.Height);

    public static bool IsImaginaryNumber(Size<N> size) => N.IsImaginaryNumber(size.Width) || N.IsImaginaryNumber(size.Height);

    public static bool IsInfinity(Size<N> size) => N.IsInfinity(size.Width) || N.IsInfinity(size.Height);

    public static bool IsInteger(Size<N> size) => N.IsInteger(size.Width) && N.IsInteger(size.Height);

    public static bool IsNaN(Size<N> size) => N.IsNaN(size.Width) || N.IsNegative(size.Height);

    public static bool IsNegative(Size<N> size) => N.IsNegative(size.Width) && N.IsNegative(size.Height);

    public static bool IsNegativeInfinity(Size<N> size) => N.IsNegativeInfinity(size.Width) || N.IsNegativeInfinity(size.Height);

    public static bool IsNormal(Size<N> size) => N.IsNormal(size.Width) && N.IsNormal(size.Height);

    public static bool IsOddInteger(Size<N> size) => N.IsOddInteger(size.Width) && N.IsOddInteger(size.Height);

    public static bool IsPositive(Size<N> size) => N.IsPositive(size.Width) && N.IsPositive(size.Height);

    public static bool IsPositiveInfinity(Size<N> size) => N.IsPositiveInfinity(size.Width) || N.IsPositiveInfinity(size.Height);

    public static bool IsRealNumber(Size<N> size) => N.IsRealNumber(size.Width) && N.IsRealNumber(size.Height);

    public static bool IsSubnormal(Size<N> size) => N.IsSubnormal(size.Width) || N.IsSubnormal(size.Height);

    public static bool IsZero(Size<N> size) => N.IsZero(size.Width) && N.IsZero(size.Height);


    public static Size<N> Abs(Size<N> size) => new Size<N>(N.Abs(size.Width), N.Abs(size.Height));

    public static Size<N> MaxMagnitude(Size<N> left, Size<N> right)
        => new(N.MaxMagnitude(left.Width, right.Width), N.MaxMagnitude(left.Height, right.Height));

    public static Size<N> MaxMagnitudeNumber(Size<N> left, Size<N> right)
        => new(N.MaxMagnitudeNumber(left.Width, right.Width), N.MaxMagnitudeNumber(left.Height, right.Height));

    public static Size<N> MinMagnitude(Size<N> left, Size<N> right)
        => new(N.MinMagnitude(left.Width, right.Width), N.MinMagnitude(left.Height, right.Height));

    public static Size<N> MinMagnitudeNumber(Size<N> left, Size<N> right)
        => new(N.MinMagnitudeNumber(left.Width, right.Width), N.MinMagnitudeNumber(left.Height, right.Height));

#endregion

#region Create

    public static Size<N> Ceiling<F>(Size<F> size)
        where F : IFloatingPoint<F>
    {
        var x = N.CreateChecked(F.Ceiling(size.Width));
        var y = N.CreateChecked(F.Ceiling(size.Height));
        return new(x, y);
    }

    public static Size<N> Floor<F>(Size<F> size)
        where F : IFloatingPoint<F>
    {
        var x = N.CreateChecked(F.Floor(size.Width));
        var y = N.CreateChecked(F.Floor(size.Height));
        return new(x, y);
    }

    public static Size<N> Truncate<F>(Size<F> size)
        where F : IFloatingPoint<F>
    {
        var x = N.CreateTruncating(F.Truncate(size.Width));
        var y = N.CreateTruncating(F.Truncate(size.Height));
        return new(x, y);
    }

    public static Size<N> Round<F>(Size<F> size)
        where F : IFloatingPoint<F>
    {
        var x = N.CreateChecked(F.Round(size.Width));
        var y = N.CreateChecked(F.Round(size.Height));
        return new(x, y);
    }

    public static Size<N> Round<F>(Size<F> size, int digits)
        where F : IFloatingPoint<F>
    {
        var x = N.CreateChecked(F.Round(size.Width, digits));
        var y = N.CreateChecked(F.Round(size.Height, digits));
        return new(x, y);
    }

    public static Size<N> Round<F>(Size<F> size, MidpointRounding midpointRounding)
        where F : IFloatingPoint<F>
    {
        var x = N.CreateChecked(F.Round(size.Width, midpointRounding));
        var y = N.CreateChecked(F.Round(size.Height, midpointRounding));
        return new(x, y);
    }

    public static Size<N> Round<F>(Size<F> size, int digits, MidpointRounding midpointRounding)
        where F : IFloatingPoint<F>
    {
        var x = N.CreateChecked(F.Round(size.Width, digits, midpointRounding));
        var y = N.CreateChecked(F.Round(size.Height, digits, midpointRounding));
        return new(x, y);
    }

    public static Size<N> FromOrigin(N offset)
    {
        return new(offset, offset);
    }

    public static Size<N> Create(N x, N y) => new(x, y);
    public static Size<N> Create(Size<N> size) => new(size.Width, size.Height);
    public static Size<N> Create((N Width, N Height) size) => new(size.Width, size.Height);
    public static Size<N> Create(Tuple<N, N> size) => new(size.Item1, size.Item2);

#endregion

    public static readonly Size<N> Empty = new Size<N>(N.Zero, N.Zero);

#endregion

    /// <summary>
    /// The Width.
    /// </summary>
    public N Width;

    /// <summary>
    /// The Height.
    /// </summary>
    public N Height;

    public readonly bool IsEmpty => Width == N.Zero && Height == N.Zero;

    public readonly N Area => Width * Height;

#region Con(des)structors

    public Size(N width, N height)
    {
        Width = width;
        Height = height;
    }

    public readonly void Deconstruct(out N width, out N height)
    {
        width = Width;
        height = Height;
    }

#endregion

    public void Offset(N offset)
    {
        this.Width += offset;
        this.Height += offset;
    }

    public void Offset(N widthOffset, N heightOffset)
    {
        this.Width += widthOffset;
        this.Height += heightOffset;
    }

    public void Offset(Size<N> offset)
    {
        this.Width += offset.Width;
        this.Height += offset.Height;
    }

    public readonly Size<N> WithOffset(N offset) => new(Width + offset, Height + offset);

    public readonly Size<N> WithOffset(Size<N> offset) => new(Width + offset.Width, Height + offset.Height);

    public readonly Size<N> WithOffset(N xOffset, N yOffset) => new(Width + xOffset, Height + yOffset);

    public readonly bool Equals(Size<N> other) => other.Width == this.Width && other.Height == this.Height;

    public readonly override bool Equals([NotNullWhen(true)] object? obj)
        => obj is Size<N> size && Equals(size);

    public readonly override int GetHashCode() => HashCode.Combine(Width, Height);

    public readonly override string ToString() => $"[{Width}x{Height}]";

    public readonly string ToString(string? format, IFormatProvider? provider = null)
    {
        return TextBuilder.Rent
            .Append('[')
            .Format(Width, format, provider)
            .Append('x')
            .Format(Height, format, provider)
            .Append(']')
            .ToStringAndDispose();
    }

    public readonly bool TryFormat(Span<char> destination, out int charsWritten, text format = default, IFormatProvider? provider = default)
    {
        return new TryFormatter(destination)
        {
            '[',
            { Width, format, provider },
            'x',
            { Height, format, provider },
            ']',
        }.TryFormat(out charsWritten);
    }
}