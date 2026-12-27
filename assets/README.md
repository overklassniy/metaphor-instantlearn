# assets

Static artwork used by the project's public-facing pages: the GitHub README hero and key art prepared for the GameBanana mod listing.

## Purpose

Holds images that are not part of the compiled mod. Nothing in `src/` references these files; they are consumed by GitHub (README embed) and uploaded manually to the mod's GameBanana page.

## Contents

- `hero.svg` — 1200x480 animated hero banner for the README: the "Instant Archetype Learning" title over embedded game artwork with a golden sweep. Embedded via `<img>` in the root `README.md`. Note: GitHub does not play SMIL animation inside SVG images, so the sweep renders as a static frame there.
- `landscape.png` — 1672x941 key art for the GameBanana submission. Not referenced by the README.

## Dependencies and interactions

- The root `README.md` embeds `hero.svg`.
- `landscape.png` is uploaded manually to the GameBanana listing; it is kept in the repository so the artwork stays versioned alongside the mod.
