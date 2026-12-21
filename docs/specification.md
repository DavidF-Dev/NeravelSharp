# The Neravel system

This page sets out the Neravel rules that the library implements, in one place. It summarises the Neravel manifesto, the Neravel website and its JavaScript reference implementation, and research note 01, *What does a 14-day month buy?* (December 2026). The website is at [neravel.com](http://neravel.com/) and the manifesto at [neravel.com/manifesto.html](http://neravel.com/manifesto.html). No copies of the sources are kept in this repository.

NeravelSharp is an independent implementation, not affiliated with Neravel's authors.

For how the library exposes these rules, see [design.md](design.md).

## Origins

Neravel combines two earlier designs by Devine Lu Linvega: Arvelie, a calendar of 26 lettered fortnights, and Neralie, a clock that divides the day into a million parts shown as two groups of three digits. French decimal time and Swatch Internet Time are also cited as influences.

Neravel's own contribution is a set of conventions for using these ideas alongside civil time:

- It keeps the Gregorian year.
- It keeps the seven-day week running through every day, including the days at the end of the year.
- It reads the clock in whatever time zone the reader chooses.

## Calendar

### Months

- The year is the Gregorian year. The reference implementation supports years 1 to 9999.
- The first 364 days of each year form 26 months, lettered A to Z, of exactly 14 days each.
- Count days from 0 on 1 January (`i`). For `i < 364`, the month index is `i / 14` (integer division, 0 = A) and the day is `1 + i % 14`.
- 1 January is always `A01`. 15 January is always `B01`.

### Threshold days

- Day 365 of the year (31 December in a common year, 30 December in a leap year) is `Z15`.
- In a leap year, day 366 (31 December) is `Z16`.
- These are *threshold days*. They carry the month letter Z and continue Z's numbering, but they are not part of any regular 14-day month.
- The reference implementation computes the month index as `min(25, i / 14)`, so threshold days fall in Z, and marks a date as a threshold day when its day number is above 14.

| Year | 29 Dec | 30 Dec | 31 Dec | 1 Jan |
|---|---|---|---|---|
| 2027 (common) | Z13 | Z14 | Z15 | A01 |
| 2028 (leap) | Z14 | Z15 | Z16 | A01 |

### Weekdays

- Weekdays are the civil weekdays. They are never paused or relabelled, including on threshold days.
- Every regular month contains exactly two of each weekday.
- Within one year every month starts on the same weekday, so `C08` falls on the same weekday as `B08`. That weekday changes at New Year.
- From any day of Z to the same day of the next year's A is 15 days after a common year and 16 after a leap year. A fortnightly event should keep its own 14-day rule across New Year, even when it lands on a threshold day.

### Spoken month names

| Letter | Name | Letter | Name | Letter | Name |
|---|---|---|---|---|---|
| A | Aren | J | Jorin | S | Seren |
| B | Bernal | K | Kalen | T | Taryn |
| C | Ciren | L | Lyris | U | Ulen |
| D | Doria | M | Meran | V | Verin |
| E | Elen | N | Nover | W | Wexel |
| F | Faron | O | Orin | X | Xyra |
| G | Galen | P | Peren | Y | Yorin |
| H | Havor | Q | Quorin | Z | Zyra |
| I | Ivara | R | Ravel | | |

The website shows months as `A · Aren`. In calendar exports it labels a threshold day "Threshold day" rather than by month name.

### Moving between months

When the website steps to the next or previous month, it keeps the day number but caps it at 14. Stepping from Z15 lands on day 14 of the neighbouring month.

## Clock

### Units

| Unit | Symbol | Contains | Share of a day |
|---|---|---|---|
| Neravel hour | nh | 100 nmin | 1% |
| Neravel minute | nmin | 100 ticks | 0.01% |
| Tick | | | one millionth |

- A day has 100 nh, 10,000 nmin and 1,000,000 ticks.
- A tick is described as "a Neravel second". On a 24-hour day it lasts 86.4 ms.
- The hour count is the percentage of the day that has passed. For example, 62 nh 50 nmin is 62.5% of the day, with 37.5% left.

### From civil time to ticks

- Take the milliseconds since local midnight on the wall clock, `ms`. The tick is `floor(ms × 5 / 432)`.
- In .NET terms (100 ns ticks), one Neravel tick is exactly 864,000 .NET ticks, so the tick is `floor(bclTicks / 864000)`.
- Ticks run from 0 to 999,999.
- A tick labels an interval, not a point. Converting a tick back gives the start of its interval, which can be up to just under 86.4 ms earlier than the original reading.
- With integer milliseconds, 600,000 tick intervals contain 86 millisecond values and 400,000 contain 87.
- Only 160 of the 1,440 civil minute starts land exactly on a tick boundary. The largest gap between a minute start and the start of its tick is 76.8 ms. Rounding the start of the tick to the nearest civil minute recovers every minute.
- Example: 15:03 is tick 627,083.

### Clock notation

The six digits of the tick, padded with leading zeros, are the only source of digits. Every notation is a different way of punctuating them. For tick 625,000 (digits `625000`):

| Notation | Text | How it is built |
|---|---|---|
| Neravel | `625:000` | First three digits, colon, last three |
| Percent | `62.50%` | Digits 1–2, point, digits 3–4, percent sign |
| Hours and minutes | `62:50` | Digits 1–2, colon, digits 3–4 |
| Raw | `625000` | All six digits |
| Hours, minutes, ticks | `62`, `50`, `00` | Digits 1–2, 3–4, 5–6 |

The percent notation drops the last two digits, so it truncates rather than rounds. The website shows the remaining share of the day as `100% − percent`, using the truncated value.

Reading `625:000` in pairs gives 62 Neravel hours, 50 Neravel minutes and 00 ticks.

## Notation for dates

| Use | Form | Example |
|---|---|---|
| Code, storage, sorting | `YYYY-MDD` | `2027-B01`, `2027-Z15`, `2028-Z16` |
| Display | `DDMYY` | `01B27`, `15Z27` |

- `M` is the single month letter. Days and two-digit years are zero-padded.
- The display form does not sort correctly: `14A27` comes before `01B27` in time but after it alphabetically. Across one 400-year cycle there are 10,000 such inversions between consecutive days within a year. Use the year-first form for anything that sorts.
- Combined with the clock, the website shows `2027-B01 500:000` in code examples and `05Z26  389:242` on its clock face.
- In code, the year comes first.

## Civil time and time zones

- A Neravel reading is a wall-clock reading in a named time zone. The website takes the local civil date and time in the chosen zone, converts the date to Neravel, and converts the time since local midnight to ticks.
- Clock changes affect readings:
  - **Gap.** When clocks go forward, some local times never occur. In Madrid on 30 March 2025, 02:00 jumped to 03:00, so 02:30 did not happen.
  - **Fold.** When clocks go back, some local times occur twice. In Madrid on 26 October 2025, 02:30 happened at 00:30 UTC and again at 01:30 UTC. Both read `104:166`.
- Across 312 time zones from 2000 to 2025 there were 7,341 offset changes. Two of them skipped an entire date: Samoa and Tokelau at the end of 2011.
- Ticks are positions on a nominal 24-hour dial. On a 23-hour or 25-hour day they do not measure elapsed time. A clock cannot keep an even 86.4 ms tick, count exactly a million ticks and reset at both local midnights on such a day.

Recommended rules:

1. Use local ticks for display.
2. For a record of what happened, keep the original instant (with its precision), offset and zone.
3. For a future or recurring appointment, keep the intended local time, the named zone and the recurrence rule, and state how gaps and repeated times are resolved.
4. Measure durations from instants, on a continuous time scale.
5. Leap seconds have no separate label.

## Durations

Durations are expressed in the same units as the clock. Some examples from the website:

| Activity | Duration | Share of a day |
|---|---|---|
| A song | 20 nmin | 0.2% |
| A feature film | 625 nmin (6.25 nh) | 6.25% |
| A 42 km run at 25 nmin/km | 1,050 nmin (10.5 nh) | 10.5% |

- A Neravel hour holds 10,000 ticks.
- A speed in km/nh converts to metres per tick by moving the decimal point one place left: 4 km/nh is 0.4 m per tick.

## Facts checked across a full Gregorian cycle

Over the 400 years 2000–2399 (146,097 days, 97 leap years):

- Every date converts to Neravel and back unchanged.
- There are 10,400 regular months. Every one has 14 days and two of each weekday.
- There are 497 threshold days, 355 of them on Monday to Friday.
- The year-first form always sorts in date order.
- 1 January falls on each weekday between 56 and 58 times.

## Why fourteen days

Research note 01 shows that 14 days is the shortest window that gives the same total for every schedule repeating every two weeks: moving a window one day forward loses one date and gains the date two weeks later, which carries the same scheduled work. For a strictly weekly schedule, seven days is enough.

The same note finds that holidays limit the benefit. Where whole days are lost to holidays, the number of open weekdays varies more between 14-day months than between civil months. Pairs of Neravel months (A+B … Y+Z) gave the steadiest counts in the four holiday calendars tested. The note recommends:

- Reporting in paired months.
- Dividing counts by the days actually open.
- Keeping a separate account of threshold days, because they contain real working days.

These findings motivate features but do not change the rules above.
