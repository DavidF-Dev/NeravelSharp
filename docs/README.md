# Neravel for .NET documentation

Neravel splits the year into 26 lettered months of 14 days, and the day into a million ticks. This library brings those dates, times and durations to .NET.

## Guides

| Page | What it covers |
|---|---|
| [Getting started](getting-started.md) | Install the package, convert your first values, and take a five-minute tour. |
| [Concepts](concepts.md) | Months, threshold days, weekdays, Neravel hours, minutes and ticks, and percentages. |
| [Conversions](conversions.md) | Moving to and from `DateTime`, `DateOnly`, `TimeOnly`, `DateTimeOffset` and `TimeSpan`, and what is lossy. |
| [Formatting and parsing](formatting.md) | Standard formats, custom patterns, parsing, two-digit years, JSON and type converters. |
| [Time zones](time-zones.md) | Readings in a zone, clock-change gaps and folds, keeping the instant, and `NeravelClock`. |
| [Durations](durations.md) | Units, factories, totals, arithmetic, and wall-clock difference versus elapsed time. |
| [Recipes](recipes.md) | Fortnightly reports, a live clock, short type aliases, storing values, and recurring events. |

## Reference

| Page | What it covers |
|---|---|
| [Specification](specification.md) | The Neravel rules that the library implements. |
| [Design](design.md) | The agreed public API and the reasons behind it. |
| [Performance](performance.md) | Benchmarks, results against the .NET types, and allocation guarantees. |

## The types at a glance

| Type | Holds | Example |
|---|---|---|
| `NeravelDate` | A calendar date | `2027-B01` |
| `NeravelTime` | A time of day, in whole ticks | `500:000` |
| `NeravelDateTime` | A date and time, with no time zone | `2027-B01 500:000` |
| `NeravelDuration` | An amount of time, in whole ticks | `6.25 nh` |
| `NeravelMonthPair` | Two adjacent months, A+B to Y+Z | `2027-A+B` |
| `NeravelMonth` | A month letter, `A` to `Z` | `NeravelMonth.B` |
| `NeravelClock` | Reads the current date and time in a zone | `NeravelClock.System.Now` |

Supporting types:

| Type | Use |
|---|---|
| `NeravelExtensions` | `ToNeravel()` and `ToNeravelDuration()` on `DateTime`, `DateTimeOffset`, `DateOnly`, `TimeOnly` and `TimeSpan`. |
| `NeravelMonthExtensions` | `GetLetter()` and `GetSpokenName()` on `NeravelMonth`, and `NeravelMonth.ParseName()` to read a letter or name. |
| `AmbiguousTimeResolution`, `SkippedTimeResolution` | How `ToInstant` resolves readings around clock changes. |
| `LocalTimeResolutionException` | Thrown when you ask `ToInstant` to throw for such a reading. |

All of these live in the `Neravel` namespace. The JSON converters live in `Neravel.Serialization`; you only need them for advanced System.Text.Json setups. See [Formatting and parsing](formatting.md).
