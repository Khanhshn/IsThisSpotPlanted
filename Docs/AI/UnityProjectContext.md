# Unity project context

Analyzed: 2026-11-14. Updated 2026-11-18 with nutrition request conversion and the waiting blink fix.

Current Mia levels use minimum nutrition in place of positive fertilizer proximity and worm-edge requirements. Two duplicates were merged into 3/3 requirements, so levels 9 and 10 now contain 13 and 18 objectives. Saved best scores use `ScoreTotal.<levelId>` to preserve their rating when totals change. `PlantFrameImage` renders atlas coordinates and frame offsets together, so switching expressions no longer briefly uses the previous expression's offset. Evidence is in `Validation.md` and `Docs/Art/BlinkTransitions/`.

Nutrition/water (2026-11-17): `LevelData.IsPlantable` now permits fertilizer, while water/rocks remain blocked. `GardenRules.NutritionAt` returns 3 for fertilizer itself or a worm edge, 1 for all eight surrounding fertilizer neighbours, otherwise 0; sources use maximum, never addition. Optional rule `nutrition` has validated `minNutrition` 1..3; absence means no nutrient requirement, and existing score/solver paths handle it as one requirement. The inspector shows three pips/current value and the required minimum. `GardenWaterArt` fills across shared cell gaps and draws only shore edges, including while dragging; diagonal water is separate. Current level JSON is byte-for-byte unchanged by user choice, including all plant requests. Plantable fertilizer increases perfect solution counts to 9,18,30,36,24,3,14,4,11,1. Details: `Docs/Mechanics-NutritionWater.md`; evidence: `Docs/Art/NutritionWater/`, `Docs/AI/NutritionCoreChecks.json` (41 passed).

Plant grounding fix (2026-11-16): all six legacy species now use measured per-expression centers/feet, including the separate corrected drag sheet, aligned to the Mia atlas ground line. Both atlas families rotate/scale around the visible root; shadow scale uses physical lift only. Evidence and measured source bounds: `Docs/Art/PlantGrounding/`. The 32-group grounding runner independently checks alpha-pixel contact for all nine species. No art pixels, levels or save data changed.

Result title font fix (2026-11-16): Caprasimo lacked Vietnamese glyphs. Both result title layers now use static Baloo 2 ExtraBold with a 4px outline. Four verified Vietnamese font choices are compared in `Docs/Art/ResultFonts/comparison.png`; Coiny and Be Vietnam Pro remain Editor-only preview assets. Coverage and source/license details: `Docs/Art/ResultFonts/README.md`.

Current scoring: `GardenState.SatisfiedRequirements` counts each fulfilled rule, including partial success within a plant; unplaced plants earn no points. `SilverThreshold` is `ceil(total / 3)`. `CanPass` allows silver completion without placing every plant; 100% earns gold. Strict `IsComplete` remains available for the perfect-solution solver. `GardenGame.Results.cs` builds the warm-washed result overlay and next/retry/map actions; `GardenRatingArt.cs` draws stars for results, notebook and map. Best scores persist at `GardenPuzzle.ProgressV2.Score.<levelId>`, using max(previous, current). Completed V2 levels lacking a score key retain gold, since previous completion required a perfect solution. Reset deletes current campaign scores as well as unlocks. Latest evidence: `Docs/Art/Scoring/Checks.txt` (13), `ScoringCoreChecks.json` (35); chapter (10), runtime (80) and gameplay polish (15) regressions passed.

Current campaign: one chapter containing ten redesigned levels, with only sunflower, tulip, daisy, white trumpet lily and pink bougainvillea. `LevelCatalog` owns chapter metadata and the ordered flat level list; it validates ten contiguous levels per chapter and unique IDs. `GardenGame.Chapters.cs` builds the folded-paper map and lock/completion controls; `GardenChapterArt.cs` paints its sheet, route and locks. `PlantArt` uses the original atlas for sunflower/daisy and generated `MiaFlowers-v1` (971×1619, 3×5) for the three new species; measured per-frame offsets compensate fractional UV cell edges and expression baseline differences. Repeated species retain independent plant IDs/requests and small number badges, including the finale's two sunflowers and three daisies. Seven/eight-plant trays tighten to avoid the panels. Progress uses `GardenPuzzle.ProgressV2.Completed` and `.LastLevel`, leaving the prototype V1 keys intact. Details: `Docs/Chapter1-Mia.md`; current captures: `Docs/Art/MiaChapter/`; prompts: `Docs/Art/MiaChapter-Prompts.json`.

Current gameplay: continuous generated grass lawn, one-pixel cell outlines only while dragging, no filter row or plant-foot labels. The request panel shows the selected name without a portrait and has a lighter list inset. The notebook shows fulfilled requirements/total and leaf/star stickers. `WormArt.cs` draws curved bodies along unchanged logical worm edges, with a generated head. `PlantArt` compensates the blink atlas baseline mismatch and clips the fern gutter spill. Current screenshots/prompts: `Docs/Art/GameplayPolish/` and `Docs/Art/GameplayPolish-prompts.json`. The older `plantNames` preference is retained only for stored-data compatibility; no corresponding setting is displayed. Chapter work used native Editor controls; official Unity MCP became available for the scoring update and was used to refresh, compile and run Play Mode validation.

## Confirmed environment

