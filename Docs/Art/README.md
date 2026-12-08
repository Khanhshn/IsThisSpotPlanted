# Garden gameplay art and motion

Nutrition and connected water (17 November 2026): `NutritionWater/` contains Unity captures of a planted fertile tile supplying 3/3, a diagonal neighbour supplying 1/3, and horizontal/vertical/2×2/L-shaped water without internal shores. Water now uses live Painter2D shapes and paper-like speckles/ripples; the generated dark fertile soil stays underneath planted characters. The selected plant's header contains a three-pip nutrition meter. No new bitmap generation was required. The campaign JSON is unchanged; the clustered-water/request examples are an Editor-only test scenario. See `../Mechanics-NutritionWater.md`.

Plant root contact was corrected for all legacy species on 16 November 2026. Waiting, blink, drag, happy and unhappy frame padding is calibrated against the Mia atlas's ground line; motion now pivots at the visible root. `PlantGrounding/all-species-standing.png` compares all nine species on grass, and `PlantGrounding/README.md` documents the measurements and 32 checks. No raster asset regeneration was needed.

Vietnamese result headings now use **Baloo 2 ExtraBold**, replacing Caprasimo, which lacked Vietnamese glyphs. Four Unity-rendered alternatives are available in `ResultFonts/comparison.png`; font sources, coverage checks and licenses are documented in `ResultFonts/README.md`. The current `Scoring/` screenshots use the corrected default.

## Requirement scoring and silver/gold results — 16 November 2026

Current Unity captures: `E:/UNITY/GardenPuzzle/Docs/Art/Scoring/`. Silver and gold result screens include the earned score, green ribbon, a large star, Vietnamese completion title and navigation buttons, over a warm translucent wash of the garden. These screens fit 1920×1080, 1024×768 and 2560×1080. The background wash does not use a blur shader.

`GardenRatingArt.cs` draws the silver/gold stars, outlines, offset shadows, highlights and gold rays in Painter2D, matching the existing interactive illustration system. The ribbon reuses the generated leaf sticker. No additional bitmap generation was needed. Map nodes show the best saved star; the notebook counts individual fulfilled requirements and marks the one-third passing threshold. This supersedes the happy-plant counter described in historical sections below. Evidence: `Scoring/Checks.txt` (13 groups).

## Chương 1 — Khu vườn của Mia — 15 November 2026

The live game now has one folded-paper chapter map with ten interactive level nodes, sequential locks, completion stickers, chapter paging and a return-to-map ending. Only the five confirmed chapter species appear in these ten redesigned levels. The finale contains two independently identified sunflowers, three daisies, a tulip, a white trumpet lily and a bougainvillea.

New project assets, generated with the built-in `image_gen` tool:

- Flower atlas: `E:/UNITY/GardenPuzzle/Assets/GardenPuzzle/Resources/Garden/Art/MiaFlowers-v1.png` (971×1619, three columns by five rows; tulip, lily, bougainvillea; waiting, blink, dragged, happy, unhappy).
- Chapter illustration: `E:/UNITY/GardenPuzzle/Assets/GardenPuzzle/Resources/Garden/Art/MiaGardenMap-v1.png` (transparent garden objects). The folded sheet, winding route, locks and numbered buttons are live UI/Painter2D elements.
- Exact generation/edit prompt set: `E:/UNITY/GardenPuzzle/Docs/Art/MiaChapter-Prompts.json`.
- Current Unity captures and chapter checks: `E:/UNITY/GardenPuzzle/Docs/Art/MiaChapter/`.
- Level design and independently counted solutions: `E:/UNITY/GardenPuzzle/Docs/Chapter1-Mia.md`.

The new atlas's per-frame centers and foot baselines were measured from its alpha silhouettes; runtime offsets align every expression before idle/drag/reaction transforms are applied. No bitmap post-processing was used. Repeated species keep distinct plant IDs, names and request targets; small number badges identify them without restoring the removed foot labels. Waiting trays tighten for seven/eight plants to keep every character clear of the panels.

The campaign saves to ProgressV2 while retaining the earlier prototype's ProgressV1 keys. Existing art below is still retained for the original renderer and historical previews, but cactus, fern, strawberry and lavender are absent from chapter 1.

