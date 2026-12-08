# Plant accessories and connected light regions

- Created eight transparent accessory sprites with built-in ImageGen. The source atlas and prompt are in `../Art/PlantAccessories/`. Runtime sprites are in `Assets/GardenPuzzle/Resources/Garden/Art/Accessories/`. Seven designs identify the chapter's repeated plants. The chapter stores each plant's accessory and display name alongside its existing ID. The accessory is attached to the body so it follows blinking, grabbing and settling.
- Adjacent cells with the same light condition meet at the same board coordinates. While dragging, the region shows its exterior outline and the hovered cell uses a small marker. The tests measured horizontal and vertical shade joins, vertical sun joins and outer borders in levels 4 and 6. Captures: `../Art/GameplayPolish/light-regions-level-04.png` and `light-regions-level-06.png`.
- Passed 43 core checks, 10 chapter groups and 17 play-mode polish groups. Verified that the tie stays on the same sunflower while waiting, dragging and planted. The finale still scores 18/18. See `../Art/MiaChapter/accessories-selection.png` for the in-game accessory preview.
- Cursor work is paused at the user's request.

The Windows player build was not rerun.

---

# Nutrition requests and waiting blink — 18 November 2026

- Replaced 11 positive requests for nearby fertilizer or a worm edge with nine minimum nutrition requests. Three require 1/3 and six require 3/3. Lily in levels 9 and 10 keeps a single 3/3 request, reducing their totals to 13 and 18. The solver found at least one perfect solution in each level and exactly one in the finale.
- Saved best scores retain their original star rating when the requirement total changes. In Unity, the map correctly displayed silver for old 13/14 and 18/19 results and gold for old 14/14 and 19/19. Finishing a replay saves the current requirement total with its score.
- The sprite renderer applies each expression's texture coordinates and position in a single draw. A Unity capture measured nine species at each of the three waiting tray sizes, including closing and reopening their eyes. Across all 27 cases the maximum observed movement of the visible foot contour was one pixel. The original capture had shown transient jumps of up to seven pixels. See `../Art/BlinkTransitions/README.md` and `../Art/BlinkTransitions/After.json` for the measurement details.
- Passed 43 CoreChecks, 80 Play Mode checks across all ten levels, 10 MiaChapterChecks, 15 ScoringChecks, 32 PlantGroundingChecks, and 11 GameplayArtChecks covering drag/drop expressions and animation opt-out. The completed finale showed 18/18 and returned to the map. Evidence is in `NutritionRequestCoreChecks.json`, `RuntimeChecks.json`, and the current reports in `../Art/`.

The Windows player build was not rerun.

---

# Nutrition and connected water — 17 November 2026

User choices: fertilizer affects all eight surrounding cells; keep the ten authored Mia levels and their existing requirements unchanged. Implemented in Unity 6000.4.7f1 at `E:/UNITY/GardenPuzzle`.

- Fertilizer accepts planting, swaps and undo; water/rocks remain blocked. `GardenRules.NutritionAt` returns 3/3 on fertilizer or worm-edge cells, 1/3 for all eight fertilizer neighbours, and 0/3 on ordinary grass. Sources combine by maximum. A new `nutrition` rule validates `minNutrition` 1..3, accepts higher available values, and uses the existing score/solver/evaluation paths as one objective. Absence means no nutrient requirement.
- The inspector shows current nutrition with three pips and the required minimum; an unplaced plant shows —/3. Tile tooltips expose nutrient values. The existing dark fertile soil remains visible under planted characters. Player help was updated.
- `GardenWaterArt` joins neighbouring water across cell gaps and draws only outer shorelines, supporting horizontal, vertical, 2×2 and L-shaped clusters. Water cells reserve no UI border space and do not reveal internal grid lines when dragging. Diagonal-only water stays separate. No bitmap generation or package/shader dependency was required.
- `Levels.json` has the identical SHA-256 before/after: `2AEA2D9CD72881734DF4D2295F862FDEAEDC988ED91E5907A4DEF62897D4BCCA`. No new nutrient requests or water clusters were authored into the existing ten levels. Editor-only scenarios demonstrate/test these capabilities. The mechanics change increases perfect solutions on level 8 to 4 and level 9 to 11; all other counts are unchanged and level 10 remains unique.

