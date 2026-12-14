namespace ScrubJay.Text.Building;

[PublicAPI]
public static class TB
{
    public static void Newline(TextWriter writer)
    {
        writer.WriteNewLine();
    }

    public static void Write<T>(TextWriter writer, T? value)
    {
        writer.Write<T>(value);
    }
}