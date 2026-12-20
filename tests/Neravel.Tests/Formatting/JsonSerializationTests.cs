using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Neravel.Tests.Formatting;

public class JsonSerializationTests
{
    private static readonly NeravelDate Date = new(2027, NeravelMonth.B, 1);
    private static readonly NeravelTime Time = NeravelTime.FromTickOfDay(625_000);
    private static readonly NeravelDateTime DateTime = new(Date, NeravelTime.FromTickOfDay(500_000));
    private static readonly NeravelDuration Duration = NeravelDuration.FromTicks(62_500);
    private static readonly JsonSerializerOptions SmallBufferOptions = new() { DefaultBufferSize = 1 };

    [Fact]
    public void Values_SerializeAsGStrings()
    {
        Assert.Equal("\"2027-B01\"", JsonSerializer.Serialize(Date));
        Assert.Equal("\"625:000\"", JsonSerializer.Serialize(Time));
        Assert.Equal("\"2027-B01 500:000\"", JsonSerializer.Serialize(DateTime));
        Assert.Equal("\"6.25 nh\"", JsonSerializer.Serialize(Duration));
    }

    [Fact]
    public void Values_Deserialize()
    {
        Assert.Equal(Date, JsonSerializer.Deserialize<NeravelDate>("\"2027-B01\""));
        Assert.Equal(Time, JsonSerializer.Deserialize<NeravelTime>("\"625:000\""));
        Assert.Equal(DateTime, JsonSerializer.Deserialize<NeravelDateTime>("\"2027-B01 500:000\""));
        Assert.Equal(Duration, JsonSerializer.Deserialize<NeravelDuration>("\"6.25 nh\""));
    }

    [Fact]
    public void Record_RoundTrips()
    {
        Appointment appointment = new(Date, Time, DateTime, Duration, null);

        string json = JsonSerializer.Serialize(appointment);

        Assert.Equal(
            "{\"Date\":\"2027-B01\",\"Time\":\"625:000\",\"Start\":\"2027-B01 500:000\",\"Length\":\"6.25 nh\",\"Until\":null}",
            json);
        Assert.Equal(appointment, JsonSerializer.Deserialize<Appointment>(json));
    }

    [Fact]
    public void NullableValue_RoundTrips()
    {
        Assert.Equal("\"2027-B01\"", JsonSerializer.Serialize<NeravelDate?>(Date));
        Assert.Equal(Date, JsonSerializer.Deserialize<NeravelDate?>("\"2027-B01\""));
        Assert.Null(JsonSerializer.Deserialize<NeravelDate?>("null"));
    }

    [Fact]
    public void DictionaryKeys_UseGFormat()
    {
        Dictionary<NeravelDate, int> byDate = new() { [Date] = 1, [Date.AddDays(14)] = 2 };
        Dictionary<NeravelTime, string> byTime = new() { [Time] = "noon-ish" };
        Dictionary<NeravelDateTime, int> byDateTime = new() { [DateTime] = 3 };
        Dictionary<NeravelDuration, int> byDuration = new() { [Duration] = 4 };

        string dateJson = JsonSerializer.Serialize(byDate);

        Assert.Equal("{\"2027-B01\":1,\"2027-C01\":2}", dateJson);
        Assert.Equal(byDate, JsonSerializer.Deserialize<Dictionary<NeravelDate, int>>(dateJson));
        Assert.Equal(byTime, JsonSerializer.Deserialize<Dictionary<NeravelTime, string>>(JsonSerializer.Serialize(byTime)));
        Assert.Equal(byDateTime, JsonSerializer.Deserialize<Dictionary<NeravelDateTime, int>>(JsonSerializer.Serialize(byDateTime)));
        Assert.Equal("{\"6.25 nh\":4}", JsonSerializer.Serialize(byDuration));
        Assert.Equal(byDuration, JsonSerializer.Deserialize<Dictionary<NeravelDuration, int>>("{\"6.25 nh\":4}"));
    }

    [Fact]
    public void EscapedString_Deserializes()
    {
        Assert.Equal(Date, JsonSerializer.Deserialize<NeravelDate>("\"\\u0032027-B01\""));
        Assert.Equal(Duration, JsonSerializer.Deserialize<NeravelDuration>("\"6.25\\u0020nh\""));
        Assert.Equal(
            new Dictionary<NeravelDate, int> { [Date] = 1 },
            JsonSerializer.Deserialize<Dictionary<NeravelDate, int>>("{\"\\u0032027-B01\":1}"));
    }

    [Fact]
    public async Task StreamedInSmallBuffers_Deserializes()
    {
        byte[] json = Encoding.UTF8.GetBytes("[\"2027-B01\",\"2028-Z16\"]");
        using MemoryStream stream = new(json);

        NeravelDate[]? dates = await JsonSerializer.DeserializeAsync<NeravelDate[]>(
            stream,
            SmallBufferOptions,
            TestContext.Current.CancellationToken);

        Assert.Equal(new[] { Date, new NeravelDate(2028, NeravelMonth.Z, 16) }, dates);
    }

    [Theory]
    [InlineData("\"2027-Z16\"")]
    [InlineData("\"2027-b01\"")]
    [InlineData("\"\"")]
    [InlineData("20270101")]
    [InlineData("true")]
    [InlineData("{}")]
    public void InvalidValue_ThrowsJsonException(string json)
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<NeravelDate>(json));
    }

    [Fact]
    public void InvalidPropertyName_ThrowsJsonException()
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Dictionary<NeravelDate, int>>("{\"2027-Z16\":1}"));
    }

    [Fact]
    public void LongEscapedValue_ThrowsJsonException()
    {
        string json = "\"" + string.Concat(Enumerable.Repeat("\\u0030", 400)) + "\"";

        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<NeravelDuration>(json));
    }

    // Source-generated serializers in other assemblies can only use a public converter.
    [Theory]
    [InlineData(typeof(NeravelDate))]
    [InlineData(typeof(NeravelTime))]
    [InlineData(typeof(NeravelDateTime))]
    [InlineData(typeof(NeravelDuration))]
    public void AttachedConverter_IsPublicWithParameterlessConstructor(Type type)
    {
        Type? converterType = type.GetCustomAttribute<JsonConverterAttribute>()?.ConverterType;

        Assert.NotNull(converterType);
        Assert.True(converterType.IsPublic);
        Assert.NotNull(converterType.GetConstructor(Type.EmptyTypes));
    }

    private sealed record Appointment(NeravelDate Date, NeravelTime Time, NeravelDateTime Start, NeravelDuration Length, NeravelDate? Until);
}
