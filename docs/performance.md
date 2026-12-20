# Performance

Neravel values are small structs. A date is one `int`, a time is one `int`, and a date-time or a duration is one `long`. Most operations cost about the same as their `DateOnly`, `TimeOnly` or `DateTime` counterparts. Parsing is often much faster.

## Allocation guarantees

- Conversions, component access, comparison and arithmetic never allocate.
- `TryFormat` never allocates, for UTF-16 and UTF-8, with standard formats and custom patterns.
- `TryParse`, `TryParseExact` and the UTF-8 overloads never allocate.
- `FromInstant` never allocates. `ToInstant` does not allocate for an ordinary reading. Resolving a fold asks `TimeZoneInfo` for the possible offsets, which returns a small array.
- `ToString` allocates only the returned string.
- The JSON converters format and parse in stack buffers. The serializer still allocates the JSON text and the objects it creates.

The benchmarks below check each of these with BenchmarkDotNet's memory diagnoser.

## Running the benchmarks

The benchmarks are in `benchmarks/Neravel.Benchmarks`. Always run them in Release.

```powershell
# Choose a benchmark class from a menu
dotnet run -c Release --project benchmarks/Neravel.Benchmarks

# Run everything with a short job (about 15 minutes)
dotnet run -c Release --project benchmarks/Neravel.Benchmarks -- --job short --filter '*'

# Run one class, or one group of methods
dotnet run -c Release --project benchmarks/Neravel.Benchmarks -- --filter '*CalendarBenchmarks*'
dotnet run -c Release --project benchmarks/Neravel.Benchmarks -- --filter '*Parsing*Date*'
```

Results are written to `BenchmarkDotNet.Artifacts/`, which git ignores.

| Class | What it measures |
|---|---|
| `CalendarBenchmarks` | `NeravelDate` conversion, construction, components, arithmetic and comparison, against `DateOnly`. |
| `ClockBenchmarks` | `NeravelTime` and `NeravelDateTime` conversion and components, against `TimeOnly` and `DateTime`. |
| `FormattingBenchmarks` | `TryFormat` (UTF-16 and UTF-8) and `ToString` for each type and its main formats. |
| `ParsingBenchmarks` | `TryParse` (UTF-16 and UTF-8) and `TryParseExact` for each type. |
| `TimeZoneBenchmarks` | `FromInstant` and `ToInstant`, against `TimeZoneInfo`. |
| `JsonBenchmarks` | Serializing and deserializing a record of all four types, against the same record with .NET types. |

Each group has a .NET baseline, so the `Ratio` column compares like with like.

## Representative results

Measured with the short job on .NET 10.0, Windows 11, AMD Ryzen 9 8940HX. Times are rounded. Anything under 1 ns is a field read or a single multiply, and the timer cannot tell it apart from zero. Expect different absolute numbers on other machines, but similar ratios.

### Calendar

| Operation | .NET | Neravel |
|---|---|---|
| From `DateOnly` | < 1 ns | < 1 ns |
| From `DateTime` | < 1 ns | < 1 ns |
| Construct from year, month and day | 1.4 ns | 1.6 ns |
| `Year` | 0.9 ns | 0.4 ns |
| `Month` | 1.7 ns | 2.0 ns |
| `Day` | 1.7 ns | 1.3 ns |
| Deconstruct | 2.6 ns | 1.8 ns |
| `AddDays` | < 1 ns | < 1 ns |
| `AddMonths` | 7.0 ns | 6.6 ns |
| `AddYears` | 5.7 ns | 3.0 ns |
| `CompareTo` | < 1 ns | < 1 ns |

### Clock

| Operation | .NET | Neravel |
|---|---|---|
| `NeravelTime.FromTimeOnly` | < 1 ns | < 1 ns |
| `NeravelDateTime.FromDateTime` | < 1 ns | < 1 ns |
| `NeravelDateTime.ToDateTime` | < 1 ns | < 1 ns |
| `Year + Hour + Minute` | 2.1 ns | 2.8 ns |

### Formatting

The .NET baseline is shown first in each group. Neravel rows use their default format unless stated.

| Operation | Time | Allocated |
|---|---|---|
| `DateOnly.TryFormat("yyyy-MM-dd")` | 30 ns | 0 |
| `DateOnly.TryFormat("O")` | 6 ns | 0 |
| `NeravelDate.TryFormat` (`G`) | 9 ns | 0 |
| `NeravelDate.TryFormat` (`G`, UTF-8) | 9 ns | 0 |
| `NeravelDate.TryFormat("dd.M.yyyy")` | 25 ns | 0 |
| `TimeOnly.TryFormat("HH:mm:ss")` | 25 ns | 0 |
| `NeravelTime.TryFormat` (`G`) | 6 ns | 0 |
| `NeravelTime.TryFormat("hh:mm:tt")` | 24 ns | 0 |
| `DateTime.TryFormat("O")` | 12 ns | 0 |
| `NeravelDateTime.TryFormat` (`G`) | 17 ns | 0 |
| `TimeSpan.TryFormat("c")` | 6 ns | 0 |
| `NeravelDuration.TryFormat` (`G`) | 9 ns | 0 |
| `DateOnly.ToString("yyyy-MM-dd")` | 33 ns | 48 B |
| `NeravelDate.ToString()` | 17 ns | 40 B |
| `NeravelDateTime.ToString()` | 26 ns | 56 B |

Custom patterns cost more than standard formats because the pattern is read on every call. Use a standard format on hot paths.

### Parsing

| Operation | Time | Allocated |
|---|---|---|
| `DateOnly.TryParseExact("yyyy-MM-dd")` | 88 ns | 0 |
| `NeravelDate.TryParse` | 2.5 ns | 0 |
| `NeravelDate.TryParseExact("dd.M.yyyy")` | 35 ns | 0 |
| `TimeOnly.TryParseExact("HH:mm:ss")` | 105 ns | 0 |
| `NeravelTime.TryParse` | 1.3 ns | 0 |
| `DateTime.TryParseExact("s")` | 124 ns | 0 |
| `NeravelDateTime.TryParse` | 7 ns | 0 |
| `TimeSpan.TryParseExact("c")` | 18 ns | 0 |
| `NeravelDuration.TryParse` | 7 ns | 0 |

The UTF-8 overloads take the same time as the UTF-16 ones.

### Time zones

| Operation | .NET | Neravel |
|---|---|---|
| Instant to local reading | 37 ns (`TimeZoneInfo.ConvertTime`) | 35 ns (`FromInstant`) |
| Local reading to instant | 29 ns (`GetUtcOffset`) | 82 ns (`ToInstant`) |

`ToInstant` costs more than a bare `GetUtcOffset` because it also checks for a clock-change gap or fold, so that it can resolve them as you ask. The baseline does neither.

### JSON

A record holding a date, a time, a date-time and a duration, compared with a record holding `DateOnly`, `TimeOnly`, `DateTime` and `TimeSpan`.

| Operation | .NET types | Neravel types |
|---|---|---|
| Serialize | 149 ns, 200 B | 180 ns, 192 B |
| Deserialize | 237 ns, 152 B | 214 ns, 136 B |

## See also

- [Formatting and parsing](formatting.md)
- [Time zones](time-zones.md)
- [Design](design.md)
