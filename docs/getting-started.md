# Getting started

## Install

The package is not on NuGet yet. Reference the project from a clone of the repository:

```powershell
dotnet add reference path/to/NeravelSharp/src/Neravel/Neravel.csproj
```

Each [release](https://github.com/DavidF-Dev/NeravelSharp/releases) has the package attached, and each CI run builds it in the `packages` artifact.

The package targets .NET 8 and .NET 10 and has no dependencies. Add the namespace:

```csharp
using Neravel;
```

## Your first conversions

Convert a civil date and time to Neravel:

```csharp
var civil = new DateTime(2027, 1, 15, 15, 3, 0);
NeravelDateTime neravel = civil.ToNeravel();

Console.WriteLine(neravel);           // 2027-B01 627:083
Console.WriteLine(neravel.ToString("d")); // 01B27 627:083
```

15 January is always `B01`: the second month, day 1. 15:03 is tick 627,083 of the day, shown as `627:083`.

Convert back:

```csharp
DateTime back = neravel.ToDateTime(); // 2027-01-15 15:02:59.9712
```

The result is the start of the tick. A tick lasts 86.4 ms, so the round trip can lose up to 86.4 ms. See [Conversions](conversions.md).

## Five-minute tour

### Dates

```csharp
var date = new NeravelDate(2027, NeravelMonth.B, 1);

date.Year;            // 2027
date.Month;           // NeravelMonth.B
date.Day;             // 1
date.DayOfWeek;       // DayOfWeek.Friday
date.ToDateOnly();    // 2027-01-15

date.AddDays(14);     // 2027-C01
date.AddMonths(3);    // 2027-E01
date.ToString("d");   // 01B27
date.ToString("L");   // B · Bernal
```

Every month has 14 days. The last one or two days of the year are *threshold days*, `Z15` and `Z16`:

```csharp
var last = new NeravelDate(2028, NeravelMonth.Z, 16);
last.IsThreshold;     // true
last.ToDateOnly();    // 2028-12-31
```

### Times

A day has 100 Neravel hours of 100 Neravel minutes of 100 ticks.

```csharp
var time = new NeravelTime(62, 50, 0);

time.ToString();      // 625:000
time.ToString("P");   // 62.50%
time.ToString("h");   // 62:50
time.Percent;         // 62.5
time.ToTimeOnly();    // 15:00:00
```

The Neravel hour is the percentage of the day that has passed.

### Durations

```csharp
var film = NeravelDuration.FromHours(6.25m);

film.ToString();      // 6.25 nh
film.TotalMinutes;    // 625
film.ToTimeSpan();    // 01:30:00
```

### Now

```csharp
NeravelDateTime now = NeravelClock.System.Now; // in the local time zone
```

Read the clock in a specific zone:

```csharp
var tokyo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");
var clock = new NeravelClock(TimeProvider.System, tokyo);
Console.WriteLine(clock.Now);
```

### Parsing

```csharp
var parsed = NeravelDateTime.Parse("2027-B01 500:000");
parsed.ToDateTime();  // 2027-01-15 12:00:00
```

## Next steps

- [Concepts](concepts.md) explains the calendar and the clock.
- [Time zones](time-zones.md) explains readings around clock changes.
- [Recipes](recipes.md) has ready-to-use patterns.
