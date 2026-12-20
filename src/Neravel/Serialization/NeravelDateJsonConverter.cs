using System.Text.Json;
using System.Text.Json.Serialization;

namespace Neravel.Serialization;

/// <summary>
/// Converts dates to and from JSON strings in the <c>G</c> format, for example <c>2027-B01</c>, as values and as property names.
/// </summary>
/// <remarks>Applied to <see cref="NeravelDate"/> automatically; there is no need to register it.</remarks>
public sealed class NeravelDateJsonConverter : JsonConverter<NeravelDate>
{
    /// <inheritdoc/>
    /// <exception cref="JsonException">The token is not a string, or the string is not in the <c>G</c> format.</exception>
    public override NeravelDate Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NeravelJson<NeravelDate>.Read(ref reader);

    /// <inheritdoc/>
    /// <exception cref="JsonException">The property name is not in the <c>G</c> format.</exception>
    public override NeravelDate ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NeravelJson<NeravelDate>.ReadAsPropertyName(ref reader);

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, NeravelDate value, JsonSerializerOptions options) =>
        NeravelJson<NeravelDate>.Write(writer, value);

    /// <inheritdoc/>
    public override void WriteAsPropertyName(Utf8JsonWriter writer, NeravelDate value, JsonSerializerOptions options) =>
        NeravelJson<NeravelDate>.WriteAsPropertyName(writer, value);
}
