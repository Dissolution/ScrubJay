using System.Text.Json;

namespace ScrubJay.Json;

public readonly record struct JsonPosition
{
    public readonly string? Path;
    public readonly long? LineNumber;
    public readonly long? BytePositionInLine;

    public JsonPosition(string? path, long? lineNumber, long? bytePositionInLine)
    {
        Path = path;
        LineNumber = lineNumber;
        BytePositionInLine = bytePositionInLine;
    }
}

[PublicAPI]
public static class JsonExceptionExtensions
{
    extension(JsonException)
    {
        public static JsonException InvalidTokenType(
            JsonTokenType currentTokenType,
            JsonTokenType expectedTokenType,
            JsonPosition position = default)
        {
            var ex = new JsonException(
                message: $"Invalid JsonTokenType: Found {currentTokenType}, expected {expectedTokenType}.",
                path: position.Path,
                lineNumber: position.LineNumber,
                bytePositionInLine: position.BytePositionInLine);
            return ex;
        }
        
        public static JsonException InvalidPropertyName(
            string? currentPropertyName,
            string? expectedPropertyName,
            JsonPosition position = default)
        {
            var ex = new JsonException(
                message: $"Invalid Json Property Name: Found \"{currentPropertyName}\", expected \"{expectedPropertyName}\".",
                path: position.Path,
                lineNumber: position.LineNumber,
                bytePositionInLine: position.BytePositionInLine);
            return ex;
        }
    }
}