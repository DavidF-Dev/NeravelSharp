# Conversions

Every Neravel type converts to and from its .NET counterpart.

| Neravel | .NET |
|---|---|
| `NeravelDate` | `DateOnly`, or the date of a `DateTime` |
| `NeravelTime` | `TimeOnly`, or a `TimeSpan` since midnight |
| `NeravelDateTime` | `DateTime`, or a `DateTimeOffset` read in a zone |
| `NeravelDuration` | `TimeSpan` |

## Three ways to convert

Use whichever reads best. They give the same results.

```csharp
var civil = new DateOnly(2027, 1, 15);

NeravelDate a = civil.ToNeravel();                 // extension method
NeravelDate b = NeravelDate.FromDateOnly(civil);   // factory method
NeravelDate c = (NeravelDate)civil;                // explicit cast
```

And back:

```csharp
DateOnly d = a.ToDateOnly();
DateOnly e = (DateOnly)a;
```

The casts are explicit on purpose. Time conversions can lose precision, and implicit conversions make overload resolution surprising.

There are four pairs of casts, one per type: `NeravelDate` and `DateOnly`, `NeravelTime` and `TimeOnly`, `NeravelDateTime` and `DateTime`, and `NeravelDuration` and `TimeSpan`. A cast to `DateTime` gives `DateTimeKind.Unspecified`.

## What is lossy

Neravel times hold whole ticks. A tick is 86.4 ms.

- **.NET to Neravel floors to the tick.** The result is the tick that contains the original time. Up to 86.4 ms is lost.
- **Neravel to .NET is exact.** The result is the start of the tick.
- **Neravel → .NET → Neravel is lossless.** You always get the same value back.
- **.NET → Neravel → .NET can lose up to 86.4 ms.**
- **Dates are always exact**, in both directions.

```csharp
var civil = new DateTime(2027, 1, 15, 15, 3, 0, 50); // 15:03:00.050
var neravel = civil.ToNeravel();                     // 2027-B01 627:083
var back = neravel.ToDateTime();                     // 15:02:59.9712
```

Only 160 of the 1,440 civil minutes start exactly on a tick, so most civil times do not survive a round trip unchanged. If you need the original value, keep it. Use Neravel for display.

## Dates

```csharp
NeravelDate date = new DateOnly(2027, 12, 31).ToNeravel(); // 2027-Z15
DateOnly civil = date.ToDateOnly();                        // 2027-12-31

NeravelDate fromDateTime = NeravelDate.FromDateTime(new DateTime(2027, 1, 15, 23, 0, 0)); // 2027-B01
```

`FromDateTime` takes the date as shown and ignores the time and `Kind`.

`NeravelDate.FromDayNumber` and `DayNumber` use the same numbering as `DateOnly.DayNumber`: days since 1 January of year 1.

## Times

```csharp
NeravelTime time = new TimeOnly(15, 3).ToNeravel();          // 627:083
NeravelTime fromSpan = NeravelTime.FromTimeSpan(TimeSpan.FromHours(12)); // 500:000

TimeOnly civil = time.ToTimeOnly();    // 15:02:59.9712
TimeSpan sinceMidnight = time.ToTimeSpan(); // 15:02:59.9712
```

`FromTimeSpan` needs a time of day: at least zero and less than one day. Otherwise it throws `ArgumentOutOfRangeException`. For an amount of time, use `NeravelDuration` instead.

## Dates and times

### From `DateTime`

`ToNeravel()` and `NeravelDateTime.FromDateTime` use the date and time *as shown*. They ignore `Kind`:

```csharp
var utc = new DateTime(2027, 1, 15, 12, 0, 0, DateTimeKind.Utc);
utc.ToNeravel();   // 2027-B01 500:000, the UTC reading
```

To read a `DateTime` in another zone, pass the zone. The value is then treated as an instant, so its `Kind` must be `Utc` or `Local`. `Unspecified` throws `ArgumentException`, because the instant is unknown.

