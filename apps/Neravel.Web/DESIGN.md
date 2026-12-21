# Neravel web app — design

The agreed design for `apps/Neravel.Web`. Build to this document; if something here turns out wrong or impossible, change this document in the same change and say why.

## Purpose and audience

A friendly showcase of the Neravel system. The reader is not a developer and has never heard of Neravel. In a minute they should understand the three ideas on the front page, and in five minutes be able to read a Neravel date and time and convert their own.

Success looks like:

- A first-time visitor can say what time it is in Neravel, and what that means, without reading any code or jargon.
- Every library feature worth showing is visible somewhere: dates, months and their names, threshold days, weekdays, paired months, the clock in its forms, percentages, durations, time zones and conversion both ways.
- It installs on a phone home screen and works offline.

## Principles

- **Plain words first.** Say "Neravel hour" before "nh", "a millionth of a day" before "tick". Each unit is explained where it first appears. No code, no format letters (`G`, `P`) in the UI.
- **Always show the familiar beside the new.** Every Neravel date or time has the everyday (civil) equivalent next to it, smaller.
- **Live and local.** The page opens on *now*, in the visitor's own time zone.
- **True numbers only.** Every value comes from the library at run time. Explanatory text uses values the tests check.
- **Small and fast.** No CSS framework, no JavaScript libraries, no web fonts, no network calls after load. Works offline once installed.

## Structure

Five pages, one route each. Navigation is a top bar on wide screens and a bottom tab bar on narrow screens (under 720 px), each tab an icon plus a one-word label.

| Route | Tab | Page |
|---|---|---|
| `/` | Now | Live clock and today's date |
| `/calendar` | Calendar | One month in detail |
| `/year` | Year | All 26 months, in pairs |
| `/convert` | Convert | Dates, times and durations, both ways |
| `/learn` | Learn | How Neravel works, in plain language |

The header shows the name "Neravel" and the time zone in use (for example "Europe/London"); the zone links to the setting. A time zone setting lives on the Now page and applies everywhere; it is remembered between visits (local storage). The default is the browser's zone. A one-line footer names the library and links to Learn, except on Learn itself.

Calendar and Year keep the month and year they show in the address (`calendar?year=2027&month=B`, `year?year=2028`), so the back button, bookmarks and the Year tiles all work. A missing or invalid value means the current month or year.

### Now (`/`)

The landing page. Top to bottom:

1. **The clock.** One large reading, `62:50`, with the ticks smaller after it (`:00`), updating smoothly (ten times a second). Under it: "62.50% of the day has passed", and a thin horizontal bar filled to that percentage, marked at 25, 50 and 75. Under that, smaller: "Your clock: 15:00:00".
2. **Today.** A card: the Neravel date in words, "Bernal 01, 2027" (day name and month name), the short forms `2027-B01` and `01B27` with a short caption each ("sorts in order", "short form"), the weekday, and "Day 1 of 14" with fourteen dots, today's filled. On a threshold day the card says so instead ("Threshold day 1 of 1 — the year's leftover day") and explains in one sentence. The card also shows the month pair ("Pair 1: A+B") and the civil date.
3. **Three ideas.** Three cards with the project's tagline, each with one live example and a link to the Learn section that explains it:
   - "An hour can be a percentage" — "It is 62.50% of the way through the day, so it is hour 62."
   - "A month can always have two Mondays" — "Every month is 14 days: two of each weekday." Shows this month's two Mondays.
   - "A tick can mark a millionth of a day" — "A tick lasts 86.4 milliseconds." Shows the live tick of the day, `625 000` of `1 000 000`.
4. **Around the world.** The same moment in four zones: the visitor's own, plus London, New York and Tokyo by default. Each row: city, Neravel date and time, civil time. The visitor's own row comes first, marked "(you)", and cannot be removed; a listed city that is the visitor's own zone is not shown twice. An "Add a city" picker (a short curated list of about 20 cities, IANA ids) and remove buttons; the list is remembered. A one-line note: "A Neravel reading is local, like any clock: each city reads its own time."
5. **Time zone setting.** "Showing times for: Europe/London — change". Opens the same city list.

### Calendar (`/calendar`)

One Neravel month, opening on the current month.

