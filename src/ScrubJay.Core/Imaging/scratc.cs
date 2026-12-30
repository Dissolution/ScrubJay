namespace ScrubJay.Imaging;

[PublicAPI]
public interface IColor : IFormattable;

[PublicAPI]
public interface IColor<S> : 
    IColor,
    IEqualityOperators<S, S, bool>,
    IEquatable<S>,
    IFormattable
    where S : struct, IColor<S>;

[PublicAPI]
public interface IRGBColor : IColor
{
    byte Red { get; }
    byte Green { get; }
    byte Blue { get; }
}

[PublicAPI]
public interface IRGBColor<S> : IColor<S>, IRGBColor
    where S : struct, IRGBColor<S>
{
    static abstract S FromRGB(byte red, byte green, byte blue);
}

[PublicAPI]
public interface IAlphaRGBColor : IRGBColor
{
    byte Alpha { get; }

    uint AsU32();
    int AsI32();
}

[PublicAPI]
public interface IAlphaRGBColor<S> : IRGBColor<S>, IAlphaRGBColor
    where S : struct, IAlphaRGBColor<S>
{
    static abstract S FromARGB(byte alpha, byte red, byte green, byte blue);
}

/// <seealso href="https://learn.microsoft.com/en-us/windows/win32/gdi/colorref"/>
// AGBR

