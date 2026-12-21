# NeravelSharp

Dates, times and durations in the [Neravel](http://neravel.com/) system, for .NET. NeravelSharp is an independent implementation, not affiliated with Neravel's authors.

> An hour can be a percentage. A month can always have two Mondays. A tick can mark a millionth of a day.
>
> — [The Neravel manifesto](http://neravel.com/manifesto.html)

- **Calendar.** The Gregorian year is split into 26 months, A to Z, of 14 days each. One or two threshold days, `Z15` and `Z16`, close the year. Every month has two of each weekday. Months pair up, A+B to Y+Z, for 28-day reporting periods.
- **Clock.** A day has 100 Neravel hours of 100 minutes of 100 ticks. An hour is 1% of the day; a tick is a millionth of it.

The library converts to and from `DateTime`, `DateOnly`, `TimeOnly` and `DateTimeOffset`, formats and parses Neravel text such as `2027-B01 500:000`, reads the clock in any time zone, and works with System.Text.Json and configuration binding.

## Quick start

The package is not on NuGet yet. Reference the project from a clone of the repository:

```powershell
dotnet add reference path/to/NeravelSharp/src/Neravel/Neravel.csproj
```

Each [release](https://github.com/DavidF-Dev/NeravelSharp/releases) has the package attached, and each CI run builds it in the `packages` artifact.

```csharp
using Neravel;

var reading = new DateTime(2027, 1, 15, 15, 3, 0).ToNeravel();
Console.WriteLine(reading);               // 2027-B01 627:083
Console.WriteLine(reading.ToString("d")); // 01B27 627:083

var now = NeravelClock.System.Now;        // the current reading in the local time zone
```

## Documentation

Start with [Getting started](docs/getting-started.md), or see the [documentation index](docs/README.md). What changed in each version is in the [changelog](CHANGELOG.md).

**Status:** version 0.1. Releases are on [GitHub](https://github.com/DavidF-Dev/NeravelSharp/releases); not on NuGet yet.

## Apps

Two apps built on the library live in [`apps/`](apps):

- [Command line](apps/Neravel.Cli/README.md): the `neravel` dotnet tool.
- [Web app](apps/Neravel.Web/README.md): the Neravel clock in a browser, installable on phones. Live at [neravel.davidfdev.com](https://neravel.davidfdev.com/).

## About Neravel

Neravel joins two earlier designs by Devine Lu Linvega: Arvelie, a calendar of lettered fortnights, and Neralie, a clock of a million parts. Read more on the [Neravel website](http://neravel.com/), whose [manifesto](http://neravel.com/manifesto.html) makes the case for the system.

NeravelSharp is an independent implementation, not affiliated with Neravel's authors.

## Requirements

.NET 8 or .NET 10. No other dependencies.

## Licence

MIT. See [LICENSE](LICENSE).
