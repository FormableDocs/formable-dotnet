using System.Text.Json;
using System.Text.Json.Serialization;

namespace Formable.Internal;

internal sealed class StringEnumConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert) =>
        typeToConvert.IsEnum || Nullable.GetUnderlyingType(typeToConvert)?.IsEnum == true;

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var enumType = Nullable.GetUnderlyingType(typeToConvert) ?? typeToConvert;
        var converterType = typeof(StringEnumConverter<>).MakeGenericType(enumType);
        return (JsonConverter)Activator.CreateInstance(converterType)!;
    }
}

internal sealed class StringEnumConverter<T> : JsonConverter<T>
    where T : struct, Enum
{
    private static readonly bool Lowercase = typeof(T) == typeof(SignatureRequestFieldType);
    private static readonly T? Unknown = Enum.TryParse<T>("Unknown", out var unknown) ? unknown : null;

    public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var text = reader.GetString();
        if (text != null && Enum.TryParse<T>(text, ignoreCase: true, out var value) && Enum.IsDefined(value))
        {
            return value;
        }

        if (Unknown.HasValue)
        {
            return Unknown.Value;
        }

        throw new JsonException($"Unknown {typeof(T).Name} value: {text}");
    }

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        var name = value.ToString();
        writer.WriteStringValue(Lowercase ? name.ToLowerInvariant() : name);
    }
}
