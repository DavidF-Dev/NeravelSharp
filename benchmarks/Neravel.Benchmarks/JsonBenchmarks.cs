using System.Text.Json;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Neravel;

namespace Neravel.Benchmarks;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class JsonBenchmarks
{
    private static readonly DateTime Sample = new(2027, 1, 15, 13, 45, 30);

    private readonly BclEvent _bclEvent = new(DateOnly.FromDateTime(Sample), TimeOnly.FromDateTime(Sample), Sample, TimeSpan.FromHours(2.5));

    private readonly NeravelEvent _neravelEvent = new(
        NeravelDate.FromDateTime(Sample),
        NeravelTime.FromTimeOnly(TimeOnly.FromDateTime(Sample)),
        NeravelDateTime.FromDateTime(Sample),
        NeravelDuration.FromTimeSpan(TimeSpan.FromHours(2.5)));

    private string _bclJson = string.Empty;
    private string _neravelJson = string.Empty;

    [GlobalSetup]
    public void Setup()
    {
        _bclJson = JsonSerializer.Serialize(_bclEvent);
        _neravelJson = JsonSerializer.Serialize(_neravelEvent);
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Serialize")]
    public string Bcl_Serialize() => JsonSerializer.Serialize(_bclEvent);

    [Benchmark, BenchmarkCategory("Serialize")]
    public string Neravel_Serialize() => JsonSerializer.Serialize(_neravelEvent);

    [Benchmark(Baseline = true), BenchmarkCategory("Deserialize")]
    public BclEvent? Bcl_Deserialize() => JsonSerializer.Deserialize<BclEvent>(_bclJson);

    [Benchmark, BenchmarkCategory("Deserialize")]
    public NeravelEvent? Neravel_Deserialize() => JsonSerializer.Deserialize<NeravelEvent>(_neravelJson);
}

public sealed record BclEvent(DateOnly Date, TimeOnly Time, DateTime Start, TimeSpan Length);

public sealed record NeravelEvent(NeravelDate Date, NeravelTime Time, NeravelDateTime Start, NeravelDuration Length);