- **Header:** month letter and name, large: "B · Bernal". Under it the year, the civil range ("15 – 28 January 2027"), and the pair ("Pair 1 with A · Aren"). Previous and next buttons step one month (across years); a "Today" button returns; a year field jumps.
- **Grid:** two rows of seven days. Column headings are the weekdays starting from the month's first day, so each column is one weekday and holds exactly two days. A caption says so: "Every month starts where the last left off, so the weekdays line up in two neat rows." Each cell: the Neravel day number large (`01`), the civil date small (`15 Jan`). Today is outlined. Weekends are lightly shaded.
- **Threshold days:** when showing Z, a separate strip after the grid titled "Threshold days", with Z15 (and Z16 in a leap year), their civil dates and weekdays, and two sentences: what they are and why they exist (26 × 14 = 364).
- **Tapping a day** shows a small panel: the date in all its forms (words, `2027-B01`, `01B27`, the month letter and name), the civil date, the weekday, day of the year, and the pair.

### Year (`/year`)

The whole year at once, opening on the current year with a year field and previous and next buttons.

- **Intro line:** "26 months of 14 days, plus 1 threshold day" (or "2 threshold days" in a leap year, with "leap year" noted).
- **Thirteen pair rows.** Each row is one pair, "Pair 1", with two month tiles: letter and name ("A · Aren"), and the civil range ("1 – 14 Jan"). The current month is highlighted. A tile opens that month in Calendar.
- **Threshold tile** after the last pair: "Threshold day(s)", with dates.
- **Caption on pairs:** "Two months together make a 28-day period with four of every weekday. Pairs give steadier totals for reports when holidays fall unevenly."

### Convert (`/convert`)

Three converters, each two-way, each updating as you type. Invalid input shows a short, plain message under the field, never an exception.

1. **Date.** Civil date (native date picker) ⇄ Neravel date (year number, month dropdown showing "B · Bernal", day dropdown 1–14, plus 15 and 16 when the month is Z and the year has them). Changing either side updates the other. The result shows the Neravel date in words and short forms, and the weekday.
2. **Time of day.** Civil time (native time picker, with seconds) ⇄ Neravel time (hours, minutes, ticks fields) ⇄ a percentage slider (0–100% of the day). All three stay in step. Result shows `625:000`, `62:50`, `62.50%`. A note explains that a Neravel tick is shorter than a second, so converting a Neravel time to the civil clock may show a fraction of a second.
3. **Duration.** "How long is …": civil hours and minutes ⇄ Neravel hours (decimal, e.g. `6.25`). Shows the result as Neravel hours, Neravel minutes and ticks, as a percentage of a day, and as an everyday length. Example presets: "a 90-minute film", "an 8-hour working day", "a 30-minute lunch". Most whole civil minutes are not a whole number of ticks (a 30-minute lunch is 2.0833 Neravel hours), so the result is rounded down to the tick, and a note says so when that happens. Lengths run up to 1000 days (24 000 hours or 100 000 Neravel hours); Neravel hours take up to four decimal places, one tick.

The slider's 100% end shows the last tick of the day, `999:999`, since 100% is the end of the day rather than a time within it. When the visitor changes the Neravel month or year so that the chosen day no longer exists (Z16 in a common year, or day 15 outside Z), the day moves to the month's last day.

### Learn (`/learn`)

A single readable page with headings that the Now page links to (anchors `#calendar`, `#clock`, `#threshold`, `#pairs`, `#zones`; the other sections have anchors too). An "On this page" list of links opens it. Short paragraphs, each with a small worked example from the library. Sections:

1. **The idea in brief.** The three ideas, one paragraph each.
2. **Why Neravel?** (`#why`). What it sets out to improve, framed as its designers' aims since Neravel is a proposal: months you can compare, dates you can place, time you can see, and that it works alongside normal time.
3. **The calendar** (`#calendar`). 26 months A–Z, 14 days each; the 26 month names in a two-row table; how to read `2027-B01` and `01B27`.
4. **Threshold days** (`#threshold`). 26 × 14 = 364; the one or two days left over; they keep the Z letter but belong to no month; weekdays carry on through them.
5. **Weekdays.** Two of each in every month; at New Year the starting weekday moves on by one or two days.
6. **The clock** (`#clock`). 100 Neravel hours × 100 Neravel minutes × 100 ticks. A comparison table:

   | Neravel | Everyday clock |
   |---|---|
   | 1 Neravel hour | 14.4 minutes |
   | 1 Neravel minute | 8.64 seconds |
   | 1 tick | 86.4 milliseconds |

   and landmarks: 06:00 = `25:00`, 12:00 = `50:00`, 18:00 = `75:00`, 15:03 = `62:70` — computed by the library, not typed in.
