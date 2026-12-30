global using TextParser = ScrubJay.Text.Parsing.SpanParser<char>;
using System.Globalization;
using ScrubJay.Comparison;

namespace ScrubJay.Text.Parsing;

[PublicAPI]
public static class CharSpanParserExtensions
{
    extension(SpanParser<char> parser)
    {
        public void Match(char ch, StringComparison comparison = StringComparison.Ordinal)
        {
            if (parser.HasError())
                return;

            if (parser._position < parser._span.Length && Relate.Equate(parser._span[parser._position], ch, comparison))
            {
                parser._position++;
                return;
            }

            parser.ReportError(args: new() { ch, comparison });
        }

        public void Match(scoped text txt, StringComparison comparison = StringComparison.Ordinal)
        {
            if (parser.HasError())
                return;

            if (parser._position + txt.Length <= parser._span.Length)
            {
                var slice = parser._span.Slice(parser._position, txt.Length);
                if (Relate.Equate(txt, slice, comparison))
                {
                    parser._position += txt.Length;
                    return;
                }
            }

            parser.ReportError(args: new() { txt, comparison });
        }

        public void ParsePartial<N>([MaybeNullWhen(false)] out N number)
            where N : INumberBase<N>
            => parser.ParsePartial<N>(NumberStyles.Default<N>(), provider: null, out number);

        public void ParsePartial<N>(
            NumberStyles numberStyle,
            [MaybeNullWhen(false)] out N number)
            where N : INumberBase<N>
            => parser.ParsePartial<N>(numberStyle, provider: null, out number);

        public void ParsePartial<N>(
            IFormatProvider? provider,
            [MaybeNullWhen(false)] out N number)
            where N : INumberBase<N>
            => parser.ParsePartial<N>(NumberStyles.Default<N>(), provider, out number);

        public void ParsePartial<N>(
            NumberStyles numberStyle,
            IFormatProvider? provider,
            [MaybeNullWhen(false)] out N number)
            where N : INumberBase<N>
        {
            if (parser.HasError())
            {
                number = default;
                return;
            }

            bool parsed = N.TryParsePartial(parser.NextItems, numberStyle, provider, out number!, out int charsConsumed);
            if (!parsed)
            {
                parser.ReportError(args: new() { numberStyle, provider });
                return;
            }

            parser._position += charsConsumed;
        }
    }
}