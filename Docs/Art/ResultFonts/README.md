# Vietnamese result title fonts — 16 November 2026

The previous Caprasimo font lacks Vietnamese characters including Đ, ả and ã. The runtime result title and its shadow now use Baloo 2 ExtraBold, with a 4px outline so accents remain legible. The original English menu title retains Caprasimo.

Four options are rendered directly in Unity in `comparison.png`: A Baloo 2 ExtraBold, B Coiny, C Be Vietnam Pro ExtraBold, D Itim. `Coverage.json` records cmap checks for 113 characters, including all precomposed Vietnamese U+1EA0–U+1EF9 characters. All four candidates cover the complete tested set; Caprasimo does not.

Official sources (SIL Open Font License included alongside each font):

- Baloo 2: https://github.com/google/fonts/tree/main/ofl/baloo2 . The downloaded variable font was instantiated at weight 800 using fontTools; the resulting static TTF is used by Unity.
- Coiny: https://github.com/google/fonts/tree/main/ofl/coiny . Editor-only comparison asset.
- Be Vietnam Pro: https://github.com/google/fonts/tree/main/ofl/bevietnampro . Editor-only comparison asset, weight 800.
- Itim: existing runtime font, https://github.com/google/fonts/tree/main/ofl/itim .

Run **Garden Puzzle → Preview Vietnamese Result Fonts** in Play Mode to regenerate the comparison. The preview restores the original render target and removes its temporary UI. Current silver/gold result screenshots are in `../Scoring/`; the scoring suite passed all 13 groups after changing the title font, including three viewport sizes. No score, save format, scene or project setting changes were required. Windows player validation was not run.
