using System.Globalization;
using ScrubJay.Text;
using ScrubJay.Text.Building;
using ScrubJay.Text.Parsing;

namespace ScrubJay.Geometry;

[PublicAPI]
[StructLayout(LayoutKind.Sequential, Pack = 0)]
public struct Point<N> :
    IIncrementOperators<Point<N>>,
    IDecrementOperators<Point<N>>,
    IUnaryPlusOperators<Point<N>, Point<N>>,
    IUnaryNegationOperators<Point<N>, Point<N>>,
    IAdditionOperators<Point<N>, Point<N>, Point<N>>,
    ISubtractionOperators<Point<N>, Point<N>, Point<N>>,
    IMultiplyOperators<Point<N>, Point<N>, Point<N>>,
    IDivisionOperators<Point<N>, Point<N>, Point<N>>,
    IModulusOperators<Point<N>, Point<N>, Point<N>>,
    IEqualityOperators<Point<N>, Point<N>, bool>,
    IComparisonOperators<Point<N>, Point<N>, bool>,
    IAdditiveIdentity<Point<N>, Point<N>>,
    IMultiplicativeIdentity<Point<N>, Point<N>>,
    IUtf8SpanParsable<Point<N>>,
    ISpanParsable<Point<N>>,
    IParsable<Point<N>>,
    IEquatable<Point<N>>,
    IComparable<Point<N>>,
    IComparable,
    IUtf8SpanFormattable,
    ISpanFormattable,
    IFormattable,
    INumber<Point<N>>
    where N : INumber<N>
{
#region static members

#region Unary Operators

    public static Point<N> operator +(Point<N> point)
        => new Point<N>(+point.X, +point.Y);

    public static Point<N> operator -(Point<N> point)
        => new Point<N>(unchecked(-point.X), unchecked(-point.Y));

    public static Point<N> operator checked -(Point<N> point)
        => new Point<N>(checked(-point.X), checked(-point.Y));


    public static Point<N> operator ++(Point<N> point)
        => new Point<N>(unchecked(point.X + N.One), unchecked(point.Y + N.One));

    public static Point<N> operator checked ++(Point<N> point)
        => new Point<N>(checked(point.X + N.One), checked(point.Y + N.One));

    public static Point<N> operator --(Point<N> point)
        => new Point<N>(unchecked(point.X - N.One), unchecked(point.Y - N.One));

    public static Point<N> operator checked --(Point<N> point)
        => new Point<N>(checked(point.X - N.One), checked(point.Y - N.One));

#endregion

#region Binary Operators

    public static Point<N> operator +(Point<N> left, Point<N> right)
        => new(unchecked(left.X + right.X), unchecked(left.Y + right.Y));

    public static Point<N> operator checked +(Point<N> left, Point<N> right)
        => new(checked(left.X + right.X), checked(left.Y + right.Y));

    public static Point<N> operator -(Point<N> left, Point<N> right)
        => new(unchecked(left.X - right.X), unchecked(left.Y - right.Y));

    public static Point<N> operator checked -(Point<N> left, Point<N> right)
        => new(checked(left.X - right.X), checked(left.Y - right.Y));

    public static Point<N> operator *(Point<N> left, Point<N> right)
        => new(unchecked(left.X * right.X), unchecked(left.Y * right.Y));

    public static Point<N> operator checked *(Point<N> left, Point<N> right)
        => new(checked(left.X * right.X), checked(left.Y * right.Y));

    public static Point<N> operator /(Point<N> left, Point<N> right)
        => new(unchecked(left.X / right.X), unchecked(left.Y / right.Y));

    public static Point<N> operator checked /(Point<N> left, Point<N> right)
        => new(checked(left.X / right.X), checked(left.Y / right.Y));

    public static Point<N> operator %(Point<N> left, Point<N> right)
        => new(left.X % right.X, left.Y % right.Y);


    public static bool operator ==(Point<N> left, Point<N> right)
        => (left.X == right.X) && (left.Y == right.Y);

    public static bool operator !=(Point<N> left, Point<N> right)
        => (left.X != right.X) || (left.Y != right.Y);

    public static bool operator >(Point<N> left, Point<N> right)
        => (left.X > right.X) && (left.Y > right.Y);

    public static bool operator >=(Point<N> left, Point<N> right)
        => (left.X >= right.X) && (left.Y >= right.Y);

    public static bool operator <(Point<N> left, Point<N> right)
        => (left.X < right.X) && (left.Y < right.Y);

    public static bool operator <=(Point<N> left, Point<N> right)
        => (left.X <= right.X) && (left.Y <= right.Y);

#endregion


#region Properties

    public static Point<N> One => new Point<N>(N.One, N.One);

    public static Point<N> Zero => new Point<N>(N.Zero, N.Zero);

    public static Point<N> AdditiveIdentity => Zero;

    public static Point<N> MultiplicativeIdentity => One;

    public static int Radix => N.Radix;

#endregion

#region Methods

#region questions

    public static bool IsCanonical(Point<N> point) => N.IsCanonical(point.X) && N.IsCanonical(point.Y);

    public static bool IsComplexNumber(Point<N> point) => N.IsComplexNumber(point.X) || N.IsComplexNumber(point.Y);

    public static bool IsEvenInteger(Point<N> point) => N.IsEvenInteger(point.X) && N.IsEvenInteger(point.Y);

    public static bool IsFinite(Point<N> point) => N.IsFinite(point.X) && N.IsFinite(point.Y);

    public static bool IsImaginaryNumber(Point<N> point) => N.IsImaginaryNumber(point.X) || N.IsImaginaryNumber(point.Y);

    public static bool IsInfinity(Point<N> point) => N.IsInfinity(point.X) || N.IsInfinity(point.Y);

    public static bool IsInteger(Point<N> point) => N.IsInteger(point.X) && N.IsInteger(point.Y);

    public static bool IsNaN(Point<N> point) => N.IsNaN(point.X) || N.IsNaN(point.Y);

    public static bool IsNegative(Point<N> point) => N.IsNegative(point.X) && N.IsNegative(point.Y);

    public static bool IsNegativeInfinity(Point<N> point) => N.IsNegativeInfinity(point.X) || N.IsNegativeInfinity(point.Y);

    public static bool IsNormal(Point<N> point) => N.IsNormal(point.X) && N.IsNormal(point.Y);

    public static bool IsOddInteger(Point<N> point) => N.IsOddInteger(point.X) && N.IsOddInteger(point.Y);

    public static bool IsPositive(Point<N> point) => N.IsPositive(point.X) && N.IsPositive(point.Y);

    public static bool IsPositiveInfinity(Point<N> point) => N.IsPositiveInfinity(point.X) || N.IsPositiveInfinity(point.Y);

    public static bool IsRealNumber(Point<N> point) => N.IsRealNumber(point.X) && N.IsRealNumber(point.Y);

    public static bool IsSubnormal(Point<N> point) => N.IsSubnormal(point.X) || N.IsSubnormal(point.Y);

    public static bool IsZero(Point<N> point) => N.IsZero(point.X) && N.IsZero(point.Y);

#endregion

#region limitations

    public static Point<N> Abs(Point<N> point) => new Point<N>(N.Abs(point.X), N.Abs(point.Y));

    public static Point<N> MaxMagnitude(Point<N> left, Point<N> right)
        => new(N.MaxMagnitude(left.X, right.X), N.MaxMagnitude(left.Y, right.Y));

    public static Point<N> MaxMagnitudeNumber(Point<N> left, Point<N> right)
        => new(N.MaxMagnitudeNumber(left.X, right.X), N.MaxMagnitudeNumber(left.Y, right.Y));

    public static Point<N> MinMagnitude(Point<N> left, Point<N> right)
        => new(N.MinMagnitude(left.X, right.X), N.MinMagnitude(left.Y, right.Y));

    public static Point<N> MinMagnitudeNumber(Point<N> left, Point<N> right)
        => new(N.MinMagnitudeNumber(left.X, right.X), N.MinMagnitudeNumber(left.Y, right.Y));

#endregion

#region Parsing

    public static Point<N> Parse(string str, IFormatProvider? provider = null)
        => TryParse(str, provider).OkOrThrow();

    public static bool TryParse([NotNullWhen(true)] string? str, IFormatProvider? provider, out Point<N> point)
        => TryParse(str, provider).IsOk(out point);

    public static Result<Point<N>, Exception> TryParse(string? str, IFormatProvider? provider = null)
    {
        if (str is null)
            return Ex.ArgNull(str);

        TextParser parser = new(str);
        parser.Match('(');
        parser.ParsePartial<N>(provider, out var x);
        parser.Match(", ");
        parser.ParsePartial<N>(provider, out var y);
        parser.Match(')');

        return parser.CreateResult(new Point<N>(x, y));
    }

    public static Point<N> Parse(string str, NumberStyles style, IFormatProvider? provider = null)
        => TryParse(str, style, provider).OkOrThrow();

    public static bool TryParse([NotNullWhen(true)] string? str, NumberStyles style, IFormatProvider? provider, out Point<N> point)
        => TryParse(str, style, provider).IsOk(out point);

    public static Result<Point<N>, Exception> TryParse(string? str, NumberStyles style, IFormatProvider? provider = null)
    {
        if (str is null)
            return Ex.ArgNull(str);

        TextParser parser = new(str);
        parser.Match('(');
        parser.ParsePartial<N>(style, provider, out var x);
        parser.Match(", ");
        parser.ParsePartial<N>(style, provider, out var y);
        parser.Match(')');

        return parser.CreateResult(new Point<N>(x, y));
    }

    public static Point<N> Parse(text txt, IFormatProvider? provider = null)
        => TryParse(txt, provider).OkOrThrow();

    public static bool TryParse(text txt, IFormatProvider? provider, out Point<N> point)
        => TryParse(txt, provider).IsOk(out point);

    public static Result<Point<N>, Exception> TryParse(scoped text txt, IFormatProvider? provider = null)
    {
        TextParser parser = new(txt);
        parser.Match('(');
        parser.ParsePartial<N>(provider, out var x);
        parser.Match(", ");
        parser.ParsePartial<N>(provider, out var y);
        parser.Match(')');

        return parser.CreateResult(new Point<N>(x, y));
    }

    public static Point<N> Parse(text txt, NumberStyles style, IFormatProvider? provider = null)
        => TryParse(txt, style, provider).OkOrThrow();

    public static bool TryParse(text txt, NumberStyles style, IFormatProvider? provider, out Point<N> point)
        => TryParse(txt, style, provider).IsOk(out point);

    public static Result<Point<N>, Exception> TryParse(scoped text txt, NumberStyles style, IFormatProvider? provider = null)
    {
        TextParser parser = new(txt);
        parser.Match('(');
        parser.ParsePartial<N>(style, provider, out var x);
        parser.Match(", ");
        parser.ParsePartial<N>(style, provider, out var y);
        parser.Match(')');

        return parser.CreateResult(new Point<N>(x, y));
    }

#endregion

#region Converting

    public static bool TryConvertFromChecked<TOther>(TOther value, out Point<N> point)
        where TOther : INumberBase<TOther>
    {
        point = default;
        return false;
    }

    public static bool TryConvertFromSaturating<TOther>(TOther value, out Point<N> point)
        where TOther : INumberBase<TOther>
    {
        point = default;
        return false;
    }

    public static bool TryConvertFromTruncating<TOther>(TOther value, out Point<N> point)
        where TOther : INumberBase<TOther>
    {
        point = default;
        return false;
    }

    public static bool TryConvertToChecked<TOther>(Point<N> point, [MaybeNullWhen(false)] out TOther result)
        where TOther : INumberBase<TOther>
    {
        result = default;
        return false;
    }

    public static bool TryConvertToSaturating<TOther>(Point<N> point, [MaybeNullWhen(false)] out TOther result)
        where TOther : INumberBase<TOther>
    {
        result = default;
        return false;
    }

    public static bool TryConvertToTruncating<TOther>(Point<N> point, [MaybeNullWhen(false)] out TOther result)
        where TOther : INumberBase<TOther>
    {
        result = default;
        return false;
    }

#endregion

#endregion

#endregion


#region static

//
//#region Create
//
//    public static Point<N> Ceiling<F>(Point<F> point)
//        where F : IFloatingPoint<F>
//    {
//        var x = N.CreateChecked(F.Ceiling(point.X));
//        var y = N.CreateChecked(F.Ceiling(point.Y));
//        return new(x, y);
//    }
//
//    public static Point<N> Floor<F>(Point<F> point)
//        where F : IFloatingPoint<F>
//    {
//        var x = N.CreateChecked(F.Floor(point.X));
//        var y = N.CreateChecked(F.Floor(point.Y));
//        return new(x, y);
//    }
//
//    public static Point<N> Truncate<F>(Point<F> point)
//        where F : IFloatingPoint<F>
//    {
//        var x = N.CreateTruncating(F.Truncate(point.X));
//        var y = N.CreateTruncating(F.Truncate(point.Y));
//        return new(x, y);
//    }
//
//    public static Point<N> Round<F>(Point<F> point)
//        where F : IFloatingPoint<F>
//    {
//        var x = N.CreateChecked(F.Round(point.X));
//        var y = N.CreateChecked(F.Round(point.Y));
//        return new(x, y);
//    }
//
//    public static Point<N> Round<F>(Point<F> point, int digits)
//        where F : IFloatingPoint<F>
//    {
//        var x = N.CreateChecked(F.Round(point.X, digits));
//        var y = N.CreateChecked(F.Round(point.Y, digits));
//        return new(x, y);
//    }
//
//    public static Point<N> Round<F>(Point<F> point, MidpointRounding midpointRounding)
//        where F : IFloatingPoint<F>
//    {
//        var x = N.CreateChecked(F.Round(point.X, midpointRounding));
//        var y = N.CreateChecked(F.Round(point.Y, midpointRounding));
//        return new(x, y);
//    }
//
//    public static Point<N> Round<F>(Point<F> point, int digits, MidpointRounding midpointRounding)
//        where F : IFloatingPoint<F>
//    {
//        var x = N.CreateChecked(F.Round(point.X, digits, midpointRounding));
//        var y = N.CreateChecked(F.Round(point.Y, digits, midpointRounding));
//        return new(x, y);
//    }
//
//    public static Point<N> FromOrigin(N offset)
//    {
//        return new(offset, offset);
//    }
//
//    public static Point<N> Create(N x, N y) => new(x, y);
//    public static Point<N> Create(Point<N> point) => new(point.X, point.Y);
//    public static Point<N> Create((N X, N Y) point) => new(point.X, point.Y);
//    public static Point<N> Create(Tuple<N, N> point) => new(point.Item1, point.Item2);
//
//#endregion
//
//    public static readonly Point<N> Origin = new Point<N>(N.Zero, N.Zero);

#endregion

    /// <summary>
    /// The X-coordinate.
    /// </summary>
    public N X;

    /// <summary>
    /// The Y-coordinate.
    /// </summary>
    public N Y;

    public readonly bool IsEmpty => X == N.Zero && Y == N.Zero;

#region Con(des)structors

    public Point(N x, N y)
    {
        X = x;
        Y = y;
    }

    public readonly void Deconstruct(out N x, out N y)
    {
        x = X;
        y = Y;
    }

#endregion

    public void Offset(N offset)
    {
        this.X += offset;
        this.Y += offset;
    }

    public void Offset(N xOffset, N yOffset)
    {
        this.X += xOffset;
        this.Y += yOffset;
    }

    public void Offset(Point<N> offset)
    {
        this.X += offset.X;
        this.Y += offset.Y;
    }

    public readonly Point<N> WithOffset(N offset) => new(X + offset, Y + offset);

    public readonly Point<N> WithOffset(Point<N> offset) => new(X + offset.X, Y + offset.Y);

    public readonly Point<N> WithOffset(N xOffset, N yOffset) => new(X + xOffset, Y + yOffset);

    public int CompareTo(Point<N> other)
    {
        // compare distance from 0,0
        unchecked
        {
            var dist = (X * X) + (Y * Y);
            var otherDist = (other.X * other.X) + (other.Y * other.Y);
            return dist.CompareTo(otherDist);
        }
    }

    public int CompareTo(object? obj)
    {
        if (obj is Point<N> point)
            return CompareTo(point);
        return 1;
    }

    public readonly bool Equals(Point<N> other) => other.X == this.X && other.Y == this.Y;

    public readonly override bool Equals([NotNullWhen(true)] object? obj)
        => obj is Point<N> point && Equals(point);

    public readonly override int GetHashCode() => HashCode.Combine(X, Y);

    public readonly override string ToString() => $"({X}, {Y})";

    public readonly string ToString(string? format, IFormatProvider? provider = null)
    {
        return TextBuilder.Rent
            .Append('(')
            .Format(X, format, provider)
            .Append(", ")
            .Format(Y, format, provider)
            .Append(')')
            .ToStringAndDispose();
    }

    public readonly bool TryFormat(Span<char> destination, out int charsWritten, text format = default, IFormatProvider? provider = default)
    {
        return new TryFormatter(destination)
        {
            '(',
            { X, format, provider },
            ", ",
            { Y, format, provider },
            ')',
        }.TryFormat(out charsWritten);
    }
}