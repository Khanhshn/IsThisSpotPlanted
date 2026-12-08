using System;
using System.Collections.Generic;

namespace GardenPuzzle.Core
{
    public enum RequirementStatus { Waiting, Unsatisfied, Satisfied }

    public static class GardenRules
    {
        public static bool KnownKind(string kind)
        {
            switch (kind)
            {
                case "north": case "south": case "east": case "west": case "sun": case "shade":
                case "alone": case "adjacent": case "far": case "worm": case "avoid_worm":
                case "near_water": case "avoid_water": case "near_fertilizer": case "avoid_fertilizer": case "nutrition": case "on_pad": case "supports_plant": return true;
                default: return false;
            }
        }

        public static RequirementStatus Evaluate(LevelData level, IReadOnlyDictionary<string, Cell> positions, string plantId, RuleData rule)
        {
            if (!KnownKind(rule.kind)) throw new ArgumentException("Unknown rule: " + rule.kind);
            if (!positions.TryGetValue(plantId, out var here)) return RequirementStatus.Waiting;
            bool satisfied;
            switch (rule.kind)
            {
                case "north": satisfied = here.y == 0; break;
                case "south": satisfied = here.y == level.height - 1; break;
                case "west": satisfied = here.x == 0; break;
                case "east": satisfied = here.x == level.width - 1; break;
                case "sun": satisfied = LevelData.Has(level.sun, here); break;
                case "shade": satisfied = LevelData.Has(level.shade, here); break;
                case "worm": satisfied = TouchesWorm(level, here); break;
                case "avoid_worm": satisfied = !TouchesWorm(level, here); break;
                case "near_water": satisfied = Near(level.water, here, rule.radius); break;
                case "avoid_water": satisfied = !Near(level.water, here, rule.radius); break;
                case "near_fertilizer": satisfied = Near(level.fertilizer, here, rule.radius); break;
                case "avoid_fertilizer": satisfied = !Near(level.fertilizer, here, rule.radius); break;
                case "nutrition": satisfied = NutritionAt(level, here) >= rule.minNutrition; break;
                case "on_pad":
                    if (!level.IsWater(here)) return RequirementStatus.Unsatisfied;
                    return GardenState.FindAt(level, positions, here, true) == null ? RequirementStatus.Waiting : RequirementStatus.Satisfied;
                case "supports_plant":
                    return GardenState.FindAt(level, positions, here, false) == null ? RequirementStatus.Waiting : RequirementStatus.Satisfied;
                case "alone":
                    satisfied = true;
                    foreach (var other in positions)
                        if (other.Key != plantId && here.Distance(other.Value) == 1) { satisfied = false; break; }
                    break;
                case "adjacent": case "far":
                    if (!positions.TryGetValue(rule.target, out var target)) return RequirementStatus.Waiting;
                    satisfied = rule.kind == "adjacent" ? here.Distance(target) == 1 : here.Distance(target) >= rule.minDistance;
                    break;
                default: throw new ArgumentException("Unsupported rule.");
            }
            return satisfied ? RequirementStatus.Satisfied : RequirementStatus.Unsatisfied;
        }

        public static bool Near(Cell[] sources, Cell cell, int radius)
        {
            foreach (var source in sources) if (source.Distance(cell) <= radius) return true;
            return false;
        }

        public static int NutritionAt(LevelData level, Cell cell)
        {
            if (!level.IsPlantable(cell)) return 0;
            if (LevelData.Has(level.fertilizer, cell) || TouchesWorm(level, cell)) return 3;
            foreach (var source in level.fertilizer)
                if (Math.Max(Math.Abs(source.x-cell.x), Math.Abs(source.y-cell.y)) == 1) return 1;
            return 0;
        }

        public static bool TouchesWorm(LevelData level, Cell cell)
        {
            foreach (var edge in level.worms)
            {
                if (edge.a.x == edge.b.x)
                {
                    int y = Math.Min(edge.a.y, edge.b.y);
                    if (cell.y == y && (cell.x == edge.a.x - 1 || cell.x == edge.a.x)) return true;
                }
                else
                {
                    int x = Math.Min(edge.a.x, edge.b.x);
                    if (cell.x == x && (cell.y == edge.a.y - 1 || cell.y == edge.a.y)) return true;
                }
            }
            return false;
        }

        public static bool PlantHappy(LevelData level, IReadOnlyDictionary<string, Cell> positions, PlantData plant)
        {
            if (!positions.ContainsKey(plant.id)) return false;
            foreach (var rule in plant.rules)
                if (Evaluate(level, positions, plant.id, rule) != RequirementStatus.Satisfied) return false;
            return true;
        }
    }
}
