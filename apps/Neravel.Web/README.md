# Neravel web app

A Blazor WebAssembly app that shows the Neravel clock. It is a progressive web app: once opened in a browser, it can be installed on a phone or desktop and works offline.

At present it shows the current date and time, updated ten times a second.

## Run locally

```powershell
dotnet run --project apps/Neravel.Web
```

Then open <http://localhost:5092>.

## Publish

```powershell
dotnet publish apps/Neravel.Web -c Release -o web
```

The site is the static files in `web/wwwroot`. CI publishes them as the `web-app` artifact. Offline support and installing only work from the published build.
