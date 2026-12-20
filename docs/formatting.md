# Formatting and parsing

Every Neravel type formats and parses text. Output is the same on every culture. Methods that take an `IFormatProvider` accept one, so the types work with standard .NET APIs, but they ignore it.

If your project enables analyzer rule CA1305, it warns when you call `ToString(format)` or `TryFormat` without a provider. Passing `CultureInfo.InvariantCulture` silences it and changes nothing.

## Standard formats

`ToString()` uses the `G` format. A null or empty format also means `G`. A format string of one character is always a standard format. Any other single character throws `FormatException`.

### `NeravelDate`

| Format | 2027-B01 | 2027-Z15 | Notes |
|---|---|---|---|
| `G` or `s` (default) | `2027-B01` | `2027-Z15` | Sortable. Round-trips. |
| `d` | `01B27` | `15Z27` | Display form, DDMYY. Does not sort. |
| `L` | `B · Bernal` | `Z · Zyra` | Month letter and spoken name. Format only: it cannot be parsed. |

### `NeravelMonthPair`

| Format | Example | Notes |
|---|---|---|
| `G` (default) | `2027-A+B` | Year, then the two month letters. Sortable. Round-trips. The only format. |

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

Each format writes the shortest exact decimal, with a minus sign when the duration is negative. Nothing is rounded or truncated.

| Format | 62,500 ticks | 1.5 days | −6.25 nh | 1 tick | Notes |
|---|---|---|---|---|---|
| `G` (default) | `6.25 nh` | `150 nh` | `-6.25 nh` | `0.0001 nh` | Neravel hours. Round-trips. |
| `m` | `625 nmin` | `15000 nmin` | `-625 nmin` | `0.01 nmin` | Neravel minutes. |
| `t` | `62500 ticks` | `1500000 ticks` | `-62500 ticks` | `1 tick` | Ticks. |
| `P` | `6.25%` | `150%` | `-6.25%` | `0.0001%` | Share of a day. |

Durations have no day component. Anything longer than a day is shown as a total, so one and a half days is `150 nh`.

The duration `P` format is exact, unlike the time `P` format, which truncates to two decimals. A third of a day is `33.3333%`.

Durations have no custom patterns. A format of more than one character throws `FormatException`.

## Using formats

```csharp
var date = new NeravelDate(2027, NeravelMonth.B, 1);
var time = new NeravelTime(62, 50, 0);

date.ToString("d");            // 01B27
$"{date:d} at {time:h}";       // 01B27 at 62:50
string.Format("{0:P}", time);  // 62.50%
```

For hot paths, `TryFormat` writes into a span and does not allocate. It returns `false` if the span is too small:

```csharp
Span<char> buffer = stackalloc char[16];
if (time.TryFormat(buffer, out int written, "G", null))
{
    ReadOnlySpan<char> text = buffer[..written]; // 625:000
}
```

UTF-8 output works the same way with a `Span<byte>`. An invalid format throws `FormatException` from `ToString` and `TryFormat` alike.

## Custom patterns

A format of two or more characters is a custom pattern. Dates, times and date-times have them. Durations do not.

### Dates

| Token | Meaning | 2027-B01 |
|---|---|---|
| `yyyy` | Four-digit year | `2027` |
| `yy` | Two-digit year | `27` |
| `M` | Month letter | `B` |
| `MMMM` | Spoken month name | `Bernal` |
| `dd` | Two-digit day | `01` |
| `d` | Day without padding | `1` |

Threshold days use the name of month Z: `MMMM` gives `Zyra` for `Z15` and `Z16`.

```csharp
date.ToString("dd MMMM yyyy");    // 01 Bernal 2027
date.ToString("dd.M.yyyy");       // 01.B.2027
date.ToString("'Day' d 'of' M");  // Day 1 of B
```

### Times

| Token | Meaning | 627,083 ticks |
|---|---|---|
| `hh` | Neravel hours, two digits | `62` |
| `mm` | Neravel minutes, two digits | `70` |
| `tt` | Ticks within the minute, two digits | `83` |

```csharp
var time = new NeravelTime(62, 70, 83);
time.ToString("hh:mm:tt");        // 62:70:83
time.ToString("hh'h' mm'm'");     // 62h 70m
```

### Dates and times

A `NeravelDateTime` pattern can use the date tokens and the time tokens together:

```csharp
var reading = new NeravelDateTime(date, time);
reading.ToString("yyyy-Mdd hh:mm");              // 2027-B01 62:70
reading.ToString("dd MMMM yyyy, hh:mm:tt");      // 01 Bernal 2027, 62:70:83
```

### Literal text and invalid patterns

- Text in single quotes is copied as it is: `'Day'`.
- A backslash copies the next character: `\D`.
- Any character that is not an ASCII letter is copied as it is: spaces, digits, punctuation, `·`.
- Any other run of letters is invalid and throws `FormatException`. `MMM`, `ddd` and an unquoted `Day` all fail.
- A date pattern cannot use time tokens, and a time pattern cannot use date tokens. Both throw `FormatException`.
- An unclosed quote or a trailing backslash throws `FormatException`.

```csharp
date.ToString(@"\D\a\y d");       // Day 1
date.ToString("d·M·yyyy");        // 1·B·2027
date.ToString("Day d of M");      // throws FormatException
```

## Parsing

### The standard form

`Parse` and `TryParse` accept only the `G` form of each type. Dates and times must match it exactly. Durations also accept redundant zeros, such as `06.250 nh`.

