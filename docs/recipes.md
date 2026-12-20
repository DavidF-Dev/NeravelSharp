# Recipes

Short patterns for common tasks.

## Fortnightly reports

Every Neravel month is 14 days with two of each weekday, so months compare fairly with each other. Group by year and month, and keep threshold days apart: they are real days, often working days, but they belong to no month.

```csharp
public record Sale(DateOnly Date, decimal Amount);

var byMonth = sales
    .Select(s => (Date: s.Date.ToNeravel(), s.Amount))
    .Where(s => !s.Date.IsThreshold)
    .GroupBy(s => (s.Date.Year, s.Date.Month))
    .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(s => s.Amount) });

var thresholdTotal = sales
    .Where(s => s.Date.ToNeravel().IsThreshold)
    .Sum(s => s.Amount);
```

A full year gives 26 groups plus the threshold days.

Holidays still make some months shorter than others. If you compare counts, divide by the days that were actually open.

### Paired months

Pairs of months, A+B, C+D … Y+Z, give steadier totals when holidays fall unevenly. Each pair is 28 days with four of every weekday. `MonthPair` is null on threshold days, so they stay apart here too:

```csharp
var byPair = sales
    .Select(s => (Pair: s.Date.ToNeravel().MonthPair, s.Amount))
    .Where(s => s.Pair is not null)
    .GroupBy(s => s.Pair!.Value)
    .OrderBy(g => g.Key)
    .Select(g => new { Pair = g.Key, Total = g.Sum(s => s.Amount) });

new NeravelDate(2027, NeravelMonth.B, 1).MonthPair;   // 2027-A+B
new NeravelMonthPair(2028, 13).LastDay;               // 2028-Z14 (29 December)
```

A full year gives 13 groups.

## A live clock

A Neravel minute lasts 8.64 s, and a tick 86.4 ms. Refresh as often as your display needs:

```csharp
var clock = NeravelClock.System;
using var timer = new PeriodicTimer(NeravelDuration.FromTicks(1).ToTimeSpan()); // 86.4 ms

while (await timer.WaitForNextTickAsync())
{
    Console.Write($"\r{clock.Now:d}");   // for example 01B27 627:083
}
```

For a calmer display, show `{clock.TimeOfDay:h}` (for example `62:70`) and refresh every Neravel minute with `NeravelDuration.FromMinutes(1).ToTimeSpan()`.

Use `{clock.TimeOfDay:P}` to show how much of the day has passed, such as `62.70%`.

## A shorter type name

The full names are clear but long. Add a global alias in one file of your project:

```csharp
// GlobalUsings.cs
global using NDate = Neravel.NeravelDate;
global using NTime = Neravel.NeravelTime;
global using NDateTime = Neravel.NeravelDateTime;
global using NDuration = Neravel.NeravelDuration;
```

Then:

```csharp
var noon = NTime.Parse("500:000");
```

## Storing values

Neravel values are easy to compute from .NET values, so store whatever keeps the most information.

| What you store | Recommended | Why |
|---|---|---|
| Something that happened | `DateTimeOffset`, or UTC `DateTime`, plus the zone ID | Keeps full precision and the instant. Neravel readings floor to 86.4 ms, and a reading in a fold is ambiguous. |
| A calendar date | `DateOnly`, or the sortable text `2027-B01` | Exact either way. |
| A future appointment | The reading as sortable text, plus the zone ID | The instant depends on zone rules that may change before the date. |
| A duration | Ticks as a `long`, or `TimeSpan` | Exact. |

### JSON

The types serialize as strings in their `G` format with no setup. See [Formatting and parsing](formatting.md).

### Databases

If you store Neravel text, use the sortable `G` form. It has a fixed width, so text order matches time order:

```csharp
string key = reading.ToString();   // 2027-B01 500:000
```

Never store the display form (`01B27`). It does not sort, and it needs a century rule to read back.

With Entity Framework Core, a value converter keeps a Neravel property in a `DateOnly` column:

```csharp
modelBuilder.Entity<Invoice>()
    .Property(i => i.DueDate)
    .HasConversion(d => d.ToDateOnly(), d => NeravelDate.FromDateOnly(d));
```

## Recurring fortnightly events

A fortnightly event repeats every 14 days. Within a year, it stays on the same day of each month. At New Year, the threshold days shift it by one or two days:

```csharp
var standup = new NeravelDate(2027, NeravelMonth.Z, 8);

standup;                // 2027-Z08, Friday
standup.AddDays(14);    // 2028-A07, Friday
standup.AddDays(28);    // 2028-B07, Friday
```

Keep the 14-day rule with `AddDays(14)`. Do not use `AddMonths(1)`: it keeps the day number, so it would break the weekday at New Year.

The rule can land on a threshold day. In 2028:

```csharp
var review = new NeravelDate(2028, NeravelMonth.Z, 3);   // Monday

review.AddDays(14);     // 2029-A01, Monday
```

and an event on `2028-Z02` (a Sunday) would next fall on `2028-Z16`. That is correct: the event keeps its weekday and its rhythm.

From any day of month Z to the same day number of the next year's month A is 15 days after a common year and 16 after a leap year:

```csharp
NeravelDate.DaysBetween(
    new NeravelDate(2027, NeravelMonth.Z, 1),
    new NeravelDate(2028, NeravelMonth.A, 1));   // 15
```
