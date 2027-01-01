using System.Globalization;
using ScrubJay.Math;
using ScrubJay.Text;
using ScrubJay.Text.Building;
using ScrubJay.Text.Parsing;
using NumberExtensions = ScrubJay.Extensions.NumberExtensions;

namespace ScrubJay.Geometry;

[PublicAPI]
[StructLayout(LayoutKind.Sequential, Pack = 0)]
public struct Size<N> :
    IIncrementOperators<Size<N>>,
    IDecrementOperators<Size<N>>,
    IUnaryPlusOperators<Size<N>, Size<N>>,
    IUnaryNegationOperators<Size<N>, Size<N>>,
    IAdditionOperators<Size<N>, Size<N>, Size<N>>,
    ISubtractionOperators<Size<N>, Size<N>, Size<N>>,
    IMultiplyOperators<Size<N>, Size<N>, Size<N>>,
    IDivisionOperators<Size<N>, Size<N>, Size<N>>,
    IModulusOperators<Size<N>, Size<N>, Size<N>>,
    IEqualityOperators<Size<N>, Size<N>, bool>,
    IComparisonOperators<Size<N>, Size<N>, bool>,
    IAdditiveIdentity<Size<N>, Size<N>>,
    IMultiplicativeIdentity<Size<N>, Size<N>>,
    IUtf8SpanParsable<Size<N>>,
    ISpanParsable<Size<N>>,
    IParsable<Size<N>>,
    IEquatable<Size<N>>,
    IComparable<Size<N>>,
    IComparable,
    IUtf8SpanFormattable,
    ISpanFormattable,
    IFormattable,
    INumber<Size<N>>
    where N : INumber<N>
{
#region static members

#region Unary Operators

    public static Size<N> operator +(Size<N> size)
        => new Size<N>(+size.Width, +size.Height);

    public static Size<N> operator -(Size<N> size)
        => new Size<N>(unchecked(-size.Width), unchecked(-size.Height));

    public static Size<N> operator checked -(Size<N> size)
        => new Size<N>(checked(-size.Width), checked(-size.Height));


    public static Size<N> operator ++(Size<N> size)
        => new Size<N>(unchecked(size.Width + N.One), unchecked(size.Height + N.One));

    public static Size<N> operator checked ++(Size<N> size)
        => new Size<N>(checked(size.Width + N.One), checked(size.Height + N.One));

    public static Size<N> operator --(Size<N> size)
        => new Size<N>(unchecked(size.Width - N.One), unchecked(size.Height - N.One));

    public static Size<N> operator checked --(Size<N> size)
        => new Size<N>(checked(size.Width - N.One), checked(size.Height - N.One));

#endregion

#region Binary Operators

    public static Size<N> operator +(Size<N> left, Size<N> right)
        => new(unchecked(left.Width + right.Width), unchecked(left.Height + right.Height));

    public static Size<N> operator checked +(Size<N> left, Size<N> right)
        => new(checked(left.Width + right.Width), checked(left.Height + right.Height));

    public static Size<N> operator +(Size<N> left, N right)
        => new(unchecked(left.Width + right), unchecked(left.Height + right));

    public static Size<N> operator checked +(Size<N> left, N right)
        => new(checked(left.Width + right), checked(left.Height + right));

    public static Size<N> operator -(Size<N> left, Size<N> right)
        => new(unchecked(left.Width - right.Width), unchecked(left.Height - right.Height));

    public static Size<N> operator checked -(Size<N> left, Size<N> right)
        => new(checked(left.Width - right.Width), checked(left.Height - right.Height));

    public static Size<N> operator -(Size<N> left, N right)
        => new(unchecked(left.Width - right), unchecked(left.Height - right));

    public static Size<N> operator checked -(Size<N> left, N right)
        => new(checked(left.Width - right), checked(left.Height - right));

    public static Size<N> operator *(Size<N> left, Size<N> right)
        => new(unchecked(left.Width * right.Width), unchecked(left.Height * right.Height));

    public static Size<N> operator checked *(Size<N> left, Size<N> right)
        => new(checked(left.Width * right.Width), checked(left.Height * right.Height));

    public static Size<N> operator *(Size<N> left, N right)
        => new(unchecked(left.Width * right), unchecked(left.Height * right));

    public static Size<N> operator checked *(Size<N> left, N right)
        => new(checked(left.Width * right), checked(left.Height * right));

    public static Size<N> operator /(Size<N> left, Size<N> right)
        => new(unchecked(left.Width / right.Width), unchecked(left.Height / right.Height));

    public static Size<N> operator checked /(Size<N> left, Size<N> right)
        => new(checked(left.Width / right.Width), checked(left.Height / right.Height));

    public static Size<N> operator /(Size<N> left, N right)
        => new(unchecked(left.Width / right), unchecked(left.Height / right));

    public static Size<N> operator checked /(Size<N> left, N right)
        => new(checked(left.Width / right), checked(left.Height / right));

    public static Size<N> operator %(Size<N> left, Size<N> right)
        => new(left.Width % right.Width, left.Height % right.Height);

    public static Size<N> operator %(Size<N> left, N right)
        => new(left.Width % right, left.Height % right);


    public static bool operator ==(Size<N> left, Size<N> right)
        => (left.Width == right.Width) && (left.Height == right.Height);

    public static bool operator !=(Size<N> left, Size<N> right)
        => (left.Width != right.Width) || (left.Height != right.Height);

    public static bool operator >(Size<N> left, Size<N> right)
        => (left.Width > right.Width) && (left.Height > right.Height);

    public static bool operator >=(Size<N> left, Size<N> right)
        => (left.Width >= right.Width) && (left.Height >= right.Height);

    public static bool operator <(Size<N> left, Size<N> right)
        => (left.Width < right.Width) && (left.Height < right.Height);

    public static bool operator <=(Size<N> left, Size<N> right)
        => (left.Width <= right.Width) && (left.Height <= right.Height);

#endregion
    
#region Properties

    public static Size<N> One => new Size<N>(N.One, N.One);

    public static Size<N> Zero => new Size<N>(N.Zero, N.Zero);

    public static Size<N> AdditiveIdentity => Zero;

    public static Size<N> MultiplicativeIdentity => One;

    public static int Radix => N.Radix;

#endregion

#region Methods

#region questions

    public static bool IsCanonical(Size<N> size) => N.IsCanonical(size.Width) && N.IsCanonical(size.Height);

    public static bool IsComplexNumber(Size<N> size) => N.IsComplexNumber(size.Width) || N.IsComplexNumber(size.Height);

    public static bool IsEvenInteger(Size<N> size) => N.IsEvenInteger(size.Width) && N.IsEvenInteger(size.Height);

    public static bool IsFinite(Size<N> size) => N.IsFinite(size.Width) && N.IsFinite(size.Height);

    public static bool IsImaginaryNumber(Size<N> size) => N.IsImaginaryNumber(size.Width) || N.IsImaginaryNumber(size.Height);

    public static bool IsInfinity(Size<N> size) => N.IsInfinity(size.Width) || N.IsInfinity(size.Height);

    public static bool IsInteger(Size<N> size) => N.IsInteger(size.Width) && N.IsInteger(size.Height);

    public static bool IsNaN(Size<N> size) => N.IsNaN(size.Width) || N.IsNaN(size.Height);

    public static bool IsNegative(Size<N> size) => N.IsNegative(size.Width) && N.IsNegative(size.Height);

    public static bool IsNegativeInfinity(Size<N> size) => N.IsNegativeInfinity(size.Width) || N.IsNegativeInfinity(size.Height);

    public static bool IsNormal(Size<N> size) => N.IsNormal(size.Width) && N.IsNormal(size.Height);

    public static bool IsOddInteger(Size<N> size) => N.IsOddInteger(size.Width) && N.IsOddInteger(size.Height);

    public static bool IsPositive(Size<N> size) => N.IsPositive(size.Width) && N.IsPositive(size.Height);

    public static bool IsPositiveInfinity(Size<N> size) => N.IsPositiveInfinity(size.Width) || N.IsPositiveInfinity(size.Height);

    public static bool IsRealNumber(Size<N> size) => N.IsRealNumber(size.Width) && N.IsRealNumber(size.Height);

    public static bool IsSubnormal(Size<N> size) => N.IsSubnormal(size.Width) || N.IsSubnormal(size.Height);

    public static bool IsZero(Size<N> size) => N.IsZero(size.Width) && N.IsZero(size.Height);

#endregion

#region limitations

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

#region Parsing

    public static Size<N> Parse(string str, IFormatProvider? provider = null)
        => TryParse(str, provider).OkOrThrow();

    public static bool TryParse([NotNullWhen(true)] string? str, IFormatProvider? provider, out Size<N> size)
        => TryParse(str, provider).IsOk(out size);

    public static Result<Size<N>, Exception> TryParse(string? str, IFormatProvider? provider = null)
    {
        if (str is null)
            return Ex.ArgNull(str);

        TextParser parser = new(str);
        parser.Match('[');
        parser.ParsePartial<N>(provider, out var width);
        parser.Match('x');
        parser.ParsePartial<N>(provider, out var height);
        parser.Match(']');

        return parser.CreateResult(new Size<N>(width, height));
    }

    public static Size<N> Parse(string str, NumberStyles style, IFormatProvider? provider = null)
        => TryParse(str, style, provider).OkOrThrow();

    public static bool TryParse([NotNullWhen(true)] string? str, NumberStyles style, IFormatProvider? provider, out Size<N> size)
        => TryParse(str, style, provider).IsOk(out size);

    public static Result<Size<N>, Exception> TryParse(string? str, NumberStyles style, IFormatProvider? provider = null)
    {
        if (str is null)
            return Ex.ArgNull(str);

        TextParser parser = new(str);
        parser.Match('[');
        parser.ParsePartial<N>(style, provider, out var width);
        parser.Match('x');
        parser.ParsePartial<N>(style, provider, out var height);
        parser.Match(']');

        return parser.CreateResult(new Size<N>(width, height));
    }

    public static Size<N> Parse(text txt, IFormatProvider? provider = null)
        => TryParse(txt, provider).OkOrThrow();

    public static bool TryParse(text txt, IFormatProvider? provider, out Size<N> size)
        => TryParse(txt, provider).IsOk(out size);

    public static Result<Size<N>, Exception> TryParse(scoped text txt, IFormatProvider? provider = null)
    {
        TextParser parser = new(txt);
        parser.Match('[');
        parser.ParsePartial<N>(provider, out var width);
        parser.Match('x');
        parser.ParsePartial<N>(provider, out var height);
        parser.Match(']');

        return parser.CreateResult(new Size<N>(width, height));
    }

    public static Size<N> Parse(text txt, NumberStyles style, IFormatProvider? provider = null)
        => TryParse(txt, style, provider).OkOrThrow();

    public static bool TryParse(text txt, NumberStyles style, IFormatProvider? provider, out Size<N> size)
        => TryParse(txt, style, provider).IsOk(out size);

    public static Result<Size<N>, Exception> TryParse(scoped text txt, NumberStyles style, IFormatProvider? provider = null)
    {
        TextParser parser = new(txt);
        parser.Match('[');
        parser.ParsePartial<N>(style, provider, out var width);
        parser.Match('x');
        parser.ParsePartial<N>(style, provider, out var height);
        parser.Match(']');

        return parser.CreateResult(new Size<N>(width, height));
    }

#endregion

#region Converting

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


    public static Size<N> Create<F>(
        Size<F> size,
        OverflowMode overflowMode = OverflowMode.Checked,
        MidpointRounding? midpointRounding = null,
        int? digits = null)
        where F : IFloatingPoint<F>
    {
        var x = NumberExtensions.FromFloat<N, F>(size.Width, overflowMode, midpointRounding, digits);
        var y = NumberExtensions.FromFloat<N, F>(size.Height, overflowMode, midpointRounding, digits);
        return new Size<N>(x, y);
    }

    public static Size<N> FromOrigin(N offset)
    {
        return new(offset, offset);
    }

    public static Size<N> Create(N x, N y) => new(x, y);
    public static Size<N> Create(Size<N> size) => new(size.Width, size.Height);
    public static Size<N> Create((N Width, N Height) size) => new(size.Width, size.Height);
    public static Size<N> Create(Tuple<N, N> size) => new(size.Item1, size.Item2);

    public static readonly Size<N> Empty = new Size<N>(N.Zero, N.Zero);

#endregion

#endregion


    /// <summary>
    /// The Width-coordinate.
    /// </summary>
    public N Width;

    /// <summary>
    /// The Height-coordinate.
    /// </summary>
    public N Height;

    public readonly bool IsEmpty => Width == N.Zero && Height == N.Zero;

#region Con(des)structors

    public Size(N x, N y)
    {
        Width = x;
        Height = y;
    }

    public readonly void Deconstruct(out N x, out N y)
    {
        x = Width;
        y = Height;
    }

#endregion

    public void Offset(N offset)
    {
        this.Width += offset;
        this.Height += offset;
    }

    public void Offset(N xOffset, N yOffset)
    {
        this.Width += xOffset;
        this.Height += yOffset;
    }

    public void Offset(Size<N> offset)
    {
        this.Width += offset.Width;
        this.Height += offset.Height;
    }

    public readonly Size<N> WithOffset(N offset) => new(Width + offset, Height + offset);

    public readonly Size<N> WithOffset(Size<N> offset) => new(Width + offset.Width, Height + offset.Height);

    public readonly Size<N> WithOffset(N xOffset, N yOffset) => new(Width + xOffset, Height + yOffset);

    public int CompareTo(Size<N> other)
    {
        // compare distance from 0,0
        unchecked
        {
            var dist = (Width * Width) + (Height * Height);
            var otherDist = (other.Width * other.Width) + (other.Height * other.Height);
            return dist.CompareTo(otherDist);
        }
    }

    public int CompareTo(object? obj)
    {
        if (obj is Size<N> size)
            return CompareTo(size);
        return 1;
    }

    public readonly bool Equals(Size<N> other) => other.Width == this.Width && other.Height == this.Height;

    public readonly override bool Equals([NotNullWhen(true)] object? obj)
        => obj is Size<N> size && Equals(size);

    public readonly override int GetHashCode() => HashCode.Combine(Width, Height);

    public readonly override string ToString() => $"({Width}, {Height})";

    public readonly string ToString(string? format, IFormatProvider? provider = null)
    {
        return TextBuilder.Rent
            .Append('(')
            .Format(Width, format, provider)
            .Append(", ")
            .Format(Height, format, provider)
            .Append(')')
            .ToStringAndDispose();
    }

    public readonly bool TryFormat(Span<char> destination, out int charsWritten, text format = default, IFormatProvider? provider = default)
    {
        return new TryFormatter(destination)
        {
            '(',
            { Width, format, provider },
            ", ",
            { Height, format, provider },
            ')',
        }.TryFormat(out charsWritten);
    }
}