Executed validation:

- **41 CoreChecks passed**, zero failed: all eight neighbours, source combination/maximum, worm edge/corner/outer-border behavior, plantable fertilizer/capacity, swap/undo, minimum 1/2/3, excess accepted, invalid nutrient ranges, optional absence, scoring and perfect-solution solver. Evidence: `NutritionCoreChecks.json`.
- **13 NutritionWaterChecks groups passed**: actual pointer-based planting/moving onto fertilizer, diagonal 1/3 rejection of a 2/3 request, combined-source 3/3 satisfaction, water-drop rejection preserving placement, optional requests/scoring, level-3 minimum, compact inspector fit and rendered water seam pixels at 1920×1080, 1024×768 and 2560×1080. Also verified L-shaped missing-cell preservation, diagonal separation, no internal water borders during drag and Escape cancellation. Evidence: `../Art/NutritionWater/Checks.txt` and PNGs.
- **80 RuntimeChecks passed** across all ten authored levels. **15 GameplayPolishChecks groups**, **10 TerrainVisualChecks groups**, **8 MenuChecks groups** passed. No regression in actual placements, finite reactions, old/new plant baselines/blinks, grass/rock/fertile soil, three viewport sizes or menu preferences/navigation.
- Visually inspected the 2×2 pond, planted 3/3 fertile cell, meter and revised help page. Final Console inspection returned zero errors/warnings. Test scenario state/render targets and menu preferences were restored; no scores or stars were awarded by feature testing. No scene, package, ProjectSettings or save-format changes.

Windows player/device tests were not run. Details and authoring examples: `../Mechanics-NutritionWater.md`. Rollback copy: `C:/Users/ADMIN/Documents/ChatGPT/Hyper casual/garden-work/before-nutrition-water-20261117`.

---

# Legacy plant ground contact — 16 November 2026

Confirmed the floating sunflower/daisy report against the actual source atlas. Both happy frames place their last visible foot pixel 22px above their waiting frame within the 221px visible cell. The old code compensated only blink frames. The same expression-padding issue affected the other four legacy species and the separately generated drag frames. Measurements: `../Art/PlantGrounding/AtlasMeasurements.json`.

`PlantArt` now uses measured per-frame centers and feet for all six old species, aligned to the Mia atlas's ground line. The corrected single-pupil cactus/sunflower drag sheet has its own measured anchor. Both old and new atlas families rotate and scale around the visible root. Shadow scaling uses physical reaction lift, independently of source padding. The short happy hop remains finite and returns to the shared contact line; no raster art, level rules, scenes, saves or project settings changed.

Executed validation in Unity 6000.4.7f1:

- PlantGroundingChecks: **32 groups passed**, independently reading the displayed texture's alpha pixels and transforming the resulting contact point to panel coordinates. All nine species passed waiting/happy/unhappy, drag/release, live blink/breathing and settled correct/incorrect drop checks. Actual Unity comparison: `../Art/PlantGrounding/all-species-standing.png`.
- GameplayPolishChecks: **15 groups passed**, covering all ten levels and three viewport sizes, 19/19 finale, live blinking and preserved corrected drag pupils. Blink checks now assert actual visible-root contact instead of the old fixed translation.
- GameplayArtChecks: **11 groups passed**, covering live drag/drop, blocked drops, finite reactions, neighbour changes, return to tray, Escape and animation opt-out. Current gameplay captures were regenerated.
- Visually inspected the all-species comparison and completed finale: sunflower/daisy feet now match tulip/lily/other flowers. Final Console inspection returned zero errors. Temporary preview UI, render targets, panel scale and CPU texture readbacks are restored/disposed by the runners.

A Windows player build was not run. Rollback copy: `C:/Users/ADMIN/Documents/ChatGPT/Hyper casual/garden-work/before-plant-grounding-20261116`.

---

# Vietnamese result title fix — 16 November 2026

Reproduced the inconsistent Vietnamese glyphs in the silver/gold captures. The bundled Caprasimo cmap lacks Đ, ả, ã and many other Vietnamese letters, while Baloo 2 ExtraBold, Coiny, Be Vietnam Pro ExtraBold and Itim cover all 113 inspected characters. Evidence: `../Art/ResultFonts/Coverage.json`.

