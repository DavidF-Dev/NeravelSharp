# Neravel web app

A friendly showcase of the Neravel clock and calendar, for people who have never heard of it. It is a Blazor WebAssembly app that runs the NeravelSharp library in the browser. It is a progressive web app: it can be installed on a phone or desktop and works offline.

The agreed design is [DESIGN.md](DESIGN.md).

## What it shows

Five pages, reached from the tabs at the top (or along the bottom on a phone):

- **Now.** The Neravel time, large and live, such as `62:50`, with how much of the day has passed (62.50%) and your everyday clock beside it. Today's Neravel date in words and short forms (`Bernal 01, 2027`, `2027-B01`, `01B27`), its place in the month, and its month pair. Three cards explain the three big ideas with live examples. A world clock shows the same moment in other cities; you can add and remove cities. The time zone setting is here too.
- **Calendar.** One month as two rows of seven days, so each column is one weekday and holds exactly two days. Each day shows its everyday date. Tap a day to see all its forms. Month Z also shows the year's threshold days.
- **Year.** All 26 months at once, in 13 pairs, with the everyday dates each covers, and the threshold days at the end. A month opens in the calendar.
- **Convert.** Dates, times of day and lengths of time, both ways, as you type. A slider sets the time as a share of the day.
- **Learn.** Why Neravel exists and how it works, in plain words, with worked examples computed by the library. It credits where Neravel comes from and links to the [Neravel website](http://neravel.com/).

The app is an independent implementation, not affiliated with Neravel's authors.

The time zone you choose, and the cities on the world clock, are remembered on that device.

## Run locally

```powershell
dotnet run --project apps/Neravel.Web
```

Then open <http://localhost:5092>.

## Test

```powershell
dotnet test --project tests/Neravel.Web.Tests
```

The tests cover the classes in `Model/` and `Services/`, and render each page with bUnit at a fixed moment.

## Publish

```powershell
dotnet publish apps/Neravel.Web -c Release -o web
```

The site is the static files in `web/wwwroot`. CI publishes them as the `web-app` artifact. Offline support and installing only work from the published build, served over HTTPS (or from `localhost`).

## Hosting

Any static file host works. Two things to know:

- **Deep links.** The app has its own routes (`/calendar`, `/year` …). The host must answer unknown paths with `index.html`, or reloading such a page gives a 404. On hosts without that setting, copy `index.html` to `404.html`.
- **Sub-paths.** The app expects to live at the root of its site. To host it under a path such as `https://example.org/neravel/`, change `<base href="/" />` in `wwwroot/index.html` to `<base href="/neravel/" />` before publishing. The service worker finds the path by itself.

### GitHub Pages

CI deploys the app to GitHub Pages on every push to `main`, once the repository is public. The `pages` job sets the base path from the Pages settings, so a project site (`https://<user>.github.io/<repository>/`) and a custom domain both work, and it copies `index.html` to `404.html` for deep links. While the repository is private the job is skipped.

To switch it on, make the repository public, then in its settings under **Pages** set **Source** to **GitHub Actions**. The next push to `main` deploys the app.
