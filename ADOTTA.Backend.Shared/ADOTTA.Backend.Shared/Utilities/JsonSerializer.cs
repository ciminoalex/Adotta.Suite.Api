using System.Text.Json;
using System.Text.Json.Serialization;

namespace ADOTTA.Backend.Shared.Utilities;

public static class JsonSerializer
{
    private static readonly JsonSerializerOptions DefaultOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static string Serialize<T>(T obj, JsonSerializerOptions? options = null)
    {
        return System.Text.Json.JsonSerializer.Serialize(obj, options ?? DefaultOptions);
    }

    public static T? Deserialize<T>(string json, JsonSerializerOptions? options = null)
    {
        if (string.IsNullOrEmpty(json))
            return default;

        try
        {
            return System.Text.Json.JsonSerializer.Deserialize<T>(json, options ?? DefaultOptions);
        }
        catch (JsonException)
        {
            return default;
        }
    }

    public static T? Deserialize<T>(ReadOnlySpan<byte> json, JsonSerializerOptions? options = null)
    {
        try
        {
            return System.Text.Json.JsonSerializer.Deserialize<T>(json.ToArray(), options ?? DefaultOptions);
        }
        catch (JsonException)
        {
            return default;
        }
    }

    public static byte[] SerializeToBytes<T>(T obj, JsonSerializerOptions? options = null)
    {
        return System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(obj, options ?? DefaultOptions);
    }

    public static JsonDocument ParseDocument(string json)
    {
        return JsonDocument.Parse(json);
    }

    public static JsonDocument ParseDocument(ReadOnlySpan<byte> json)
    {
        return JsonDocument.Parse(json.ToArray());
    }

    public static bool TryDeserialize<T>(string json, out T? result, JsonSerializerOptions? options = null)
    {
        result = default;
        
        if (string.IsNullOrEmpty(json))
            return false;

        try
        {
            result = System.Text.Json.JsonSerializer.Deserialize<T>(json, options ?? DefaultOptions);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    public static bool IsValidJson(string json)
    {
        if (string.IsNullOrEmpty(json))
            return false;

        try
        {
            JsonDocument.Parse(json);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    public static string FormatJson(string json)
    {
        if (!IsValidJson(json))
            return json;

        try
        {
            using var document = JsonDocument.Parse(json);
            return System.Text.Json.JsonSerializer.Serialize(document, DefaultOptions);
        }
        catch
        {
            return json;
        }
    }
}