## Minimal grass garden — 15 November 2026

Current art was generated with the built-in `image_gen` tool and copied into the Unity project:

- Grass lawn: `E:/UNITY/GardenPuzzle/Assets/GardenPuzzle/Resources/Garden/Art/GrassLawn-v3.png`
- Transparent earthworm head: `E:/UNITY/GardenPuzzle/Assets/GardenPuzzle/Resources/Garden/Art/WormHead-v1.png`
- Transparent leaf/star sticker strip: `E:/UNITY/GardenPuzzle/Assets/GardenPuzzle/Resources/Garden/Art/ProgressStickers-v1.png`
- Exact final prompt set: `E:/UNITY/GardenPuzzle/Docs/Art/GameplayPolish-prompts.json`
- Unity screenshots and validation: `E:/UNITY/GardenPuzzle/Docs/Art/GameplayPolish/`

The wooden bed now contains a continuous green lawn. The per-cell grass layer only supplies subtle sun/shade tinting. Cells have no visible outline at rest, including selected cells; a one-pixel outline appears during actual dragging and clears on release or cancellation. Water remains a full blue tile, the rock has no terrain square, and fertile soil stays dark brown.

Removed filters, waiting captions, compass, plant-foot names, requirement portrait/eyebrow and notebook captions/count rows. Only the selected plant's name appears in the requirement card, whose list has a lighter green inset. Confirmation uses one happy-plant progress bar with a count and the generated stickers. Its gate still requires all plants to be happy. The obsolete name-label setting was removed from the menu.

`WormArt.cs` follows the original logical worm edges with rounded quadratic bends, segmented pink strokes and the generated friendly head. Rules and level data are unchanged. `PlantArt` compensates the blink row's measured 12-pixel vertical mismatch and excludes an eight-pixel bottom gutter containing fern pixels from the following row. Happy faces already have closed eyes, so they keep their stable expression. The corrected sunflower/cactus drag pupils remain in use.

Earlier screenshots/GIFs below predate this minimal UI update.

Validation: 13 gameplay-polish groups, eight terrain groups, eight menu groups, all 52 Play Mode gameplay checks and 25 .NET CoreChecks passed. Native mouse drag/Undo was also verified on level 08, including progress 0/5 → 1/5 → 0/5. Final Console: zero errors, existing Unity AI account-service warning only. The current idle/drag/completion captures are in `GameplayPolish/`; Windows player and device tests were not run.

## Terrain refresh — 15 November 2026

Generated with the built-in imagegen tool and integrated into the live game:

- Grassy soil: `E:/UNITY/GardenPuzzle/Assets/GardenPuzzle/Resources/Garden/Art/SoilGrass-v2.png`
- Full water cell: `E:/UNITY/GardenPuzzle/Assets/GardenPuzzle/Resources/Garden/Art/WaterTile-v2.png`
- Dark fertile soil: `E:/UNITY/GardenPuzzle/Assets/GardenPuzzle/Resources/Garden/Art/FertileSoil-v2.png`
- Exact prompts: `E:/UNITY/GardenPuzzle/Docs/Art/TerrainRefresh-Prompts.json`
- Current screenshot: `E:/UNITY/GardenPuzzle/Docs/Art/TerrainRefresh/level-08.png`

Removed the two below-bed instruction lines and the rock/water/fertilizer cell labels. Filter buttons and plant requirements remain available. Rocks have their own artwork and transparent cell background with no soil tile underneath; water and fertilizer each use a full square texture, without the old puddle or fertilizer-pile icons. Sun/shade tints apply only to plantable soil so terrain types keep their distinctive colors. Grass tufts retain their upright orientation.

Unity compiled successfully. `Garden Puzzle > Validate Terrain Tiles` passed all eight levels in Play Mode and captured levels 01 and 08. Report: `TerrainRefresh/Checks.txt`. All 25 CoreChecks passed. Visual inspection confirmed removed text, grassy tiles, a full water square, bare rock and dark fertile earth. No level data, rules, scene or package changes were needed. Windows player build was not run.

## Drag-eye correction — 15 November 2026

