using Neravel.Web.Model;

namespace Neravel.Web.Tests.Model;

public class DateConverterTests
{
    private static DateConverter Create() => new(Zones.Date(2027, 1, 1));

    [Fact]
    public void Constructor_FillsBothSides()
    {
        var converter = new DateConverter(Zones.Date(2027, 1, 15));

        Assert.Equal("2027-01-15", converter.CivilText);
        Assert.Equal("2027", converter.YearText);
        Assert.Equal(NeravelMonth.B, converter.Month);
        Assert.Equal(1, converter.Day);
    }

    [Fact]
    public void SetCivil_ValidDate_UpdatesNeravelSide()
    {
        var converter = Create();

        converter.SetCivil("2027-01-15");

        Assert.Null(converter.CivilError);
        Assert.Equal("2027-B01", converter.Description.Sortable);
        Assert.Equal("01B27", converter.Description.Display);
        Assert.Equal(NeravelMonth.B, converter.Month);
        Assert.Equal(1, converter.Day);
    }

    [Theory]
    [InlineData("2027-12-31", "2027-Z15")]
    [InlineData("2028-12-31", "2028-Z16")]
    public void SetCivil_NewYearsEve_IsAThresholdDay(string civil, string expected)
    {
        var converter = Create();

        converter.SetCivil(civil);

        Assert.Equal(expected, converter.Description.Sortable);
        Assert.True(converter.Description.IsThreshold);
    }

    [Theory]
    [InlineData(null, "Enter a date.")]
    [InlineData("", "Enter a date.")]
    [InlineData("15/01/2027", "Enter a date such as 2027-01-15.")]
    [InlineData("2027-02-30", "Enter a date such as 2027-01-15.")]
    [InlineData("tomorrow", "Enter a date such as 2027-01-15.")]
    public void SetCivil_BadText_ShowsMessageAndKeepsResult(string? text, string message)
    {
        var converter = Create();

        converter.SetCivil(text);

        Assert.Equal(message, converter.CivilError);
        Assert.Equal("2027-A01", converter.Description.Sortable);
        Assert.Equal(text ?? string.Empty, converter.CivilText);
    }

    [Fact]
    public void SetMonthAndDay_UpdateCivilSide()
    {
        var converter = Create();

        converter.SetMonth(NeravelMonth.B);
        converter.SetDay(14);

        Assert.Equal("2027-01-28", converter.CivilText);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("10000")]
    [InlineData("-5")]
    [InlineData("twenty")]
    [InlineData("")]
    public void SetYear_OutOfRange_ShowsMessageAndKeepsResult(string text)
    {
        var converter = Create();

        converter.SetYear(text);

        Assert.Equal("Enter a year from 1 to 9999.", converter.YearError);
        Assert.Equal("2027-A01", converter.Description.Sortable);
    }

    [Fact]
    public void SetMonth_WhileYearInvalid_KeepsResultUntilYearIsFixed()
    {
        var converter = Create();

        converter.SetYear("abc");
        converter.SetMonth(NeravelMonth.C);
        Assert.Equal("2027-A01", converter.Description.Sortable);

        converter.SetYear("2030");
        Assert.Null(converter.YearError);
        Assert.Equal("2030-C01", converter.Description.Sortable);
    }

    [Fact]
    public void DayOptions_RegularMonth_AreOneToFourteen()
    {
        var converter = Create();

        Assert.Equal(Enumerable.Range(1, 14), converter.DayOptions);
    }

    [Theory]
    [InlineData("2027", 15)]
    [InlineData("2028", 16)]
    public void DayOptions_MonthZ_IncludeTheYearsThresholdDays(string year, int last)
    {
        var converter = Create();

        converter.SetYear(year);
        converter.SetMonth(NeravelMonth.Z);

        Assert.Equal(Enumerable.Range(1, last), converter.DayOptions);
    }

    [Fact]
    public void SetYear_FromLeapYearZ16ToCommonYear_MovesToZ15()
    {
        var converter = Create();
        converter.SetYear("2028");
        converter.SetMonth(NeravelMonth.Z);
        converter.SetDay(16);
        Assert.Equal("2028-12-31", converter.CivilText);

        converter.SetYear("2027");

        Assert.Equal(15, converter.Day);
        Assert.Equal("2027-12-31", converter.CivilText);
    }

    [Fact]
    public void SetMonth_FromThresholdDayToRegularMonth_MovesToDay14()
    {
        var converter = new DateConverter(Zones.Date(2027, 12, 31));

        converter.SetMonth(NeravelMonth.A);

        Assert.Equal(14, converter.Day);
        Assert.Equal("2027-A14", converter.Description.Sortable);
    }

    [Fact]
    public void SetDay_PastTheMonth_IsClamped()
    {
        var converter = Create();

        converter.SetDay(16);

        Assert.Equal(14, converter.Day);
    }

    [Fact]
    public void SetYear_FirstAndLastYears_AreAccepted()
    {
        var converter = Create();

        converter.SetYear("1");
        Assert.Equal("0001-01-01", converter.CivilText);

        converter.SetYear("9999");
        converter.SetMonth(NeravelMonth.Z);
        converter.SetDay(15);
        Assert.Equal("9999-12-31", converter.CivilText);
    }
}
