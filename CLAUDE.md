# NeravelSharp

A C# library for dates, times and durations in the Neravel system. The agreed design is [docs/design.md](docs/design.md): it is the source of truth for behaviour and public API. The Neravel rules are summarised in [docs/specification.md](docs/specification.md).

## Working rules

- Do not use superpowers skills.
- Follow `docs/design.md`. If a change departs from it, raise it first, then update the design document in the same change.
- Where `docs/design.md` is silent, follow [docs/specification.md](docs/specification.md).
- A local, untracked `reference/` folder may hold the original source documents. Never commit it, and never link to it from tracked files.

## Git

- Commit messages are a single brief line, in the imperative ("Add NeravelDate parsing"). No body.
- No attribution lines of any kind: no `Co-Authored-By`, no "Generated with Claude", no mention of Claude or AI.
- Commit only when asked. Never push, force-push or rewrite history unless asked.
- Do not commit build output, test results or benchmark artifacts.

## Code

These rules are for the library, `src/Neravel`. The apps follow the Apps section.

- Target `net8.0` and `net10.0`. No runtime dependencies.
- Nullable enabled, warnings as errors, analyzers at `latest-recommended`. Fix warnings; suppress only with a stated reason.
- Public value types are immutable `readonly struct`s with value equality, following the interface list in the design.
- No allocations on formatting, parsing or arithmetic paths except `ToString()`.
- Formatting and parsing are culture-invariant.
- Validate once, at construction and in factory methods. Internal paths trust validated values.
- Throw as the BCL does: `ArgumentOutOfRangeException` for bad values, `FormatException` for bad text, `OverflowException` for duration overflow.
- Never name a Neravel tick property `Ticks`: use `Tick`, `TickOfDay` or `TotalTicks`, so it cannot be confused with .NET ticks.
- The public API is tracked in `src/Neravel/PublicAPI.Shipped.txt` and `PublicAPI.Unshipped.txt` (PublicApiAnalyzers). Any public API change must update `PublicAPI.Unshipped.txt` in the same change; treat that diff as the API review. At 1.0, move the entries to `PublicAPI.Shipped.txt`; until then the API is unshipped.
- File-scoped namespaces, one public type per file, file name matches the type. A large type may be split into partial files named `Type.Aspect.cs` (for example `NeravelDate.Formatting.cs`).

## Apps

- `apps/` holds programs built on the library: `Neravel.Cli` (the `neravel` dotnet tool) and `Neravel.Web` (a Blazor WebAssembly app, installable as a PWA).
- Apps reference the library by project, target `net10.0` only, and keep the shared build settings (nullable, warnings as errors, analyzers).
- Apps may take package dependencies, through `Directory.Packages.props`. The library's allocation and public API rules do not apply.
- An app needing something the library lacks is a library change: follow `docs/design.md` and its rules for it.
- The apps are not part of the library's design document. Describe each app in its own `README.md`.

## Comments

- XML documentation on every public member. Keep it brief: what it does, units, when it throws. Do not restate the signature.
- Implementation comments only where the reason is not obvious from the code. Say why, not what.
- No change history, TODO lists, author names or narrative in comments.
- Prefer comments that stay true as the code changes: avoid citing line numbers, counts of members or other code that may move.

## Tests

- xUnit v3 in `tests/Neravel.Tests`. Tests run on both target frameworks.
- Prefer exhaustive checks over sampling where feasible (for example, every day of the 400-year Gregorian cycle).
- Golden values from the reference implementation and the research note are test data (`tests/Neravel.Tests/Data/`), not re-derived in the test.
- Test names describe behaviour: `AddMonths_FromThresholdDay_ClampsToDay14`.

## Documentation

- Record changes users would notice under `## [Unreleased]` in `CHANGELOG.md`, in the same change: Added, Changed, Fixed or Removed, one plain line each. Prefix command-line and web app entries with `Command line:` or `Web app:`. Mark breaking changes.
- User documentation is Markdown in `docs/`, readable in both Obsidian and VS Code: standard relative links (`[Formatting](formatting.md)`), no `[[wikilinks]]`.
- Update the relevant page in the same change as the behaviour it describes.
- Plain, short sentences. Examples use real values that the tests also check.

## Continuous integration

- `.github/workflows/ci.yml` builds and tests on Linux, Windows and macOS, then packs the library and the command-line tool and publishes the web app as artifacts. Keep it passing on all three.
- `.github/workflows/deploy.yml` deploys the web app to GitHub Pages at https://neravel.davidfdev.com/. It runs only by hand, from the Actions tab.

## Releases

- One version for the library and the tool, in `Directory.Build.props`. Semantic versioning; stay below 1.0 until the public API has settled.
- To release: rename `## [Unreleased]` in `CHANGELOG.md` to `## [X.Y.Z] - YYYY-MM-DD` and start a new empty `Unreleased` above it, update the link list at the bottom, set the version, commit, tag that commit `vX.Y.Z`, and push the tag. Tag and push only when asked.
- `.github/workflows/release.yml` runs on the tag: it tests on all three platforms, checks the tag matches the version, and creates a GitHub release with the library and tool packages and the web app as a zip. The release notes are that version's section of `CHANGELOG.md`; the release fails if it is missing. A version with a suffix (`1.0.0-rc.1`) becomes a pre-release.
- A release does not deploy the web app or publish to NuGet.

## Commands

```powershell
dotnet build
dotnet test
dotnet run -c Release --project benchmarks/Neravel.Benchmarks
dotnet run --project apps/Neravel.Cli
dotnet run --project apps/Neravel.Web
```
