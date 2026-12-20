using System.Text.Json;
using System.Text.Json.Serialization;

namespace Neravel.Serialization;

/// <summary>
/// Converts month pairs to and from JSON strings in the <c>G</c> format, for example <c>2027-A+B</c>, as values and as property names.
/// </summary>
/// <remarks>Applied to <see cref="NeravelMonthPair"/> automatically; there is no need to register it.</remarks>
public sealed class NeravelMonthPairJsonConverter : JsonConverter<NeravelMonthPair>
{
    /// <inheritdoc/>
    /// <exception cref="JsonException">The token is not a string, or the string is not in the <c>G</c> format.</exception>
    public override NeravelMonthPair Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NeravelJson<NeravelMonthPair>.Read(ref reader);

    /// <inheritdoc/>
    /// <exception cref="JsonException">The property name is not in the <c>G</c> format.</exception>
    public override NeravelMonthPair ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        NeravelJson<NeravelMonthPair>.ReadAsPropertyName(ref reader);

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, NeravelMonthPair value, JsonSerializerOptions options) =>
        NeravelJson<NeravelMonthPair>.Write(writer, value);

    /// <inheritdoc/>
    public override void WriteAsPropertyName(Utf8JsonWriter writer, NeravelMonthPair value, JsonSerializerOptions options) =>
        NeravelJson<NeravelMonthPair>.WriteAsPropertyName(writer, value);
}
