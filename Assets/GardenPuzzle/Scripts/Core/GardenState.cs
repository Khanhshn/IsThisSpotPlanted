using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace GardenPuzzle.Core
{
    public enum LevelRating { None, Silver, Gold }

    public sealed class GardenState
    {
        private readonly Dictionary<string, Cell> positions = new Dictionary<string, Cell>();
        private readonly Stack<Dictionary<string, Cell>> history = new Stack<Dictionary<string, Cell>>();
        public LevelData Level { get; }
        public IReadOnlyDictionary<string, Cell> Positions { get; }
        public bool CanUndo => history.Count > 0;
        public int HappyCount
        {
            get { int count = 0; foreach (var plant in Level.plants) if (GardenRules.PlantHappy(Level, positions, plant)) count++; return count; }
        }
        public bool IsComplete => positions.Count == Level.plants.Length && HappyCount == Level.plants.Length;
        public int TotalRequirements => Level.RequirementCount;
        public int SatisfiedRequirements
        {
            get
            {
                int count=0;
                foreach(var plant in Level.plants)
                {
                    // A requirement-free plant still contributes one planting objective.
                    if(plant.rules.Length==0){if(positions.ContainsKey(plant.id))count++;continue;}
                    foreach(var rule in plant.rules)
                        if(GardenRules.Evaluate(Level,positions,plant.id,rule)==RequirementStatus.Satisfied)count++;
                }
                return count;
            }
        }
        public int SilverThreshold => (TotalRequirements+2)/3;
        public LevelRating Rating => Rate(SatisfiedRequirements,TotalRequirements);
        public bool CanPass => Rating!=LevelRating.None;
        public static LevelRating Rate(int satisfied,int total)
        {
            if(total<=0)return LevelRating.None;
            if(satisfied>=total)return LevelRating.Gold;
            return satisfied*3>=total?LevelRating.Silver:LevelRating.None;
        }
        public static int RebaseScore(int score,int oldTotal,int total)
        {
            if(oldTotal<=0||total<=0)return 0;
            score=Math.Max(0,Math.Min(score,oldTotal));
            if(score==oldTotal)return total;
            int rebased=score*total/oldTotal;
            if(Rate(score,oldTotal)==LevelRating.Silver&&total>1)
                rebased=Math.Max((total+2)/3,Math.Min(total-1,rebased));
            return rebased;
        }
        public GardenState(LevelData level)
        {
            level.Validate(); Level = level;
            Positions = new ReadOnlyDictionary<string, Cell>(positions);
        }
        public string At(Cell cell) => FindAt(Level, positions, cell, false);
        public string PadAt(Cell cell) => FindAt(Level, positions, cell, true);

        internal static string FindAt(LevelData level, IReadOnlyDictionary<string, Cell> layout, Cell cell, bool pad)
        {
            foreach (var plant in level.plants)
                if (plant.IsPad == pad && layout.TryGetValue(plant.id, out var at) && at.Equals(cell)) return plant.id;
            return null;
        }

        public bool CanPlace(string plantId, Cell cell)
        {
            var plant = Level.FindPlant(plantId);
            if (plant == null || !Level.Contains(cell)) return false;
            if (positions.TryGetValue(plantId, out var previous) && previous.Equals(cell)) return true;

            if (!Level.IsWater(cell)) return !plant.NeedsWater && Level.IsPlantable(cell);
            string pad = PadAt(cell);
            if (plant.IsPad) return pad == null && At(cell) == null;
            return plant.NeedsWater ? pad == null : pad != null;
        }
        public bool Place(string plantId, Cell cell)
        {
            if (!CanPlace(plantId, cell)) return false;
            bool wasPlaced = positions.TryGetValue(plantId, out var previous);
            if (wasPlaced && previous.Equals(cell)) return false;
            history.Push(new Dictionary<string, Cell>(positions));
            if (Level.FindPlant(plantId).IsPad)
            {
                string passenger = wasPlaced ? At(previous) : null;
                if (passenger != null) positions[passenger] = cell;
                positions[plantId] = cell;
                return true;
            }
            var occupant = At(cell);
            if (occupant != null)
            {
                if (wasPlaced) positions[occupant] = previous;
                else positions.Remove(occupant); // A plant dragged from the tray swaps its tray place with the occupant.
            }
            positions[plantId] = cell;
            return true;
        }
        public bool Remove(string plantId)
        {
            if (!positions.TryGetValue(plantId, out var at)) return false;
            history.Push(new Dictionary<string, Cell>(positions));
            if (Level.FindPlant(plantId).IsPad)
            {
                string passenger = At(at);
                if (passenger != null) positions.Remove(passenger);
            }
            return positions.Remove(plantId);
        }
        public bool Undo()
        {
            if (history.Count == 0) return false;
            var previous = history.Pop(); positions.Clear();
            foreach (var item in previous) positions.Add(item.Key, item.Value);
            return true;
        }
        public bool Reset()
        {
            if (positions.Count == 0) return false;
            history.Push(new Dictionary<string, Cell>(positions)); positions.Clear(); return true;
        }
    }

    public static class GardenSolver
    {
        public static int CountSolutions(LevelData level, out Dictionary<string, Cell> first, int limit = int.MaxValue)
        {
            level.Validate();
            var candidates = new Dictionary<string, List<Cell>>();
            var partial = new Dictionary<string, Cell>();
            bool hasPads = Array.Exists(level.plants, plant => plant.IsPad);
            foreach (var plant in level.plants)
            {
                var cells = new List<Cell>();
                for (int y = 0; y < level.height; y++) for (int x = 0; x < level.width; x++)
                {
                    var cell = new Cell(x, y);
                    bool water = level.IsWater(cell);
                    if (plant.NeedsWater ? !water : !level.IsPlantable(cell) && !(water && hasPads)) continue;
                    partial[plant.id] = cell;
                    bool possible = true;
                    foreach (var rule in plant.rules)
                        if (GardenRules.Evaluate(level, partial, plant.id, rule) == RequirementStatus.Unsatisfied) { possible = false; break; }
                    if (possible) cells.Add(cell);
                    partial.Clear();
                }
                candidates.Add(plant.id, cells);
            }
            var order = new List<PlantData>(level.plants);
            order.Sort((a,b) => a.IsPad == b.IsPad ? candidates[a.id].Count.CompareTo(candidates[b.id].Count) : a.IsPad ? -1 : 1);
            var pads = new HashSet<Cell>();
            var occupied = new HashSet<Cell>();
            Dictionary<string, Cell> solution = null;
            int count = 0;
            Action<int> search = null;
            search = depth =>
            {
                if (count >= limit) return;
                if (depth == order.Count)
                {
                    foreach (var completePlant in level.plants) if (!GardenRules.PlantHappy(level, partial, completePlant)) return;
                    count++; if (solution == null) solution = new Dictionary<string, Cell>(partial); return;
                }
                var plant = order[depth];
                var plantId = plant.id;
                foreach (var cell in candidates[plantId])
                {
                    if (!plant.IsPad && (occupied.Contains(cell) || (level.IsWater(cell) && plant.NeedsWater == pads.Contains(cell)))) continue;
                    var footprint = plant.IsPad ? pads : occupied;
                    if (!footprint.Add(cell)) continue;
                    partial[plantId] = cell;
                    bool possible = true;
                    foreach (var placed in order)
                    {
                        if (!partial.ContainsKey(placed.id)) continue;
                        foreach (var rule in placed.rules)
                            if (GardenRules.Evaluate(level, partial, placed.id, rule) == RequirementStatus.Unsatisfied) { possible = false; break; }
                        if (!possible) break;
                    }
                    if (possible) search(depth + 1);
                    partial.Remove(plantId);
                    footprint.Remove(cell);
                    if (count >= limit) break;
                }
            };
            search(0); first = solution; return count;
        }
    }
}
