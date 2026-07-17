using System.Text.Json;
using System.Text.Json.Serialization;

namespace MinBok.Common;

/// <summary>
/// Serializes long values as strings to preserve precision in JavaScript
/// (Snowflake IDs exceed Number.MAX_SAFE_INTEGER = 2^53 - 1).
/// </summary>
public class LongToStringJsonConverter : JsonConverter<long>
{
    public override long Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
            return long.Parse(reader.GetString()!);
        return reader.GetInt64();
    }

    public override void Write(Utf8JsonWriter writer, long value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}
