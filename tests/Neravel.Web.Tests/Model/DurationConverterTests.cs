using Neravel.Web.Model;

namespace Neravel.Web.Tests.Model;

public class DurationConverterTests
{
    private static DurationConverter Create() => new(TimeSpan.Zero);

    [Fact]
    public void Presets_AreFilmWorkingDayAndLunch() =>
        Assert.Equal(
            ["a 90-minute film", "an 8-hour working day", "a 30-minute lunch"],
            DurationPreset.All.Select(preset => preset.Name));

    [Fact]
    public void SetCivil_NinetyMinuteFilm_IsSixAndAQuarterNeravelHours()
    {
        var converter = Create();

        converter.SetCivil(DurationPreset.All[0].Length);

        Assert.Equal("1", converter.HoursText);
        Assert.Equal("30", converter.MinutesText);
        Assert.Equal("6.25", converter.NeravelHoursText);
        Assert.Equal("6.25", converter.NeravelHours);
        Assert.Equal("625", converter.NeravelMinutes);
        Assert.Equal("62 500", converter.Ticks);
        Assert.Equal("6.25%", converter.PercentOfDay);
        Assert.Equal("1 h 30 min", converter.CivilLength);
        Assert.False(converter.IsRounded);
    }

    [Fact]
    public void SetCivil_EightHourDay_IsRoundedDownToATick()
    {
        var converter = Create();

        converter.SetCivil(DurationPreset.All[1].Length);

        Assert.Equal("33.3333", converter.NeravelHours);
        Assert.Equal("333 333", converter.Ticks);
        Assert.True(converter.IsRounded);
    }

    [Fact]
    public void SetCivil_ThirtyMinuteLunch_IsAboutTwoNeravelHours()
    {
        var converter = Create();

        converter.SetCivil(DurationPreset.All[2].Length);

        Assert.Equal("2.0833", converter.NeravelHours);
        Assert.True(converter.IsRounded);
    }

    [Fact]
    public void SetHoursAndMinutes_UpdateNeravelSide()
    {
        var converter = Create();

        converter.SetHours("2");
        converter.SetMinutes("24");

        Assert.Equal("10", converter.NeravelHoursText);
        Assert.False(converter.IsRounded);
    }

    [Fact]
    public void SetNeravelHours_One_Is14Minutes24Seconds()
    {
        var converter = Create();

        converter.SetNeravelHours("1");

        Assert.Null(converter.NeravelHoursError);
        Assert.Equal("14 min 24 s", converter.CivilLength);
        Assert.Equal("0", converter.HoursText);
        Assert.Equal("14", converter.MinutesText);
        Assert.Equal("1%", converter.PercentOfDay);
        Assert.False(converter.IsRounded);
    }

    [Fact]
    public void SetNeravelHours_DecimalComma_IsAccepted()
    {
        var converter = Create();

        converter.SetNeravelHours("6,25");

        Assert.Null(converter.NeravelHoursError);
        Assert.Equal("1 h 30 min", converter.CivilLength);
        Assert.Equal("6,25", converter.NeravelHoursText);
    }

    [Theory]
    [InlineData(null, "Enter a number of Neravel hours, such as 6.25.")]
    [InlineData("", "Enter a number of Neravel hours, such as 6.25.")]
    [InlineData("abc", "Enter a number of Neravel hours, such as 6.25.")]
    [InlineData("-1", "Enter a number of Neravel hours, such as 6.25.")]
    [InlineData("1.23456", "Use at most four decimal places: a tick is 0.0001 Neravel hours.")]
    [InlineData("100001", "Enter at most 100000 Neravel hours (1000 days).")]
    public void SetNeravelHours_BadText_ShowsMessageAndKeepsResult(string? text, string message)
    {
        var converter = new DurationConverter(TimeSpan.FromMinutes(90));

        converter.SetNeravelHours(text);

        Assert.Equal(message, converter.NeravelHoursError);
        Assert.Equal("6.25", converter.NeravelHours);
    }

    [Theory]
    [InlineData("24001", null)]
    [InlineData("x", null)]
    [InlineData(null, "60")]
    [InlineData(null, "-1")]
    public void SetCivil_BadText_ShowsMessageAndKeepsResult(string? hours, string? minutes)
    {
        var converter = new DurationConverter(TimeSpan.FromMinutes(90));

        if (hours is not null)
        {
            converter.SetHours(hours);
            Assert.Equal("Enter whole hours from 0 to 24000.", converter.HoursError);
        }

        if (minutes is not null)
        {
            converter.SetMinutes(minutes);
            Assert.Equal("Enter whole minutes from 0 to 59.", converter.MinutesError);
        }

        Assert.Equal("6.25", converter.NeravelHours);
    }

    [Fact]
    public void Limits_AreTheSameLengthOnBothSides() =>
        Assert.Equal(
            NeravelDuration.FromHours(DurationConverter.MaxNeravelHours),
            NeravelDuration.FromTimeSpan(TimeSpan.FromHours(DurationConverter.MaxCivilHours)));
}