Changed only the result title/shadow font to static Baloo 2 ExtraBold and reduced the outline from 6px to 4px. The English home title retains its original font. Alternatives and their bundled OFL licenses are available through the Editor-only font preview, with the actual Unity-rendered comparison in `../Art/ResultFonts/comparison.png`.

Unity compiled the final changes. ScoringChecks passed 13 groups with the new title, including silver/gold layouts at three viewport sizes; the gold capture was visually inspected for consistent accents. No gameplay or save changes. Windows player validation was not run.

---

# Individual requirement scores and silver/gold completion — 16 November 2026

Implemented in `E:/UNITY/GardenPuzzle`, Unity 6000.4.7f1, with the user's confirmed choices: score each requirement independently and allow passing without planting every character.

- Each fulfilled rule earns one point. Silver requires at least `ceil(total / 3)`; gold requires 100%. Unplaced plants earn no points. Partial success within a multi-rule plant contributes points even when the plant is not fully happy. Existing strict perfect-solution evaluation remains unchanged for the solver.
- The notebook shows fulfilled requirements/total, with a one-third marker and rating sticker. Confirm enables at silver. The result overlay presents a large silver/gold star, score ribbon, Vietnamese completion title and next/retry/map actions over a warm translucent garden wash. It does not use a blur shader or add package dependencies.
- Best scores persist at `GardenPuzzle.ProgressV2.Score.<levelId>`, never decreasing on replay. Previously completed V2 levels without score keys retain gold because the previous gate required perfect completion. Silver unlocks the next level and completes the chapter on level ten. Reset clears campaign scores as well as progression; V1 data remains intact.
- Official Unity MCP was available for this update and used for refresh/compilation, Play Mode runners and Console inspection. No scene, package, ProjectSettings or existing asset GUID changes were required.

Executed validation:

- CoreChecks: 35 passed, zero failed. Covers exact/rounded one-third thresholds, partial per-plant points, unplaced plants, remove/undo/reset, neighbour changes, zero-rule fallback and exhaustive perfect solutions for the ten authored levels. Evidence: `ScoringCoreChecks.json`.
- ScoringChecks: 13 groups passed. Verified 1/4 cannot confirm; exactly 1/3 awards silver with two plants still waiting; both result layouts at 1920×1080, 1024×768 and 2560×1080; next/map actions; silver-to-gold upgrade; lower replay preserves best gold; retry clears the board; reload retains best star; partial silver finale completes the chapter. Evidence: `../Art/Scoring/Checks.txt` and PNGs, visually inspected for silver/gold and map ratings.
- An initial replay test incorrectly expected selecting the current level from the map to reset its board. That navigation intentionally resumes the board. The test was corrected to use Chơi lại before testing a lower-scoring run; the complete rerun passed without changing that product behavior.
- Regressions: MiaChapterChecks ten groups; RuntimeChecks 80 checks; GameplayPolishChecks 15 groups; MenuChecks eight groups. These cover all ten levels, independent repeated species, the 19/19 finale, hidden drag-only outlines, all five species blinking, menu settings/navigation and three viewport sizes. Evidence: the current chapter/polish/menu reports and `RuntimeChecks.json`.
- Final Unity Console query returned zero errors and zero warnings. Temporary scoring/chapters' PlayerPrefs values were restored after the runners. The Editor is left in Play Mode on the user's chapter map.

A Windows player build and device-specific tests were not run. Board arrangements are still not persisted across app exits. Rollback copy: `C:/Users/ADMIN/Documents/ChatGPT/Hyper casual/garden-work/before-scoring-20261116`.

---

# Chapter 1: Khu vườn của Mia — 15 November 2026

Implemented in `E:/UNITY/GardenPuzzle`, Unity 6000.4.7f1, following the user's confirmed choices: exactly ten redesigned levels and only sunflower, tulip, daisy, white trumpet lily and pink bougainvillea.

