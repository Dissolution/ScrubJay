using System.Drawing;
using System.Globalization;
using ScrubJay.Text;
using ScrubJay.Text.Building;
using ScrubJay.Text.Parsing;

namespace ScrubJay.Drawing;

[PublicAPI]
[StructLayout(LayoutKind.Sequential, Pack = 0)]
public struct Point<N> :
    IEqualityOperators<Point<N>, Point<N>, bool>,
    IAdditionOperators<Point<N>, Point<N>, Point<N>>,
    ISubtractionOperators<Point<N>, Point<N>, Point<N>>,
    IMultiplyOperators<Point<N>, Point<N>, Point<N>>,
    IDivisionOperators<Point<N>, Point<N>, Point<N>>,
    IAdditiveIdentity<Point<N>, Point<N>>,
    IMultiplicativeIdentity<Point<N>, Point<N>>,
    IIncrementOperators<Point<N>>,
    IDecrementOperators<Point<N>>,
    IUnaryPlusOperators<Point<N>, Point<N>>,
    IUnaryNegationOperators<Point<N>, Point<N>>,
    IEquatable<Point<N>>,
    ITryNumberParsable<Point<N>>,
    ITryUtf8SpanParsable<Point<N>>,
    ISpanFormattable,
    IFormattable
    where N : INumberBase<N>
{
#region static

#region operators

    public static explicit operator ValueTuple<N, N>(Point<N> point) => (point.X, point.Y);
    public static explicit operator Point<N>(ValueTuple<N, N> tuple) => new(tuple.Item1, tuple.Item2);

    public static Point<N> operator +(Point<N> value) => new Point<N>(+value.X, +value.Y);
    public static Point<N> operator -(Point<N> value) => new Point<N>(-value.X, -value.Y);
    
    public static Point<N> operator ++(Point<N> value) => new Point<N>(value.X + N.One, value.Y + N.One);
    public static Point<N> operator --(Point<N> value) => new Point<N>(value.X - N.One, value.Y - N.One);
  

    public static bool operator ==(Point<N> left, Point<N> right) => left.X == right.X && left.Y == right.Y;
    public static bool operator !=(Point<N> left, Point<N> right) => left.X != right.X || left.Y != right.Y;

    public static Point<N> operator +(Point<N> point, N offset)
        => new(point.X + offset, point.Y + offset);

    public static Point<N> operator +(Point<N> point, Point<N> offsetPoint)
        => new(point.X + offsetPoint.X, point.Y + offsetPoint.Y);

    public static Point<N> operator -(Point<N> point, N offset)
        => new(point.X - offset, point.Y - offset);

    public static Point<N> operator -(Point<N> point, Point<N> offsetPoint)
        => new(point.X - offsetPoint.X, point.Y - offsetPoint.Y);

    public static Point<N> operator *(Point<N> point, N offset)
        => new Point<N>(point.X * offset, point.Y * offset);

    public static Point<N> operator *(Point<N> point, Point<N> offsetPoint)
        => new Point<N>(point.X * offsetPoint.X, point.Y * offsetPoint.Y);

    public static Point<N> operator /(Point<N> point, N offset)
        => new Point<N>(point.X / offset, point.Y / offset);

    public static Point<N> operator /(Point<N> point, Point<N> offsetPoint)
        => new Point<N>(point.X / offsetPoint.X, point.Y / offsetPoint.Y);

#endregion

    public static Point<N> AdditiveIdentity => new Point<N>(N.Zero, N.Zero);
    public static Point<N> MultiplicativeIdentity => new Point<N>(N.One, N.One);
    
    
#region (Try)Parse

    public static Result<Point<N>, Exception> TryParse(text txt, NumberStyles numberStyle, IFormatProvider? provider = null)
    {
        TextParser parser = new(txt);

        parser.Match('(');
        parser.ParsePartial<N>(numberStyle, provider, out var x);
        parser.Match(", ");
        parser.ParsePartial<N>(numberStyle, provider, out var y);
        parser.Match(')');
        parser.MustBeAtEnd();

        var result = parser.CreateResult(new Point<N>(x, y));
        if (result.IsOk(out var point, out var error))
            return point;
        return Ex.Operation();
    }

    public static Result<Point<N>, Exception> TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider = default)
    {
        
    }

#endregion

#region Create

    public static Point<N> Ceiling<F>(Point<F> point)
        where F : IFloatingPoint<F>
    {
        var x = N.CreateChecked(F.Ceiling(point.X));
        var y = N.CreateChecked(F.Ceiling(point.Y));
        return new(x, y);
    }

    public static Point<N> Floor<F>(Point<F> point)
        where F : IFloatingPoint<F>
    {
        var x = N.CreateChecked(F.Floor(point.X));
        var y = N.CreateChecked(F.Floor(point.Y));
        return new(x, y);
    }

    public static Point<N> Truncate<F>(Point<F> point)
        where F : IFloatingPoint<F>
    {
        var x = N.CreateTruncating(F.Truncate(point.X));
        var y = N.CreateTruncating(F.Truncate(point.Y));
        return new(x, y);
    }

    public static Point<N> Round<F>(Point<F> point)
        where F : IFloatingPoint<F>
    {
        var x = N.CreateChecked(F.Round(point.X));
        var y = N.CreateChecked(F.Round(point.Y));
        return new(x, y);
    }

    public static Point<N> Round<F>(Point<F> point, int digits)
        where F : IFloatingPoint<F>
    {
        var x = N.CreateChecked(F.Round(point.X, digits));
        var y = N.CreateChecked(F.Round(point.Y, digits));
        return new(x, y);
    }

    public static Point<N> Round<F>(Point<F> point, MidpointRounding midpointRounding)
        where F : IFloatingPoint<F>
    {
        var x = N.CreateChecked(F.Round(point.X, midpointRounding));
        var y = N.CreateChecked(F.Round(point.Y, midpointRounding));
        return new(x, y);
    }

    public static Point<N> Round<F>(Point<F> point, int digits, MidpointRounding midpointRounding)
        where F : IFloatingPoint<F>
    {
        var x = N.CreateChecked(F.Round(point.X, digits, midpointRounding));
        var y = N.CreateChecked(F.Round(point.Y, digits, midpointRounding));
        return new(x, y);
    }

    public static Point<N> FromOrigin(N offset)
    {
        return new(offset, offset);
    }

#endregion

    public static readonly Point<N> Empty = new Point<N>(N.Zero, N.Zero);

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

    public Point(Point<N> point)
    {
        X = point.X;
        Y = point.Y;
    }

    public Point((N X, N Y) tuple)
    {
        X = tuple.X;
        Y = tuple.Y;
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