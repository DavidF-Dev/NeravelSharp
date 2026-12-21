# Changelog

Notable changes to NeravelSharp: the library, the `neravel` command-line tool and the web app. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow [semantic versioning](https://semver.org/). Before 1.0, a minor version may change the public API.

## [Unreleased]

## [0.1.0] - 2026-12-21

The first release.

### Added

- `NeravelDate`, `NeravelTime`, `NeravelDateTime` and `NeravelDuration`: dates, times of day, date-times and durations in the Neravel system, as immutable value types.
- `NeravelMonth`, with letters and spoken names (`B`, `Bernal`), and `NeravelMonth.ParseName` to read either.
- `NeravelMonthPair` for 28-day periods (`2027-A+B`), and `NeravelDate.WeekdaysInMonth` for the two days of a month on a weekday.
- Conversions to and from `DateTime`, `DateTimeOffset`, `DateOnly`, `TimeOnly` and `TimeSpan`, flooring to the tick. `NeravelTime.FromPercent` makes a time from a share of the day.
- Culture-invariant formatting and parsing, with standard formats (`2027-B01`, `01B27`, `625:000`, `62.50%`, `6.25 nh`) and custom patterns. Formatting and parsing into spans and UTF-8 do not allocate.
- Time zones: read any instant in any zone, and turn a reading back into an instant with a choice of how to resolve clock-change gaps and folds.
- `NeravelClock`, which reads the time from a `TimeProvider`.
- System.Text.Json converters and type converters for configuration binding.
- Command line: the `neravel` tool, with `now`, `cal`, `year`, `convert`, `duration` and `about`.
- Web app: the Neravel clock, calendar, year view, converter and a plain-language guide, at [neravel.davidfdev.com](https://neravel.davidfdev.com/). It installs on phones and works offline.

[Unreleased]: https://github.com/DavidF-Dev/NeravelSharp/compare/v0.1.0...HEAD
[0.1.0]: https://github.com/DavidF-Dev/NeravelSharp/releases/tag/v0.1.0