- `LevelCatalog` now validates ordered chapters of ten levels, unique IDs and chapter references. The flat level list remains compatible with the existing solver and state model. All ten levels were authored anew, with 2–8 plants and mechanics introduced in stages. Exact solution counts: 9, 18, 30, 36, 24, 3, 14, 2, 2, 1. The finale includes two sunflowers and three daisies with independent IDs and requests. Design: `../Chapter1-Mia.md`.
- Added the folded-paper map with ten live level nodes, sequential locks, current/completed markers, chapter controls and completion stickers. Only chapter 1 exists; no fake future chapters are shown. Home → Vào vườn opens the map; the in-game Bản đồ button returns to it. Completing level ten returns to the completed chapter map.
- Generated and integrated a three-species/five-expression flower atlas and transparent garden-map illustration using built-in `image_gen`. Actual atlas dimensions are 971×1619. Its measured alpha centers/foot baselines are normalized using the fractional UV cell dimensions, preserving stable blink/body placement. Exact prompts and asset paths: `../Art/MiaChapter-Prompts.json` and `../Art/README.md`.
- Repeated species retain distinct selection, requirements, swaps, undo and happiness states. Number badges identify them without adding foot-name captions. Waiting trays tighten for seven/eight plants; explicit checks ensure the notebook and requirement card do not cover any waiting plant.
- Campaign progress uses `GardenPuzzle.ProgressV2.Completed` and `.LastLevel`. Reload tests verified level unlocks, last played level, final chapter completion and unchanged original ProgressV1 values. No scene, package, ProjectSettings or existing asset GUID changes were required. Unity generated metadata for the new files.

Executed validation:

- .NET CoreChecks: 30 passed, zero failed, including independent same-species behavior, chapter validation and exhaustive solution counts for all ten authored levels. Evidence: `MiaCoreChecks.json`.
- `MiaChapterChecks`: ten groups passed: map entry/Back and locks at 1920×1080, 1024×768 and 2560×1080; saved unlock/reload; duplicate plant selection; eight-plant layouts without panel overlap at all three sizes; finale 8/8; ten-star ending and persisted completion. Evidence: `../Art/MiaChapter/Checks.txt` and PNG captures.
- Existing Play Mode RuntimeChecks, updated by catalog iteration: 80 checks passed across all ten levels. Evidence: `RuntimeChecks.json`.
- GameplayPolishChecks: 15 groups passed, including all ten levels, thin outlines only while dragging, selected names, 8/8 gating, all five species blinking with compensated source offsets, and the preserved single-pupil sunflower drag patch. Evidence: `../Art/GameplayPolish/Checks.txt`.
- MenuChecks: eight groups passed with Home → chapter map → Continue navigation, three viewport sizes, settings drafts/confirmation, audio/FPS, reset cancellation and preserved board state. Evidence: `MenuPreview/Checks.txt`.

Final chapter validation also passed all 11 GameplayArtChecks groups after atlas calibration, including live expressions, blocked drops, neighbour feedback, return-to-tray, Escape and animation opt-out. Native mouse selection/drag of Tulip updated the first level's counter and Undo restored it. The fresh Console then showed zero errors and the existing Unity AI account-service warning. A Windows player build and device-specific tests were not run. Current campaign placements are intentionally not persisted between app exits, as in the existing prototype.

Rollback copy: `C:/Users/ADMIN/Documents/ChatGPT/Hyper casual/garden-work/before-mia-chapter-20261115`.

---

# Minimal grass-garden UI — 15 November 2026

Implemented directly in `E:/UNITY/GardenPuzzle`, Unity 6000.4.7f1. The user chose one happy-plant progress bar with a count and unchanged worm influence rules.

