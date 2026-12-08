using GardenPuzzle.Core;

namespace GardenPuzzle.Presentation
{
    public static class GardenCopy
    {
        public static string Requirement(LevelData level,RuleData rule)
        {
            string other=string.IsNullOrEmpty(rule.target)?"":level.FindPlant(rule.target).name;
            switch(rule.kind)
            {
                case "north":return "Tớ muốn ở hàng Bắc (trên cùng).";
                case "south":return "Tớ muốn ở hàng Nam (dưới cùng).";
                case "west":return "Tớ thích cột Tây (bên trái).";
                case "east":return "Tớ thích cột Đông (bên phải).";
                case "adjacent":return "Tớ muốn đứng cạnh "+other+".";
                case "far":return "Cách "+other+" ít nhất "+rule.minDistance+" bước nhé.";
                case "alone":return "Tớ không muốn có cây ở ô chung cạnh.";
                case "sun":return "Tớ cần một ô có nắng.";
                case "shade":return "Tớ muốn một ô có bóng mát.";
                case "worm":return "Ô của tớ phải chung cạnh với giun.";
                case "avoid_worm":return "Đừng để ô của tớ tiếp xúc đường giun.";
                case "near_water":return "Gần nước: tối đa "+rule.radius+" bước.";
                case "avoid_water":return "Ngoài vùng ẩm "+rule.radius+" bước nhé.";
                case "near_fertilizer":return "Gần phân bón: tối đa "+rule.radius+" bước.";
                case "nutrition":return "Tớ cần ít nhất "+rule.minNutrition+"/3 dinh dưỡng.";
                case "on_pad":return "Tớ muốn đứng trên một lá lily.";
                case "supports_plant":return "Tớ muốn đỡ một cây trên lá mình.";
                case "avoid_fertilizer":return "Tránh vùng mùi phân bón "+rule.radius+" bước.";
                default:return rule.kind;
            }
        }
        public static string LayerFor(RuleData rule)
        {
            switch(rule.kind)
            {
                case "near_water": case "avoid_water":return "Ẩm";
                case "near_fertilizer":case "nutrition":return "Dinh dưỡng";
                case "avoid_fertilizer":return "Mùi";
                case "sun":return "Nắng";
                case "shade":return "Bóng mát";
                case "worm":case "avoid_worm":return "Giun";
                default:return "Tất cả";
            }
        }
    }
}
