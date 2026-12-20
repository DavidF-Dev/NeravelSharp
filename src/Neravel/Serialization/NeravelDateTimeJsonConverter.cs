using System.Text.Json;
using System.Text.Json.Serialization;

namespace Neravel.Serialization;

/// <summary>
/// Converts dates and times to and from JSON strings in the <c>G</c> format, for example <c>2027-B01 500:000</c>, as values and as property names.
/// </summary>
/// <remarks>Applied to <see cref="NeravelDateTime"/> automatically; there is no need to register it.</remarks>
public sealed class NeravelDateTimeJsonConverter : JsonConverter<NeravelDateTime>
{
    /// <inheritdoc/>
    /// <exception cref="JsonException">The token is not a string, or the string is not in the <c>G</c> format.</exception>
    public override NeravelDateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NeravelJson<NeravelDateTime>.Read(ref reader);

    /// <inheritdoc/>
    /// <exception cref="JsonException">The property name is not in the <c>G</c> format.</exception>
    public override NeravelDateTime ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NeravelJson<NeravelDateTime>.ReadAsPropertyName(ref reader);

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, NeravelDateTime value, JsonSerializerOptions options) =>
        NeravelJson<NeravelDateTime>.Write(writer, value);

    /// <inheritdoc/>
    public override void WriteAsPropertyName(Utf8JsonWriter writer, NeravelDateTime value, JsonSerializerOptions options) =>
        NeravelJson<NeravelDateTime>.WriteAsPropertyName(writer, value);
}
