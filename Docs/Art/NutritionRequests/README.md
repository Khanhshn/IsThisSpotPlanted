# Mia nutrition request conversion — 18 November 2026

`Conversion.json` lists the eleven source-specific requirements converted from `worm` (minimum 3) and `near_fertilizer` (minimum 1). Per the user's choice, Lily's duplicated nutrient requests in levels 9 and 10 are merged to the maximum, leaving nine nutrient requests overall. Other plant requests, species, IDs and environment cells are unchanged.

Level 9 has 13 objectives; level 10 has 18. The exhaustive solver finds 9, 18, 30, 36, 24, 3, 14, 26, 23 and 1 perfect solutions across levels 1–10. Runtime nutrient rules accept any qualifying source, so a fertilizer cell or worm edge can meet a 3/3 request; diagonally adjacent fertilizer can meet 1/3. Smell avoidance remains source-specific.

Best scores now store their denominator at `GardenPuzzle.ProgressV2.ScoreTotal.<levelId>`. Missing denominators for legacy levels 9/10 default to 14/19. Reading a legacy best score rescales it to the current denominator, preserving none/silver/gold for these conversions; replay saves the new numerator/denominator together. This avoids promoting an old 18/19 silver result into 18/18 gold. Score/unlock keys are not deleted. Reset removes the score metadata too.

Core evidence: `../../AI/NutritionRequestCoreChecks.json` (43 passed). Unity screenshots and runtime reports are described in `../../AI/Validation.md`.
