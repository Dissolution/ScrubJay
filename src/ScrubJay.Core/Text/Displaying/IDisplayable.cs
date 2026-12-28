using TextWriter = ScrubJay.Text.Building.TextWriter;

namespace ScrubJay.Text.Displaying;

[PublicAPI]
public interface IDisplayable
{
    string Display()
    {
        using var builder = Building.TextBuilder.Rent;
        this.DisplayTo(builder);
        return builder.ToString();
    }

    void DisplayTo(TextWriter textBuilder);
}