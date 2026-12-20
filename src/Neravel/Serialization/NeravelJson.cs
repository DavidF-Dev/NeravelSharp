using System.Text.Json;

namespace Neravel.Serialization;

// Reads and writes a Neravel value as a JSON string in its G format, as a value or a property name.
internal static class NeravelJson<T>
    where T : struct, ISpanParsable<T>, IUtf8SpanParsable<T>, IUtf8SpanFormattable
{
    // Longer than any G form.
    private const int MaxLength = 64;
    private const int MaxEscapedLength = MaxLength * 6;

    public static T Read(ref Utf8JsonReader reader)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException($"Expected a JSON string for {typeof(T).Name}.");
        }

        return ReadCore(ref reader);
    }

    public static T ReadAsPropertyName(ref Utf8JsonReader reader) => ReadCore(ref reader);

    public static void Write(Utf8JsonWriter writer, T value)
    {
        ArgumentNullException.ThrowIfNull(writer);
        Span<byte> buffer = stackalloc byte[MaxLength];
        writer.WriteStringValue(Format(value, buffer));
    }

    public static void WriteAsPropertyName(Utf8JsonWriter writer, T value)
    {
        ArgumentNullException.ThrowIfNull(writer);
        Span<byte> buffer = stackalloc byte[MaxLength];
        writer.WritePropertyName(Format(value, buffer));
    }

    private static ReadOnlySpan<byte> Format(T value, Span<byte> buffer)
    {
        if (!value.TryFormat(buffer, out int written, default, null))
        {
            throw new InvalidOperationException("The formatted text exceeded its expected length.");
        }

        return buffer[..written];
    }

    private static T ReadCore(ref Utf8JsonReader reader)
    {
        T result;
        bool parsed;
        if (!reader.HasValueSequence && !reader.ValueIsEscaped)
        {
            parsed = T.TryParse(reader.ValueSpan, null, out result);
        }
        else
        {
            // Unescaped text is never longer in characters than the escaped bytes, and a valid
            // value escapes to at most six bytes per character.
            long length = reader.HasValueSequence ? reader.ValueSequence.Length : reader.ValueSpan.Length;
            Span<char> buffer = stackalloc char[MaxEscapedLength];
            result = default;
            parsed = length <= MaxEscapedLength
                && T.TryParse(buffer[..reader.CopyString(buffer)], null, out result);
        }

        return parsed ? result : throw new JsonException($"The JSON value is not a valid {typeof(T).Name}.");
    }
}
