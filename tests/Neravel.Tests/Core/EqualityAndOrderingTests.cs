namespace Neravel.Tests.Core;

public class EqualityAndOrderingTests
{
    private delegate bool Operator<in T>(T left, T right);

    [Fact]
    public void NeravelDate_EqualityAndOrdering_AreConsistent()
    {
        NeravelDate low = new(2027, NeravelMonth.Z, 15);
        NeravelDate high = new(2028, NeravelMonth.A, 1);

        AssertConsistent(
            low,
            NeravelDate.FromDateOnly(new DateOnly(2027, 12, 31)),
            high,
            (a, b) => a == b,
            (a, b) => a != b,
            (a, b) => a < b,
            (a, b) => a <= b,
            (a, b) => a > b,
            (a, b) => a >= b);
        AssertDefaultIsMinimum(NeravelDate.MinValue, NeravelDate.MaxValue);
    }

    [Fact]
    public void NeravelTime_EqualityAndOrdering_AreConsistent()
    {
        AssertConsistent(
            NeravelTime.FromTickOfDay(499_999),
            new NeravelTime(49, 99, 99),
            NeravelTime.FromTickOfDay(500_000),
            (a, b) => a == b,
            (a, b) => a != b,
            (a, b) => a < b,
            (a, b) => a <= b,
            (a, b) => a > b,
            (a, b) => a >= b);
        AssertDefaultIsMinimum(NeravelTime.MinValue, NeravelTime.MaxValue);
    }

    [Fact]
    public void NeravelDateTime_EqualityAndOrdering_AreConsistent()
    {
        NeravelDate date = new(2027, NeravelMonth.Z, 15);
        NeravelDateTime low = new(date, NeravelTime.MaxValue);

        AssertConsistent(
            low,
            NeravelDateTime.FromDateTime(low.ToDateTime()),
            new NeravelDateTime(date.AddDays(1), NeravelTime.Midnight),
            (a, b) => a == b,
            (a, b) => a != b,
            (a, b) => a < b,
            (a, b) => a <= b,
            (a, b) => a > b,
            (a, b) => a >= b);
        AssertDefaultIsMinimum(NeravelDateTime.MinValue, NeravelDateTime.MaxValue);
    }

    [Fact]
    public void NeravelDuration_EqualityAndOrdering_AreConsistent()
    {
        AssertConsistent(
            NeravelDuration.FromTicks(-1),
            -NeravelDuration.FromTicks(1),
            NeravelDuration.Zero,
            (a, b) => a == b,
            (a, b) => a != b,
            (a, b) => a < b,
            (a, b) => a <= b,
            (a, b) => a > b,
            (a, b) => a >= b);
        Assert.True(NeravelDuration.MinValue < NeravelDuration.Zero);
        Assert.True(NeravelDuration.MaxValue > NeravelDuration.Zero);
        Assert.Equal(NeravelDuration.Zero, default);
    }

    [Fact]
    public void NeravelMonthPair_EqualityAndOrdering_AreConsistent()
    {
        AssertConsistent(
            new NeravelMonthPair(2027, 13),
            NeravelMonthPair.FromMonth(2027, NeravelMonth.Z),
            new NeravelMonthPair(2028, 1),
            (a, b) => a == b,
            (a, b) => a != b,
            (a, b) => a < b,
            (a, b) => a <= b,
            (a, b) => a > b,
            (a, b) => a >= b);
        AssertDefaultIsMinimum(NeravelMonthPair.MinValue, NeravelMonthPair.MaxValue);
    }

    [Fact]
    public void NeravelDate_OrderingMatchesDayNumberAcrossCycle()
    {
        NeravelDate previous = NeravelDate.FromDateOnly(new DateOnly(1999, 12, 31));
        for (int n = new DateOnly(2000, 1, 1).DayNumber; n <= new DateOnly(2399, 12, 31).DayNumber; n++)
        {
            NeravelDate current = NeravelDate.FromDayNumber(n);
            if (!(previous < current) || previous.CompareTo(current) >= 0 || current.CompareTo(previous) <= 0)
            {
                Assert.Fail($"Day number {n} is not ordered after its predecessor.");
            }

            // Year, month, day order is the same as day-number order.
            if ((previous.Year, previous.Month, previous.Day).CompareTo((current.Year, current.Month, current.Day)) >= 0)
            {
                Assert.Fail($"Day number {n} is out of year, month, day order.");
            }

            previous = current;
        }
    }

    private static void AssertConsistent<T>(
        T low,
        T lowCopy,
        T high,
        Operator<T> equal,
        Operator<T> notEqual,
        Operator<T> less,
        Operator<T> lessOrEqual,
        Operator<T> greater,
        Operator<T> greaterOrEqual)
        where T : struct, IEquatable<T>, IComparable<T>, IComparable
    {
        Assert.True(low.Equals(lowCopy));
        Assert.True(low.Equals((object)lowCopy));
        Assert.False(low.Equals(high));
        Assert.False(low.Equals((object)high));
        Assert.False(low.Equals(null));
        Assert.False(low.Equals("not a value"));
        Assert.Equal(low.GetHashCode(), lowCopy.GetHashCode());

        Assert.Equal(0, low.CompareTo(lowCopy));
        Assert.True(low.CompareTo(high) < 0);
        Assert.True(high.CompareTo(low) > 0);
        Assert.Equal(0, low.CompareTo((object)lowCopy));
        Assert.True(low.CompareTo((object)high) < 0);
        Assert.True(high.CompareTo((object)low) > 0);
        Assert.Equal(1, low.CompareTo(null));
        var ex = Assert.Throws<ArgumentException>(() => low.CompareTo("not a value"));
        Assert.Equal("obj", ex.ParamName);
        Assert.Throws<ArgumentException>(() => low.CompareTo(0));

        Assert.True(equal(low, lowCopy));
        Assert.False(equal(low, high));
        Assert.False(notEqual(low, lowCopy));
        Assert.True(notEqual(low, high));

        Assert.True(less(low, high));
        Assert.False(less(high, low));
        Assert.False(less(low, lowCopy));
        Assert.True(lessOrEqual(low, high));
        Assert.True(lessOrEqual(low, lowCopy));
        Assert.False(lessOrEqual(high, low));

        Assert.True(greater(high, low));
        Assert.False(greater(low, high));
        Assert.False(greater(low, lowCopy));
        Assert.True(greaterOrEqual(high, low));
        Assert.True(greaterOrEqual(low, lowCopy));
        Assert.False(greaterOrEqual(low, high));

        HashSet<T> set = [low, lowCopy, high];
        Assert.Equal(2, set.Count);

        T[] sorted = [high, low];
        Array.Sort(sorted);
        Assert.Equal([low, high], sorted);
    }

    private static void AssertDefaultIsMinimum<T>(T minValue, T maxValue)
        where T : struct, IEquatable<T>, IComparable<T>
    {
        Assert.True(default(T).Equals(minValue));
        Assert.True(minValue.CompareTo(maxValue) < 0);
        Assert.NotEqual(minValue.GetHashCode(), maxValue.GetHashCode());
    }
}
