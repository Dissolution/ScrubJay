using System.Globalization;

namespace ScrubJay.Functional;

[PublicAPI]
public interface ITryParsable<S> : IParsable<S>
    where S : ITryParsable<S>
{
    static S IParsable<S>.Parse(string s, IFormatProvider? provider)
        => S.TryParse(s, provider).OkOrThrow();

    static bool IParsable<S>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out S result)
        => S.TryParse(s, provider).IsOk(out result);

    static abstract Result<S, Exception> TryParse([NotNullWhen(true)] string? str, IFormatProvider? provider = null);
}

[PublicAPI]
public interface ITrySpanParsable<S> : ITryParsable<S>, ISpanParsable<S>
    where S : ITrySpanParsable<S>
{
    static S ISpanParsable<S>.Parse(text s, IFormatProvider? provider)
        => S.TryParse(s, provider).OkOrThrow();

    static bool ISpanParsable<S>.TryParse(text s, IFormatProvider? provider, [MaybeNullWhen(false)] out S result)
        => S.TryParse(s, provider).IsOk(out result);

    static Result<S, Exception> ITryParsable<S>.TryParse([NotNullWhen(true)] string? str, IFormatProvider? provider)
        => S.TryParse(str.AsSpan(), provider);

    static abstract Result<S, Exception> TryParse(text txt, IFormatProvider? provider = default);
}

[PublicAPI]
public interface ITryUtf8SpanParsable<S> : IUtf8SpanParsable<S>
    where S : ITryUtf8SpanParsable<S>
{
    static S IUtf8SpanParsable<S>.Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider)
        => S.TryParse(utf8Text, provider).OkOrThrow();

    static bool IUtf8SpanParsable<S>.TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, [MaybeNullWhen(false)] out S result)
        => S.TryParse(utf8Text, provider).IsOk(out result);

    static abstract Result<S, Exception> TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider = default);
}

[PublicAPI]
public interface ITryNumberParsable<S> : ITrySpanParsable<S>
    where S : ITryNumberParsable<S>
{
    static virtual S Parse(text txt, NumberStyles numberStyle, IFormatProvider? provider = default)
        => S.TryParse(txt, numberStyle, provider).OkOrThrow();

    static virtual bool TryParse(text txt, NumberStyles numberStyle, IFormatProvider? provider, [MaybeNullWhen(false)] out S result)
        => S.TryParse(txt, numberStyle, provider).IsOk(out result);

    static abstract Result<S, Exception> TryParse(text txt, NumberStyles numberStyle, IFormatProvider? provider = null);
}

[PublicAPI]
public interface ITryUtf8NumberParsable<S> : ITryUtf8SpanParsable<S>
    where S : ITryUtf8NumberParsable<S>
{
    static virtual S Parse(ReadOnlySpan<byte> utf8Text, NumberStyles numberStyle, IFormatProvider? provider = default)
        => S.TryParse(utf8Text, numberStyle, provider).OkOrThrow();

    static virtual bool TryParse(ReadOnlySpan<byte> utf8Text, NumberStyles numberStyle, IFormatProvider? provider, [MaybeNullWhen(false)] out S result)
        => S.TryParse(utf8Text, numberStyle, provider).IsOk(out result);

    static abstract Result<S, Exception> TryParse(ReadOnlySpan<byte> utf8Text, NumberStyles numberStyle, IFormatProvider? provider = null);
}