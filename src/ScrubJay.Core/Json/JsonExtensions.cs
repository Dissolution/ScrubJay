using System.Text.Json;
using System.Text.Json.Serialization;

namespace ScrubJay.Json;

[PublicAPI]
public static class JsonExtensions
{
    extension(JsonSerializerOptions options)
    {
        public JsonConverter<T> GetConverter<T>() => options.TryGetConverter<T>().OkOrThrow();
        
        public Result<JsonConverter<T>, Exception> TryGetConverter<T>()
        {
            try
            {
                var converter = options.GetConverter(typeof(T)) as JsonConverter<T>;
                if (converter is not null)
                    return converter;
                return new JsonException($"Could not find a JsonConverter for type '{typeof(T).Alias}'.");
            }
            catch (Exception ex)
            {
                return ex;
            }
        }
    }

    extension<T>(JsonConverter<T> converter)
    {
        public T? Read(ref Utf8JsonReader reader, JsonSerializerOptions options) => converter.Read(ref reader, typeof(T), options);
    }
}