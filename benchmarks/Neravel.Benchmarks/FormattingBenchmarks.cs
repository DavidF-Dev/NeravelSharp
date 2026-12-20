using System.Globalization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Neravel;

namespace Neravel.Benchmarks;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class FormattingBenchmarks
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private readonly char[] _chars = new char[64];
    private readonly byte[] _bytes = new byte[64];

    private readonly DateOnly _dateOnly = new(2027, 1, 15);
    private readonly TimeOnly _timeOnly = new(13, 45, 30);
    private readonly DateTime _dateTime = new(2027, 1, 15, 13, 45, 30);
    private readonly TimeSpan _timeSpan = TimeSpan.FromHours(2.5);

    private readonly NeravelDate _date = NeravelDate.FromDateOnly(new DateOnly(2027, 1, 15));
    private readonly NeravelTime _time = NeravelTime.FromTickOfDay(625_000);
    private readonly NeravelDateTime _neravelDateTime = new(NeravelDate.FromDateOnly(new DateOnly(2027, 1, 15)), NeravelTime.FromTickOfDay(625_000));
    private readonly NeravelDuration _duration = NeravelDuration.FromTicks(62_500);

    [Benchmark(Baseline = true), BenchmarkCategory("Date")]
    public bool DateOnly_TryFormat_yyyyMMdd() => _dateOnly.TryFormat(_chars, out _, "yyyy-MM-dd", Invariant);

    [Benchmark, BenchmarkCategory("Date")]
    public bool DateOnly_TryFormat_O() => _dateOnly.TryFormat(_chars, out _, "O", Invariant);

    [Benchmark, BenchmarkCategory("Date")]
    public bool NeravelDate_TryFormat_G() => _date.TryFormat(_chars, out _, default, Invariant);

    [Benchmark, BenchmarkCategory("Date")]
    public bool NeravelDate_TryFormat_d() => _date.TryFormat(_chars, out _, "d", Invariant);

    [Benchmark, BenchmarkCategory("Date")]
    public bool NeravelDate_TryFormat_L() => _date.TryFormat(_chars, out _, "L", Invariant);

    [Benchmark, BenchmarkCategory("Date")]
    public bool NeravelDate_TryFormat_Custom() => _date.TryFormat(_chars, out _, "dd.M.yyyy", Invariant);

    [Benchmark, BenchmarkCategory("Date")]
    public bool NeravelDate_TryFormat_Utf8_G() => _date.TryFormat(_bytes, out _, default, Invariant);

    [Benchmark, BenchmarkCategory("Date")]
    public bool NeravelDate_TryFormat_Utf8_Custom() => _date.TryFormat(_bytes, out _, "dd.M.yyyy", Invariant);

    [Benchmark, BenchmarkCategory("Date")]
    public string DateOnly_ToString() => _dateOnly.ToString("yyyy-MM-dd", Invariant);

    [Benchmark, BenchmarkCategory("Date")]
    public string NeravelDate_ToString() => _date.ToString();

    [Benchmark(Baseline = true), BenchmarkCategory("Time")]
    public bool TimeOnly_TryFormat_HHmmss() => _timeOnly.TryFormat(_chars, out _, "HH:mm:ss", Invariant);

    [Benchmark, BenchmarkCategory("Time")]
    public bool NeravelTime_TryFormat_G() => _time.TryFormat(_chars, out _, default, Invariant);

    [Benchmark, BenchmarkCategory("Time")]
    public bool NeravelTime_TryFormat_P() => _time.TryFormat(_chars, out _, "P", Invariant);

    [Benchmark, BenchmarkCategory("Time")]
    public bool NeravelTime_TryFormat_H() => _time.TryFormat(_chars, out _, "H", Invariant);

    [Benchmark, BenchmarkCategory("Time")]
    public bool NeravelTime_TryFormat_Custom() => _time.TryFormat(_chars, out _, "hh:mm:tt", Invariant);

    [Benchmark, BenchmarkCategory("Time")]
    public bool NeravelTime_TryFormat_Utf8_G() => _time.TryFormat(_bytes, out _, default, Invariant);

    [Benchmark, BenchmarkCategory("Time")]
    public string NeravelTime_ToString() => _time.ToString();

    [Benchmark(Baseline = true), BenchmarkCategory("DateTime")]
    public bool DateTime_TryFormat_O() => _dateTime.TryFormat(_chars, out _, "O", Invariant);

    [Benchmark, BenchmarkCategory("DateTime")]
    public bool DateTime_TryFormat_s() => _dateTime.TryFormat(_chars, out _, "s", Invariant);

    [Benchmark, BenchmarkCategory("DateTime")]
    public bool NeravelDateTime_TryFormat_G() => _neravelDateTime.TryFormat(_chars, out _, default, Invariant);

    [Benchmark, BenchmarkCategory("DateTime")]
    public bool NeravelDateTime_TryFormat_d() => _neravelDateTime.TryFormat(_chars, out _, "d", Invariant);

    [Benchmark, BenchmarkCategory("DateTime")]
    public bool NeravelDateTime_TryFormat_Utf8_G() => _neravelDateTime.TryFormat(_bytes, out _, default, Invariant);

    [Benchmark, BenchmarkCategory("DateTime")]
    public string DateTime_ToString() => _dateTime.ToString("s", Invariant);

    [Benchmark, BenchmarkCategory("DateTime")]
    public string NeravelDateTime_ToString() => _neravelDateTime.ToString();

    [Benchmark(Baseline = true), BenchmarkCategory("Duration")]
    public bool TimeSpan_TryFormat_c() => _timeSpan.TryFormat(_chars, out _, "c", Invariant);

    [Benchmark, BenchmarkCategory("Duration")]
    public bool NeravelDuration_TryFormat_G() => _duration.TryFormat(_chars, out _, default, Invariant);

    [Benchmark, BenchmarkCategory("Duration")]
    public bool NeravelDuration_TryFormat_t() => _duration.TryFormat(_chars, out _, "t", Invariant);

    [Benchmark, BenchmarkCategory("Duration")]
    public bool NeravelDuration_TryFormat_Utf8_G() => _duration.TryFormat(_bytes, out _, default, Invariant);

    [Benchmark, BenchmarkCategory("Duration")]
    public string NeravelDuration_ToString() => _duration.ToString();
}
