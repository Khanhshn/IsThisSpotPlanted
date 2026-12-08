using System;
using System.Collections.Generic;

namespace GardenPuzzle.Core
{
    [Serializable]
    public struct Cell : IEquatable<Cell>
    {
        public int x;
        public int y;
        public Cell(int x, int y) { this.x = x; this.y = y; }
        public bool Equals(Cell other) => x == other.x && y == other.y;
        public override bool Equals(object obj) => obj is Cell other && Equals(other);
        public override int GetHashCode() => (x * 397) ^ y;
        public int Distance(Cell other) => Math.Abs(x - other.x) + Math.Abs(y - other.y);
        public override string ToString() => $"{(char)('A' + x)}{y + 1}";
    }

    [Serializable] public sealed class RuleData
    {
        public string kind;
        public string target;
        public int radius;
        public int minDistance;
        public int minNutrition;
    }

    [Serializable] public sealed class PlantData
    {
        public string id;
        public string name;
        public string species;
        public string accessory;
        public string habitat;
        public string quote;
        public RuleData[] rules = Array.Empty<RuleData>();

        public bool IsPad => habitat == "pad";
        public bool NeedsWater => habitat == "water" || IsPad;
    }

    [Serializable] public sealed class WormEdge { public Cell a; public Cell b; }
    [Serializable] public sealed class ChapterData
    {
        public string id;
        public string title;
        public string mapArt;
        public string backdropArt;
    }
    [Serializable] public sealed class LevelCatalog
    {
        public ChapterData[] chapters = Array.Empty<ChapterData>();
        public LevelData[] levels;

        public List<int> ChapterLevels(string chapterId)
        {
            var result=new List<int>();
            for(int i=0;i<levels.Length;i++)if(levels[i]!=null&&levels[i].chapterId==chapterId)result.Add(i);
            return result;
        }
        public int ChapterIndex(int levelIndex)
        {
            for(int i=0;i<chapters.Length;i++)if(chapters[i].id==levels[levelIndex].chapterId)return i;
            throw new ArgumentException("Level has no chapter.");
        }
        public void Validate()
        {
            if(chapters==null||chapters.Length==0||levels==null||levels.Length==0)
                throw new ArgumentException("The chapter catalog is empty.");
            var chapterIds=new HashSet<string>();var levelIds=new HashSet<string>();int first=0;
            foreach(var chapter in chapters)
            {
                if(chapter==null||string.IsNullOrEmpty(chapter.id)||!chapterIds.Add(chapter.id)||string.IsNullOrEmpty(chapter.title)||string.IsNullOrEmpty(chapter.mapArt))
                    throw new ArgumentException("Invalid or duplicate chapter.");
                var indices=ChapterLevels(chapter.id);
                if(indices.Count!=10)throw new ArgumentException("Each chapter must contain exactly ten levels.");
                foreach(int index in indices)if(index!=first++)throw new ArgumentException("Chapter levels must be contiguous and ordered.");
            }
            foreach(var level in levels)
            {
                if(level==null||string.IsNullOrEmpty(level.id)||!levelIds.Add(level.id)||!chapterIds.Contains(level.chapterId))
                    throw new ArgumentException("Invalid level ID or chapter reference.");
                level.Validate();
            }
        }
    }

    [Serializable] public sealed class LevelData
    {
        public string id;
        public string chapterId;
        public string title;
        public string introduction;
        public int width;
        public int height;
        public PlantData[] plants = Array.Empty<PlantData>();
        public Cell[] water = Array.Empty<Cell>();
        public Cell[] fertilizer = Array.Empty<Cell>();
        public Cell[] rocks = Array.Empty<Cell>();
        public Cell[] sun = Array.Empty<Cell>();
        public Cell[] shade = Array.Empty<Cell>();
        public WormEdge[] worms = Array.Empty<WormEdge>();

        public int RequirementCount
        {
            get {int total=0;foreach(var plant in plants)total+=Math.Max(1,plant.rules.Length);return total;}
        }

        public bool Contains(Cell cell) => cell.x >= 0 && cell.y >= 0 && cell.x < width && cell.y < height;
        public bool IsPlantable(Cell cell) => Contains(cell) && !Has(water, cell) && !Has(rocks, cell);
        public bool IsWater(Cell cell) => Has(water, cell);
        public PlantData FindPlant(string id)
        {
            foreach (var plant in plants) if (plant.id == id) return plant;
            return null;
        }
        public static bool Has(Cell[] cells, Cell value) => Array.IndexOf(cells, value) >= 0;

        public void Validate()
        {
            if (width < 1 || height < 1 || width > 12 || height > 12) throw new ArgumentException("Invalid board dimensions.");
            if (plants == null || water == null || fertilizer == null || rocks == null || sun == null || shade == null || worms == null)
                throw new ArgumentException("Level arrays must not be null.");
            var ids = new HashSet<string>();
            foreach (var plant in plants)
            {
                if (plant == null || string.IsNullOrEmpty(plant.id) || !ids.Add(plant.id) || plant.rules == null)
                    throw new ArgumentException("Invalid or duplicate plant ID.");
                if (!string.IsNullOrEmpty(plant.habitat) && plant.habitat != "water" && plant.habitat != "pad")
                    throw new ArgumentException("Unknown plant habitat.");
            }
            var blocked = new HashSet<Cell>();
            foreach (var group in new[] { water, fertilizer, rocks })
                foreach (var cell in group)
                    if (!Contains(cell) || !blocked.Add(cell)) throw new ArgumentException("Invalid or overlapping environment cells.");
            foreach (var group in new[] { sun, shade })
                foreach (var cell in group) if (!IsPlantable(cell)) throw new ArgumentException("Environment tags must be on plantable cells.");
            foreach (var cell in sun) if (Has(shade, cell)) throw new ArgumentException("Sun and shade overlap.");
            int aquatic = Array.FindAll(plants, plant => plant.NeedsWater).Length;
            int pads = Array.FindAll(plants, plant => plant.IsPad).Length;
            if (aquatic > water.Length || plants.Length - aquatic > width * height - water.Length - rocks.Length + pads)
                throw new ArgumentException("More plants than available habitat.");
            foreach (var plant in plants)
                foreach (var rule in plant.rules)
                {
                    if (rule == null || !GardenRules.KnownKind(rule.kind)) throw new ArgumentException("Unknown requirement.");
                    if ((rule.kind == "adjacent" || rule.kind == "far") && (rule.target == plant.id || !ids.Contains(rule.target)))
                        throw new ArgumentException("Invalid requirement target.");
                    if (rule.radius < 0 || rule.minDistance < 0) throw new ArgumentException("Negative distance.");
                    if (rule.kind == "nutrition" && (rule.minNutrition < 1 || rule.minNutrition > 3))
                        throw new ArgumentException("Nutrition requirements must be between 1 and 3.");
                    if ((rule.kind == "on_pad" && plant.NeedsWater) || (rule.kind == "supports_plant" && !plant.IsPad))
                        throw new ArgumentException("Lily pad requirement does not match the plant habitat.");
                }
            foreach (var edge in worms)
                if (edge == null || edge.a.Distance(edge.b) != 1 || !ValidVertex(edge.a) || !ValidVertex(edge.b))
                    throw new ArgumentException("Worm segments must be unit grid edges.");
        }
        private bool ValidVertex(Cell cell) => cell.x >= 0 && cell.y >= 0 && cell.x <= width && cell.y <= height;
    }
}
