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

    public static Action<TextWriter> Write(char ch) => writer => writer.Write(ch);
    
    public static Action<TextWriter> Write(string? str) => writer => writer.Write(str);

    public static Action<TextWriter> Write<T>(T? value) => writer => writer.Write<T>(value);
}