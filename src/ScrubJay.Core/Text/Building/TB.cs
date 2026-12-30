namespace ScrubJay.Text.Building;

[PublicAPI]
public static class TB
{
    public static void Newline(TextWriter writer)
        => writer?.WriteNewLine();

    public static void Write<T>(TextWriter writer, T? value)
        where T : allows ref struct
        => writer?.Write<T>(value);

    public static void Format<T>(TextWriter writer, T? value)
        => writer?.WriteFormatted<T>(value, default, default);

    public static void Format<T>(TextWriter writer, T? value, string? format)
        => writer?.WriteFormatted<T>(value, format, default);

    public static void Format<T>(TextWriter writer, T? value, string? format, IFormatProvider? provider)
        => writer?.WriteFormatted<T>(value, format, provider);

    public static Action<TextWriter> Write(char ch)
        => writer => writer.Write(ch);

    public static Action<TextWriter> Write(string? str)
        => writer => writer.Write(str);

    public static Action<TextWriter> Write<T>(T? value)
        => writer => writer.Write<T>(value);

    public static Action<TextWriter> Format<T>(T? value)
        => writer => writer.WriteFormatted<T>(value, default, default);

    public static Action<TextWriter> Format<T>(T? value, string? format)
        => writer => writer.WriteFormatted<T>(value, format, default);

    public static Action<TextWriter> Format<T>(T? value, string? format, IFormatProvider? provider)
        => writer => writer.WriteFormatted<T>(value, format, provider);
}