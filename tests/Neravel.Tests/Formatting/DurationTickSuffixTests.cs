namespace Neravel.Tests.Formatting;

public class DurationTickSuffixTests
{
    [Theory]
    [InlineData("1 tick", 1)]
    [InlineData("-1 tick", -1)]
    [InlineData("1 ticks", 1)]
    [InlineData("2 ticks", 2)]
    public void ParseExact_TickFormat_AcceptsSingularOnlyForOne(string text, long expected)
    {
        Assert.Equal(NeravelDuration.FromTicks(expected), NeravelDuration.ParseExact(text, "t"));
    }

    [Theory]
    [InlineData("2 tick")]
    [InlineData("0 tick")]
    [InlineData("11 tick")]
    public void TryParseExact_SingularWithOtherCounts_Fails(string text)
    {
        Assert.False(NeravelDuration.TryParseExact(text, "t", out _));
    }
}
