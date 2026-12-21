# Neravel command line

`neravel` is a dotnet tool for Neravel dates and times in a terminal. It shows the current reading, prints calendars, and converts dates, times and durations between Neravel and civil.

New to Neravel? Run `neravel about`, or read [Concepts](../../docs/concepts.md).

## Install

The tool needs the .NET 10 runtime. Build the package and install it from the folder:

```powershell
dotnet pack apps/Neravel.Cli -c Release -o artifacts
dotnet tool install --global NeravelSharp.Cli --add-source artifacts
neravel
```

To update, run `dotnet tool update --global NeravelSharp.Cli --add-source artifacts`. To remove it, run `dotnet tool uninstall --global NeravelSharp.Cli`.

Or download `NeravelSharp.Cli.<version>.nupkg` from a [release](https://github.com/DavidF-Dev/NeravelSharp/releases) into a folder, and install from there:

```powershell
dotnet tool install --global NeravelSharp.Cli --add-source path/to/folder
```

CI also builds the package, in the `packages` artifact.

To run it from the repository without installing:

```powershell
dotnet run --project apps/Neravel.Cli -- cal
```

## Commands

| Command | What it does |
|---|---|
| `neravel` or `neravel now` | Shows the current Neravel date and time. |
| `neravel cal [year] [month]` | Shows a month as a calendar. |
| `neravel year [year]` | Shows the 26 months of a year, with civil dates. |
| `neravel convert <value>` | Converts a date or time between Neravel and civil. |
| `neravel duration <value>` | Converts a length of time between civil and Neravel units. |
| `neravel about` or `neravel explain` | Explains Neravel in plain words. |

Every command has `--help`, with examples. `neravel --version` prints the version.

The examples below were taken at 15:03 UTC on 15 January 2027, in the UTC time zone.

### now

Shows the current reading in the local time zone. `neravel` on its own does the same.

```text
> neravel now
2027-B01 627:083
```

Options:

- `--zone <id>` or `-z <id>`: read the clock in another time zone, given as an IANA name such as `Asia/Tokyo` or `UTC`.
- `--format <name>` or `-f <name>`: choose how to write the reading. See [Formats](#formats).

```text
> neravel now --format long
Friday, 1 Bernal 2027, 627:083
```

At noon UTC on 15 January 2027:

```text
> neravel now --zone America/New_York
2027-B01 291:666

> neravel now --zone Asia/Tokyo
2027-B01 875:000
```

### Formats

| Name | Writes | Example |
|---|---|---|
| `standard` (default) | Date and time, sortable | `2027-B01 627:083` |
| `display` | Display form of the date, and the time | `01B27 627:083` |
| `long` | The date in words, and the time | `Friday, 1 Bernal 2027, 627:083` |
| `date` | The date only | `2027-B01` |
| `time` | The time only | `627:083` |
| `percent` | The share of the day that has passed | `62.70%` |
| `hours` | Neravel hours and minutes | `62:70` |
| `full` | Neravel hours, minutes and ticks | `62:70:83` |
| `ticks` | The tick of the day | `627083` |

The `percent` format is cut to two decimals, so it never shows more of the day than has passed. See [Formatting](../../docs/formatting.md) for the library formats behind these names.

### cal

Shows one month as two weeks. Each column is one weekday, starting from the weekday of the month's first day. Each cell shows the Neravel day and, below it, the civil date. Today is in brackets.

```text
> neravel cal
B Bernal 2027
15 Jan 2027 to 28 Jan 2027

    Fri     Sat     Sun     Mon     Tue     Wed     Thu
   [B01]    B02     B03     B04     B05     B06     B07
 15 Jan  16 Jan  17 Jan  18 Jan  19 Jan  20 Jan  21 Jan

    B08     B09     B10     B11     B12     B13     B14
 22 Jan  23 Jan  24 Jan  25 Jan  26 Jan  27 Jan  28 Jan

Today is 2027-B01.
```

With no arguments it shows the current month. Give a year, a month, or both, in either order. A month is a letter (`B`) or a spoken name (`Bernal`), in any case: `neravel cal 2027 b`, `neravel cal Bernal`, `neravel cal zyra 2028`.

Month Z ends the year, so its calendar also lists the threshold days, which belong to no month:

```text
> neravel cal 2028 Z
Z Zyra 2028
16 Dec 2028 to 29 Dec 2028

    Sat     Sun     Mon     Tue     Wed     Thu     Fri
    Z01     Z02     Z03     Z04     Z05     Z06     Z07
 16 Dec  17 Dec  18 Dec  19 Dec  20 Dec  21 Dec  22 Dec

    Z08     Z09     Z10     Z11     Z12     Z13     Z14
 23 Dec  24 Dec  25 Dec  26 Dec  27 Dec  28 Dec  29 Dec

Threshold days, after month Z:
   Z15  Sat 30 Dec 2028
   Z16  Sun 31 Dec 2028
```

Option: `--zone <id>` decides which date is today. The default is the local zone.

### year

Shows the 26 months of a year in their 13 pairs, with the civil dates of each month, then the threshold days. The current month is marked.

```text
> neravel year
2027
26 months of 14 days in 13 pairs, then 1 threshold day.
Every month starts on a Friday.

A+B  A  Aren    1 Jan to 14 Jan
     B  Bernal 15 Jan to 28 Jan  <- today

C+D  C  Ciren  29 Jan to 11 Feb
     D  Doria  12 Feb to 25 Feb
...

Y+Z  Y  Yorin   3 Dec to 16 Dec
     Z  Zyra   17 Dec to 30 Dec

Threshold day
     Z15       31 Dec
```

With no argument it shows the current year. `neravel year 2028` shows a leap year, which has two threshold days. Option: `--zone <id>`, as for `cal`.

### convert

Converts a date, a time, or a date and time. The tool works out the direction from the value. It prints the result, then a line of context.

| You give | Example | You get |
|---|---|---|
| Neravel date | `2027-B01` | Civil date |
| Neravel date and time | `2027-B01 500:000` | Civil date and time |
| Neravel time | `625:000` | Civil time |
| Civil date | `2027-01-15` | Neravel date |
| Civil date and time | `2027-01-15T15:03` or `2027-01-15 15:03` | Neravel date and time |
| Civil time | `15:03`, `15:03:20` or `15:03:20.5` | Neravel time |
| Civil instant | `2027-01-15T12:00Z` or `2027-01-15T21:00+09:00` | Neravel date and time in a time zone |

Letters may be in any case. A date and time can be one quoted value or two values: `neravel convert 2027-B01 500:000` works.

```text
> neravel convert 2027-01-15
2027-B01
Friday, 1 Bernal 2027

> neravel convert 2027-12-31
2027-Z15
Friday, threshold day Z15 of 2027

> neravel convert 2027-B01
2027-01-15
Friday, 15 January 2027

> neravel convert 2027-01-15T15:03
2027-B01 627:083
Friday, 1 Bernal 2027, 62.70% of the day

> neravel convert 2027-B01 627:083
2027-01-15 15:02:59.971
Friday, 15 January 2027

> neravel convert 15:03
627:083
62.70% of the day

> neravel convert 625:000
15:00:00
62.50% of the day
```

A tick lasts 86.4 ms, so a civil time becomes the tick it falls in. Converting back gives the start of that tick, which can be a little earlier: `627:083` is `15:02:59.971`, not `15:03`.

A civil date and time is read as a wall-clock reading, with no time zone. If it ends in `Z` or an offset such as `+09:00`, it is an instant instead. The tool reads that instant in the time zone given by `--zone`, or in the local zone:

```text
> neravel convert 2027-01-15T12:00Z --zone America/New_York
2027-B01 291:666
Friday, 1 Bernal 2027, 29.16% of the day
Read in time zone America/New_York.
```

`--zone` has no effect on other values. A Neravel reading has no time zone. See [Time zones](../../docs/time-zones.md).

### duration

Converts a length of time. Spaces and case do not matter.

| You give | Examples |
|---|---|
| Neravel hours | `6.25nh` |
| Neravel minutes | `625nmin` |
| Ticks | `62500ticks`, `1tick` |
| Share of a day | `6.25%` |
| Civil hours and minutes | `1:30`, `1:30:15` |
| Civil units | `90m`, `90min`, `1h30m`, `1.5h`, `45s`, `500ms`, `2d` |

```text
> neravel duration 90m
1 h 30 min = 6.25 nh
           = 625 nmin
           = 62500 ticks
           = 6.25% of a day

> neravel duration 6.25nh
6.25 nh = 1 h 30 min
        = 625 nmin
        = 62500 ticks
        = 6.25% of a day

> neravel duration 20 nmin
20 nmin = 2 min 52.8 s
        = 0.2 nh
        = 2000 ticks
        = 0.2% of a day
```

Durations are whole ticks. A civil duration that is not a whole number of ticks is cut to the tick, and the tool says so:

```text
> neravel duration 8h
8 h = 33.3333 nh
    = 3333.33 nmin
    = 333333 ticks
    = 33.3333% of a day
      (cut to a whole tick: a tick is 86.4 ms)
```

A Neravel duration must be a whole number of ticks: `1.23456nh` is an error.

A duration may be negative: `neravel duration -6.25nh`. See [Durations](../../docs/durations.md).

### about

Prints a short explanation of the calendar, the clock and the units in civil time, and the address of the [Neravel website](http://neravel.com/). `neravel explain` does the same.

This tool is an independent implementation, not affiliated with Neravel's authors.

## Exit codes

| Code | Meaning |
|---|---|
| 0 | Success. |
| 1 | The tool could not read a value, such as a date, a duration or a time zone. The message is on standard error. |
| 2 | The command line was wrong, such as an unknown command or option, a missing value, or an unknown format name. The message is on standard error, with a pointer to `--help`. |

```text
> neravel convert tomorrow
neravel: Cannot read 'tomorrow' as a date or time. Examples: 2027-B01, "2027-B01 500:000", 625:000, 2027-01-15, 2027-01-15T15:03, 15:03.
```

## Output

Output is plain text, without colour. It is the same on every culture: civil dates are written like `15 Jan 2027`, and civil times use the 24-hour clock.
