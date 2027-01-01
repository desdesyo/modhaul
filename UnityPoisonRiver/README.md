# SOLO:WG — Poison River on Unity (experimental port)

This is an isolated Unity experiment stored in the legacy `modhaul` workspace. It does **not** replace or modify the production Babylon.js game in `desdesyo/CSS-Bot-Community`.

## Open
1. Install Unity **2022.3 LTS** (project baseline: 2022.3.62f1).
2. Open the `UnityPoisonRiver` folder in Unity Hub.
3. Open an empty scene and press Play. `PoisonRiverBootstrap` creates the Stage-1 vertical slice automatically.
4. Controls: WASD, mouse look, Shift run, F flashlight, Esc unlock cursor. Click to relock.

## What this first port contains
- A 150 × 300 m playable forest-industrial environment, based on the approved Poison River Stage 1 scale.
- Procedural terrain, wet paths, blue-green river, mountain spring and waterfall.
- A mountain mass with a dry traversable tunnel, wooden bridge and exactly four MID chemical stepping cubes (three crossings total).
- A/B facility compounds, perimeter fencing, mixed autumn woodland, dusk lighting and fog.
- First-person movement, flashlight, ambient wind bed, simple footfall/rustle feedback.

## Accuracy / limitations
This is a **first playable visual prototype**, not a 1:1 asset conversion. The canonical plan's drawing-derived outlines remain provisional; the scene uses confirmed dimensions, site relationships and crossing semantics without pretending uncertain traces are exact. Current trees and buildings are procedural placeholders. No original GLB/texture/audio assets have yet been converted. AI bot logic, weapons, round flow, objective interaction, mobile touch controls, authored terrain/river mesh fidelity and final soundscape are not ported in this first slice.

## Safety boundary
Only files under `UnityPoisonRiver/` belong to this experiment. Keep the existing SourceMod/PCBridge recovery tooling in `modhaul` intact. Keep the production web game unchanged. No DLL replacement or local game installation is part of this task.
