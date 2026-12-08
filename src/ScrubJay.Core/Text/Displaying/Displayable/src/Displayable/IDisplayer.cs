using ScrubJay.Text.Building;
using TextWriter = ScrubJay.Text.Building.TextWriter;

namespace ScrubJay.Text.Displaying.Displayable.Displayable;

[PublicAPI]
public interface IDisplayer
{
}

[PublicAPI]
public interface IDisplayer<T>
#if NET9_0_OR_GREATER
    where T : allows ref struct
#endif
{
    void DisplayTo(in T value, TextWriter textBuilder);
}

public abstract class Displayer<T> : Displayer, IDisplayer<T>
{
    public abstract void DisplayTo(in T value, TextWriter textBuilder);
}