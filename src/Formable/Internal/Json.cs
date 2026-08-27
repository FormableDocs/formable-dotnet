namespace Formable.Internal;

internal static class Json
{
    internal static readonly System.Text.Json.JsonSerializerOptions Options = CreateOptions();

    private static System.Text.Json.JsonSerializerOptions CreateOptions()
    {
        var options = new System.Text.Json.JsonSerializerOptions
        {
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true,
        };
        options.Converters.Add(new StringEnumConverterFactory());
        return options;
    }

    internal static string Serialize(object value)
    {
        try
        {
            return System.Text.Json.JsonSerializer.Serialize(value, Options);
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new ArgumentException("Failed to serialize request body", ex);
        }
    }

    internal static T Deserialize<T>(string text)
    {
        try
        {
            return System.Text.Json.JsonSerializer.Deserialize<T>(text, Options)
                ?? throw new InvalidOperationException("Failed to parse Formable API response");
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Failed to parse Formable API response", ex);
        }
    }

    internal static object? Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        try
        {
            return ToObject(System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(text, Options));
        }
        catch (System.Text.Json.JsonException)
        {
            return text;
        }
    }

    internal static object? ToObject(System.Text.Json.JsonElement element) =>
        element.ValueKind switch
        {
            System.Text.Json.JsonValueKind.Object => element
                .EnumerateObject()
                .ToDictionary(property => property.Name, property => ToObject(property.Value), StringComparer.Ordinal),
            System.Text.Json.JsonValueKind.Array => element.EnumerateArray().Select(ToObject).ToList(),
            System.Text.Json.JsonValueKind.String => element.GetString(),
            System.Text.Json.JsonValueKind.Number when element.TryGetInt64(out var number) => number,
            System.Text.Json.JsonValueKind.Number => element.GetDouble(),
            System.Text.Json.JsonValueKind.True => true,
            System.Text.Json.JsonValueKind.False => false,
            System.Text.Json.JsonValueKind.Null => null,
            _ => element.GetRawText(),
        };
}
