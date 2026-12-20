using System.Text.Json;
using System.Text.Json.Serialization;

namespace Neravel.Serialization;

/// <summary>
/// Converts times of day to and from JSON strings in the <c>G</c> format, for example <c>625:000</c>, as values and as property names.
/// </summary>
/// <remarks>Applied to <see cref="NeravelTime"/> automatically; there is no need to register it.</remarks>
public sealed class NeravelTimeJsonConverter : JsonConverter<NeravelTime>
{
    /// <inheritdoc/>
    /// <exception cref="JsonException">The token is not a string, or the string is not in the <c>G</c> format.</exception>
    public override NeravelTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NeravelJson<NeravelTime>.Read(ref reader);

    /// <inheritdoc/>
    /// <exception cref="JsonException">The property name is not in the <c>G</c> format.</exception>
    public override NeravelTime ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NeravelJson<NeravelTime>.ReadAsPropertyName(ref reader);

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, NeravelTime value, JsonSerializerOptions options) =>
        NeravelJson<NeravelTime>.Write(writer, value);

    /// <inheritdoc/>
    public override void WriteAsPropertyName(Utf8JsonWriter writer, NeravelTime value, JsonSerializerOptions options) =>
        NeravelJson<NeravelTime>.WriteAsPropertyName(writer, value);
}
