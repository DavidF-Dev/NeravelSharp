using Neravel.Web.Model;

namespace Neravel.Web.Tests.Model;

public class TimeConverterTests
{
    private static TimeConverter Create() => new(NeravelTime.Midnight);

    [Fact]
    public void SetCivil_1500_IsHour62()
    {
        var converter = Create();

        converter.SetCivil("15:00:00");

        Assert.Null(converter.CivilError);
        Assert.Equal("62", converter.HourText);
        Assert.Equal("50", converter.MinuteText);
        Assert.Equal("00", converter.TickText);
        Assert.Equal("625:000", converter.Face.Standard);
        Assert.Equal("62:50", converter.Face.HoursAndMinutes);
        Assert.Equal("62.50%", converter.Face.PercentText);
    }

    [Fact]
    public void SetCivil_WithoutSeconds_IsAccepted()
    {
        var converter = Create();

        converter.SetCivil("15:03");

        Assert.Equal("627:083", converter.Face.Standard);
        Assert.Equal("62:70", converter.Face.HoursAndMinutes);
    }

    [Fact]
    public void SetCivil_KeepsTheTextAsTyped()
    {
        var converter = Create();

        converter.SetCivil("15:03");

        Assert.Equal("15:03", converter.CivilText);
    }

    [Theory]
    [InlineData(null, "Enter a time.")]
    [InlineData("", "Enter a time.")]
    [InlineData("25:00", "Enter a time such as 15:03:00.")]
    [InlineData("3pm", "Enter a time such as 15:03:00.")]
    public void SetCivil_BadText_ShowsMessageAndKeepsResult(string? text, string message)
    {
        var converter = Create();

        converter.SetCivil(text);

        Assert.Equal(message, converter.CivilError);
        Assert.Equal("000:000", converter.Face.Standard);
    }

    [Fact]
    public void SetNeravelParts_UpdateCivilTimeAndPercentage()
    {
        var converter = Create();

        converter.SetHour("62");
        converter.SetMinute("70");
        converter.SetTick("83");

        Assert.Equal("627:083", converter.Face.Standard);
        Assert.Equal("15:02:59", converter.CivilText);
        Assert.Equal("15:02:59.9712", converter.CivilExact);
        Assert.Equal("62.70%", converter.Face.PercentText);
    }

    [Fact]
    public void SetNeravelParts_ToMidday_IsTwelveOClockExactly()
    {
        var converter = Create();

        converter.SetHour("50");

        Assert.Equal("500:000", converter.Face.Standard);
        Assert.Equal("12:00:00", converter.CivilExact);
    }

    [Theory]
    [InlineData("100", "Neravel hours run from 0 to 99.")]
    [InlineData("-1", "Neravel hours run from 0 to 99.")]
    [InlineData("x", "Neravel hours run from 0 to 99.")]
    [InlineData("", "Enter Neravel hours from 0 to 99.")]
    public void SetHour_BadText_ShowsMessageAndKeepsResult(string text, string message)
    {
        var converter = new TimeConverter(new NeravelTime(62, 50, 0));

        converter.SetHour(text);

        Assert.Equal(message, converter.HourError);
        Assert.Equal("625:000", converter.Face.Standard);
    }

    [Fact]
    public void SetMinuteAndTick_BadText_ShowMessages()
    {
        var converter = Create();

        converter.SetMinute("100");
        converter.SetTick("abc");

        Assert.Equal("Neravel minutes run from 0 to 99.", converter.MinuteError);
        Assert.Equal("Ticks run from 0 to 99.", converter.TickError);
    }

    [Fact]
    public void SetHour_AfterFixingAnotherField_ClearsAllMessages()
    {
        var converter = Create();
        converter.SetMinute("100");

        converter.SetMinute("50");
        converter.SetHour("62");

        Assert.Null(converter.MinuteError);
        Assert.Null(converter.HourError);
        Assert.Equal("625:000", converter.Face.Standard);
    }

    [Theory]
    [InlineData("62.5", "625:000", "15:00:00")]
    [InlineData("25", "250:000", "06:00:00")]
    [InlineData("0", "000:000", "00:00:00")]
    [InlineData("100", "999:999", "23:59:59")]
    public void SetPercent_MovesEveryOtherForm(string percent, string standard, string civil)
    {
        var converter = Create();

        converter.SetPercent(percent);

        Assert.Equal(standard, converter.Face.Standard);
        Assert.Equal(civil, converter.CivilText);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("-3")]
    public void SetPercent_BadText_IsIgnored(string? text)
    {
        var converter = new TimeConverter(new NeravelTime(62, 50, 0));

        converter.SetPercent(text);

        Assert.Equal("625:000", converter.Face.Standard);
    }
}
