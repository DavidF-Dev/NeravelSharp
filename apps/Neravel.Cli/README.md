# Neravel command line

The `neravel` dotnet tool: Neravel dates and times in a terminal.

At present it prints the current reading in the local time zone:

```powershell
dotnet run --project apps/Neravel.Cli
# 2026-Z05 459:010
```

## Install from a build

```powershell
dotnet pack apps/Neravel.Cli -c Release -o artifacts
dotnet tool install --global Neravel.Cli --add-source artifacts
neravel
```

CI also builds the package, in the `packages` artifact.
