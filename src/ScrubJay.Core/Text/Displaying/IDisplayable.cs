using ScrubJay.Text.Building;
using TextWriter = ScrubJay.Text.Building.TextWriter;

namespace ScrubJay.Text.Displaying;

[PublicAPI]
public interface IDisplayable
{
    string Display()
    {
        using var builder = Building.TextBuilder.New;
        this.DisplayTo(builder);
        return builder.ToString();
    }

    void DisplayTo(TextWriter textBuilder);
}