- Built-in `image_gen` generated the continuous grass texture, transparent earthworm head and transparent leaf/star stickers. Final paths and exact prompts are listed in `../Art/README.md` and `../Art/GameplayPolish-prompts.json`.
- Removed filters, compass/waiting captions, plant-foot names, request portrait/eyebrow and redundant notebook rows/captions. Added the lighter requirement inset and happy progress/count. Only actual dragging reveals thin cell outlines; release/cancel removes them.
- Worm artwork uses rounded quadratic bends along the original edges. Core sources, authored levels, scenes, packages and ProjectSettings were not edited.
- Blink investigation measured all six closed-eye frames 12 source pixels above their waiting baselines. Runtime compensation uses the visible 221px frame height after excluding an 8px gutter; the fern's following-row pixels began at source y=222. Closed-eye happy expressions remain stable. Corrected cactus/sunflower drag sprites are preserved.
- Unity imported and compiled the runtime/Editor changes. `GameplayPolishChecks`: 13 groups passed, covering all eight levels, hidden/restored drag outlines, selected names, simplified panels, 5/5 confirmation gating, 16:9/4:3/ultrawide layouts and live blinking for all six species. Evidence: `../Art/GameplayPolish/Checks.txt` and PNG captures.
- `TerrainVisualChecks`: eight levels passed with continuous lawn, full water tile, rock without a terrain square and dark fertile soil. Evidence: `../Art/TerrainRefresh/Checks.txt`.
- `MenuChecks`: eight groups passed after starting from the home menu. One initial invocation from gameplay failed its existing home-menu precondition; a clean Play Mode startup and correctly initialized rerun passed without a product change. User preferences were restored.
- .NET CoreChecks: 25 passed, zero failed, including worm adjacency and solutions for all eight levels.
- Full Play Mode RuntimeChecks: 52 passed across eight levels, including placements, returns, completion gating, viewport fit and finite celebrations. Evidence: `RuntimeChecks.json`.
- Screenshots were visually inspected for the continuous lawn, thin drag grid, water/rock/fertile cells, rounded worm/head, legible Vietnamese copy, lighter request inset and 0/5–5/5 progress. Earlier gameplay GIFs predate this update.

Final native Editor verification: a mouse click opened level 08; dragging sunflower onto its sunny cell changed the progress from 0/5 to 1/5 and showed the satisfied requirement. Undo returned it to the tray and restored 0/5, with no cell outlines remaining. The fresh Console showed zero errors and the existing Unity AI account-service warning. Temporary render targets and the Console popup were closed; Unity remains in Play Mode on level 08 at 0/5. A Windows player build and device-specific checks were not run.

Rollback copy: `C:/Users/ADMIN/Documents/ChatGPT/Hyper casual/garden-work/before-grass-polish`.

---

# Generated garden gameplay refresh — 14 November 2026

The live Unity project now uses generated garden paper art and expressive plant sprites. The playable grid occupies the center; waiting plants stand on both sides, the request card sits lower left, and the spiral notebook sits lower right. No scene, rule, level-data or package changes were needed.

- Built-in image_gen produced the concept, backdrop, 6×5 transparent expression atlas and transparent soil tile. Exact prompts and production paths: `../Art/README.md` and `../Art/ImageGeneration-Prompts.json`.
- Unity imported and compiled all runtime and Editor changes. Final inspected Console: zero errors, with only the known Unity AI account-service connection warning.
- 25 CoreChecks passed; the full eight-level Play Mode suite passed 52 checks.
- New art/motion runner passed 11 groups: 16:9, 4:3 and ultrawide fit, blinking, dragged pose, happy/unhappy drop reactions, blocked drop preservation, neighbour feedback, right-side return, Escape and animation opt-out.
- Menu regression suite passed eight groups with the new plant renderer.
- Captures were visually reviewed for Vietnamese glyphs, labels, board size, notebook content, widest grid and plant placement. Looping GIF was encoded from 33 actual Unity-rendered frames and validated as 960×540 with infinite looping.
- Evidence: `../Art/GameplayPreview/Checks.txt`, `RuntimeChecks.json`, `MenuPreview/Checks.txt`, and `../Art/GardenGameplay-Motion-v1.gif`.

A Windows player build and device-specific tests were not run.

---

# Reference-inspired garden menu — 14 November 2026

Updated the live project at `E:/UNITY/GardenPuzzle` on Unity 6000.4.7f1.

- Full-screen cream halftone paper, large ink-purple Caprasimo title, mint active buttons and four vertically stacked home actions.
- Original vector props: watering can, seed packet, plant pot, hose and hand trowel. No reference-game artwork was copied into the project.
- Tilted settings notebook with four tabs: gameplay, video, sound and controls. Confirm persists and applies draft settings; Back discards unconfirmed changes; defaults remain a draft. Reset progress requires a separate in-game confirmation.
- Kept the existing game title and Vietnamese interface. Added bundled OFL-licensed Caprasimo and Itim fonts and license files.
- Existing gameplay uses the confirmed name-label, celebration, click-placement and drag-threshold options. Audio uses the existing generated effects and mute key. Fullscreen/windowed changes apply in a Windows player; frame limit applies in the Editor too.

