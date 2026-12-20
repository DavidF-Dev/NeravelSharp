using System.Text.Json;
using System.Text.Json.Serialization;

namespace Neravel.Serialization;

/// <summary>
/// Converts durations to and from JSON strings in the <c>G</c> format, for example <c>6.25 nh</c>, as values and as property names.
/// </summary>
/// <remarks>Applied to <see cref="NeravelDuration"/> automatically; there is no need to register it.</remarks>
public sealed class NeravelDurationJsonConverter : JsonConverter<NeravelDuration>
{
    /// <inheritdoc/>
    /// <exception cref="JsonException">The token is not a string, or the string is not in the <c>G</c> format.</exception>
    public override NeravelDuration Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NeravelJson<NeravelDuration>.Read(ref reader);

    /// <inheritdoc/>
    /// <exception cref="JsonException">The property name is not in the <c>G</c> format.</exception>
    public override NeravelDuration ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NeravelJson<NeravelDuration>.ReadAsPropertyName(ref reader);

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, NeravelDuration value, JsonSerializerOptions options) =>
        NeravelJson<NeravelDuration>.Write(writer, value);

    /// <inheritdoc/>
    public override void WriteAsPropertyName(Utf8JsonWriter writer, NeravelDuration value, JsonSerializerOptions options) =>
        NeravelJson<NeravelDuration>.WriteAsPropertyName(writer, value);
}
