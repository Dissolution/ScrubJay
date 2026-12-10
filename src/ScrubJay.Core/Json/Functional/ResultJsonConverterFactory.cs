using System.Text.Json;
using System.Text.Json.Serialization;
using ScrubJay.Reflection.Extensions;

namespace ScrubJay.Json.Functional;

[PublicAPI]
public sealed class ResultJsonConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert)
    {
        if (!typeToConvert.IsGenericType)
            return false;
        var genericType = typeToConvert.GetGenericTypeDefinition();
        return genericType == typeof(Result<,>);
    }

    public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        if (!typeToConvert.IsGenericType)
            throw new JsonException();

        var genericTypeDef = typeToConvert.GetGenericTypeDefinition();
        var genericTypes = typeToConvert.GetGenericArguments();

        if (genericTypeDef == typeof(Result<,>))
        {
            return Activator.CreateInstance(typeof(ResultJsonConverter<,>).MakeGeneric(genericTypes)) as JsonConverter;
        }

        throw new JsonException();
    }
}