```csharp
var tokyo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");
utc.ToNeravel(tokyo);   // 2027-B01 875:000
```

### From `DateTimeOffset`

`ToNeravel()` uses the date and time shown at the value's own offset. `ToNeravel(zone)` reads the instant in `zone`:

```csharp
var newYork = new DateTimeOffset(2027, 1, 15, 7, 0, 0, TimeSpan.FromHours(-5));

newYork.ToNeravel();        // 2027-B01 291:666
newYork.ToNeravel(tokyo);   // 2027-B01 875:000
```

`NeravelDateTime.FromInstant(instant, zone)` does the same as `instant.ToNeravel(zone)`.

### Back to .NET

`ToDateTime` returns the start of the tick. Choose the `Kind`; the default is `Unspecified`:

```csharp
var reading = NeravelDateTime.Parse("2027-B01 500:000");

reading.ToDateTime();                    // 2027-01-15 12:00:00, Unspecified
reading.ToDateTime(DateTimeKind.Utc);    // 2027-01-15 12:00:00, Utc
```

Setting the `Kind` only labels the value. It does not convert between zones. To turn a reading in a zone into an instant, use `ToInstant`. See [Time zones](time-zones.md).

You can also combine a date and a time:

```csharp
var date = new NeravelDate(2027, NeravelMonth.B, 1);
date.ToDateTime(new NeravelTime(50, 0, 0));   // 2027-01-15 12:00:00, Unspecified
```

This method also takes an optional `DateTimeKind`.

## Durations

```csharp
NeravelDuration duration = TimeSpan.FromMinutes(90).ToNeravelDuration(); // 6.25 nh
TimeSpan span = duration.ToTimeSpan();                                   // 01:30:00
```

`FromTimeSpan` and `ToNeravelDuration` truncate toward zero, so a negative span mirrors its positive. One civil hour is 41,666 ticks; minus one hour is −41,666 ticks.

`ToTimeSpan` is exact, but throws `OverflowException` if the duration is longer than a `TimeSpan` can hold.

## Summary

| From | To | Method | Exact? |
|---|---|---|---|
| `DateOnly` | `NeravelDate` | `ToNeravel()`, `FromDateOnly`, cast | Yes |
| `DateTime` | `NeravelDate` | `FromDateTime` | Yes (time ignored) |
| `TimeOnly` | `NeravelTime` | `ToNeravel()`, `FromTimeOnly`, cast | Floors to the tick |
| `TimeSpan` | `NeravelTime` | `FromTimeSpan` | Floors to the tick |
| `DateTime` | `NeravelDateTime` | `ToNeravel()`, `FromDateTime`, cast | Floors to the tick |
| `DateTime` | `NeravelDateTime` | `ToNeravel(zone)` | Floors to the tick |
| `DateTimeOffset` | `NeravelDateTime` | `ToNeravel()`, `ToNeravel(zone)`, `FromInstant` | Floors to the tick |
| `TimeSpan` | `NeravelDuration` | `ToNeravelDuration()`, `FromTimeSpan`, cast | Truncates toward zero |
| `NeravelDate` | `DateOnly` | `ToDateOnly()`, cast | Yes |
| `NeravelTime` | `TimeOnly` | `ToTimeOnly()`, cast | Yes |
| `NeravelTime` | `TimeSpan` | `ToTimeSpan()` | Yes |
| `NeravelDateTime` | `DateTime` | `ToDateTime(kind)`, cast | Yes |
| `NeravelDate` and `NeravelTime` | `DateTime` | `date.ToDateTime(time, kind)` | Yes |
| `NeravelDateTime` | `DateTimeOffset` | `ToInstant(zone)` | Yes, but see [Time zones](time-zones.md) |
| `NeravelDuration` | `TimeSpan` | `ToTimeSpan()`, cast | Yes |
