//using System.Drawing;
//using System.Globalization;
//using ScrubJay.Text;
//using ScrubJay.Text.Building;
//using ScrubJay.Text.Parsing;
//
//namespace ScrubJay.Geometry;
//
//[PublicAPI]
//[StructLayout(LayoutKind.Sequential, Pack = 0)]
//public struct Rectangle<N> :
//    INumberBase<Rectangle<N>>,
//    ITryNumberParsable<Rectangle<N>>,
//    ITryUtf8NumberParsable<Rectangle<N>>
//    where N : INumberBase<N>
//{
//#region static
//
//#region operators
//
//    public static Rectangle<N> operator +(Rectangle<N> rect) => new Rectangle<N>(+rect.X, +rect.Y, +rect.Width, +rect.Height);
//    public static Rectangle<N> operator -(Rectangle<N> rect) => new Rectangle<N>(-rect.X, -rect.Y, -rect.Width, -rect.Height);
//
//    public static Rectangle<N> operator ++(Rectangle<N> rect) => new Rectangle<N>(rect.Location + N.One, rect.Size);
//    public static Rectangle<N> operator --(Rectangle<N> rect) => new Rectangle<N>(rect.Location - N.One, rect.Size);
//
//    public static bool operator ==(Rectangle<N> left, Rectangle<N> right) => left.Equals(right);
//    public static bool operator !=(Rectangle<N> left, Rectangle<N> right) => !left.Equals(right);
//
//    public static Rectangle<N> operator +(Rectangle<N> rect, N offset)
//        => new(rect.Location + offset, rect.Size);
//
//    public static Rectangle<N> operator +(Rectangle<N> rect, Rectangle<N> offsetRectangle)
//        => new(rect.Location + offsetRectangle.Location, rect.Size + offsetRectangle.Size);
//
//    public static Rectangle<N> operator -(Rectangle<N> rect, N offset)
//        => new(rect.Location - offset, rect.Size);
//
//    public static Rectangle<N> operator -(Rectangle<N> rect, Rectangle<N> offsetRectangle)
//        => new(rect.Location - offsetRectangle.Location, rect.Size - offsetRectangle.Size);
//
//    public static Rectangle<N> operator *(Rectangle<N> rect, N offset)
//        => new(rect.Location * offset, rect.Size);
//
//    public static Rectangle<N> operator *(Rectangle<N> rect, Rectangle<N> offsetRectangle)
//        => new(rect.Location * offsetRectangle.Location, rect.Size * offsetRectangle.Size);
//
//    public static Rectangle<N> operator /(Rectangle<N> rect, N offset)
//        => new(rect.Location / offset, rect.Size);
//
//    public static Rectangle<N> operator /(Rectangle<N> rect, Rectangle<N> offsetRectangle)
//        => new(rect.Location / offsetRectangle.Location, rect.Size / offsetRectangle.Size);
//
//#endregion
//
//#region (Try)Parse
//
//    public static Rectangle<N> Parse(string str, IFormatProvider? provider = null)
//        => TryParse(str, provider).OkOrThrow();
//
//    public static Rectangle<N> Parse(string str, NumberStyles numberStyle, IFormatProvider? provider = null)
//        => TryParse(str, numberStyle, provider).OkOrThrow();
//
//    public static bool TryParse([NotNullWhen(true)] string? str, IFormatProvider? provider, out Rectangle<N> rect)
//        => TryParse(str.AsSpan(), provider).IsOk(out rect);
//
//    public static bool TryParse([NotNullWhen(true)] string? str, NumberStyles numberStyle, IFormatProvider? provider, out Rectangle<N> rect)
//        => TryParse(str.AsSpan(), numberStyle, provider).IsOk(out rect);
//
//    public static Result<Rectangle<N>, Exception> TryParse(text txt, IFormatProvider? provider = default)
//    {
//        TextParser parser = new(txt);
//
//        parser.Match('(');
//        parser.ParsePartial<N>(provider, out var x);
//        parser.Match(", ");
//        parser.ParsePartial<N>(provider, out var y);
//        parser.Match(')');
//        parser.MustBeAtEnd();
//
//        return parser.CreateResult(new Rectangle<N>(x, y));
//    }
//
//    public static Rectangle<N> Parse(text txt, NumberStyles numberStyle, IFormatProvider? provider = null)
//        => TryParse(txt, numberStyle, provider).OkOrThrow();
//
//    public static bool TryParse(text txt, NumberStyles numberStyle, IFormatProvider? provider, out Rectangle<N> rect)
//        => TryParse(txt, numberStyle, provider).IsOk(out rect);
//
//    public static Result<Rectangle<N>, Exception> TryParse(text txt, NumberStyles numberStyle, IFormatProvider? provider = null)
//    {
//        TextParser parser = new(txt);
//
//        parser.Match('(');
//        parser.ParsePartial<N>(numberStyle, provider, out var x);
//        parser.Match(", ");
//        parser.ParsePartial<N>(numberStyle, provider, out var y);
//        parser.Match(')');
//        parser.MustBeAtEnd();
//
//        return parser.CreateResult(new Rectangle<N>(x, y));
//    }
//
//    public static Rectangle<N> Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider = null)
//        => TryParse(utf8Text, provider).OkOrThrow();
//
//    public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out Rectangle<N> rect)
//        => TryParse(utf8Text, provider).IsOk(out rect);
//
//    public static Result<Rectangle<N>, Exception> TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider = default)
//    {
//        ByteParser parser = new(utf8Text);
//
//        parser.MatchAscii('(');
//        parser.ParsePartial<N>(provider, out var x);
//        parser.MatchAscii(',');
//        parser.MatchAscii(' ');
//        parser.ParsePartial<N>(provider, out var y);
//        parser.MatchAscii(')');
//        parser.MustBeAtEnd();
//
//        return parser.CreateResult(new Rectangle<N>(x, y));
//    }
//
//    public static Rectangle<N> Parse(ReadOnlySpan<byte> utf8Text, NumberStyles numberStyle, IFormatProvider? provider = null)
//        => TryParse(utf8Text, numberStyle, provider).OkOrThrow();
//
//    public static bool TryParse(ReadOnlySpan<byte> utf8Text, NumberStyles numberStyle, IFormatProvider? provider, out Rectangle<N> rect)
//        => TryParse(utf8Text, numberStyle, provider).IsOk(out rect);
//
//    public static Result<Rectangle<N>, Exception> TryParse(ReadOnlySpan<byte> utf8Text, NumberStyles numberStyle, IFormatProvider? provider = default)
//    {
//        ByteParser parser = new(utf8Text);
//
//        parser.MatchAscii('(');
//        parser.ParsePartial<N>(numberStyle, provider, out var x);
//        parser.MatchAscii(',');
//        parser.MatchAscii(' ');
//        parser.ParsePartial<N>(numberStyle, provider, out var y);
//        parser.MatchAscii(')');
//        parser.MustBeAtEnd();
//
//        return parser.CreateResult(new Rectangle<N>(x, y));
//    }
//
//#endregion
//
//#region TryConvert(To|From)*
//
//    public static bool TryConvertFromChecked<TOther>(TOther value, out Rectangle<N> result)
//        where TOther : INumberBase<TOther>
//    {
//        result = default;
//        return false;
//    }
//
//    public static bool TryConvertFromSaturating<TOther>(TOther value, out Rectangle<N> result)
//        where TOther : INumberBase<TOther>
//    {
//        result = default;
//        return false;
//    }
//
//    public static bool TryConvertFromTruncating<TOther>(TOther value, out Rectangle<N> result)
//        where TOther : INumberBase<TOther>
//    {
//        result = default;
//        return false;
//    }
//
//    public static bool TryConvertToChecked<TOther>(Rectangle<N> value, [MaybeNullWhen(false)] out TOther result)
//        where TOther : INumberBase<TOther>
//    {
//        result = default;
//        return false;
//    }
//
//    public static bool TryConvertToSaturating<TOther>(Rectangle<N> value, [MaybeNullWhen(false)] out TOther result)
//        where TOther : INumberBase<TOther>
//    {
//        result = default;
//        return false;
//    }
//
//    public static bool TryConvertToTruncating<TOther>(Rectangle<N> value, [MaybeNullWhen(false)] out TOther result)
//        where TOther : INumberBase<TOther>
//    {
//        result = default;
//        return false;
//    }
//
//#endregion
//
//#region other INumberBase*
//
//    public static Rectangle<N> One => new Rectangle<N>(N.One, N.One);
//
//    public static Rectangle<N> Zero => new Rectangle<N>(N.Zero, N.Zero);
//
//    public static Rectangle<N> AdditiveIdentity => Zero;
//
//    public static Rectangle<N> MultiplicativeIdentity => One;
//
//    public static int Radix => N.Radix;
//
//
//    public static bool IsCanonical(Rectangle<N> rect) => N.IsCanonical(rect.X) && N.IsCanonical(rect.Y);
//
//    public static bool IsComplexNumber(Rectangle<N> rect) => N.IsComplexNumber(rect.X) || N.IsComplexNumber(rect.Y);
//
//    public static bool IsEvenInteger(Rectangle<N> rect) => N.IsEvenInteger(rect.X) && N.IsEvenInteger(rect.Y);
//
//    public static bool IsFinite(Rectangle<N> rect) => N.IsFinite(rect.X) && N.IsFinite(rect.Y);
//
//    public static bool IsImaginaryNumber(Rectangle<N> rect) => N.IsImaginaryNumber(rect.X) || N.IsImaginaryNumber(rect.Y);
//
//    public static bool IsInfinity(Rectangle<N> rect) => N.IsInfinity(rect.X) || N.IsInfinity(rect.Y);
//
//    public static bool IsInteger(Rectangle<N> rect) => N.IsInteger(rect.X) && N.IsInteger(rect.Y);
//
//    public static bool IsNaN(Rectangle<N> rect) => N.IsNaN(rect.X) || N.IsNegative(rect.Y);
//
//    public static bool IsNegative(Rectangle<N> rect) => N.IsNegative(rect.X) && N.IsNegative(rect.Y);
//
//    public static bool IsNegativeInfinity(Rectangle<N> rect) => N.IsNegativeInfinity(rect.X) || N.IsNegativeInfinity(rect.Y);
//
//    public static bool IsNormal(Rectangle<N> rect) => N.IsNormal(rect.X) && N.IsNormal(rect.Y);
//
//    public static bool IsOddInteger(Rectangle<N> rect) => N.IsOddInteger(rect.X) && N.IsOddInteger(rect.Y);
//
//    public static bool IsPositive(Rectangle<N> rect) => N.IsPositive(rect.X) && N.IsPositive(rect.Y);
//
//    public static bool IsPositiveInfinity(Rectangle<N> rect) => N.IsPositiveInfinity(rect.X) || N.IsPositiveInfinity(rect.Y);
//
//    public static bool IsRealNumber(Rectangle<N> rect) => N.IsRealNumber(rect.X) && N.IsRealNumber(rect.Y);
//
//    public static bool IsSubnormal(Rectangle<N> rect) => N.IsSubnormal(rect.X) || N.IsSubnormal(rect.Y);
//
//    public static bool IsZero(Rectangle<N> rect) => N.IsZero(rect.X) && N.IsZero(rect.Y);
//
//
//    public static Rectangle<N> Abs(Rectangle<N> rect) => new Rectangle<N>(N.Abs(rect.X), N.Abs(rect.Y));
//
//    public static Rectangle<N> MaxMagnitude(Rectangle<N> left, Rectangle<N> right)
//        => new(N.MaxMagnitude(left.X, right.X), N.MaxMagnitude(left.Y, right.Y));
//
//    public static Rectangle<N> MaxMagnitudeNumber(Rectangle<N> left, Rectangle<N> right)
//        => new(N.MaxMagnitudeNumber(left.X, right.X), N.MaxMagnitudeNumber(left.Y, right.Y));
//
//    public static Rectangle<N> MinMagnitude(Rectangle<N> left, Rectangle<N> right)
//        => new(N.MinMagnitude(left.X, right.X), N.MinMagnitude(left.Y, right.Y));
//
//    public static Rectangle<N> MinMagnitudeNumber(Rectangle<N> left, Rectangle<N> right)
//        => new(N.MinMagnitudeNumber(left.X, right.X), N.MinMagnitudeNumber(left.Y, right.Y));
//
//#endregion
//
//#region Create
//
//    public static Rectangle<N> Ceiling<F>(Rectangle<F> rect)
//        where F : IFloatingPoint<F>
//    {
//        var x = N.CreateChecked(F.Ceiling(rect.X));
//        var y = N.CreateChecked(F.Ceiling(rect.Y));
//        var width = N.CreateChecked(F.Ceiling(rect.Width));
//        var height = N.CreateChecked(F.Ceiling(rect.Height));
//        return new(x, y, width, height);
//    }
//
//    public static Rectangle<N> Floor<F>(Rectangle<F> rect)
//        where F : IFloatingPoint<F>
//    {
//        var x = N.CreateChecked(F.Floor(rect.X));
//        var y = N.CreateChecked(F.Floor(rect.Y));
//        var width = N.CreateChecked(F.Floor(rect.Width));
//        var height = N.CreateChecked(F.Truncate(rect.Height));
//        return new(x, y, width, height);
//    }
//
//    public static Rectangle<N> Truncate<F>(Rectangle<F> rect)
//        where F : IFloatingPoint<F>
//    {
//        var x = N.CreateTruncating(F.Truncate(rect.X));
//        var y = N.CreateTruncating(F.Truncate(rect.Y));
//        var width = N.CreateTruncating(F.Truncate(rect.Width));
//        var height = N.CreateTruncating(F.Truncate(rect.Height));
//        return new(x, y, width, height);
//    }
//
//    public static Rectangle<N> Round<F>(Rectangle<F> rect)
//        where F : IFloatingPoint<F>
//    {
//        var x = N.CreateChecked(F.Round(rect.X));
//        var y = N.CreateChecked(F.Round(rect.Y));
//        var width = N.CreateChecked(F.Round(rect.Width));
//        var height = N.CreateChecked(F.Round(rect.Height));
//        return new(x, y, width, height);
//    }
//
//    public static Rectangle<N> Round<F>(Rectangle<F> rect, int digits)
//        where F : IFloatingPoint<F>
//    {
//        var x = N.CreateChecked(F.Round(rect.X, digits));
//        var y = N.CreateChecked(F.Round(rect.Y, digits));
//        var width = N.CreateChecked(F.Round(rect.Width, digits));
//        var height = N.CreateChecked(F.Round(rect.Height, digits));
//        return new(x, y, width, height);
//    }
//
//    public static Rectangle<N> Round<F>(Rectangle<F> rect, MidpointRounding midpointRounding)
//        where F : IFloatingPoint<F>
//    {
//        var x = N.CreateChecked(F.Round(rect.X, midpointRounding));
//        var y = N.CreateChecked(F.Round(rect.Y, midpointRounding));
//        var width = N.CreateChecked(F.Round(rect.Width, midpointRounding));
//        var height = N.CreateChecked(F.Round(rect.Height, midpointRounding));
//        return new(x, y, width, height);
//    }
//
//    public static Rectangle<N> Round<F>(Rectangle<F> rect, int digits, MidpointRounding midpointRounding)
//        where F : IFloatingPoint<F>
//    {
//        var x = N.CreateChecked(F.Round(rect.X, digits, midpointRounding));
//        var y = N.CreateChecked(F.Round(rect.Y, digits, midpointRounding));
//        var width = N.CreateChecked(F.Round(rect.Width, digits, midpointRounding));
//        var height = N.CreateChecked(F.Round(rect.Height, digits, midpointRounding));
//        return new(x, y, width, height);
//    }
//
//    public Rectangle<N> FromLTWH(N left, N top, N width, N height)
//    {
//        return new Rectangle<N>(left, top, width, height);
//    }
//
//    public Rectangle<N> FromLTRB(N left, N top, N right, N bottom)
//    {
//        return new Rectangle<N>(left, top, left + right, top + bottom);
//    }
//
//#endregion
//
//    public static readonly Rectangle<N> Origin = new Rectangle<N>(N.Zero, N.Zero);
//
//#endregion
//
//    /// <summary>
//    /// The X-coordinate.
//    /// </summary>
//    public N X;
//
//    /// <summary>
//    /// The Y-coordinate.
//    /// </summary>
//    public N Y;
//
//    /// <summary>
//    /// The Width.
//    /// </summary>
//    public N Width;
//
//    /// <summary>
//    /// The Height.
//    /// </summary>
//    public N Height;
//
//    public Point<N> Location
//    {
//        readonly get => new(X, Y);
//        set
//        {
//            X = value.X;
//            Y = value.Y;
//        }
//    }
//
//    public Size<N> Size
//    {
//        readonly get => new(Width, Height);
//        set
//        {
//            Width = value.Width;
//            Height = value.Height;
//        }
//    }
//
//    public N Left
//    {
//        readonly get => X;
//        set => X = value;
//    }
//
//    public N Top
//    {
//        readonly get => Y;
//        set => Y = value;
//    }
//
//    public N Right
//    {
//        readonly get => X + Width;
//        set => Width = value - X;
//    }
//
//    public N Bottom
//    {
//        readonly get => Y + Height;
//        set => Height = value - Y;
//    }
//
//    public readonly bool IsEmpty => X == N.Zero && Y == N.Zero && Width == N.Zero && Height == N.Zero;
//
//#region Con(des)structors
//
//    public Rectangle(N x, N y, N width, N height)
//    {
//        X = x;
//        Y = y;
//        Width = width;
//        Height = height;
//    }
//
//    public Rectangle(Point<N> location, Size<N> size)
//    {
//        (X, Y) = location;
//        (Width, Height) = size;
//    }
//
//    public readonly void Deconstruct(out N x, out N y, out N width, out N height)
//    {
//        x = X;
//        y = Y;
//        width = Width;
//        height = Height;
//    }
//
//    public readonly void Deconstruct(out Point<N> location, out Size<N> size)
//    {
//        location = Location;
//        size = Size;
//    }
//
//#endregion
//
//    public readonly bool Contains(N x, N y)
//        => X <= x && x < (X + Width) && Y <= y && y < (Y + Height);
//
//    public readonly bool Contains(Point<N> point)
//        => Contains(point.X, point.Y);
//
//    public readonly bool Contains(Rectangle rect) =>
//        (X <= rect.X) && (rect.X + rect.Width <= X + Width) &&
//        (Y <= rect.Y) && (rect.Y + rect.Height <= Y + Height);
//
//    public readonly Rectangle<N> OffsetBy(Point<N> locationOffset)
//    {
//        return new Rectangle<N>(Location + locationOffset, Size);
//    }
//    
//    public readonly bool IntersectsWith(Rectangle rect) =>
//        (rect.X < X + Width) && (X < rect.X + rect.Width) &&
//        (rect.Y < Y + Height) && (Y < rect.Y + rect.Height);
//
//    public readonly Rectangle<N> IntersectWith(Rectangle<N> other)
//    {
//        N x1 = N.Max(Left, other.Left);
//        N x2 = N.Min(Right, other.Right);
//        N y1 = N.Max(Top, other.Top);
//        N y2 = N.Min(Bottom, other.Bottom);
//
//        if (x2 >= x1 && y2 >= y1)
//        {
//            return new(x1, y1, x2 - x1, y2 - y1);
//        }
//
//        return Rectangle<N>.Empty;
//    }
//    
//    public Rectangle<N> UnionWith(Rectangle<N> other)
//    {
//        N x1 = N.Min(Left, other.Left);
//        N x2 = N.Max(Right, other.Right);
//        N y1 = N.Min(Top, other.Top);
//        N y2 = N.Max(Bottom, other.Bottom);
//
//        return new Rectangle<N>(x1, y1, x2 - x1, y2 - y1);
//    }
//    
//    public readonly bool Equals(Rectangle<N> other)
//        => other.X == this.X
//            && other.Y == this.Y
//            && other.Width == this.Width
//            && other.Height == this.Height;
//
//    public readonly override bool Equals([NotNullWhen(true)] object? obj)
//        => obj is Rectangle<N> rect && Equals(rect);
//
//    public readonly override int GetHashCode() => HashCode.Combine(X, Y, Width, Height);
//
//    public readonly override string ToString() => $"{{ X:{X}, Y:{Y}, Width:{Width}, Height:{Height} }}";
//
//    public readonly string ToString(string? format, IFormatProvider? provider = null)
//    {
//        return TextBuilder.Rent
//            .Append('(')
//            .Format(X, format, provider)
//            .Append(", ")
//            .Format(Y, format, provider)
//            .Append(')')
//            .ToStringAndDispose();
//    }
//
//    public readonly bool TryFormat(Span<char> destination, out int charsWritten, text format = default, IFormatProvider? provider = default)
//    {
//        return new TryFormatter(destination)
//        {
//            '(',
//            { X, format, provider },
//            ", ",
//            { Y, format, provider },
//            ')',
//        }.TryFormat(out charsWritten);
//    }
//}