```csharp
NeravelDate.Parse("2027-B01");
NeravelTime.Parse("625:000");
NeravelDateTime.Parse("2027-B01 500:000");
NeravelDuration.Parse("6.25 nh");

NeravelDate.TryParse("2027-Z16", out var threshold);  // false: 2027 is not a leap year
NeravelDate.TryParse("2028-Z16", out threshold);      // true
```

`Parse` throws `FormatException` for text it cannot read. `TryParse` returns `false`. Both also accept UTF-8 bytes.

Parsing is strict:

- No surrounding whitespace. `" 2027-B01"` fails.
- Month letters are upper case. `2027-b01` fails.
- Threshold days are checked against the year. `2028-Z16` succeeds; `2027-Z16` fails.
- Digits are ASCII digits.
- Other forms, such as `01B27` or `625 nmin`, need `ParseExact`.

A duration may start with a minus sign, such as `-6.25 nh`. A plus sign is not allowed. A decimal point needs digits on both sides. The number may have up to four decimal places in `G` and `P`, two in `m`, and none in `t`: no more than whole ticks need.

### Other formats

`ParseExact` and `TryParseExact` take a standard format or a custom pattern. An empty format means `G`.

```csharp
NeravelTime.ParseExact("62:50:00", "H");              // 625:000
NeravelDate.ParseExact("01.B.2027", "dd.M.yyyy");     // 2027-B01
NeravelDate.ParseExact("01 Bernal 2027", "dd MMMM yyyy"); // 2027-B01
NeravelDuration.ParseExact("625 nmin", "m");          // 6.25 nh
```

`TryParseExact` returns `false` if the format is invalid or the text does not match.

The rules for custom patterns:

- A date pattern must contain a year, a month and a day. Otherwise the format is invalid.
- A date-time pattern must contain a year, a month and a day too. Missing hours, minutes or ticks are zero.
- A time pattern treats missing hours, minutes or ticks as zero.
- If a field appears twice, both must agree. `M` and `MMMM` must name the same month; `yyyy` and `yy` must give the same year.
- `d` reads one or two digits. `dd`, `hh`, `mm` and `tt` need exactly two.
- Month letters and names are case-sensitive: `B` and `Bernal`, not `b` or `bernal`.
- `L` is format only. Parsing with it throws `FormatException`.

```csharp
NeravelDate.ParseExact("12.B.2027", "d.M.yyyy");             // 2027-B12
NeravelDateTime.ParseExact("2027-B01", "yyyy-Mdd");          // 2027-B01 000:000
NeravelTime.ParseExact("62h", "hh'h'");                      // 620:000
```

Formats that leave out the last digits cannot recover them. For times, `P` and `h` give the first tick of the Neravel minute:

```csharp
NeravelTime.ParseExact("62.70%", "P");   // 627:000
NeravelTime.ParseExact("62:70", "h");    // 627:000
```

### Two-digit years

A two-digit year needs a century rule. When a format has `yy` but not `yyyy`, pass `twoDigitYearMax`. This applies to the display format `d` too. `NeravelDate` and `NeravelDateTime` have these overloads.

The year is taken from the hundred years that end at `twoDigitYearMax`. With 2049, `50` is 1950 and `49` is 2049:

```csharp
NeravelDate.ParseExact("14A27", "d", twoDigitYearMax: 2049);  // 2027-A14
NeravelDate.ParseExact("14A72", "d", twoDigitYearMax: 2049);  // 1972-A14
NeravelDateTime.ParseExact("01B27 500:000", "d", 2049);       // 2027-B01 500:000
```

Without `twoDigitYearMax`, such a format cannot be parsed. `ParseExact` throws `FormatException` and `TryParseExact` returns `false`. When the format has `yyyy`, `twoDigitYearMax` is ignored. A `twoDigitYearMax` outside 1 to 9999 throws `ArgumentOutOfRangeException`, from `TryParseExact` too.

Prefer the sortable form for anything you store.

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

The values also work as dictionary keys:

```csharp
JsonSerializer.Serialize(new Dictionary<NeravelDate, int> { [meeting.Day] = 1 });
// {"2027-B01":1}
```

The default encoder writes the `+` in a month pair as `\u002B`, so `2027-A+B` appears as `"2027-A\u002BB"`. Reading accepts both. Use `JavaScriptEncoder.UnsafeRelaxedJsonEscaping` if you want a plain `+`.

Reading JSON uses the same strict rules as `Parse`. A value that is not a string, or not in the `G` format, throws `JsonException`.

### Source generation and AOT

The converters are public classes in the `Neravel.Serialization` namespace: `NeravelDateJsonConverter`, `NeravelTimeJsonConverter`, `NeravelDateTimeJsonConverter`, `NeravelDurationJsonConverter` and `NeravelMonthPairJsonConverter`. The source generator finds them through the attribute on each type, so a `JsonSerializerContext` needs no extra setup:

```csharp
[JsonSerializable(typeof(Meeting))]
internal partial class AppJsonContext : JsonSerializerContext
{
}

string json = JsonSerializer.Serialize(meeting, AppJsonContext.Default.Meeting);
var back = JsonSerializer.Deserialize(json, AppJsonContext.Default.Meeting);
```

You can also add a converter to `JsonSerializerOptions.Converters` yourself, but there is no need.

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
var time = (NeravelTime)converter.ConvertFromInvariantString("350:000")!;  // 350:000
converter.ConvertToInvariantString(time);                                  // "350:000"
```

A type converter reads the `G` form, like `Parse`, but it ignores surrounding whitespace, as the .NET converters do. `" 350:000 "` reads as `350:000`. Text it cannot read throws `FormatException`.
