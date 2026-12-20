using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Neravel;

namespace Neravel.Benchmarks;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class TimeZoneBenchmarks
{
    private readonly TimeZoneInfo _zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
    private readonly DateTimeOffset _instant = new(2027, 7, 15, 12, 30, 0, TimeSpan.Zero);
    private readonly DateTime _local = new(2027, 7, 15, 13, 30, 0, DateTimeKind.Unspecified);
    private readonly NeravelDateTime _neravelLocal = NeravelDateTime.FromDateTime(new DateTime(2027, 7, 15, 13, 30, 0));

    [Benchmark(Baseline = true), BenchmarkCategory("FromInstant")]
    public DateTimeOffset TimeZoneInfo_ConvertTime() => TimeZoneInfo.ConvertTime(_instant, _zone);

    [Benchmark, BenchmarkCategory("FromInstant")]
    public NeravelDateTime NeravelDateTime_FromInstant() => NeravelDateTime.FromInstant(_instant, _zone);

    [Benchmark(Baseline = true), BenchmarkCategory("ToInstant")]
    public DateTimeOffset TimeZoneInfo_GetUtcOffset() => new(_local, _zone.GetUtcOffset(_local));

    [Benchmark, BenchmarkCategory("ToInstant")]
    public DateTimeOffset NeravelDateTime_ToInstant() => _neravelLocal.ToInstant(_zone);
}
