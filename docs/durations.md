# Durations

`NeravelDuration` is an amount of time in whole ticks. It can be negative.

## Units

| Unit | Ticks | Constant | Civil length |
|---|---|---|---|
| Tick | 1 | | 86.4 ms |
| Neravel minute (nmin) | 100 | `NeravelDuration.TicksPerMinute` | 8.64 s |
| Neravel hour (nh) | 10,000 | `NeravelDuration.TicksPerHour` | 14 min 24 s |
| Day | 1,000,000 | `NeravelDuration.TicksPerDay` | 24 h |

`NeravelDuration.BclTicksPerTick` is 864,000: the number of .NET ticks in one Neravel tick.

A duration in Neravel hours is also a share of the day in percent. 6.25 nh is 6.25% of a day.

## Creating durations

```csharp
NeravelDuration.FromTicks(62_500);      // 6.25 nh
NeravelDuration.FromMinutes(625);       // 6.25 nh
NeravelDuration.FromHours(6.25m);       // 6.25 nh
NeravelDuration.FromDays(0.0625m);      // 6.25 nh
NeravelDuration.FromTimeSpan(TimeSpan.FromMinutes(90)); // 6.25 nh
```

`FromMinutes`, `FromHours` and `FromDays` take a `decimal`, so values such as `6.25m` are exact. The value must come to a whole number of ticks. Otherwise they throw `ArgumentException`:

```csharp
NeravelDuration.FromHours(4.16666m);   // throws: 41,666.6 ticks
```

`FromTimeSpan` truncates toward zero instead. One civil hour is 41,666 ticks, and the remaining 57.6 ms is dropped.

`NeravelDuration.Zero`, `MinValue` and `MaxValue` are also available.

## Totals

```csharp
var film = NeravelDuration.FromHours(6.25m);

film.TotalTicks;     // 62500 (long)
film.TotalMinutes;   // 625 (decimal)
film.TotalHours;     // 6.25 (decimal)
film.TotalDays;      // 0.0625 (decimal)
film.ToTimeSpan();   // 01:30:00
```

`ToTimeSpan` is exact.

Some everyday durations:

| Activity | Duration | Civil length |
|---|---|---|
| A song | 20 nmin | 2 min 52.8 s |
| A feature film | 6.25 nh | 1 h 30 min |
| A 42 km run at 25 nmin per km | 10.5 nh | 2 h 31 min 12 s |

## Arithmetic

```csharp
var a = NeravelDuration.FromHours(10.5m);
var b = NeravelDuration.FromHours(6.25m);

a + b;        // 16.75 nh
a - b;        // 4.25 nh
-b;           // -6.25 nh
b * 2;        // 12.5 nh
a / 2;        // 5.25 nh
a / b;        // 1.68 (decimal ratio)
(b - a).Abs(); // 4.25 nh
```

Durations compare with `<`, `>`, `==` and the other operators.

Arithmetic that overflows throws `OverflowException`. Division by a `long` truncates toward zero to whole ticks.

### With times and dates

Adding a duration to a `NeravelTime` wraps around midnight. The `out` overload tells you how many days it wrapped:

```csharp
var late = new NeravelTime(95, 0, 0);
var next = late.Add(NeravelDuration.FromHours(10), out int wrappedDays);
// next: 050:000, wrappedDays: 1
```

Adding a duration to a `NeravelDateTime` carries into the date:

```csharp
var reading = NeravelDateTime.Parse("2027-B01 950:000");
reading + NeravelDuration.FromHours(10);   // 2027-B02 050:000
reading - NeravelDuration.FromHours(10);   // 2027-B01 850:000
```

## Wall-clock difference versus elapsed time

Subtracting two `NeravelDateTime` values gives the *wall-clock difference*: the distance between the two readings on the dial. It is not always the time that passed.

On a day when clocks change, the two differ. In Madrid on 26 October 2025, clocks went back an hour. From midnight to midday:

```csharp
var madrid = TimeZoneInfo.FindSystemTimeZoneById("Europe/Madrid");
var start = NeravelDateTime.Parse("2025-V05 000:000");
var end = NeravelDateTime.Parse("2025-V05 500:000");

NeravelDuration wallClock = end - start;   // 50 nh
```

But 13 civil hours passed, not 12. To measure elapsed time, subtract instants:

```csharp
TimeSpan elapsed = end.ToInstant(madrid) - start.ToInstant(madrid);   // 13:00:00
NeravelDuration.FromTimeSpan(elapsed);                                // 54.1666 nh
```

The rules:

- Use the wall-clock difference for display, such as "50 nh after midnight".
- Use instants for anything that measures time: billing, timeouts, durations of events.
- Better still, keep the original instants. See [Time zones](time-zones.md).
