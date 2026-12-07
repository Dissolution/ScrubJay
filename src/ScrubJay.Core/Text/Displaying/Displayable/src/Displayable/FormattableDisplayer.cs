using ScrubJay.Text.Building;

namespace ScrubJay.Text.Displaying.Displayable.Displayable;

public class FormattableDisplayer<T> : Displayer<T>
    where T : IFormattable
{
    public string? Format { get; init; }
    public IFormatProvider? Provider { get; init; }

    public FormattableDisplayer()
    {
    }

    public FormattableDisplayer(string? format)
    {
        Format = format;
    }

    public FormattableDisplayer(string? format, IFormatProvider? provider)
    {
        Format = format;
        Provider = provider;
    }

    public override void DisplayTo(in T value, TextBuilderBase textBuilder)
    {
        string? str = value.ToString(Format, Provider);
        textBuilder.Write(str);
    }
}