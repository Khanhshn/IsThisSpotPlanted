# Nutrition and clustered water previews — 17 November 2026

These PNGs were rendered by the actual game UI in Unity 6000.4.7f1 using an Editor-only scenario. `Levels.json` and all ten authored levels remain unchanged.

- `fertilizer-three-of-three.png`: Tulip is planted on dark fertilizer, receives 3/3 and satisfies a 2/3 minimum.
- `diagonal-one-of-three.png`: the diagonal neighbour receives 1/3 and does not satisfy a 2/3 minimum.
- `cluster-1920x1080.png`, `cluster-1024x768.png`, `cluster-2560x1080.png`: a joined 2×2 pond, a separate water tile and the compact selected-plant nutrition meter.
- `L-shaped-water.png`: connected L-shaped shoreline without internal edges or filling the missing tile.
- `diagonal-water-separated.png`: diagonal-only water remains separated by grass.

`Checks.txt` records 13 passing groups, including actual drag/drop, blocked water drops, optional requirements, scoring, minimum 1/2/3, physical source max-combination, rendered seam-pixel checks at three viewport sizes, drag-time border hiding and Escape cancellation. The runner restores the original campaign level, render target and background setting; it awards no campaign stars or scores. CPU readback images and temporary render targets are disposed after use.

Regenerate with **Garden Puzzle → Validate Nutrition And Water Clusters** in Play Mode. The new authoring field and rule contract are documented in `../../Mechanics-NutritionWater.md`.
