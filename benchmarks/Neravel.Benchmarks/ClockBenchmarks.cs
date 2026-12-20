using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Neravel;

namespace Neravel.Benchmarks;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class ClockBenchmarks
{
    private readonly TimeOnly _timeOnly = new(13, 45, 30, 250);
    private readonly TimeSpan _timeSpan = new(0, 13, 45, 30, 250);
    private readonly DateTime _dateTime = new(2027, 1, 15, 13, 45, 30, 250);
    private readonly NeravelTime _time = NeravelTime.FromTimeOnly(new TimeOnly(13, 45, 30, 250));
    private readonly NeravelDateTime _neravelDateTime = NeravelDateTime.FromDateTime(new DateTime(2027, 1, 15, 13, 45, 30, 250));

    [Benchmark(Baseline = true), BenchmarkCategory("FromTimeOnly")]
    public TimeOnly TimeOnly_FromTimeSpan() => TimeOnly.FromTimeSpan(_timeSpan);

    [Benchmark, BenchmarkCategory("FromTimeOnly")]
    public NeravelTime NeravelTime_FromTimeOnly() => NeravelTime.FromTimeOnly(_timeOnly);

    [Benchmark(Baseline = true), BenchmarkCategory("ToTimeOnly")]
    public TimeOnly TimeOnly_FromDateTime() => TimeOnly.FromDateTime(_dateTime);

    [Benchmark, BenchmarkCategory("ToTimeOnly")]
    public TimeOnly NeravelTime_ToTimeOnly() => _time.ToTimeOnly();

    [Benchmark(Baseline = true), BenchmarkCategory("FromDateTime")]
    public DateOnly DateOnly_FromDateTime() => DateOnly.FromDateTime(_dateTime);

    [Benchmark, BenchmarkCategory("FromDateTime")]
    public NeravelDateTime NeravelDateTime_FromDateTime() => NeravelDateTime.FromDateTime(_dateTime);

    [Benchmark(Baseline = true), BenchmarkCategory("ToDateTime")]
    public DateTime DateTime_Construct() => new(_dateTime.Ticks, DateTimeKind.Unspecified);

    [Benchmark, BenchmarkCategory("ToDateTime")]
    public DateTime NeravelDateTime_ToDateTime() => _neravelDateTime.ToDateTime();

    [Benchmark(Baseline = true), BenchmarkCategory("Components")]
    public int DateTime_Components() => _dateTime.Year + _dateTime.Hour + _dateTime.Minute;

    [Benchmark, BenchmarkCategory("Components")]
    public int NeravelDateTime_Components() => _neravelDateTime.Year + _neravelDateTime.Hour + _neravelDateTime.Minute;
}