The cactus and sunflower drag sprites had a duplicate dark pupil in the right-hand eyeball. The built-in imagegen edit corrected those two sprites in `E:/UNITY/GardenPuzzle/Assets/GardenPuzzle/Resources/Garden/Art/PlantDragEyes-v2.png`. Exact edit prompt: `E:/UNITY/GardenPuzzle/Docs/Art/DragEyeFix-Prompt.txt`.

The runtime uses this two-cell strip only for those two dragged poses; waiting, blink, happy, unhappy and the other four species continue to use the original atlas. Unity batch compilation and `ValidateDragEyeFix` passed, checking both corrected selections, daisy compatibility and return to the original atlas on release. Report: `GameplayPreview/DragEyeFixChecks.txt`. The earlier gameplay GIF below predates this correction. Interactive Play Mode was not rerun for this image-only fix.

Created with the built-in `image_gen` tool, using the user's screenshots and the original garden concept as visual references. The supplied YouTube video was accessible in Chrome through computer-use; gameplay around 3:22–3:48 was observed for the printed-paper presentation, expressive character feedback and drag selection.

## Deliverables

- Concept: `E:/UNITY/GardenPuzzle/Docs/Art/GardenGameplay-Concept-v1.png`
- Runtime backdrop: `E:/UNITY/GardenPuzzle/Assets/GardenPuzzle/Resources/Garden/Art/GardenBackdrop-v1.png`
- Transparent plant atlas: `E:/UNITY/GardenPuzzle/Assets/GardenPuzzle/Resources/Garden/Art/PlantExpressions-v1.png`
- Transparent soil tile: `E:/UNITY/GardenPuzzle/Assets/GardenPuzzle/Resources/Garden/Art/SoilTile-v1.png`
- Exact generation prompts: `E:/UNITY/GardenPuzzle/Docs/Art/ImageGeneration-Prompts.json`
- Captured gameplay screen: `E:/UNITY/GardenPuzzle/Docs/Art/GameplayPreview/gameplay-1920x1080.png`
- Looping preview captured from Unity: `E:/UNITY/GardenPuzzle/Docs/Art/GardenGameplay-Motion-v1.gif` (960×540, 33 frames; waiting → dragging → unhappy → happy).

## Atlas layout and behavior

The atlas is 1374×1145: six columns and five rows, with 229×229 cells. Columns: cactus (`gai`), sunflower (`duong`), daisy (`cuc`), fern (`xi`), strawberry (`dau`), lavender (`oai`). Rows: waiting, blink, dragged, happy, unhappy. It retains genuine transparent alpha; no background removal step was needed.

`PlantArt` selects the appropriate frame and animates its body, shadow and reaction cue. Waiting plants sway, breathe and blink on an unscaled clock. A dragged plant lifts, stretches and tilts with horizontal pointer motion. Correct placement produces one short happy bounce; unsatisfied placement produces one short shake and keeps the unhappy expression. Invalid drops restore the source with rejection feedback. Newly unsatisfied neighbours also react.

Both side waiting areas accept plants returned from the bed. The source dims while being dragged; release, Escape and pointer-capture cancellation restore it. Settings → Trò chơi → Hoạt ảnh cây disables continuous motion and reactions.

## Verification and regeneration

- CoreChecks: 25 passed.
- Existing Play Mode gameplay suite: 52 passed across eight levels.
- New `Garden Puzzle > Validate Garden Art And Motion`: 11 groups passed, including 1920×1080, 1024×768 and 2560×1080 layouts, all four motion states, blink, blocked drops, neighbour feedback, return to the right tray, Escape and animation opt-out. Evidence: `GameplayPreview/Checks.txt` and captures.
- Existing menu suite: eight groups passed after the gameplay update.
- Final Console inspection: zero errors; the pre-existing Unity AI account-service connection warning remained.

No scene, package, core rule, level data or ProjectSettings edits were required. The fixed 1600×900 authored stage scales as a whole to fit the viewport, while the generated backdrop covers it. A Windows player build and device tests were not run.

Rollback copy of changed existing presentation files: `C:/Users/ADMIN/Documents/ChatGPT/Hyper casual/garden-work/before-gameplay-art`.
