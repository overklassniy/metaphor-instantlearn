# Contributing

Thanks for your interest in improving Instant Archetype Learning. This document covers how to build the mod, how releases work, and the conventions the project follows.

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download) (or newer)
- A checkout of this repository
- For in-game testing: Metaphor: ReFantazio, Reloaded-II, and MF.Toolkit.Reloaded installed

## Building

```bash
dotnet build src/mf.instantlearn.csproj -c Release
```

The build outputs `mf.instantlearn.dll` and its dependencies into `build/` at the repository root. That folder is git-ignored.

To test a local build in-game, mirror the release package layout: run `dotnet publish src/mf.instantlearn.csproj -c Release` (outputs to `build/publish/`, including `MF.Toolkit.Interfaces.dll`), then copy `ModConfig.json`, `mf.instantlearn.png`, `build/publish/mf.instantlearn.dll`, and `build/publish/MF.Toolkit.Interfaces.dll` into a `mf.instantlearn` folder inside your Reloaded-II mods directory, and launch the game.

## Versioning and releases

- `ModConfig.json` (`ModVersion`) and `src/mf.instantlearn.csproj` (`<Version>`) must stay in sync — the release workflow fails the build otherwise.
- Pushes to `main` that touch `ModConfig.json`, `src/**`, `mf.instantlearn.png`, or `.github/workflows/**` trigger the release workflow, which builds the mod and publishes `mf.instantlearn.zip` as a GitHub Release tagged with the version. Releases that already exist are skipped, so bump the version before merging a releasable change.
- The workflow can also be run manually from the Actions tab (`workflow_dispatch`).

## Project layout

- `src/` — C# source: `Startup.cs` (Reloaded-II entry point), `Config.cs` (user options), `Template/` (mod logic plus Reloaded-II scaffolding). See `src/README.md`.
- `assets/` — README hero and GameBanana key art. See `assets/README.md`.
- `ModConfig.json` — Reloaded-II mod manifest, including version, icon, and dependency metadata.
- `.github/workflows/release.yml` — automated build and release pipeline.

## Conventions

- C# with XML doc comments (`///`) on public members of the mod's own code.
- All comments and documentation in English, plain text only: no emojis, decorative separators, or pseudographics.
- `src/Template/` mirrors the upstream Reloaded-II mod template — keep scaffolding changes minimal and consistent with upstream.
- The generated Squirrel patch must keep double-quoted string literals: this game's Squirrel dialect treats single quotes as char literals (see the comment in `src/Template/Mod.cs`).

## Testing

There is no automated test suite; verification is manual in-game:

1. Build and install the mod as described above.
2. Launch the game with MF.Toolkit.Reloaded enabled.
3. Check the Reloaded-II log for `[mf.instantlearn] Registered instant-learn patch`.
4. In the Akademia, select an archetype and confirm learning completes without the cutscene. Toggle each configuration option, relaunch, and verify the behavior again.

## Submitting changes

- Open a pull request against `main` with a short description of the change and how you tested it.
- Keep commits focused; conventional-commit style messages are appreciated (`feat`, `fix`, `docs`, `refactor`, `chore`, and so on).
- Do not commit build output (`build/`, `src/obj/`, `src/bin/`), deployed DLLs, or `*.zip` archives — `.gitignore` already covers them.

## Assets

- `assets/hero.svg` — README hero banner. Note that GitHub does not animate SVG images, so the golden sweep renders as a static frame there.
- `assets/landscape.png` — key art for the GameBanana listing.
