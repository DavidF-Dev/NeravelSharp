# Concepts

This page explains the Neravel calendar and clock as the library models them. The full rules are in the [specification](specification.md).

## The calendar

### Years

Neravel keeps the Gregorian year. The library supports years 1 to 9999, the same range as `DateOnly`.

### Months

The first 364 days of each year form 26 months, lettered `A` to `Z`. Every month has exactly 14 days.

- 1 January is always `A01`.
- 15 January is always `B01`.
- From 1 March, a civil date lands one Neravel day further on in a leap year, because February has 29 days. For example, 31 December is `Z15` in 2027 but `Z16` in 2028.

The `NeravelMonth` enum has one member per letter, from `NeravelMonth.A` (0) to `NeravelMonth.Z` (25).

Each letter has a spoken name:

```csharp
NeravelMonth.B.GetLetter();      // 'B'
NeravelMonth.B.GetSpokenName();  // "Bernal"
```

To read a month that someone typed, use `ParseName` or `TryParseName`. They accept the letter or the spoken name, in any case, but no spaces:

```csharp
NeravelMonth.ParseName("Bernal");               // NeravelMonth.B
NeravelMonth.ParseName("b");                    // NeravelMonth.B
NeravelMonth.TryParseName("Bern", out _);       // false
```

These are C# 14 extension members. With an older compiler, call `NeravelMonthExtensions.ParseName`. They are not called `Parse`, because `Enum.Parse` would answer instead and expect `"B"` only.

| | | | | | | | | | | | | |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| A Aren | B Bernal | C Ciren | D Doria | E Elen | F Faron | G Galen | H Havor | I Ivara | J Jorin | K Kalen | L Lyris | M Meran |
| N Nover | O Orin | P Peren | Q Quorin | R Ravel | S Seren | T Taryn | U Ulen | V Verin | W Wexel | X Xyra | Y Yorin | Z Zyra |

`NeravelDate.DaysInMonth(year, month)` is always 14.

### Threshold days

26 months of 14 days make 364 days. The year still has 365 or 366, so one or two days are left over. These are *threshold days*:

- Day 365 is `Z15`.
- In a leap year, day 366 is `Z16`.

They carry the letter Z and continue its numbering, but they are not part of month Z. `IsThreshold` tells them apart.

| Year | 29 Dec | 30 Dec | 31 Dec |
|---|---|---|---|
| 2027 (common) | `Z13` | `Z14` | `Z15` |
| 2028 (leap) | `Z14` | `Z15` | `Z16` |

```csharp
NeravelDate.ThresholdDays(2027);   // 1
NeravelDate.ThresholdDays(2028);   // 2

var date = NeravelDate.FromDateOnly(new DateOnly(2027, 12, 31));
date.ToString();                   // 2027-Z15
date.IsThreshold;                  // true
date.ToFirstOfMonth();             // 2027-Z01
```

### Paired months

Two adjacent months make a *pair*: A+B, C+D … Y+Z, 13 a year. A pair is 28 days with four of every weekday, and evens out holidays better than a single month. Threshold days belong to no pair.

```csharp
var pair = new NeravelDate(2027, NeravelMonth.B, 1).MonthPair;   // 2027-A+B
NeravelDate.FromDateOnly(new DateOnly(2027, 12, 31)).MonthPair;  // null
```

### Weekdays

Weekdays are the ordinary civil weekdays. Neravel never pauses or renames them, not even on threshold days. `DayOfWeek` returns `System.DayOfWeek`.

Because 14 is two weeks:

- Every regular month contains exactly two of each weekday.
- Within a year, every month starts on the same weekday. In 2027 every month starts on a Friday and ends on a Thursday.
- At New Year the starting weekday changes, because the threshold days push it on by one or two days.

```csharp
new NeravelDate(2027, NeravelMonth.B, 1).DayOfWeek;   // Friday
new NeravelDate(2027, NeravelMonth.B, 14).DayOfWeek;  // Thursday
new NeravelDate(2028, NeravelMonth.A, 1).DayOfWeek;   // Saturday
```

`WeekdaysInMonth` finds the two days of a month that fall on a weekday:

```csharp
var (first, second) = NeravelDate.WeekdaysInMonth(2027, NeravelMonth.B, DayOfWeek.Monday);
// first is 2027-B04 (18 January), second is 2027-B11 (25 January)
```

### Moving between months and years

`AddMonths` moves by whole months and keeps the day. A threshold day has no counterpart in another month, so the day is capped at 14:

```csharp
new NeravelDate(2027, NeravelMonth.B, 10).AddMonths(3);  // 2027-E10
new NeravelDate(2026, NeravelMonth.Z, 15).AddMonths(1);  // 2027-A14
```

`AddYears` keeps the month and day. `Z16` becomes `Z15` when the target year is not a leap year:

```csharp
new NeravelDate(2028, NeravelMonth.Z, 16).AddYears(1);   // 2029-Z15
```

`AddDays` counts real days, threshold days included.

### Writing dates

| Use | Form | Example |
|---|---|---|
| Code, storage, sorting | `YYYY-MDD` | `2027-B01` |
| Display | `DDMYY` | `01B27` |

The display form does not sort: `14A27` comes before `01B27` in time, but after it alphabetically. Use the year-first form for anything that is sorted or stored. See [Formatting and parsing](formatting.md).

## The clock

### Units

| Unit | Symbol | Contains | Share of a day | Civil length |
|---|---|---|---|---|
| Neravel hour | nh | 100 nmin | 1% | 14 min 24 s |
| Neravel minute | nmin | 100 ticks | 0.01% | 8.64 s |
| Tick | | | one millionth | 86.4 ms |

A day has 100 Neravel hours, 10,000 Neravel minutes and 1,000,000 ticks.

### Reading a time

A time is six digits: the tick of the day, padded with zeros. The standard form puts a colon in the middle. Read the digits in pairs for hours, minutes and ticks:

```csharp
var time = NeravelTime.FromTimeOnly(new TimeOnly(15, 3));

time.ToString();   // 627:083
time.TickOfDay;    // 627083
time.Hour;         // 62
time.Minute;       // 70
time.Tick;         // 83 (the tick within the minute)
```

Midday is `500:000`. The last tick of the day is `999:999`.

> `NeravelTime.Tick` is the tick within the minute, 0 to 99. `TickOfDay` is the tick of the whole day, 0 to 999,999. Neither is a .NET tick.

### Percentages

The Neravel hour is the percentage of the day that has passed. `Percent` gives the exact share:

```csharp
time.Percent;          // 62.7083
time.ToString("P");    // 62.70%
```

The `P` format keeps two decimals and truncates, so it never shows more of the day than has passed.

`FromPercent` goes the other way. It floors to the tick, so any value that `Percent` returned comes back exactly:

```csharp
NeravelTime.FromPercent(62.5m);      // 625:000
NeravelTime.FromPercent(62.7083m);   // 627:083
```

The percentage must be at least 0 and less than 100.

### A tick is an interval

A tick covers 86.4 ms. Converting a civil time to Neravel floors it to the start of its tick. Converting back gives that start, which can be up to 86.4 ms earlier than the original. See [Conversions](conversions.md).

## Readings, not instants

A Neravel date and time is a wall-clock reading. It has no time zone. The same instant reads differently in different zones, and on days when clocks change, some readings are skipped or repeated. See [Time zones](time-zones.md).
