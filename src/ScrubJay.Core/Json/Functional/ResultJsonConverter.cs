using System.Text.Json;
using System.Text.Json.Serialization;

namespace ScrubJay.Json.Functional;

/// <summary>
/// A <see cref="JsonConverter{T}"/> that works with <see cref="Result{T,E}"/>
/// </summary>
[PublicAPI]
public sealed class ResultJsonConverter<T, E> : JsonConverter<Result<T, E>>
{
    public override Result<T, E> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw JsonException.InvalidTokenType(reader.TokenType, JsonTokenType.StartObject);

        _ = reader.Read();

        if (reader.TokenType != JsonTokenType.PropertyName)
            throw JsonException.InvalidTokenType(reader.TokenType, JsonTokenType.PropertyName);

        Result<T, E> result;

        if (reader.ValueTextEquals("ok"u8) && reader.Read())
        {
            var converter = options.GetConverter<T>();
            var value = converter.Read(ref reader, options);
            result = Result<T, E>.Ok(value!);
        }
        else if (reader.ValueTextEquals("error"u8) && reader.Read())
        {
            var converter = options.GetConverter<E>();
            var error = converter.Read(ref reader, options);
            result = Result<T, E>.Error(error!);
        }
        else
        {
            throw JsonException.InvalidPropertyName(reader.GetString(), "ok  |  error");
        }

        if (!reader.Read() || reader.TokenType != JsonTokenType.EndObject)
            throw JsonException.InvalidTokenType(reader.TokenType, JsonTokenType.EndObject);

        return result;
    }

    public override void Write(Utf8JsonWriter writer, Result<T, E> result, JsonSerializerOptions options)
    {
        writer.WriteStartObject();

        if (result.IsOk(out var ok, out var error))
        {
            writer.WritePropertyName("ok");
            var converter = options.GetConverter<T>()!;
            converter.Write(writer, ok, options);
        }
        else
        {
            writer.WritePropertyName("error");
            var converter = options.GetConverter<E>()!;
            converter.Write(writer, error, options);
        }

        writer.WriteEndObject();
    }
}