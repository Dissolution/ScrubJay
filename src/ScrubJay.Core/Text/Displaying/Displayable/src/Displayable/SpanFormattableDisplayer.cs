using ScrubJay.Text.Building;
using TextWriter = ScrubJay.Text.Building.TextWriter;

namespace ScrubJay.Text.Displaying.Displayable.Displayable;

public class SpanFormattableDisplayer<T> : FormattableDisplayer<T>
    where T : ISpanFormattable
{
    public SpanFormattableDisplayer()
    {
    }

    public SpanFormattableDisplayer(string? format) : base(format)
    {
    }

    public SpanFormattableDisplayer(string? format, IFormatProvider? provider) : base(format, provider)
    {
    }

    public override void DisplayTo(in T value, TextWriter textBuilder)
    {
        int charsWritten;
        while (!value.TryFormat(textBuilder.Available, out charsWritten, Format, Provider))
        {
            throw Ex.NotImplemented();
        }
    }
}