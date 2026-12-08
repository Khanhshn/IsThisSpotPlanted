# Plant root contact correction — 16 November 2026

The legacy 1374×1145 atlas has 229px cells, with an 8px bottom gutter omitted by the renderer. Its sunflower and daisy happy frames place their visible feet 22 source pixels above their waiting frames. The old code compensated only the blink row, so happy/unhappy expressions floated above their unchanged shadows. The corrected cactus/sunflower drag sheet also has different transparent padding from the original atlas.

`AtlasMeasurements.json` records alpha-threshold-96 bounds, silhouette centers and the last visible foot pixels for all 30 legacy frames and both corrected drag frames. No raster assets were edited or regenerated.

`PlantArt` now aligns each old frame to the same normalized ground line as the Mia atlas, including the corrected drag sprites. Both atlas families scale and rotate around their visible root rather than the image center. Shadow scale responds to physical reaction lift rather than transparent frame padding. The short happy hop remains bounded and settles to the shared contact point.

Run **Garden Puzzle → Validate Plant Ground Contact** in Play Mode. The check reads the currently displayed source alpha pixels independently of the runtime alignment tables and transforms that contact point into panel coordinates. It covers all nine species in waiting/happy/unhappy states, drag/release, live blink/breathing and settled success/rejection reactions. All 32 groups passed; `all-species-standing.png` is the actual Unity-rendered comparison against ground lines. Temporary UI, render targets, panel scaling and CPU texture readbacks are restored or disposed after the run.

The existing polish blink check now measures actual contact rather than asserting the old hard-coded translation. Windows player validation was not run.
