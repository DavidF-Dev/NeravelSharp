using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Neravel;

namespace Neravel.Benchmarks;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class ParsingBenchmarks
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private readonly string _isoDate = "2027-01-15";
    private readonly string _isoTime = "13:45:30";
    private readonly string _isoDateTime = "2027-01-15T13:45:30";
    private readonly string _timeSpanText = "02:30:00";

    private readonly string _date = "2027-B01";
    private readonly byte[] _dateUtf8 = Encoding.UTF8.GetBytes("2027-B01");
    private readonly string _dateCustom = "01.B.2027";
    private readonly string _time = "625:000";
    private readonly byte[] _timeUtf8 = Encoding.UTF8.GetBytes("625:000");
    private readonly string _dateTime = "2027-B01 625:000";
    private readonly byte[] _dateTimeUtf8 = Encoding.UTF8.GetBytes("2027-B01 625:000");
    private readonly string _duration = "6.25 nh";
    private readonly byte[] _durationUtf8 = Encoding.UTF8.GetBytes("6.25 nh");

    [Benchmark(Baseline = true), BenchmarkCategory("Date")]
    public bool DateOnly_TryParseExact() =>
        DateOnly.TryParseExact(_isoDate.AsSpan(), "yyyy-MM-dd", Invariant, DateTimeStyles.None, out _);

    [Benchmark, BenchmarkCategory("Date")]
    public bool DateOnly_TryParse() => DateOnly.TryParse(_isoDate.AsSpan(), Invariant, out _);

    [Benchmark, BenchmarkCategory("Date")]
    public bool NeravelDate_TryParse() => NeravelDate.TryParse(_date.AsSpan(), out _);

    [Benchmark, BenchmarkCategory("Date")]
    public bool NeravelDate_TryParse_Utf8() => NeravelDate.TryParse(_dateUtf8, out _);

    [Benchmark, BenchmarkCategory("Date")]
    public bool NeravelDate_TryParseExact_Custom() => NeravelDate.TryParseExact(_dateCustom.AsSpan(), "dd.M.yyyy", out _);

    [Benchmark(Baseline = true), BenchmarkCategory("Time")]
    public bool TimeOnly_TryParseExact() =>
        TimeOnly.TryParseExact(_isoTime.AsSpan(), "HH:mm:ss", Invariant, DateTimeStyles.None, out _);

    [Benchmark, BenchmarkCategory("Time")]
    public bool NeravelTime_TryParse() => NeravelTime.TryParse(_time.AsSpan(), out _);

    [Benchmark, BenchmarkCategory("Time")]
    public bool NeravelTime_TryParse_Utf8() => NeravelTime.TryParse(_timeUtf8, out _);

    [Benchmark(Baseline = true), BenchmarkCategory("DateTime")]
    public bool DateTime_TryParseExact() =>
        DateTime.TryParseExact(_isoDateTime.AsSpan(), "s", Invariant, DateTimeStyles.None, out _);

    [Benchmark, BenchmarkCategory("DateTime")]
    public bool NeravelDateTime_TryParse() => NeravelDateTime.TryParse(_dateTime.AsSpan(), out _);

    [Benchmark, BenchmarkCategory("DateTime")]
    public bool NeravelDateTime_TryParse_Utf8() => NeravelDateTime.TryParse(_dateTimeUtf8, out _);

    [Benchmark(Baseline = true), BenchmarkCategory("Duration")]
    public bool TimeSpan_TryParseExact() =>
        TimeSpan.TryParseExact(_timeSpanText.AsSpan(), "c", Invariant, out _);

    [Benchmark, BenchmarkCategory("Duration")]
    public bool NeravelDuration_TryParse() => NeravelDuration.TryParse(_duration.AsSpan(), out _);

    [Benchmark, BenchmarkCategory("Duration")]
    public bool NeravelDuration_TryParse_Utf8() => NeravelDuration.TryParse(_durationUtf8, out _);
}
