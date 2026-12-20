# Formatting and parsing

Every Neravel type formats and parses text. Output is the same on every culture: an `IFormatProvider` argument is accepted, so the types work with standard .NET APIs, but it is ignored.

## Standard formats

`ToString()` uses the `G` format. A single-character format string is always a standard format.

### `NeravelDate`

| Format | 2027-B01 | 2027-Z15 | Notes |
|---|---|---|---|
| `G` or `s` (default) | `2027-B01` | `2027-Z15` | Sortable. Round-trips. |
| `d` | `01B27` | `15Z27` | Display form, DDMYY. Does not sort. |
| `L` | `B · Bernal` | `Z · Zyra` | Month letter and spoken name. |

### `NeravelTime`

All forms punctuate the same six digits of the tick of the day.

| Format | 625,000 ticks | 627,083 ticks | Notes |
|---|---|---|---|
| `G` (default) | `625:000` | `627:083` | Round-trips. |
| `P` | `62.50%` | `62.70%` | Truncated to two decimals. |
| `h` | `62:50` | `62:70` | Neravel hours and minutes. |
| `H` | `62:50:00` | `62:70:83` | Hours, minutes and ticks. |
| `R` | `625000` | `627083` | Raw tick of the day. |

### `NeravelDateTime`

| Format | Example |
|---|---|
| `G` or `s` (default) | `2027-B01 500:000` |
| `d` | `01B27 500:000` |

### `NeravelDuration`

| Format | 62,500 ticks | Notes |
|---|---|---|
| `G` (default) | `6.25 nh` | Shortest exact decimal. Round-trips. |
| `m` | `625 nmin` | Neravel minutes. |
| `t` | `62500 ticks` | Ticks. |
| `P` | `6.25%` | Share of a day. |

Durations have no day component. Anything longer than a day is shown as a total in Neravel hours: one and a half days is `150 nh`.

## Using formats

```csharp
var date = new NeravelDate(2027, NeravelMonth.B, 1);
var time = new NeravelTime(62, 50, 0);

date.ToString("d");            // 01B27
$"{date:d} at {time:h}";       // 01B27 at 62:50
string.Format("{0:P}", time);  // 62.50%
```

For hot paths, `TryFormat` writes into a span and does not allocate:

```csharp
Span<char> buffer = stackalloc char[16];
if (time.TryFormat(buffer, out int written, "G", null))
{
    ReadOnlySpan<char> text = buffer[..written]; // 625:000
}
```

UTF-8 output works the same way with a `Span<byte>`.

## Custom patterns

### Dates

| Token | Meaning | 2027-B01 |
|---|---|---|
| `yyyy` | Four-digit year | `2027` |
| `yy` | Two-digit year | `27` |
| `M` | Month letter | `B` |
| `MMMM` | Spoken month name | `Bernal` |
| `dd` | Two-digit day | `01` |
| `d` | Day without padding | `1` |
| `'text'` | Literal text | |
| `\x` | Literal character `x` | |

Threshold days use the name of month Z: `MMMM` gives `Zyra` for `Z15` and `Z16`.

```csharp
date.ToString("dd MMMM yyyy");    // 01 Bernal 2027
date.ToString("dd.M.yyyy");       // 01.B.2027
date.ToString("'Day' d 'of' M");  // Day 1 of B
```

Quote any text that contains letters, so they are not read as tokens.

### Times

| Token | Meaning | 627,083 ticks |
|---|---|---|
| `hh` | Neravel hours | `62` |
| `mm` | Neravel minutes | `70` |
| `tt` | Ticks within the minute | `83` |

Literal text uses the same rules as dates.

```csharp
var time = new NeravelTime(62, 70, 83);
time.ToString("hh:mm:tt");        // 62:70:83
time.ToString("hh'h' mm'm'");     // 62h 70m
```

### Dates and times

A `NeravelDateTime` pattern can use the date tokens and the time tokens together:

```csharp
var reading = new NeravelDateTime(date, time);
reading.ToString("yyyy-Mdd hh:mm");   // 2027-B01 62:70
```

## Parsing

### The standard form

`Parse` and `TryParse` accept the `G` form of each type, exactly. No surrounding whitespace is allowed.

```csharp
NeravelDate.Parse("2027-B01");
NeravelTime.Parse("625:000");
NeravelDateTime.Parse("2027-B01 500:000");
NeravelDuration.Parse("6.25 nh");

if (NeravelDate.TryParse("2027-Z16", out var threshold)) { }  // false: 2027 is not a leap year
```

`Parse` throws `FormatException` for text it cannot read. `TryParse` returns `false`.

Parsing is strict:

- Month letters are upper case. `2027-b01` fails.
- Threshold days are checked against the year. `2028-Z16` succeeds; `2027-Z16` fails.
- Digits are invariant ASCII digits.

### Other formats

`ParseExact` and `TryParseExact` take any standard format or custom pattern:

```csharp
NeravelTime.ParseExact("62:50:00", "H");            // 625:000
NeravelDate.ParseExact("01.B.2027", "dd.M.yyyy");   // 2027-B01
```

Formats that leave out the last digits, such as `P` and `h` for times, cannot recover them.

### Two-digit years

A two-digit year needs a century rule. When a format contains `yy` but not `yyyy`, such as the display format `d`, pass `twoDigitYearMax`. The year is taken from the hundred years that end at `twoDigitYearMax`:

```csharp
NeravelDate.ParseExact("14A27", "d", twoDigitYearMax: 2049);  // 2027-A14
NeravelDate.ParseExact("14A72", "d", twoDigitYearMax: 2049);  // 1972-A14
```

Without `twoDigitYearMax`, such a format cannot be parsed. Prefer the sortable form for anything you store.

## JSON

The types work with System.Text.Json out of the box. Each type carries its own converter, so you do not need to register anything. Values are JSON strings in the `G` format.

```csharp
public record Meeting(NeravelDate Day, NeravelTime Start, NeravelDuration Length);

var meeting = new Meeting(
    new NeravelDate(2027, NeravelMonth.B, 1),
    new NeravelTime(50, 0, 0),
    NeravelDuration.FromHours(6.25m));

string json = JsonSerializer.Serialize(meeting);
// {"Day":"2027-B01","Start":"500:000","Length":"6.25 nh"}

var back = JsonSerializer.Deserialize<Meeting>(json);
```

Reading JSON uses the same strict rules as `Parse`.

## Type converters

Each type also has a `TypeConverter`. This lets configuration binding, property grids and other designers read Neravel values from text.

```json
{
  "Reports": {
    "FirstReport": "2027-B01",
    "SendAt": "350:000"
  }
}
```

```csharp
public class ReportOptions
{
    public NeravelDate FirstReport { get; set; }
    public NeravelTime SendAt { get; set; }
}

builder.Services.Configure<ReportOptions>(builder.Configuration.GetSection("Reports"));
```

You can also call a converter directly:

```csharp
var converter = TypeDescriptor.GetConverter(typeof(NeravelTime));
var time = (NeravelTime)converter.ConvertFromInvariantString("350:000")!;
```
