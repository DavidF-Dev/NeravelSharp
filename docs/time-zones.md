# Time zones

A `NeravelDateTime` is a wall-clock reading. It has no time zone and no offset. To connect it to a real moment, you need a zone.

## Reading an instant in a zone

The same instant gives a different reading in each zone. Take noon UTC on 15 January 2027:

```csharp
var instant = new DateTimeOffset(2027, 1, 15, 12, 0, 0, TimeSpan.Zero);

var newYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
var tokyo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");

instant.ToNeravel(TimeZoneInfo.Utc);           // 2027-B01 500:000
instant.ToNeravel(newYork);                    // 2027-B01 291:666
NeravelDateTime.FromInstant(instant, tokyo);   // 2027-B01 875:000
```

`FromInstant(instant, zone)` and `instant.ToNeravel(zone)` are the same. A `DateTime` with `Kind` set to `Utc` or `Local` works too: `dateTime.ToNeravel(zone)`.

IANA names such as `Europe/Madrid` work on every supported platform.

Readings use the time-zone data of the operating system. On Windows, .NET maps IANA names to Windows time zones, whose history differs from IANA for some places and years. For example, Windows data has no skipped 30 December 2011 in Samoa (`Pacific/Apia`). Recent rules agree; old readings in such zones may differ between Windows and Linux or macOS, and may not round-trip through `ToInstant`.

## Clock changes

When clocks change, the wall clock jumps. Neravel readings jump with it.

### Gaps

When clocks go forward, some readings never happen. In Madrid on 30 March 2025, clocks went from 02:00 to 03:00. Every reading from `083:334` to `124:999` was skipped that day. The date was `2025-G05`.

### Folds

When clocks go back, some readings happen twice. In Madrid on 26 October 2025 (`2025-V05`), clocks went from 03:00 back to 02:00:

```csharp
var madrid = TimeZoneInfo.FindSystemTimeZoneById("Europe/Madrid");

new DateTimeOffset(2025, 10, 26, 0, 30, 0, TimeSpan.Zero).ToNeravel(madrid); // 2025-V05 104:166
new DateTimeOffset(2025, 10, 26, 1, 30, 0, TimeSpan.Zero).ToNeravel(madrid); // 2025-V05 104:166
```

Two instants an hour apart give the same reading.

## From a reading to an instant

`ToInstant` turns a reading back into a `DateTimeOffset`. Most readings match exactly one instant. For the others, you choose what happens.

| Case | Option | Result |
|---|---|---|
| Fold (reading happens twice) | `AmbiguousTimeResolution.Earlier` (default) | The first occurrence |
| | `AmbiguousTimeResolution.Later` | The second occurrence |
| | `AmbiguousTimeResolution.Throw` | Throws `LocalTimeResolutionException` |
| Gap (reading never happens) | `SkippedTimeResolution.ShiftForward` (default) | The reading moved forward by the length of the gap |
| | `SkippedTimeResolution.Throw` | Throws `LocalTimeResolutionException` |

### A fold

`100:000` is 02:24 on the civil clock. On 26 October 2025 it happened twice in Madrid:

```csharp
var reading = NeravelDateTime.Parse("2025-V05 100:000");

reading.ToInstant(madrid);
// 2025-10-26 02:24:00 +02:00

reading.ToInstant(madrid, AmbiguousTimeResolution.Later);
// 2025-10-26 02:24:00 +01:00
```

### A gap

On 30 March 2025, 02:24 did not happen in Madrid. The default moves it forward by the one-hour gap:

```csharp
var gapReading = NeravelDateTime.Parse("2025-G05 100:000");

DateTimeOffset instant = gapReading.ToInstant(madrid);
// 2025-03-30 03:24:00 +02:00

instant.ToNeravel(madrid);
// 2025-G05 141:666
```

### Throwing instead

Set an option to `Throw` when a silent choice would be wrong, for example when a user typed the time:

```csharp
try
{
    gapReading.ToInstant(madrid, skipped: SkippedTimeResolution.Throw);
}
catch (LocalTimeResolutionException ex)
{
    // ex.LocalDateTime  2025-G05 100:000
    // ex.Zone?.Id       Europe/Madrid
    // ex.IsSkippedTime  true (false for a fold)
}
```

The message gives the civil time and the zone, for example: "The local time 2025-03-30T02:24:00.000 does not occur in time zone 'Europe/Madrid' because the clocks went forward."

`Zone` is nullable, because the exception also has the standard constructors that take only a message. `ToInstant` always sets it.

`ToInstant` throws `ArgumentOutOfRangeException` if an option is not a defined enum value, or if the instant is outside the range of `DateTimeOffset`.

## Keep the instant

A Neravel reading is for display. It is not a record of when something happened:

- Ticks floor to 86.4 ms, so the original precision is lost.
- A reading in a fold matches two instants.
- Without the zone, a reading matches no instant at all.

For records, keep the original `DateTimeOffset` (or a UTC `DateTime`) and the zone ID. Work out the Neravel reading when you show it.

For a future appointment, keep the intended reading, the zone ID, and how you resolve gaps and folds. Convert to an instant when you need one, with the zone rules current at that time.

To measure how long something took, subtract instants, not readings. See [Durations](durations.md).

## `NeravelClock`

`NeravelClock` reads the current date and time in a zone.

```csharp
NeravelClock clock = NeravelClock.System;   // system time, local zone

NeravelDateTime now = clock.Now;
NeravelDate today = clock.Today;
NeravelTime time = clock.TimeOfDay;
TimeZoneInfo zone = clock.Zone;
```

For another zone, create a clock with a `TimeProvider` and the zone:

```csharp
var tokyoClock = new NeravelClock(TimeProvider.System, tokyo);
```

### Testing with a fake time

`NeravelClock` reads the time from a `TimeProvider`, so tests can control it. `FakeTimeProvider` is in the `Microsoft.Extensions.TimeProvider.Testing` package:

```csharp
var time = new FakeTimeProvider(new DateTimeOffset(2027, 1, 15, 12, 0, 0, TimeSpan.Zero));
var clock = new NeravelClock(time, tokyo);

clock.Now;                          // 2027-B01 875:000

time.Advance(TimeSpan.FromHours(3));
clock.Now;                          // 2027-B02 000:000
```

Inject `NeravelClock` (or a `TimeProvider`) into your services instead of reading `NeravelClock.System` directly. Your code then works the same in tests and in production.

```csharp
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(sp => new NeravelClock(
    sp.GetRequiredService<TimeProvider>(),
    TimeZoneInfo.FindSystemTimeZoneById("Europe/Madrid")));
```
