using System.Text.Json;
using System.Text.Json.Serialization;

namespace ScrubJay.Json.Functional;

/// <summary>
/// A <see cref="JsonConverter{T}"/> that works with <see cref="Option{T}"/>
/// </summary>
/// <typeparam name="T"></typeparam>
[PublicAPI]
public sealed class OptionJsonConverter<T> : JsonConverter<Option<T>>
{
    public override Option<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return default;
        }

        var converter = options.TryGetConverter<T>().OkOrThrow();
        var value = converter.Read(ref reader, options);
        return value!;
    }

    public override void Write(Utf8JsonWriter writer, Option<T> option, JsonSerializerOptions options)
    {
        if (option.IsSome(out var value))
        {
            var converter = options.TryGetConverter<T>().OkOrThrow();
            converter.Write(writer, value, options);
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}