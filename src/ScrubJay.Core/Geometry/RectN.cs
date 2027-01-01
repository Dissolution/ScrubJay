using System.Globalization;
using ScrubJay.Math;
using ScrubJay.Text;
using ScrubJay.Text.Building;
using ScrubJay.Text.Parsing;
using NumberExtensions = ScrubJay.Extensions.NumberExtensions;

namespace ScrubJay.Geometry;

[PublicAPI]
[StructLayout(LayoutKind.Sequential, Pack = 0)]
public struct Rectangle<N> :
    IIncrementOperators<Rectangle<N>>,
    IDecrementOperators<Rectangle<N>>,
    IUnaryPlusOperators<Rectangle<N>, Rectangle<N>>,
    IUnaryNegationOperators<Rectangle<N>, Rectangle<N>>,
    IAdditionOperators<Rectangle<N>, Rectangle<N>, Rectangle<N>>,
    ISubtractionOperators<Rectangle<N>, Rectangle<N>, Rectangle<N>>,
    IMultiplyOperators<Rectangle<N>, Rectangle<N>, Rectangle<N>>,
    IDivisionOperators<Rectangle<N>, Rectangle<N>, Rectangle<N>>,
    IModulusOperators<Rectangle<N>, Rectangle<N>, Rectangle<N>>,
    IEqualityOperators<Rectangle<N>, Rectangle<N>, bool>,
    IAdditiveIdentity<Rectangle<N>, Rectangle<N>>,
    IMultiplicativeIdentity<Rectangle<N>, Rectangle<N>>,
    IUtf8SpanParsable<Rectangle<N>>,
    ISpanParsable<Rectangle<N>>,
    IParsable<Rectangle<N>>,
    IEquatable<Rectangle<N>>,
    IUtf8SpanFormattable,
    ISpanFormattable,
    IFormattable,
    INumberBase<Rectangle<N>>
    where N : INumber<N>
{
#region static members

#region Unary Operators

    public static Rectangle<N> operator +(Rectangle<N> rect)
        => new Rectangle<N>(+rect.Location, +rect.Size);

    public static Rectangle<N> operator -(Rectangle<N> rect)
        => new Rectangle<N>(unchecked(-rect.Location), unchecked(-rect.Size));

    public static Rectangle<N> operator checked -(Rectangle<N> rect)
        => new Rectangle<N>(checked(-rect.Location), checked(-rect.Size));


    public static Rectangle<N> operator ++(Rectangle<N> rect)
        => new Rectangle<N>(unchecked(rect.Location + N.One), unchecked(rect.Size + N.One));

    public static Rectangle<N> operator checked ++(Rectangle<N> rect)
        => new Rectangle<N>(checked(rect.Location + N.One), checked(rect.Size + N.One));

    public static Rectangle<N> operator --(Rectangle<N> rect)
        => new Rectangle<N>(unchecked(rect.Location - N.One), unchecked(rect.Size - N.One));

    public static Rectangle<N> operator checked --(Rectangle<N> rect)
        => new Rectangle<N>(checked(rect.Location - N.One), checked(rect.Size - N.One));

#endregion

#region Binary Operators

    public static Rectangle<N> operator +(Rectangle<N> left, Rectangle<N> right)
        => new(unchecked(left.Location + right.Location), unchecked(left.Size + right.Size));

    public static Rectangle<N> operator checked +(Rectangle<N> left, Rectangle<N> right)
        => new(checked(left.Location + right.Location), checked(left.Size + right.Size));

    public static Rectangle<N> operator -(Rectangle<N> left, Rectangle<N> right)
        => new(unchecked(left.Location - right.Location), unchecked(left.Size - right.Size));

    public static Rectangle<N> operator checked -(Rectangle<N> left, Rectangle<N> right)
        => new(checked(left.Location - right.Location), checked(left.Size - right.Size));

    public static Rectangle<N> operator *(Rectangle<N> left, Rectangle<N> right)
        => new(unchecked(left.Location * right.Location), unchecked(left.Size * right.Size));

    public static Rectangle<N> operator checked *(Rectangle<N> left, Rectangle<N> right)
        => new(checked(left.Location * right.Location), checked(left.Size * right.Size));

    public static Rectangle<N> operator /(Rectangle<N> left, Rectangle<N> right)
        => new(unchecked(left.Location / right.Location), unchecked(left.Size / right.Size));

    public static Rectangle<N> operator checked /(Rectangle<N> left, Rectangle<N> right)
        => new(checked(left.Location / right.Location), checked(left.Size / right.Size));

    public static Rectangle<N> operator %(Rectangle<N> left, Rectangle<N> right)
        => new(left.Location % right.Location, left.Size % right.Size);


    public static bool operator ==(Rectangle<N> left, Rectangle<N> right)
        => (left.X == right.X)
            && (left.Y == right.Y)
            && (left.Width == right.Width)
            && (left.Height == right.Height);

    public static bool operator !=(Rectangle<N> left, Rectangle<N> right)
        => (left.X != right.X)
            || (left.Y != right.Y)
            || (left.Width != right.Width)
            || (left.Height != right.Height);

#endregion

#region Properties

    public static Rectangle<N> One => new Rectangle<N>(N.One, N.One, N.One, N.One);

    public static Rectangle<N> Zero => new Rectangle<N>(N.Zero, N.Zero, N.Zero, N.Zero);

    public static Rectangle<N> AdditiveIdentity => Zero;

    public static Rectangle<N> MultiplicativeIdentity => One;

    public static int Radix => N.Radix;

#endregion

#region Methods

#region questions

    public static bool IsCanonical(Rectangle<N> rect)
        => N.IsCanonical(rect.X)
            && N.IsCanonical(rect.Y)
            && N.IsCanonical(rect.Width)
            && N.IsCanonical(rect.Height);

    public static bool IsComplexNumber(Rectangle<N> rect)
        => N.IsComplexNumber(rect.X)
            || N.IsComplexNumber(rect.Y)
            || N.IsComplexNumber(rect.Width)
            || N.IsComplexNumber(rect.Height);

    public static bool IsEvenInteger(Rectangle<N> rect)
        => N.IsEvenInteger(rect.X)
            && N.IsEvenInteger(rect.Y)
            && N.IsEvenInteger(rect.Width)
            && N.IsEvenInteger(rect.Height);

    public static bool IsFinite(Rectangle<N> rect)
        => N.IsFinite(rect.X)
            && N.IsFinite(rect.Y)
            && N.IsFinite(rect.Width)
            && N.IsFinite(rect.Height);

    public static bool IsImaginaryNumber(Rectangle<N> rect)
        => N.IsImaginaryNumber(rect.X)
            || N.IsImaginaryNumber(rect.Y)
            || N.IsImaginaryNumber(rect.Width)
            || N.IsImaginaryNumber(rect.Height);

    public static bool IsInfinity(Rectangle<N> rect)
        => N.IsInfinity(rect.X)
            || N.IsInfinity(rect.Y)
            || N.IsInfinity(rect.Width)
            || N.IsInfinity(rect.Height);

    public static bool IsInteger(Rectangle<N> rect)
        => N.IsInteger(rect.X)
            && N.IsInteger(rect.Y)
            && N.IsInteger(rect.Width)
            && N.IsInteger(rect.Height);

    public static bool IsNaN(Rectangle<N> rect)
        => N.IsNaN(rect.X)
            || N.IsNaN(rect.Y)
            || N.IsNaN(rect.Width)
            || N.IsNaN(rect.Height);

    public static bool IsNegative(Rectangle<N> rect)
        => N.IsNegative(rect.X)
            && N.IsNegative(rect.Y)
            && N.IsNegative(rect.Width)
            && N.IsNegative(rect.Height);

    public static bool IsNegativeInfinity(Rectangle<N> rect)
        => N.IsNegativeInfinity(rect.X)
            || N.IsNegativeInfinity(rect.Y)
            || N.IsNegativeInfinity(rect.Width)
            || N.IsNegativeInfinity(rect.Height);

    public static bool IsNormal(Rectangle<N> rect)
        => N.IsNormal(rect.X)
            && N.IsNormal(rect.Y)
            && N.IsNormal(rect.Width)
            && N.IsNormal(rect.Height);

    public static bool IsOddInteger(Rectangle<N> rect)
        => N.IsOddInteger(rect.X)
            && N.IsOddInteger(rect.Y)
            && N.IsOddInteger(rect.Width)
            && N.IsOddInteger(rect.Height);

    public static bool IsPositive(Rectangle<N> rect)
        => N.IsPositive(rect.X)
            && N.IsPositive(rect.Y)
            && N.IsPositive(rect.Width)
            && N.IsPositive(rect.Height);

    public static bool IsPositiveInfinity(Rectangle<N> rect)
        => N.IsPositiveInfinity(rect.X)
            || N.IsPositiveInfinity(rect.Y)
            || N.IsPositiveInfinity(rect.Width)
            || N.IsPositiveInfinity(rect.Height);

    public static bool IsRealNumber(Rectangle<N> rect)
        => N.IsRealNumber(rect.X)
            && N.IsRealNumber(rect.Y)
            && N.IsRealNumber(rect.Width)
            && N.IsRealNumber(rect.Height);

    public static bool IsSubnormal(Rectangle<N> rect)
        => N.IsSubnormal(rect.X)
            || N.IsSubnormal(rect.Y)
            || N.IsSubnormal(rect.Width)
            || N.IsSubnormal(rect.Height);

    public static bool IsZero(Rectangle<N> rect)
        => N.IsZero(rect.X)
            && N.IsZero(rect.Y)
            && N.IsZero(rect.Width)
            && N.IsZero(rect.Height);

#endregion

#region limitations

    public static Rectangle<N> Abs(Rectangle<N> rect)
        => new Rectangle<N>(N.Abs(rect.X), N.Abs(rect.Y), N.Abs(rect.Width), N.Abs(rect.Height));

    public static Rectangle<N> MaxMagnitude(Rectangle<N> left, Rectangle<N> right)
        => new(N.MaxMagnitude(left.X, right.X),
            N.MaxMagnitude(left.Y, right.Y),
            N.MaxMagnitude(left.Width, right.Width),
            N.MaxMagnitude(left.Height, right.Height));

    public static Rectangle<N> MaxMagnitudeNumber(Rectangle<N> left, Rectangle<N> right)
        => new(N.MaxMagnitudeNumber(left.X, right.X), N.MaxMagnitudeNumber(left.Y, right.Y),
            N.MaxMagnitudeNumber(left.Width, right.Width),
            N.MaxMagnitudeNumber(left.Height, right.Height));

    public static Rectangle<N> MinMagnitude(Rectangle<N> left, Rectangle<N> right)
        => new(N.MinMagnitude(left.X, right.X), N.MinMagnitude(left.Y, right.Y),
            N.MinMagnitude(left.Width, right.Width),
            N.MinMagnitude(left.Height, right.Height));

    public static Rectangle<N> MinMagnitudeNumber(Rectangle<N> left, Rectangle<N> right)
        => new(N.MinMagnitudeNumber(left.X, right.X), N.MinMagnitudeNumber(left.Y, right.Y),
            N.MinMagnitudeNumber(left.Width, right.Width),
            N.MinMagnitudeNumber(left.Height, right.Height));

#endregion

#region Parsing

    public static Rectangle<N> Parse(string str, IFormatProvider? provider = null)
        => TryParse(str, provider).OkOrThrow();

    public static bool TryParse([NotNullWhen(true)] string? str, IFormatProvider? provider, out Rectangle<N> rect)
        => TryParse(str, provider).IsOk(out rect);

    public static Result<Rectangle<N>, Exception> TryParse(string? str, IFormatProvider? provider = null)
    {
        if (str is null)
            return Ex.ArgNull(str);

        TextParser parser = new(str);
        parser.Match("[X:");
        parser.ParsePartial<N>(provider, out var x);
        parser.Match(", Y:");
        parser.ParsePartial<N>(provider, out var y);
        parser.Match(", W:");
        parser.ParsePartial<N>(provider, out var width);
        parser.Match(", H:");
        parser.ParsePartial<N>(provider, out var height);
        parser.Match(']');

        return parser.CreateResult(new Rectangle<N>(x, y, width, height));
    }

    public static Rectangle<N> Parse(string str, NumberStyles style, IFormatProvider? provider = null)
        => TryParse(str, style, provider).OkOrThrow();

    public static bool TryParse([NotNullWhen(true)] string? str, NumberStyles style, IFormatProvider? provider, out Rectangle<N> rect)
        => TryParse(str, style, provider).IsOk(out rect);

    public static Result<Rectangle<N>, Exception> TryParse(string? str, NumberStyles style, IFormatProvider? provider = null)
    {
        if (str is null)
            return Ex.ArgNull(str);

        TextParser parser = new(str);
        parser.Match("[X:");
        parser.ParsePartial<N>(style, provider, out var x);
        parser.Match(", Y:");
        parser.ParsePartial<N>(style, provider, out var y);
        parser.Match(", W:");
        parser.ParsePartial<N>(style, provider, out var width);
        parser.Match(", H:");
        parser.ParsePartial<N>(style, provider, out var height);
        parser.Match(']');

        return parser.CreateResult(new Rectangle<N>(x, y, width, height));
    }

    public static Rectangle<N> Parse(text txt, IFormatProvider? provider = null)
        => TryParse(txt, provider).OkOrThrow();

    public static bool TryParse(text txt, IFormatProvider? provider, out Rectangle<N> rect)
        => TryParse(txt, provider).IsOk(out rect);

    public static Result<Rectangle<N>, Exception> TryParse(scoped text txt, IFormatProvider? provider = null)
    {
        TextParser parser = new(txt);
        parser.Match("[X:");
        parser.ParsePartial<N>(provider, out var x);
        parser.Match(", Y:");
        parser.ParsePartial<N>(provider, out var y);
        parser.Match(", W:");
        parser.ParsePartial<N>(provider, out var width);
        parser.Match(", H:");
        parser.ParsePartial<N>(provider, out var height);
        parser.Match(']');

        return parser.CreateResult(new Rectangle<N>(x, y, width, height));
    }

    public static Rectangle<N> Parse(text txt, NumberStyles style, IFormatProvider? provider = null)
        => TryParse(txt, style, provider).OkOrThrow();

    public static bool TryParse(text txt, NumberStyles style, IFormatProvider? provider, out Rectangle<N> rect)
        => TryParse(txt, style, provider).IsOk(out rect);

    public static Result<Rectangle<N>, Exception> TryParse(scoped text txt, NumberStyles style, IFormatProvider? provider = null)
    {
        TextParser parser = new(txt);
        parser.Match("[X:");
        parser.ParsePartial<N>(style, provider, out var x);
        parser.Match(", Y:");
        parser.ParsePartial<N>(style, provider, out var y);
        parser.Match(", W:");
        parser.ParsePartial<N>(style, provider, out var width);
        parser.Match(", H:");
        parser.ParsePartial<N>(style, provider, out var height);
        parser.Match(']');

        return parser.CreateResult(new Rectangle<N>(x, y, width, height));
    }

#endregion

#region Converting

    public static bool TryConvertFromChecked<TOther>(TOther value, out Rectangle<N> rect)
        where TOther : INumberBase<TOther>
    {
        rect = default;
        return false;
    }

    public static bool TryConvertFromSaturating<TOther>(TOther value, out Rectangle<N> rect)
        where TOther : INumberBase<TOther>
    {
        rect = default;
        return false;
    }

    public static bool TryConvertFromTruncating<TOther>(TOther value, out Rectangle<N> rect)
        where TOther : INumberBase<TOther>
    {
        rect = default;
        return false;
    }

    public static bool TryConvertToChecked<TOther>(Rectangle<N> rect, [MaybeNullWhen(false)] out TOther result)
        where TOther : INumberBase<TOther>
    {
        result = default;
        return false;
    }

    public static bool TryConvertToSaturating<TOther>(Rectangle<N> rect, [MaybeNullWhen(false)] out TOther result)
        where TOther : INumberBase<TOther>
    {
        result = default;
        return false;
    }

    public static bool TryConvertToTruncating<TOther>(Rectangle<N> rect, [MaybeNullWhen(false)] out TOther result)
        where TOther : INumberBase<TOther>
    {
        result = default;
        return false;
    }

#endregion


    public static Rectangle<N> Create<F>(
        Rectangle<F> rect,
        OverflowMode overflowMode = OverflowMode.Checked,
        MidpointRounding? midpointRounding = null,
        int? digits = null)
        where F : IFloatingPoint<F>
    {
        var x = NumberExtensions.FromFloat<N, F>(rect.X, overflowMode, midpointRounding, digits);
        var y = NumberExtensions.FromFloat<N, F>(rect.Y, overflowMode, midpointRounding, digits);
        var width = NumberExtensions.FromFloat<N, F>(rect.Width, overflowMode, midpointRounding, digits);
        var height = NumberExtensions.FromFloat<N, F>(rect.Height, overflowMode, midpointRounding, digits);
        return new Rectangle<N>(x, y, width, height);
    }

    public static Rectangle<N> FromLTRB(N left, N top, N right, N bottom)
    {
        return new Rectangle<N>(x: left, y: top, width: right - left, height: bottom - top);
    }

    public static Rectangle<N> FromLTWH(N left, N top, N width, N height)
    {
        return new Rectangle<N>(x: left, y: top, width: width, height: height);
    }

    public static Rectangle<N> Empty => new Rectangle<N>(Point<N>.Empty, Size<N>.Empty);

#endregion

#endregion


    /// <summary>
    /// The X-coordinate.
    /// </summary>
    public N X;

    /// <summary>
    /// The Y-coordinate.
    /// </summary>
    public N Y;

    public N Width;

    public N Height;

    public N Left
    {
        readonly get => X;
        set => X = value;
    }

    public N Top
    {
        readonly get => Y;
        set => Y = value;
    }

    public N Right
    {
        readonly get => X + Width;
        set => Width = value - X;
    }

    public N Bottom
    {
        readonly get => Y + Height;
        set => Height = value - Y;
    }

    public Point<N> Center => new Point<N>(X + (Width / (N.One + N.One)), Y + (Height / (N.One + N.One)));

    public Point<N> Location
    {
        readonly get => new Point<N>(X, Y);
        set
        {
            this.X = value.X;
            this.Y = value.Y;
        }
    }

    public Size<N> Size
    {
        readonly get => new Size<N>(Width, Height);
        set
        {
            this.Width = value.Width;
            this.Height = value.Height;
        }
    }

    public readonly bool IsEmpty => X == N.Zero && Y == N.Zero && Width == N.Zero && Height == N.Zero;

#region Con(des)structors

    public Rectangle(N x, N y, N width, N height)
    {
        this.X = x;
        this.Y = y;
        this.Width = width;
        this.Height = height;
    }

    public Rectangle(Point<N> location, Size<N> size)
    {
        (X, Y) = location;
        (Width, Height) = size;
    }

    public readonly void Deconstruct(out N x, out N y, out N width, out N height)
    {
        x = this.X;
        y = this.Y;
        width = this.Width;
        height = this.Height;
    }

    public readonly void Deconstruct(out Point<N> location, out Size<N> size)
    {
        location = this.Location;
        size = this.Size;
    }

#endregion


    public readonly bool Equals(Rectangle<N> other)
        => other.X == this.X && other.Y == this.Y
            && other.Width == this.Width && other.Height == this.Height;

    public readonly override bool Equals([NotNullWhen(true)] object? obj)
        => obj is Rectangle<N> rect && Equals(rect);

    public readonly override int GetHashCode() => HashCode.Combine(X, Y, Width, Height);

    public readonly override string ToString() => $"[X:{X}, Y:{Y}, W:{Width}, H:{Height}]";

    public readonly string ToString(string? format, IFormatProvider? provider = null)
    {
        return TextBuilder.Rent
            .Append("[X:")
            .Format(X, format, provider)
            .Append(", Y:")
            .Format(Y, format, provider)
            .Append(", W:")
            .Format(Width, format, provider)
            .Append(", H:")
            .Format(Height, format, provider)
            .Append(']')
            .ToStringAndDispose();
    }

    public readonly bool TryFormat(Span<char> destination, out int charsWritten, text format = default, IFormatProvider? provider = default)
    {
        return new TryFormatter(destination)
        {
            "[X:",
            { X, format, provider },
            ", Y:",
            { Y, format, provider },
            ", W:",
            { Width, format, provider },
            ", H:",
            { Height, format, provider },
            ']',
        }.TryFormat(out charsWritten);
    }
}