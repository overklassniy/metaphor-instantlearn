# Template

Mod logic and Reloaded-II scaffolding classes for `mf.instantlearn`.

## Purpose

`Mod.cs` contains the actual mod behavior — it builds the Squirrel `.nut` patch
text from the current configuration and registers it with `MF.Toolkit.Reloaded`
through `IMetaphorToolkit.AddFolder`. The remaining files are the standard
Reloaded-II mod template scaffolding (`ModBase`, `Configurable`, `Configurator`)
that provides the configuration plumbing; they intentionally mirror the upstream
template and are kept undocumented.

## Contents

- `Mod.cs` — mod logic: toolkit controller lookup, `.nut` generation
  (`BuildNut`), folder registration, config-change logging.
- `ModBase.cs` — `ModBase` lifecycle stub and `ModContext` dependency bag.
- `Configurable.cs` — generic JSON-backed `IConfigurable` implementation with
  file-watch reload.
- `Configurator.cs` — `IConfiguratorV3` implementation plus `Utilities` helper.

## Dependencies and interactions

- `Mod.cs` uses `Config` (`../Config.cs`), `IMetaphorToolkit`
  (`MF.Toolkit.Interfaces`), and Reloaded-II loader/config interfaces.
- `Startup.cs` (`../Startup.cs`) instantiates `Mod` and `Configurator`.
