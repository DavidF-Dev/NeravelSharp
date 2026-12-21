# NeravelSharp

Dates, times and durations in the [Neravel](http://neravel.com/) system, for .NET 8 and .NET 10. NeravelSharp is an independent implementation, not affiliated with Neravel's authors.

> An hour can be a percentage. A month can always have two Mondays. A tick can mark a millionth of a day.
>
> — [The Neravel manifesto](http://neravel.com/manifesto.html)

- **Calendar.** The Gregorian year is split into 26 months, A to Z, of 14 days each. One or two threshold days, `Z15` and `Z16`, close the year. Every month has two of each weekday.
- **Clock.** A day has 100 Neravel hours of 100 minutes of 100 ticks. An hour is 1% of the day; a tick is a millionth of it, or 86.4 ms.

## Install

```powershell
dotnet add package NeravelSharp
```

The package has no dependencies.

## Quick start

```csharp
using Neravel;

var reading = new DateTime(2027, 1, 15, 15, 3, 0).ToNeravel();
Console.WriteLine(reading);               // 2027-B01 627:083
Console.WriteLine(reading.ToString("d")); // 01B27 627:083

var date = new NeravelDate(2027, NeravelMonth.B, 1);
date.DayOfWeek;        // Friday
date.AddDays(14);      // 2027-C01
date.ToDateOnly();     // 2027-01-15

var time = new NeravelTime(62, 50, 0);
time.ToString("P");    // 62.50%
time.ToTimeOnly();     // 15:00:00

var film = NeravelDuration.FromHours(6.25m);
film.ToString();       // 6.25 nh
film.ToTimeSpan();     // 01:30:00

var tokyo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");
var instant = new DateTimeOffset(2027, 1, 15, 12, 0, 0, TimeSpan.Zero);
instant.ToNeravel(tokyo);           // 2027-B01 875:000

NeravelDateTime now = NeravelClock.System.Now;   // the current reading in the local time zone
```

## The main types

| Type | Holds | Example |
|---|---|---|
| `NeravelDate` | A calendar date | `2027-B01` |
| `NeravelTime` | A time of day, in whole ticks | `500:000` |
| `NeravelDateTime` | A date and time, with no time zone | `2027-B01 500:000` |
| `NeravelDuration` | An amount of time, in whole ticks | `6.25 nh` |
| `NeravelMonthPair` | Two adjacent months, A+B to Y+Z | `2027-A+B` |
| `NeravelMonth` | A month letter, `A` to `Z` | `NeravelMonth.B` |
| `NeravelClock` | Reads the current date and time in a zone | `NeravelClock.System.Now` |

## Features

- Conversions to and from `DateTime`, `DateTimeOffset`, `DateOnly`, `TimeOnly` and `TimeSpan`, by extension method, factory method or explicit cast. Times floor to the tick, so a round trip from .NET can lose up to 86.4 ms.
- Culture-invariant formatting and parsing, with standard formats and custom patterns such as `dd MMMM yyyy` and `hh:mm:tt`. Formatting into spans does not allocate.
- Time zones: read an instant in any zone, and turn a reading back into an instant with a choice of how to resolve clock-change gaps and folds.
- `NeravelClock` reads the time from a `TimeProvider`, so tests can control it.
- System.Text.Json support with no setup, including source generation, and type converters for configuration binding.

## About Neravel

Neravel joins two earlier designs by Devine Lu Linvega: Arvelie, a calendar of lettered fortnights, and Neralie, a clock of a million parts. Read more on the [Neravel website](http://neravel.com/), whose [manifesto](http://neravel.com/manifesto.html) makes the case for the system.

NeravelSharp is an independent implementation, not affiliated with Neravel's authors.

## Licence

MIT.
