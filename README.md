<p align="center">
  <img src="./assets/hero.svg" width="100%" alt="Instant Archetype Learning — a Metaphor: ReFantazio mod that skips the archetype learning cutscene in the Akademia">
</p>

# Instant Archetype Learning

A [Reloaded-II](https://reloaded.project.dev/) mod for **Metaphor: ReFantazio** that removes the dialogue and cutscene when learning an archetype at the Akademia. Confirm the MAG cost once and the archetype is learned instantly.

## What it does

- Completes archetype learning instantly — no learning dialogue or cutscene plays after confirmation.
- Can skip the "learn archetype for X MAG?" yes/no prompt entirely, so selecting an archetype learns it right away. MAG is still spent as usual.
- Optionally shows the "Archetype Learned" system message popup.

## Requirements

- Metaphor: ReFantazio (Steam)
- [Reloaded-II](https://reloaded.project.dev/)
- [MF.Toolkit.Reloaded](https://github.com/RyoTune/MF.Toolkit) — the Metaphor Modding Toolkit (required dependency)

## Installation

1. Download `mf.instantlearn.zip` from the latest [GitHub Release](https://github.com/overklassniy/metaphor-instantlearn/releases/latest), or add this repository in Reloaded-II and let it resolve the release and dependencies automatically.
2. Extract the archive into your Reloaded-II mods folder (by default `%AppData%\Reloaded-II\Mods`) or install it through the Reloaded-II mod installer.
3. Launch the game.

## Configuration

Both options live in the Reloaded-II mod configuration screen and are off by default. Changes apply on the next game launch because the script patch is generated once at startup.

| Option | Description |
| ------ | ----------- |
| Skip Learn Confirmation | Skips the "learn archetype for X MAG?" yes/no prompt. Selecting an archetype learns it instantly (MAG is still spent). |
| Show 'Archetype Learned' Popup | Shows the system message popup when an archetype is learned. |

## How it works

At startup the mod generates a Squirrel script patch — `academeia_tree_talk.nut` — that overrides the Akademia learning functions, and registers it with MF.Toolkit.Reloaded through `IMetaphorToolkit.AddFolder`. The toolkit injects the script into the game. See [`src/Template/Mod.cs`](src/Template/Mod.cs).

## Building from source

Requires the .NET 9 SDK.

```bash
dotnet build src/mf.instantlearn.csproj -c Release
```

The build outputs to `build/` at the repository root. See [CONTRIBUTING.md](CONTRIBUTING.md) for the release process and versioning rules.

## Credits

- [MF.Toolkit](https://github.com/RyoTune/MF.Toolkit) by RyoTune — required runtime dependency that makes script patching possible.