- Root: `E:/UNITY/GardenPuzzle`.
- Editor: 6000.4.7f1, installed at `E:/UNITY/6000.4.7f1/Editor`.
- Built-in renderer, orthographic camera; UI Toolkit overlay drives the 2D puzzle.
- `Packages/manifest.json` contains Unity built-in modules and `com.unity.ai.assistant` 2.21.0-pre.2; no community MCP provider.
- Mouse / UI Toolkit pointer events; legacy default input, no Input System package or custom action maps.
- Single-player; no networking, cloud services or third-party assets.
- Official Unity MCP is connected to this project. `Unity_RunCommand` and `Unity_GetConsoleLogs` were verified during the scoring update; prefer them for Editor commands and validation.

## Ownership and startup

- Startup scene: `Assets/GardenPuzzle/Scenes/Garden.unity`, prepared by `GardenProjectSetup`.
- `GardenGame.Bootstrap`, after scene load, adds one UIDocument and GardenGame when none exists.
- `GardenState` owns mutable plant positions and atomic undo snapshots; views derive from that state.
- `GardenRules` and `GardenSolver` are deterministic plain C# and do not depend on Unity.
- `GardenGame` owns input capture, selection and view composition; `GardenGame.Stage.cs` composes the scaled gameplay stage, while `GardenGame.PaperUI.cs` adds waiting plants on both sides and the confirmation notebook. `GardenGame.Menu.cs` owns the full-screen reference-inspired menu, four-tab settings notebook, credits and help; `GardenMenuArt.cs` supplies original vector gardening props and paper halftone. Menu styling is isolated in `Resources/Garden/Menu.uss`; bundled Caprasimo and Itim fonts include their OFL licenses. `GardenArt` uses the generated transparent 6×5 plant atlas for waiting/blink, drag, happy and unhappy expressions, with bounded drop reactions and scheduled unscaled idle motion. `GardenStageArt` draws the wooden bed and environment objects, with a generated soil texture; `GardenSounds` owns generated clips and cleans them up on destruction.
- `Levels.json` stores authored levels. Distances use Manhattan geometry; worms use unit vertex edges.
- `GardenPuzzle.MenuV1` stores confirmed menu settings (plant labels, celebration animation, click placement, drag threshold, audio levels, display mode and frame limit); existing mute preference remains compatible.
- PlayerPrefs stores current campaign completion/last level under `GardenPuzzle.ProgressV2.*`; menu/audio preferences keep their existing V1 keys. Prototype ProgressV1 keys are preserved. Board placements are not persisted across app exits.

## Boundaries and conventions

- Runtime namespace: `GardenPuzzle.Core` and `GardenPuzzle.Presentation`; Editor namespace: `GardenPuzzle.Editor`.
- Runtime scripts are under `Assets/GardenPuzzle/Scripts`; Editor-only tooling is under `Assets/GardenPuzzle/Editor`.
- No asmdefs needed for this small first prototype. Runtime files never reference UnityEditor.
- Public fields are confined to serializable data DTOs. Mutable board state is private and exposed through a read-only view.
- Keep Vietnamese player-facing copy in `GardenCopy` / the level catalog; UI labels currently target Vietnamese only.
- Preserve Unity-generated GUIDs and metadata; avoid hand-editing serialized scenes.
- Generated caches, logs and builds are not source. `Tests/CoreChecks` uses the same Core source without Unity dependencies.

## Validation

- Framework-free checks in `Editor/DomainChecks.cs` can run in Unity or through the .NET 10 console harness.
- External compilation can reference the installed Unity 6000.4 assemblies as a fallback; this is distinct from Editor import and player validation.
- Current evidence and limitations: `Validation.md`.
- CoreChecks passed 35 checks; Play Mode passed 80 checks across all ten levels, plus 13 scoring groups. The Editor runner advances once per player frame so layout and animation checks observe rendered UI.
- No Git commit is associated with this new local project.

## Reference menu update — 2026-11-14

- Eight menu validation groups passed, including 1920×1080, 1024×768 and 2560×1080 layouts. See `MenuPreview/Checks.txt` and captures.
- Core checks: 25 passed. Existing Play Mode gameplay suite: 52 passed across all eight levels.
- `Garden Puzzle > Validate Reference Menu` runs the focused menu integration check while in Play Mode.

## Generated garden gameplay art — 2026-11-14

- Generated background, transparent plant expression atlas and soil tile are in `Resources/Garden/Art`; original concept, exact imagegen prompts, screenshots and looping runtime GIF are in `Docs/Art`.
- `Resources/Garden/Gameplay.uss` styles the 1600×900 authored stage. It scales to fit 16:9, 4:3 and ultrawide panels with no gameplay scrollbars.
- `Editor/GameplayArtChecks.cs` passed 11 layout and motion groups. CoreChecks passed 25; RuntimeChecks passed 52; menu checks passed eight groups.
- Both side waiting zones remove returned plants. A valid soil placement can remain unsatisfied, while blocked/outside drops preserve the old placement.
- No manual scene wiring is required. See `Docs/Art/README.md` for atlas layout and evidence.

## Terrain tiles — 2026-11-15

- `GardenPlotArt` uses generated `SoilGrass-v2`, `WaterTile-v2`, and `FertileSoil-v2` textures. Rocks use `GardenRockArt` with no underlying tile.
- Removed below-bed helper text and terrain cell labels. Filter buttons and gameplay requirements remain.
- `Editor/TerrainVisualChecks.cs` passed every level in Play Mode; 25 CoreChecks passed. Captures and prompts: `Docs/Art/TerrainRefresh`.