Validation:

- Unity imported and compiled the changed runtime and Editor scripts.
- `MenuChecks.Run()`: eight groups passed. Checked 16:9 (1920×1080), 4:3 (1024×768), ultrawide (2560×1080), keyboard navigation, Escape, draft retention across tabs, cancel, confirmation, audio application, FPS dropdown, progress reset cancellation and board preservation. User settings were restored after testing.
- Captures in `MenuPreview/`: home/settings at three sizes, plus audio, controls, video, credits and help. Visually reviewed title, Vietnamese glyphs, props, notebook controls and help text.
- .NET CoreChecks: 25 passed, zero failed.
- Existing Play Mode RuntimeChecks: 52 passed across all eight levels, including drag placement/removal, completion gating, paper dock layout and finite celebrations.
- Fresh Play Mode startup and a second 52-check gameplay run passed with zero Console errors. Only the existing Unity AI account-service connection warning remained. A pointer click opened Settings successfully; Esc returned to the home menu. Temporary render targets were removed; Unity remains in Play Mode on the new menu.
- No scene, package, core rule, level-data or ProjectSettings edits were needed. Unity generated metadata for the new files.
- Backup of the changed existing files: `C:/Users/ADMIN/Documents/ChatGPT/Hyper casual/garden-work/before-menu-reference`.

A Windows player build and device-specific tests were not run. Display-mode behavior is implemented but needs a player build to exercise outside the Editor.

---

# Paper UI integration — 14 November 2026

Target: `E:/UNITY/GardenPuzzle`, Unity 6000.4.7f1.

Applied the four presentation assets from `GardenPuzzle_PaperUI_Update.unitypackage`, matching the prepared `GardenPuzzle-VisualRefresh` source: `GardenGame.cs`, `GardenGame.PaperUI.cs`, `GardenArt.cs`, and `Garden.uss`. Preserved existing GUIDs and added the prepared metadata for the new partial class.

The update adds the English game title, Vietnamese paper menu, pastel soil cells, lower-left requirement card, central plant tray, lower-right confirmation notebook, and a finite celebration when a planted character becomes satisfied.

The prepared `Editor/RuntimeChecks.cs` was integrated. Its Editor update loop originally read freshly rebuilt UI before layout had run, causing a false failure at the notebook positioning check. The runner now advances once per player frame; no gameplay rule was changed to accommodate validation.

## Executed validation

- Unity imported and compiled the runtime and Editor scripts successfully. Subsequent MCP commands compiled and executed against the updated project.
- `dotnet run --project E:/UNITY/GardenPuzzle/Tests/CoreChecks/CoreChecks.csproj --configuration Release`: 25 passed, 0 failed, including solution checks for all eight levels.
- `GardenPuzzle.Editor.RuntimeChecks.Run()` in Play Mode: 52 checks passed across eight levels. Covered drag placement, removing plants to the tray, solved-state completion, confirmation gating, requirement-card/notebook placement, and celebration start/stop. Full result: `RuntimeChecks.json`.
- Visually inspected captured UI at 1440×900 and 1024×768, including Vietnamese text. The 4:3 capture also passed a check that the dock fits within the panel.
- Final Console sample after the successful runtime suite: 0 errors, 1 warning from the existing Unity AI account service (`Account API did not become accessible within 30 seconds`). Earlier Import Package exceptions were present before this update; importing the prepared source files did not require that broken import window.
- Hash comparison confirmed that Core sources, all eight level definitions, scene files, existing metadata, ProjectSettings and Packages were preserved.
- Exited Play Mode, released temporary render textures, restored the previous Game View maximization state and original saved last-level value. No scene was saved during validation.

## Evidence and rollback

- `VisualRefresh/paper-menu-1440.png`
- `VisualRefresh/paper-level08-1440.png`
- `VisualRefresh/paper-level08-1024.png`
- Backup of original Assets, ProjectSettings and Packages: `C:/Users/ADMIN/Documents/ChatGPT/Hyper casual/garden-work/before-paper-update-20261114-225445.zip`.

Windows player build was not run. Layout and input on mobile devices or portrait Game View were not accepted by this desktop validation; narrow windows use the prepared scrollable canvas.