7. **Percentages.** The hour *is* the percentage of the day; reading `62:50` as 62.50%.
8. **Paired months** (`#pairs`). What a pair is and why it helps reports.
9. **Time zones** (`#zones`). A reading is a local wall-clock reading; the same instant reads differently in each city; daylight-saving changes repeat or skip some readings, like any clock.
10. **Where it comes from** (`#source`). Credits Arvelie and Neralie by Devine Lu Linvega; links to the Neravel website (`http://neravel.com/`) and its manifesto; says this app runs the open-source NeravelSharp library in the browser, and that NeravelSharp is an independent implementation, not affiliated with Neravel's authors.

## Visual design

- **Feel:** calm, clear, a little playful. Generous spacing, one accent colour, large numerals.
- **Colour:** light and dark themes from `prefers-color-scheme`, defined as CSS custom properties. Neutral background, near-black or near-white text, one accent (a deep teal) for highlights, today and progress bars. Text contrast at least WCAG AA.
- **Type:** the system font stack. Numerals use `font-variant-numeric: tabular-nums` so live times do not jitter. The big clock is about 4–5rem on phones, larger on desktop.
- **Layout:** mobile first, single column, content max width about 960 px, cards with subtle borders and rounded corners. Grids collapse cleanly at 360 px wide.
- **Icons:** a few inline SVGs (clock, calendar, grid, arrows, book) in the nav. A simple app icon: a circle with a 62.5% arc, in the accent colour, as SVG favicon and as 192 and 512 px PNGs for the manifest.
- **Motion:** none beyond the live clock and the progress bar; honour `prefers-reduced-motion`.

## Accessibility

- Semantic landmarks and one `h1` per page; headings in order.
- All controls reachable and usable by keyboard, with visible focus.
- The live clock is not an `aria-live` region (it would announce ten times a second). A visually hidden, `aria-live="polite"` summary updates once a minute.
- Form fields have labels; errors are tied to fields with `aria-describedby`.
- Colour is never the only signal (today has an outline and the text "Today").

## Technical design

- Blazor WebAssembly, `net10.0`, the existing PWA template and service worker. Project reference to `src/Neravel`.
- **Logic out of components.** Text and calculations that pages show (date in words, month tiles, grid layout, conversions, duration presets, city list) live in plain C# classes under `Model/`, so they can be unit tested without a browser. Components only bind and render.
- **Time zone** is a scoped service holding the chosen `TimeZoneInfo` and a `NeravelClock`; it raises a change event. Persistence uses a few lines of JS interop to local storage, behind a small `ISettingsStore` interface so the service can be tested without a browser. Keys: `neravel.zone` (absent means the browser's zone) and `neravel.cities` (comma-separated IANA ids). The browser's zone comes from `Intl.DateTimeFormat().resolvedOptions().timeZone`. Use IANA ids; WebAssembly includes time zone data, but check every curated city resolves.
- **Time source:** the app reads the time and creates timers through an injected `TimeProvider`, so tests can stop the clock.
- **Anchors:** Blazor does not scroll to a fragment when a page first renders, so Learn scrolls to it with one line of JS interop.
- **Offline:** if the browser refuses the service worker, the app logs a warning and runs as an ordinary page.
- **Clock refresh:** a single timer at 100 ms on the Now page only; other pages refresh once a second at most, and only where they show the current time. Dispose timers with the component.
- **Base path:** keep `<base href="/" />`; hosting under a sub-path is a deployment change, documented in the README.
- **Culture:** month names come from the library. Civil dates and times in the UI use a fixed, readable invariant style ("15 Jan 2027", "15:03:00"), not the browser culture, so text and tests agree.
- **No new runtime packages** beyond the Blazor template's.

## Testing

- `tests/Neravel.Web.Tests` (xUnit v3, `net10.0`) tests the `Model/` classes with fixed dates and times: date in words, calendar grid (two of each weekday, threshold strip only for Z, leap years), year tiles and civil ranges, converters both ways and their validation messages, duration presets, every curated city resolving to a zone.
- Components are smoke-tested with bUnit (it works with xUnit v3): each page renders at a fixed instant and shows the expected values; key interactions (adding a city, choosing a zone, tapping a day, bad input) behave.
- A manual check in a browser before finishing: each page at 375 px and 1280 px, light and dark, keyboard-only navigation, install prompt available from the published build.
