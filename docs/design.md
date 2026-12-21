# NeravelSharp — design specification

Status: implemented. Version 0.1; the public API is unshipped until 1.0.

This document records what the library does and why. User-facing documentation lives alongside it in `docs/` (see [Documentation](#documentation)).

## Sources

The Neravel rules themselves are summarised in [specification.md](specification.md), drawn from the Neravel manifesto, the Neravel website and its JavaScript reference implementation, and research note 01. This document covers how the library exposes them, including choices the sources leave open.

## The system in brief

### Calendar

- The year is the Gregorian year, from 1 to 9999.
- Days 1–364 of the year form 26 months, lettered A to Z, of exactly 14 days each.
  For a zero-based day of year `i < 364`: month index `i / 14`, day `1 + i % 14`.
- Day 365 is **Z15**. In a leap year, day 366 is **Z16**. These are *threshold days*: they belong to month Z for labelling, but sit outside the 26 regular months.
- Civil weekdays continue unchanged. Every regular month contains two of each weekday, and within a year every month starts on the same weekday.
- Each month letter has a spoken name:

  | | | | | | | | | | | | | |
  |---|---|---|---|---|---|---|---|---|---|---|---|---|
  | A Aren | B Bernal | C Ciren | D Doria | E Elen | F Faron | G Galen | H Havor | I Ivara | J Jorin | K Kalen | L Lyris | M Meran |
  | N Nover | O Orin | P Peren | Q Quorin | R Ravel | S Seren | T Taryn | U Ulen | V Verin | W Wexel | X Xyra | Y Yorin | Z Zyra |

### Clock

- A day has 100 Neravel hours (nh). An hour has 100 Neravel minutes (nmin). A minute has 100 ticks.
- A day therefore has 1,000,000 ticks. One tick is 86.4 ms, exactly 864,000 .NET ticks.
- One Neravel hour is 1% of the day.
- A tick is computed from the nominal local wall clock: `tick = floor(ms * 5 / 432)` for milliseconds since local midnight, equivalently `floor(bclTicksOfDay / 864_000)`.
- A tick labels an interval. Converting a tick back gives the start of that interval, up to 86.4 ms earlier than the original reading.
- On a day with a clock change, ticks skip ahead or repeat with the wall clock. Elapsed time must be measured from instants, not from ticks.

## Agreed decisions

| # | Topic | Decision |
|---|---|---|
| 1 | Type names | Full names: `NeravelDate`, `NeravelTime`, `NeravelDateTime`, `NeravelDuration`. Consumers may alias (`global using NTime = Neravel.NeravelTime;`). |
| 2 | Precision | Time values hold whole ticks only. Converting from .NET floors to the tick. |
| 3 | Threshold days | `Z15` and `Z16`, month `Z`, with `IsThreshold`. Not a 27th month. |
| 4 | Days in month | `DaysInMonth` is 14 for every month. Threshold days are counted separately. |
| 5 | Adding months | Moves by month index; clamps the day to 14. `2026-Z15` + 1 month = `2027-A14`. |
| 6 | Adding years | Keeps month and day; `Z16` clamps to `Z15` in a common year. |
| 7 | Paired months | `NeravelMonthPair` (A+B … Y+Z, 13 a year). Threshold days belong to no pair. |
| 8 | Percent | `decimal`. The percent format truncates to two decimals, matching the site. |
| 9 | Durations | Whole ticks in a `long`. Can be negative. Shown as total nh beyond a day; no day component. |
| 10 | Clock formats | `625:000`, `62.50%`, `62:50`, `62:50:00`, `625000`. |
| 11 | Date and time text | `2027-B01 500:000` is the standard and round-trip form. |
| 12 | Two-digit years | Parsing `14A27` requires an explicit century rule. The sortable form needs none. |
| 13 | Culture | All formatting is culture-invariant. `IFormatProvider` arguments are accepted and ignored. |
| 14 | Clock changes | Repeated local time resolves to the earlier occurrence; skipped local time shifts forward by the gap. Either can be set to throw. |
| 15 | Packaging | Package ID `NeravelSharp` (the tool: `NeravelSharp.Cli`), namespace `Neravel`. An independent implementation does not take the plain `Neravel` ID. MIT licence, version 0.1, targets `net8.0` and `net10.0`, no dependencies. JSON converters in the main package. |
| 16 | Repository | [github.com/DavidF-Dev/NeravelSharp](https://github.com/DavidF-Dev/NeravelSharp). CI builds and tests on Linux, Windows and macOS. The web app is deployed by hand to GitHub Pages, at [neravel.davidfdev.com](https://neravel.davidfdev.com/). Pushing a version tag (`v0.1.0`) creates a GitHub release with the packages attached. Not published to NuGet yet. |

## Public API

All public types live in the `Neravel` namespace, except the JSON converters, which are in `Neravel.Serialization`. Every value type is an immutable `readonly struct` with value equality.

Every value type implements:

- `IEquatable<T>`, `IComparable<T>`, `IComparable`, and the `==`, `!=`, `<`, `<=`, `>`, `>=` operators.
- `ISpanFormattable`, `IUtf8SpanFormattable`, `ISpanParsable<T>`, `IUtf8SpanParsable<T>`.
- `IMinMaxValue<T>` where a range exists.
- `ToString()` using the type's `G` format.

Invalid arguments throw `ArgumentOutOfRangeException`. Arithmetic beyond the supported range throws `ArgumentOutOfRangeException`, as `DateOnly` does. Parsing failures throw `FormatException` from `Parse` and return `false` from `TryParse`.

### `NeravelMonth`

```csharp
public enum NeravelMonth { A, B, C, /* … */ Y, Z }   // A = 0 … Z = 25
```

Extension methods on `NeravelMonth`:

| Member | Result |
|---|---|
| `GetLetter()` | `'A'` … `'Z'` |
| `GetSpokenName()` | `"Aren"` … `"Zyra"` |

Static members on `NeravelMonth`, declared as C# 14 extension members in `NeravelMonthExtensions`. Older compilers call them as `NeravelMonthExtensions.ParseName`. They are not called `Parse` and `TryParse` because `Enum.Parse` and `Enum.TryParse` would hide them.

| Member | Result |
|---|---|
| `ParseName(string)`, `ParseName(ReadOnlySpan<char>)` | The month for a letter (`B`) or spoken name (`Bernal`), ignoring ASCII case. No whitespace. Throws `FormatException`. |
| `TryParseName(string?, out NeravelMonth)`, `TryParseName(ReadOnlySpan<char>, out NeravelMonth)` | As `ParseName`, returning `false` instead of throwing. |

### `NeravelDate`

A calendar date. Stores the day number (days since 0001-01-01, as `DateOnly.DayNumber`) in an `int`.

| Member | Notes |
|---|---|
| `NeravelDate(int year, NeravelMonth month, int day)` | `day` is 1–14, or 15–16 for Z where the year allows it. |
| `static FromDayOfYear(int year, int dayOfYear)` | 1–365 or 1–366. |
| `static FromDayNumber(int dayNumber)` | Same numbering as `DateOnly`. |
| `static FromDateOnly(DateOnly)`, `static FromDateTime(DateTime)` | `FromDateTime` uses the date as shown, whatever its `Kind`. |
| `Year`, `Month`, `Day`, `DayOfYear`, `DayOfWeek`, `DayNumber` | `DayOfWeek` is `System.DayOfWeek`. |
| `IsThreshold` | True for `Z15` and `Z16`. |
| `MonthPair` | `NeravelMonthPair?`: null for a threshold day. Also on `NeravelDateTime`. |
| `AddDays(int)`, `AddMonths(int)`, `AddYears(int)` | See decisions 5 and 6. |
| `ToFirstOfMonth()` | Day 1 of the same month. For a threshold day, `Z01`. |
| `Deconstruct(out year, out month, out day)` | |
| `static DaysBetween(NeravelDate start, NeravelDate end)` | Signed whole days. |
| `ToDateOnly()`, `ToDateTime(NeravelTime time, DateTimeKind kind = Unspecified)` | Exact. |
| `static DaysInMonth(int year, NeravelMonth month)` | Always 14. |
| `static ThresholdDays(int year)` | 1, or 2 in a leap year. |
| `static WeekdaysInMonth(int year, NeravelMonth month, DayOfWeek dayOfWeek)` | `(NeravelDate First, NeravelDate Second)`: the two days of the month on that weekday, seven days apart. Threshold days are not counted. |
| `MinValue`, `MaxValue` | `0001-A01`, `9999-Z15`. |

`default(NeravelDate)` is `0001-A01`.

### `NeravelMonthPair`

Two adjacent months, A+B to Y+Z: a 28-day reporting period with four of every weekday. Stores the pair index since 0001-A+B in an `int`.

| Member | Notes |
|---|---|
| `NeravelMonthPair(int year, int number)` | `number` is 1 (A+B) to 13 (Y+Z). |
| `static FromMonth(int year, NeravelMonth month)` | The pair holding the month. |
| `Year`, `Number`, `FirstMonth`, `SecondMonth` | |
| `FirstDay`, `LastDay` | Day 1 of the first month, day 14 of the second. |
| `Contains(NeravelDate)` | False for threshold days. |
| `AddPairs(int)` | Runs on across years. |
| `Deconstruct(out year, out number)` | |
| `DaysPerPair`, `PairsPerYear` | 28 and 13. |
| `MinValue`, `MaxValue` | `0001-A+B`, `9999-Y+Z`. |

`default(NeravelMonthPair)` is `0001-A+B`. The only text form is `G`, `2027-A+B`; it is sortable and round-trips. Interfaces as for the other types, including JSON and `TypeConverter`.

### `NeravelTime`

A time of day. Stores the tick of the day (0–999,999) in an `int`.

| Member | Notes |
|---|---|
| `NeravelTime(int hour, int minute, int tick)` | Each 0–99. |
| `static FromTickOfDay(int)` | 0–999,999. |
| `static FromPercent(decimal)` | At least 0 and less than 100. Floors to the tick, so `FromPercent(p).Percent` is `p` to four decimals. |
| `static FromTimeOnly(TimeOnly)`, `static FromTimeSpan(TimeSpan timeOfDay)` | Floors to the tick. The `TimeSpan` must be within one day. |
| `Hour`, `Minute`, `Tick` | The three 0–99 parts. `Tick` is the tick *within the minute*. |
| `TickOfDay` | 0–999,999. |
| `Percent` | Exact share of the day as `decimal`, e.g. `62.5042`. |
| `Add(NeravelDuration)`, `Add(NeravelDuration, out int wrappedDays)` | Wraps around midnight, like `TimeOnly.Add`. |
| `ToTimeOnly()`, `ToTimeSpan()` | Start of the tick. Exact. |
| `Deconstruct(out hour, out minute, out tick)` | |
| `Midnight`, `MinValue`, `MaxValue` | `000:000`, `000:000`, `999:999`. |

Neravel → .NET → Neravel is lossless. .NET → Neravel → .NET can lose up to 86.4 ms.

### `NeravelDateTime`

A date and time of day with no time zone. Stores `DayNumber * 1_000_000 + TickOfDay` in a `long`.

| Member | Notes |
|---|---|
| `NeravelDateTime(NeravelDate date, NeravelTime time)` | |
| `static FromDateTime(DateTime)` | Uses the date and time as shown, whatever its `Kind`. Floors to the tick. |
| `static FromInstant(DateTimeOffset instant, TimeZoneInfo zone)` | The local reading in `zone`. |
| `Date`, `Time`, plus pass-through `Year`, `Month`, `Day`, `DayOfYear`, `DayOfWeek`, `IsThreshold`, `Hour`, `Minute`, `Tick`, `TickOfDay` | |
| `Add(NeravelDuration)`, `AddDays`, `AddMonths`, `AddYears`, `operator +` and `operator -` with a `NeravelDuration` | Wall-clock arithmetic. |
| `Deconstruct(out date, out time)` | |
| `operator -(NeravelDateTime, NeravelDateTime)` → `NeravelDuration` | Wall-clock difference. Not elapsed time across a clock change. |
| `ToDateTime(DateTimeKind kind = Unspecified)` | Start of the tick. Exact. |
| `ToInstant(TimeZoneInfo zone, AmbiguousTimeResolution ambiguous = Earlier, SkippedTimeResolution skipped = ShiftForward)` → `DateTimeOffset` | See [Time zones](#time-zones). |
| `MinValue`, `MaxValue` | `0001-A01 000:000`, `9999-Z15 999:999`. |

### `NeravelDuration`

An amount of time in ticks, stored in a `long`. Can be negative.

| Member | Notes |
|---|---|
| `static FromTicks(long)`, `FromMinutes(decimal)`, `FromHours(decimal)`, `FromDays(decimal)` | Input must come to whole ticks, or throws `ArgumentOutOfRangeException`. |
| `static FromTimeSpan(TimeSpan)` | Truncates toward zero, so a negative span mirrors its positive. |
| `TotalTicks` (`long`), `TotalMinutes`, `TotalHours`, `TotalDays` (`decimal`) | `TotalHours` is also the share of a day in percent. |
| `ToTimeSpan()` | Exact. |
| `+`, `-`, unary `-`, `* long`, `/ long`, `Duration / Duration` → `decimal`, `Abs()` | Overflow throws `OverflowException`. |
| `Zero`, `MinValue`, `MaxValue` | |
| Constants `TicksPerMinute` (100), `TicksPerHour` (10,000), `TicksPerDay` (1,000,000), `BclTicksPerTick` (864,000) | |

### `NeravelClock`

Reads the current Neravel date and time. Built on `TimeProvider` so it can be faked in tests.

```csharp
public sealed class NeravelClock
{
    public NeravelClock(TimeProvider timeProvider, TimeZoneInfo zone);
    public static NeravelClock System { get; }        // TimeProvider.System, local zone
    public NeravelDateTime Now { get; }
    public NeravelDate Today { get; }
    public NeravelTime TimeOfDay { get; }
    public TimeZoneInfo Zone { get; }
}
```

### Conversion extensions

In the static class `NeravelExtensions`:

| Extension | Result | Notes |
|---|---|---|
| `DateTime.ToNeravel()` | `NeravelDateTime` | Date and time as shown, whatever its `Kind`. |
| `DateTime.ToNeravel(TimeZoneInfo zone)` | `NeravelDateTime` | Treats the value as an instant. `Kind` must be `Utc` or `Local`; `Unspecified` throws `ArgumentException`. |
| `DateTimeOffset.ToNeravel()` | `NeravelDateTime` | Date and time as shown at its own offset. |
| `DateTimeOffset.ToNeravel(TimeZoneInfo zone)` | `NeravelDateTime` | The reading in `zone`. |
| `DateOnly.ToNeravel()` | `NeravelDate` | |
| `TimeOnly.ToNeravel()` | `NeravelTime` | Floors to the tick. |
| `TimeSpan.ToNeravelDuration()` | `NeravelDuration` | Truncates toward zero. |

Each Neravel type also has explicit conversion operators to and from its .NET counterpart. They are explicit, never implicit, because the time conversions lose precision and implicit conversions make overload resolution surprising.

## Formatting and parsing

Formatting never allocates through `TryFormat`. Output is identical on every culture.

### Standard formats

**`NeravelDate`**

| Format | Example | Notes |
|---|---|---|
| `G` or `s` (default) | `2027-B01` | Sortable. Round-trip. |
| `d` | `01B27` | Display (DDMYY). Does not sort correctly. |
| `L` | `B · Bernal` | Month letter and spoken name, as the site's pickers show. |

**`NeravelTime`**

| Format | Example (625,000 ticks) |
|---|---|
| `G` (default) | `625:000` |
| `P` | `62.50%` (truncated) |
| `h` | `62:50` |
| `H` | `62:50:00` |
| `R` | `625000` |

**`NeravelDateTime`**

| Format | Example |
|---|---|
| `G` or `s` (default) | `2027-B01 500:000` |
| `d` | `01B27 500:000` |

**`NeravelMonthPair`**

| Format | Example |
|---|---|
| `G` (default) | `2027-A+B` |

**`NeravelDuration`**

| Format | Example |
|---|---|
| `G` (default) | `6.25 nh` (shortest exact decimal; round-trip) |
| `m` | `625 nmin` |
| `t` | `62500 ticks` (`1 tick` for one) |
| `P` | `6.25%` (exact shortest decimal; not truncated) |

Durations have no custom patterns.

### Custom date patterns

| Token | Meaning |
|---|---|
| `yyyy` | Four-digit year |
| `yy` | Two-digit year |
| `M` | Month letter |
| `MMMM` | Spoken month name (Z15 and Z16 give `Zyra`) |
| `dd` | Two-digit day |
| `d` | Day without padding |
| `'…'`, `\x` | Literal text |

A single-character format string is always a standard format.

Custom time patterns use `hh` (Neravel hours), `mm` (Neravel minutes) and `tt` (ticks within the minute), with the same literal rules. `NeravelDateTime` patterns accept both date and time tokens; `NeravelDate` rejects time tokens and `NeravelTime` rejects date tokens.

A token is a run of one repeated ASCII letter. Any run other than those listed (such as `MM` or `HH`) is a `FormatException`. Characters other than ASCII letters are literals.

### Parsing

- `Parse` and `TryParse` accept the `G` form of each type exactly: no surrounding whitespace, invariant digits.
- `ParseExact` and `TryParseExact` take any standard or custom format.
- A format containing `yy` but not `yyyy` needs a century rule: `ParseExact(text, format, int twoDigitYearMax)`. The year is the one within the hundred years ending at `twoDigitYearMax`.
- Month letters are upper case. Parsing is case-sensitive. The exception is `NeravelMonth.ParseName`, which reads a single month for people typing it and ignores case.
- Parsing a date validates threshold days: `2027-Z16` fails because 2027 is not a leap year.
- A custom date pattern must contain a year, month and day to be parsed, so `L` is format-only. Missing time fields parse as zero. A field that appears twice must agree.
- Parsing time formats that drop digits (`P`, `h`) gives the first tick they describe.
- `twoDigitYearMax` must be 1–9999. Using `d` or a `yy`-only pattern without it throws `FormatException` from `ParseExact`; `TryParseExact` returns `false`.
- An empty format means `G`. Invalid formats throw from `ToString`, `TryFormat` and `ParseExact`; `TryParseExact` returns `false`.
- Duration text accepts leading and trailing zeros (`06.250 nh`) but no sign other than `-` and no whitespace. Values outside the range are a `FormatException`.

### Serialization

- System.Text.Json converters are attached to each type with `[JsonConverter]`. Values are JSON strings in the `G` format, and the types also work as dictionary keys. Invalid JSON values throw `JsonException`.
- The converters are public classes in `Neravel.Serialization`, so the System.Text.Json source generator can use them (it ignores internal converters).
- Each type also has a `TypeConverter`, for configuration binding and designers. It trims surrounding whitespace before parsing.

## Time zones

- `FromInstant` and `ToNeravel(zone)` convert the instant with `TimeZoneInfo`, then take the local wall-clock reading. IANA names such as `Europe/Madrid` work on all supported platforms.
- `ToInstant(zone, …)` resolves a local reading to an instant:

  | Case | Option | Result |
  |---|---|---|
  | Repeated time (fold) | `AmbiguousTimeResolution.Earlier` (default) | The first occurrence |
  | | `Later` | The second occurrence |
  | | `Throw` | `LocalTimeResolutionException` |
  | Skipped time (gap) | `SkippedTimeResolution.ShiftForward` (default) | The reading moved forward by the length of the gap |
  | | `Throw` | `LocalTimeResolutionException` |

- `LocalTimeResolutionException` carries `LocalDateTime`, `Zone` (`TimeZoneInfo?`, null only when one of the standard exception constructors is used) and `IsSkippedTime` (true for a gap, false for a fold). It is not serializable, as binary exception serialization is obsolete.
- A gap is resolved by reading the reading with the offset in force before the gap; the result carries the zone's actual offset (Madrid 02:30 becomes 03:30 +02:00). A fold uses `GetAmbiguousTimeOffsets`: the larger offset gives the earlier occurrence.
- `NeravelClock.System` captures `TimeZoneInfo.Local` when first used.
- The library never treats a tick count as elapsed time across a clock change. Documentation tells users to keep the original instant for records.

## Implementation notes

- **Date arithmetic** uses `DateOnly` for day-number ↔ Gregorian conversion and integer division for months. No lookup tables.
- **Month addition** works on a month address `year * 26 + monthIndex`, then clamps the day.
- **Time conversion** is `bclTicksOfDay / 864_000` for .NET → Neravel and `tickOfDay * 864_000` for Neravel → .NET.
- **Formatting and parsing** work on `Span<char>` and `ReadOnlySpan<char>`, with UTF-8 paths for `IUtf8SpanFormattable` and `IUtf8SpanParsable`. `ToString()` is the only allocating path.
- **Validation** is done once, in constructors and factory methods. Internal paths skip re-validation.
- Performance targets: no allocations outside `ToString`, and conversion and comparison costs in line with `DateOnly` and `TimeOnly`. Verified with BenchmarkDotNet.

## Code standards

- Nullable reference types enabled; .NET analyzers at the recommended level; warnings as errors.
- Deterministic builds, SourceLink, symbol packages, `GenerateDocumentationFile`.
- XML documentation on every public member, written briefly: what it does, units, and when it throws. No restatement of the signature.
- Comments in the implementation only where the reason is not obvious from the code (for example, why a tick floors). No change logs or narrative in comments.
- The public API is tracked with PublicApiAnalyzers (`PublicAPI.Shipped.txt`, `PublicAPI.Unshipped.txt`). Until 1.0 everything is unshipped.
- Central package management (`Directory.Packages.props`) and shared build settings (`Directory.Build.props`), plus `.editorconfig` and `global.json`.

## Repository layout

```
NeravelSharp/
├── src/Neravel/                    library
├── tests/Neravel.Tests/            xUnit tests
├── benchmarks/Neravel.Benchmarks/  BenchmarkDotNet
├── apps/                           programs built on the library (not covered here)
├── docs/                           Markdown documentation
├── NeravelSharp.slnx
├── Directory.Build.props
├── Directory.Packages.props
├── global.json
├── .editorconfig
├── LICENSE                         MIT
└── README.md
```

## Testing

**Calendar checks across a full 400-year cycle (2000–2399)**, repeating the research note's results:

- All 146,097 dates convert to Neravel and back unchanged.
- 10,400 regular months, each of 14 days with two of every weekday.
- 497 threshold days, 355 of them Monday to Friday.
- The sortable form always sorts in date order; the display form has 10,000 descents, as reported.
- From any day of Z to the same day of the next year's A is 15 days after a common year and 16 after a leap year.

**Clock checks**

- All 1,000,000 tick bins are 86 or 87 integer milliseconds wide (600,000 and 400,000 of them).
- 160 of the 1,440 civil minute starts fall on an exact tick; the largest error is 76.8 ms; rounding recovers every minute label.
- 15:03 gives 627,083 ticks. 12:00 gives `500:000`.

**Reference vectors from the site**, generated once by running the website's JavaScript implementation under Node and stored as `tests/Neravel.Tests/Data/reference-readings.csv` (instant, zone, date, time, tick, civil reading). They include:

- `2027-01-15T12:00:00Z` reads `2027-B01 500:000` in UTC, `291:666` in New York and `875:000` in Tokyo.
- `2028-12-31` is `2028-Z16`; `2027-12-31` is `2027-Z15`.
- Madrid, 26 October 2025: UTC 00:30 and 01:30 both read `104:166`. 30 March 2025: 02:30 is skipped.

**Property tests** for round trips (Neravel → .NET → Neravel), format → parse, ordering consistency between the stored value, `CompareTo` and the sortable text, and month and year arithmetic clamping.

## Documentation

Markdown in `docs/`, using standard relative links so it reads the same in Obsidian and VS Code.

| Page | Content |
|---|---|
| `README.md` | Index of the pages below |
| `getting-started.md` | Install, first conversions, the five-minute tour |
| `concepts.md` | Months, threshold days, Neravel hours, minutes and ticks |
| `conversions.md` | To and from `DateTime`, `DateOnly`, `TimeOnly`, `DateTimeOffset`; what is lossy |
| `formatting.md` | Standard and custom formats, parsing, JSON |
| `time-zones.md` | Readings in a zone, gaps and folds, keeping the instant |
| `durations.md` | Units, arithmetic, wall-clock versus elapsed time |
| `recipes.md` | Fortnightly reports, a live clock, short type aliases |
| `design.md` | This document |

The repository `README.md` gives a short overview and links into `docs/`.

## Out of scope for version 1

- Other reporting periods, such as a year-and-month type.
- A zoned type that keeps instant, zone and reading together (`NeravelZonedDateTime`).
- Recurrence rules and calendar (iCalendar) export.
- NodaTime interoperability (possible separate package).
- Holiday data and the research analyses.
- Localised weekday names in formats.

## Open items

- Confirm the `NeravelSharp` and `NeravelSharp.Cli` package IDs are available on NuGet before the first release.
