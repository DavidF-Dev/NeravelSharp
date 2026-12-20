using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Neravel;

namespace Neravel.Benchmarks;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class CalendarBenchmarks
{
    private readonly DateOnly _dateOnly = new(2027, 1, 15);
    private readonly DateTime _dateTime = new(2027, 1, 15, 13, 45, 30);
    private readonly NeravelDate _date = NeravelDate.FromDateOnly(new DateOnly(2027, 1, 15));
    private readonly int _year = 2027;
    private readonly NeravelMonth _month = NeravelMonth.B;
    private readonly int _day = 1;
    private readonly int _bclMonth = 1;
    private readonly int _bclDay = 15;

    [Benchmark(Baseline = true), BenchmarkCategory("FromDateOnly")]
    public int DateOnly_DayNumber() => _dateOnly.DayNumber;

    [Benchmark, BenchmarkCategory("FromDateOnly")]
    public NeravelDate NeravelDate_FromDateOnly() => NeravelDate.FromDateOnly(_dateOnly);

    [Benchmark(Baseline = true), BenchmarkCategory("FromDateTime")]
    public DateOnly DateOnly_FromDateTime() => DateOnly.FromDateTime(_dateTime);

    [Benchmark, BenchmarkCategory("FromDateTime")]
    public NeravelDate NeravelDate_FromDateTime() => NeravelDate.FromDateTime(_dateTime);

    [Benchmark(Baseline = true), BenchmarkCategory("Construct")]
    public DateOnly DateOnly_Construct() => new(_year, _bclMonth, _bclDay);

    [Benchmark, BenchmarkCategory("Construct")]
    public NeravelDate NeravelDate_Construct() => new(_year, _month, _day);

    [Benchmark(Baseline = true), BenchmarkCategory("Year")]
    public int DateOnly_Year() => _dateOnly.Year;

    [Benchmark, BenchmarkCategory("Year")]
    public int NeravelDate_Year() => _date.Year;

    [Benchmark(Baseline = true), BenchmarkCategory("Month")]
    public int DateOnly_Month() => _dateOnly.Month;

    [Benchmark, BenchmarkCategory("Month")]
    public NeravelMonth NeravelDate_Month() => _date.Month;

    [Benchmark(Baseline = true), BenchmarkCategory("Day")]
    public int DateOnly_Day() => _dateOnly.Day;

    [Benchmark, BenchmarkCategory("Day")]
    public int NeravelDate_Day() => _date.Day;

    [Benchmark(Baseline = true), BenchmarkCategory("Deconstruct")]
    public int DateOnly_Deconstruct()
    {
        _dateOnly.Deconstruct(out int year, out int month, out int day);
        return year + month + day;
    }

    [Benchmark, BenchmarkCategory("Deconstruct")]
    public int NeravelDate_Deconstruct()
    {
        (int year, NeravelMonth month, int day) = _date;
        return year + (int)month + day;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("AddDays")]
    public DateOnly DateOnly_AddDays() => _dateOnly.AddDays(40);

    [Benchmark, BenchmarkCategory("AddDays")]
    public NeravelDate NeravelDate_AddDays() => _date.AddDays(40);

    [Benchmark(Baseline = true), BenchmarkCategory("AddMonths")]
    public DateOnly DateOnly_AddMonths() => _dateOnly.AddMonths(5);

    [Benchmark, BenchmarkCategory("AddMonths")]
    public NeravelDate NeravelDate_AddMonths() => _date.AddMonths(5);

    [Benchmark(Baseline = true), BenchmarkCategory("AddYears")]
    public DateOnly DateOnly_AddYears() => _dateOnly.AddYears(3);

    [Benchmark, BenchmarkCategory("AddYears")]
    public NeravelDate NeravelDate_AddYears() => _date.AddYears(3);

    [Benchmark(Baseline = true), BenchmarkCategory("Compare")]
    public int DateOnly_CompareTo() => _dateOnly.CompareTo(_dateOnly);

    [Benchmark, BenchmarkCategory("Compare")]
    public int NeravelDate_CompareTo() => _date.CompareTo(_date);
}
