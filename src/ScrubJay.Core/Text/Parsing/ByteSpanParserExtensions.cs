global using ByteParser = ScrubJay.Text.Parsing.SpanParser<byte>;
using System.Globalization;

namespace ScrubJay.Text.Parsing;

[PublicAPI]
public static class ByteSpanParserExtensions
{
    extension(SpanParser<byte> parser)
    {
        public void MatchAscii(char ch)
        {
            if (!char.IsAscii(ch))
                throw Ex.Arg(ch);
            parser.Match((byte)ch);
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

            bool parsed = N.TryParsePartial(parser.NextItems, numberStyle, provider, out number!, out int bytesConsumed);
            if (!parsed)
            {
                parser.ReportError(args: new() { numberStyle, provider });
                return;
            }

            parser._position += bytesConsumed;
        }
    }
}