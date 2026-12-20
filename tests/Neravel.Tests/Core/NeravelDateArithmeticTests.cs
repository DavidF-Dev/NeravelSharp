namespace Neravel.Tests.Core;

public class NeravelDateArithmeticTests
{
    [Fact]
    public void AddDays_MatchesDateOnlyAcrossYears()
    {
        NeravelDate start = new(2027, NeravelMonth.Z, 10);
        DateOnly civil = start.ToDateOnly();
        for (int days = -800; days <= 800; days++)
        {
            Assert.Equal(civil.AddDays(days), start.AddDays(days).ToDateOnly());
        }
    }

    [Fact]
    public void AddDays_WholeRange_ReachesBounds()
    {
        Assert.Equal(NeravelDate.MaxValue, NeravelDate.MinValue.AddDays(3_652_058));
        Assert.Equal(NeravelDate.MinValue, NeravelDate.MaxValue.AddDays(-3_652_058));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(int.MaxValue)]
    public void AddDays_PastMaxValue_Throws(int days)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDate.MaxValue.AddDays(days));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void AddDays_BeforeMinValue_Throws(int days)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDate.MinValue.AddDays(days));
    }

    [Fact]
    public void AddDays_FromZ15InCommonYear_ReachesNextA01()
    {
        Assert.Equal(new NeravelDate(2028, NeravelMonth.A, 1), new NeravelDate(2027, NeravelMonth.Z, 15).AddDays(1));
        Assert.Equal(new NeravelDate(2028, NeravelMonth.Z, 16), new NeravelDate(2028, NeravelMonth.Z, 15).AddDays(1));
    }

    [Fact]
    public void AddMonths_Zero_ReturnsSameDate()
    {
        NeravelDate threshold = new(2028, NeravelMonth.Z, 16);

        Assert.Equal(threshold, threshold.AddMonths(0));
        Assert.Equal(NeravelDate.MaxValue, NeravelDate.MaxValue.AddMonths(0));
    }

    [Fact]
    public void AddMonths_FromThresholdDay_ClampsToDay14()
    {
        Assert.Equal(new NeravelDate(2027, NeravelMonth.A, 14), new NeravelDate(2026, NeravelMonth.Z, 15).AddMonths(1));
        Assert.Equal(new NeravelDate(2029, NeravelMonth.A, 14), new NeravelDate(2028, NeravelMonth.Z, 16).AddMonths(1));
        Assert.Equal(new NeravelDate(2026, NeravelMonth.Y, 14), new NeravelDate(2026, NeravelMonth.Z, 15).AddMonths(-1));
        Assert.Equal(new NeravelDate(2027, NeravelMonth.Z, 14), new NeravelDate(2026, NeravelMonth.Z, 15).AddMonths(26));
    }

    [Fact]
    public void AddMonths_BackFromA05_GivesPreviousYearZ05()
    {
        Assert.Equal(new NeravelDate(2026, NeravelMonth.Z, 5), new NeravelDate(2027, NeravelMonth.A, 5).AddMonths(-1));
    }

    [Fact]
    public void AddMonths_RegularDay_KeepsDayAndMovesByMonthIndex()
    {
        for (int day = 1; day <= 14; day++)
        {
            NeravelDate start = new(2027, NeravelMonth.M, day);
            for (int months = -60; months <= 60; months++)
            {
                NeravelDate result = start.AddMonths(months);
                int address = (2027 * 26) + (int)NeravelMonth.M + months;

                Assert.Equal(day, result.Day);
                Assert.Equal(address / 26, result.Year);
                Assert.Equal((NeravelMonth)(address % 26), result.Month);
            }
        }
    }

    [Fact]
    public void AddMonths_TwentySix_EqualsAddYearsOneForRegularDays()
    {
        NeravelDate date = new(2027, NeravelMonth.Q, 9);

        Assert.Equal(date.AddYears(1), date.AddMonths(26));
        Assert.Equal(date.AddYears(-3), date.AddMonths(-78));
    }

    [Fact]
    public void AddMonths_WithinRange_ReachesLastAndFirstMonths()
    {
        Assert.Equal(new NeravelDate(9999, NeravelMonth.Z, 1), new NeravelDate(9999, NeravelMonth.Y, 1).AddMonths(1));
        Assert.Equal(NeravelDate.MinValue, new NeravelDate(1, NeravelMonth.B, 1).AddMonths(-1));
        Assert.Equal(new NeravelDate(9999, NeravelMonth.Z, 14), NeravelDate.MinValue.AddMonths((9999 * 26) - 1).AddDays(13));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(int.MaxValue)]
    public void AddMonths_PastMaxValue_Throws(int months)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new NeravelDate(9999, NeravelMonth.Z, 1).AddMonths(months));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void AddMonths_BeforeMinValue_Throws(int months)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDate.MinValue.AddMonths(months));
    }

    [Fact]
    public void AddYears_KeepsMonthAndDay()
    {
        Assert.Equal(new NeravelDate(2030, NeravelMonth.G, 7), new NeravelDate(2027, NeravelMonth.G, 7).AddYears(3));
        Assert.Equal(new NeravelDate(2026, NeravelMonth.Z, 15), new NeravelDate(2027, NeravelMonth.Z, 15).AddYears(-1));
    }

    [Fact]
    public void AddYears_Z16ToCommonYear_ClampsToZ15()
    {
        NeravelDate z16 = new(2028, NeravelMonth.Z, 16);

        Assert.Equal(new NeravelDate(2029, NeravelMonth.Z, 15), z16.AddYears(1));
        Assert.Equal(new NeravelDate(2027, NeravelMonth.Z, 15), z16.AddYears(-1));
        Assert.Equal(new NeravelDate(2100, NeravelMonth.Z, 15), new NeravelDate(2096, NeravelMonth.Z, 16).AddYears(4));
    }

    [Fact]
    public void AddYears_Z16ToLeapYear_StaysZ16()
    {
        Assert.Equal(new NeravelDate(2032, NeravelMonth.Z, 16), new NeravelDate(2028, NeravelMonth.Z, 16).AddYears(4));
        Assert.Equal(new NeravelDate(2000, NeravelMonth.Z, 16), new NeravelDate(2004, NeravelMonth.Z, 16).AddYears(-4));
    }

    [Fact]
    public void AddYears_Zero_ReturnsSameDate()
    {
        NeravelDate z16 = new(2028, NeravelMonth.Z, 16);

        Assert.Equal(z16, z16.AddYears(0));
    }

    [Fact]
    public void AddYears_WholeRange_ReachesBounds()
    {
        Assert.Equal(new NeravelDate(9999, NeravelMonth.A, 1), NeravelDate.MinValue.AddYears(9998));
        Assert.Equal(new NeravelDate(1, NeravelMonth.Z, 15), NeravelDate.MaxValue.AddYears(-9998));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(int.MaxValue)]
    public void AddYears_PastMaxValue_Throws(int years)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new NeravelDate(9999, NeravelMonth.A, 1).AddYears(years));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void AddYears_BeforeMinValue_Throws(int years)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDate.MinValue.AddYears(years));
    }
}
