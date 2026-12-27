# src

C# source code of the `mf.instantlearn` Reloaded-II mod (.NET 9).

## Purpose

Contains the mod entry point, user-facing configuration, and the mod logic that
generates and registers the Squirrel script patch.

## Contents

- `mf.instantlearn.csproj` — project file; targets `net9.0`, outputs to
  `../build/` (the `build/` folder at the mod root), restores
  `MF.Toolkit.Interfaces` and `Reloaded.Mod.Interfaces` from NuGet.
- `Startup.cs` — `IMod` entry point: loads configuration, constructs `Mod`,
  forwards lifecycle and config-update events.
- `Config.cs` — user-configurable options exposed in the Reloaded-II UI.
- `Template/` — mod logic (`Mod.cs`) plus Reloaded-II scaffolding base classes.
  See `Template/README.md`.

## Dependencies and interactions

- `MF.Toolkit.Interfaces` (NuGet, ships runtime assets to `../build/`) and
  `Reloaded.Mod.Interfaces` (NuGet, compile-only via `IncludeAssets="compile"`).
- `Mod.cs` consumes `IMetaphorToolkit` from the `MF.Toolkit.Reloaded` mod at
  runtime.
