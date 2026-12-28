//using System.Drawing;
//using ScrubJay.Text;
//using ScrubJay.Text.Building;
//
//namespace ScrubJay.Drawing;
//
//[PublicAPI]
//[StructLayout(LayoutKind.Sequential, Pack = 0)]
//public struct Size<N> :
//    IEqualityOperators<Size<N>, Size<N>, bool>,
//    IEquatable<Size<N>>,
//    ISpanFormattable, IFormattable
//    where N : INumberBase<N>
//{
//    public static readonly Size<N> Empty = new Size<N>(N.Zero, N.Zero);
//
//    public N Width;
//    public N Height;
//
//    public readonly N Area => Width * Height;
//    
//    public readonly bool IsEmpty => Width == N.Zero && Height == N.Zero;
//
//    public Size(N width, N height)
//    {
//        Width = width;
//        Height = height;
//    }
//
//    public Size(Size<N> size)
//    {
//        Width = size.Width;
//        Height = size.Height;
//    }
//
//    public Size(Point<N> point)
//    {
//        Width = point.X;
//        Height = point.Y;
//    }
//
//    public Size((N Width, N Height) tuple)
//    {
//        Width = tuple.Width;
//        Height = tuple.Height;
//    }
//
//    public readonly void Deconstruct(out N width, out N height)
//    {
//        width = Width;
//        height = Height;
//    }
//
//
//    public readonly override string ToString() => $"[{Width}x{Height}]";
//
//    public readonly string ToString(string? format, IFormatProvider? provider = null)
//    {
//        return TextBuilder.New
//            .Append('[')
//            .Format(Width, format, provider)
//            .Append('x')
//            .Format(Height, format, provider)
//            .Append(']')
//            .ToStringAndDispose();
//    }
//
//    public bool TryFormat(Span<char> destination, out int charsWritten, text format = default, IFormatProvider? provider = default)
//    {
//        return new TryFormatter(destination)
//        {
//            '[',
//            { Width, format, provider },
//            "x",
//            { Height, format, provider },
//            ']',
//        }.TryFormat(out charsWritten);
//    }
//}