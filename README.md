# Neravel for .NET

Dates, times and durations in the Neravel system.

> An hour can be a percentage. A month can always have two Mondays. A tick can mark a millionth of a day.

- **Calendar.** The Gregorian year is split into 26 months, A to Z, of 14 days each. One or two threshold days, `Z15` and `Z16`, close the year. Every month has two of each weekday.
- **Clock.** A day has 100 Neravel hours of 100 minutes of 100 ticks. An hour is 1% of the day; a tick is a millionth of it.

The library converts to and from `DateTime`, `DateOnly`, `TimeOnly` and `DateTimeOffset`, formats and parses Neravel text such as `2027-B01 500:000`, and reads the clock in any time zone.

**Status:** in development. The agreed design is in [docs/design.md](docs/design.md).

## Requirements

.NET 8 or .NET 10. No other dependencies.

## Licence

MIT. See [LICENSE](LICENSE).
