using System;
using System.Collections.Generic;
using GardenPuzzle.Core;

namespace GardenPuzzle.Validation
{
    public static class DomainChecks
    {
        public static List<string> Run(LevelCatalog catalog)
        {
            var passed=new List<string>();
            Action<string,Action> check=(name,body)=> {try {body();passed.Add(name);}catch(Exception error){throw new InvalidOperationException(name+": "+error.Message,error);}};
            check("Orthogonal adjacency",()=>
            {
                var L=Basic();var P=new Dictionary<string,Cell>{{"a",new Cell(0,0)},{"b",new Cell(1,0)}};
                Assert(Status(L,P,"a","adjacent","b")==RequirementStatus.Satisfied);
                P["b"]=new Cell(1,1);Assert(Status(L,P,"a","adjacent","b")==RequirementStatus.Unsatisfied);
            });
            check("Alone ignores diagonal but reacts to neighbours",()=>
            {
                var L=Basic();var P=new Dictionary<string,Cell>{{"a",new Cell(0,0)},{"b",new Cell(1,1)}};
                Assert(Status(L,P,"a","alone")==RequirementStatus.Satisfied);P["b"]=new Cell(0,1);
                Assert(Status(L,P,"a","alone")==RequirementStatus.Unsatisfied);
            });
            check("Direction is distinct from sunlight",()=>
            {
                var L=Basic();L.sun=new[]{new Cell(2,2)};var P=new Dictionary<string,Cell>{{"a",new Cell(0,0)}};
                Assert(Status(L,P,"a","north")==RequirementStatus.Satisfied);Assert(Status(L,P,"a","sun")==RequirementStatus.Unsatisfied);
                P["a"]=new Cell(2,2);Assert(Status(L,P,"a","sun")==RequirementStatus.Satisfied);Assert(Status(L,P,"a","north")==RequirementStatus.Unsatisfied);
            });
            check("Manhattan radius is not pathfinding",()=>
            {
                var L=Basic();L.water=new[]{new Cell(0,1)};L.rocks=new[]{new Cell(1,1)};
                Assert(GardenRules.Near(L.water,new Cell(2,1),2));Assert(!GardenRules.Near(L.water,new Cell(1,0),1));
            });
            check("Worm affects its two adjoining cells, not corner contacts",()=>
            {
                var L=Basic();L.worms=new[]{new WormEdge{a=new Cell(1,0),b=new Cell(1,1)}};
                Assert(GardenRules.TouchesWorm(L,new Cell(0,0)));Assert(GardenRules.TouchesWorm(L,new Cell(1,0)));
                Assert(!GardenRules.TouchesWorm(L,new Cell(0,1)));Assert(!GardenRules.TouchesWorm(L,new Cell(2,0)));
            });
            check("Worm on outer border affects one inside cell",()=>
            {
                var L=Basic();L.worms=new[]{new WormEdge{a=new Cell(0,0),b=new Cell(1,0)}};
                Assert(GardenRules.TouchesWorm(L,new Cell(0,0)));Assert(!GardenRules.TouchesWorm(L,new Cell(1,0)));
            });
            check("Nutrition and smell have different ranges",()=>
            {
                var source=new[]{new Cell(0,1)};var here=new Cell(1,0);
                Assert(!GardenRules.Near(source,here,1));Assert(GardenRules.Near(source,here,2));
            });
            check("Missing source or target remains waiting",()=>
            {
                var L=Basic();var P=new Dictionary<string,Cell>();
                Assert(Status(L,P,"a","north")==RequirementStatus.Waiting);P["a"]=new Cell(0,0);
                Assert(Status(L,P,"a","adjacent","b")==RequirementStatus.Waiting);
            });
            check("Swap and undo restore both plants",()=>
            {
                var S=new GardenState(Basic());S.Place("a",new Cell(0,0));S.Place("b",new Cell(2,2));
                S.Place("a",new Cell(2,2));Assert(S.Positions["b"].Equals(new Cell(0,0)));S.Undo();
                Assert(S.Positions["a"].Equals(new Cell(0,0))&&S.Positions["b"].Equals(new Cell(2,2)));
            });
            check("Tray-to-occupied swap returns the occupant to tray",()=>
            {
                var S=new GardenState(Basic());S.Place("b",new Cell(1,1));S.Place("a",new Cell(1,1));
                Assert(!S.Positions.ContainsKey("b"));S.Undo();Assert(!S.Positions.ContainsKey("a")&&S.At(new Cell(1,1))=="b");
            });
            check("Invalid drop does not create undo history",()=>
            {
                var S=new GardenState(Basic());Assert(!S.Place("a",new Cell(-1,0))&&!S.CanUndo);
                Assert(!S.Place("missing",new Cell(0,0))&&!S.CanUndo);
            });
            check("Blocked cells reject placement",()=>
            {
                var L=Basic();L.water=new[]{new Cell(1,1)};var S=new GardenState(L);Assert(!S.Place("a",new Cell(1,1)));
            });
            check("Fertilizer supports planting, swapping, undo and full-board capacity",()=>
            {
                var L=Basic();L.fertilizer=new[]{new Cell(1,1)};var S=new GardenState(L);
                Assert(S.Place("a",new Cell(1,1)));Assert(S.Place("b",new Cell(1,1))&&S.At(new Cell(1,1))=="b");
                S.Undo();Assert(S.At(new Cell(1,1))=="a");
                var one=new LevelData{width=1,height=1,fertilizer=new[]{new Cell(0,0)},plants=new[]{new PlantData{id="a"}}};one.Validate();
                one.sun=new[]{new Cell(0,0)};one.Validate();
                one.water=new[]{new Cell(0,0)};Throws(()=>one.Validate());
            });
            check("Nutrition is three on fertilizer, one on all eight neighbours, and zero elsewhere",()=>
            {
                var L=Basic();L.width=L.height=5;L.fertilizer=new[]{new Cell(2,2)};
                Assert(GardenRules.NutritionAt(L,new Cell(2,2))==3);
                for(int y=1;y<=3;y++)for(int x=1;x<=3;x++)if(x!=2||y!=2)Assert(GardenRules.NutritionAt(L,new Cell(x,y))==1);
                Assert(GardenRules.NutritionAt(L,new Cell(0,0))==0&&GardenRules.NutritionAt(L,new Cell(2,0))==0);
            });
            check("Worm nutrition uses edges, includes outer edges, and combines by maximum",()=>
            {
                var L=Basic();L.fertilizer=new[]{new Cell(1,1)};
                L.worms=new[]{new WormEdge{a=new Cell(1,0),b=new Cell(1,1)},new WormEdge{a=new Cell(1,1),b=new Cell(2,1)},new WormEdge{a=new Cell(0,2),b=new Cell(0,3)}};
                Assert(GardenRules.NutritionAt(L,new Cell(0,0))==3&&GardenRules.NutritionAt(L,new Cell(1,0))==3);
                Assert(GardenRules.NutritionAt(L,new Cell(1,1))==3&&GardenRules.NutritionAt(L,new Cell(0,2))==3);
                Assert(GardenRules.NutritionAt(L,new Cell(2,2))==1);
                L.worms=Array.Empty<WormEdge>();L.fertilizer=new[]{new Cell(0,1),new Cell(2,1)};
                Assert(GardenRules.NutritionAt(L,new Cell(1,1))==1);
            });
            check("Nutrition requirements accept excess and count as one scored objective",()=>
            {
                for(int minimum=1;minimum<=3;minimum++)
                {
                    var L=Basic();L.fertilizer=new[]{new Cell(1,1)};
                    L.plants[0].rules=new[]{new RuleData{kind="nutrition",minNutrition=minimum}};var S=new GardenState(L);
                    Assert(GardenRules.Evaluate(L,S.Positions,"a",L.plants[0].rules[0])==RequirementStatus.Waiting);
                    S.Place("a",new Cell(0,0));Assert(S.SatisfiedRequirements==(minimum==1?1:0));
                    S.Place("a",new Cell(1,1));Assert(S.HappyCount==1&&S.SatisfiedRequirements==1&&S.TotalRequirements==2);
                    S.Undo();Assert(S.HappyCount==(minimum==1?1:0));
                }
            });
            check("Nutrition requirement validation and optional absence",()=>
            {
                var L=Basic();L.Validate();
                foreach(int invalid in new[]{-1,0,4}){L.plants[0].rules=new[]{new RuleData{kind="nutrition",minNutrition=invalid}};Throws(()=>L.Validate());}
            });
            check("Solver finds a required fertilizer planting and a nutrient-free legacy level",()=>
            {
                var L=new LevelData{width=2,height=1,fertilizer=new[]{new Cell(0,0)},plants=new[]{new PlantData{id="a",rules=new[]{new RuleData{kind="nutrition",minNutrition=2}}}}};
                Assert(GardenSolver.CountSolutions(L,out var solution)==1&&solution["a"].Equals(new Cell(0,0)));
                L.plants[0].rules=Array.Empty<RuleData>();Assert(GardenSolver.CountSolutions(L,out solution)==2);
            });
            check("Reset and remove are undoable",()=>
            {
                var S=new GardenState(Basic());S.Place("a",new Cell(0,0));S.Remove("a");S.Undo();Assert(S.Positions.ContainsKey("a"));
                S.Reset();Assert(S.Positions.Count==0);S.Undo();Assert(S.Positions.ContainsKey("a"));
            });
            check("A requirement-free plant must still be planted",()=>
            {
                var S=new GardenState(Basic());S.Place("a",new Cell(0,0));Assert(!S.IsComplete);S.Place("b",new Cell(2,2));Assert(S.IsComplete);
            });
            check("Adding a neighbour can invalidate a previously happy plant",()=>
            {
                var L=Basic();L.plants[0].rules=new[]{new RuleData{kind="alone"}};var S=new GardenState(L);
                S.Place("a",new Cell(0,0));Assert(S.HappyCount==1);S.Place("b",new Cell(0,1));Assert(S.HappyCount==1&&!S.IsComplete);
            });
            check("Invalid references and diagonal worm segments are rejected",()=>
            {
                var L=Basic();L.plants[0].rules=new[]{new RuleData{kind="adjacent",target="missing"}};Throws(()=>L.Validate());
                L=Basic();L.worms=new[]{new WormEdge{a=new Cell(0,0),b=new Cell(1,1)}};Throws(()=>L.Validate());
            });
            check("Unknown requirements fail loudly",()=>
            {
                var L=Basic();L.plants[0].rules=new[]{new RuleData{kind="unknown"}};Throws(()=>L.Validate());
            });
            check("Chapter catalog contains ten ordered Mia levels and only the five chapter flowers",()=>
            {
                catalog.Validate();Assert(catalog.chapters.Length==2&&catalog.chapters[0].id=="mia"&&catalog.ChapterLevels("mia").Count==10);
                var species=new HashSet<string>{"duong","tulip","cuc","loa_ken","hoa_giay"};
                foreach(int index in catalog.ChapterLevels("mia"))foreach(var plant in catalog.levels[index].plants)Assert(species.Contains(plant.species));
            });
            check("Sue has ten water-majority levels, no worms and nine species",()=>
            {
                Assert(catalog.chapters[1].id=="sue"&&catalog.ChapterLevels("sue").Count==10);
                var species=new HashSet<string>();
                foreach(int index in catalog.ChapterLevels("sue"))
                {
                    var level=catalog.levels[index];
                    Assert(level.water.Length*2>level.width*level.height&&level.worms.Length==0);
                    foreach(var plant in level.plants)species.Add(plant.species);
                }
                Assert(species.SetEquals(new[]{"lily_pad","lotus","bach_thuy_tien","lan_y","hong_mon","marsh_marigold","hoa_tim","thanh_tu","xa_can"}));
            });
            check("Lily supports one flower and carries it through move, undo and tray return",()=>
            {
                var state=new GardenState(catalog.levels[11]);
                var land=new Cell(0,0);var first=new Cell(2,0);var second=new Cell(2,1);
                Assert(!state.Place("p",land)&&!state.Place("s",land)&&!state.Place("c",first));
                Assert(state.Place("p",first)&&state.At(first)==null&&state.PadAt(first)=="p");
                Assert(!state.Place("s",first)&&state.Place("c",first)&&state.At(first)=="c");
                Assert(state.Place("s",second)&&state.IsComplete&&!state.Place("p",second));
                Assert(state.Place("p",new Cell(1,0))&&state.At(new Cell(1,0))=="c"&&state.At(first)==null);
                Assert(state.Undo()&&state.IsComplete&&state.Remove("p")&&state.Positions.Count==1);
                Assert(state.Undo()&&state.IsComplete&&state.Remove("c")&&state.PadAt(first)=="p");
            });
            check("Same-species plants retain independent requirements and undo identity",()=>
            {
                var L=Basic();L.plants[0].species=L.plants[1].species="duong";
                L.plants[0].rules=new[]{new RuleData{kind="north"}};L.plants[1].rules=new[]{new RuleData{kind="south"}};
                var S=new GardenState(L);S.Place("a",new Cell(0,0));S.Place("b",new Cell(1,0));Assert(S.HappyCount==1);
                S.Place("b",new Cell(1,2));Assert(S.IsComplete);S.Undo();Assert(S.HappyCount==1&&S.Positions["a"].Equals(new Cell(0,0)));
            });
            check("Chapter validation rejects wrong counts, missing chapter references and duplicate IDs",()=>
            {
                var shortCatalog=new LevelCatalog{chapters=catalog.chapters,levels=new[]{catalog.levels[0]}};Throws(()=>shortCatalog.Validate());
                string saved=catalog.levels[0].chapterId;catalog.levels[0].chapterId="missing";
                try{Throws(()=>catalog.Validate());}finally{catalog.levels[0].chapterId=saved;}
                string id=catalog.levels[1].id;catalog.levels[1].id=catalog.levels[0].id;
                try{Throws(()=>catalog.Validate());}finally{catalog.levels[1].id=id;}
            });
            check("Silver starts at one third with integer rounding; gold requires every objective",()=>
            {
                Assert(GardenState.Rate(0,3)==LevelRating.None&&GardenState.Rate(1,3)==LevelRating.Silver);
                Assert(GardenState.Rate(2,3)==LevelRating.Silver&&GardenState.Rate(3,3)==LevelRating.Gold);
                Assert(GardenState.Rate(1,4)==LevelRating.None&&GardenState.Rate(2,4)==LevelRating.Silver);
                Assert(GardenState.Rate(0,0)==LevelRating.None);
            });
            check("Partial plant requirements earn points and silver without planting every plant",()=>
            {
                var L=Basic();L.plants[0].rules=new[]{new RuleData{kind="north"},new RuleData{kind="south"}};
                L.plants[1].rules=new[]{new RuleData{kind="east"}};
                var S=new GardenState(L);Assert(!S.CanPass&&S.TotalRequirements==3&&S.SilverThreshold==1);
                S.Place("a",new Cell(0,0));Assert(S.HappyCount==0&&S.SatisfiedRequirements==1&&S.Rating==LevelRating.Silver&&S.CanPass&&S.Positions.Count==1);
            });
            check("Requirement score follows remove, undo and reset without stale gold",()=>
            {
                var L=Basic();L.plants[0].rules=new[]{new RuleData{kind="north"},new RuleData{kind="west"}};
                L.plants[1].rules=new[]{new RuleData{kind="south"}};
                var S=new GardenState(L);S.Place("a",new Cell(0,0));S.Place("b",new Cell(2,2));Assert(S.Rating==LevelRating.Gold&&S.SatisfiedRequirements==3);
                S.Remove("b");Assert(S.Rating==LevelRating.Silver&&S.SatisfiedRequirements==2);S.Undo();Assert(S.Rating==LevelRating.Gold);
                S.Reset();Assert(!S.CanPass&&S.SatisfiedRequirements==0);S.Undo();Assert(S.Rating==LevelRating.Gold);
            });
            check("Neighbour changes recalculate individual requirement points",()=>
            {
                var L=Basic();L.plants[0].rules=new[]{new RuleData{kind="alone"}};L.plants[1].rules=new[]{new RuleData{kind="north"}};
                var S=new GardenState(L);S.Place("a",new Cell(0,0));S.Place("b",new Cell(1,0));Assert(S.SatisfiedRequirements==1);
                S.Place("b",new Cell(2,0));Assert(S.SatisfiedRequirements==2&&S.Rating==LevelRating.Gold);
            });
            check("Requirement-free plants count as planting objectives and an empty level cannot award a star",()=>
            {
                var S=new GardenState(Basic());Assert(S.TotalRequirements==2&&!S.CanPass);S.Place("a",new Cell(0,0));Assert(S.Rating==LevelRating.Silver);
                S.Place("b",new Cell(2,2));Assert(S.Rating==LevelRating.Gold);
                Assert(!new GardenState(new LevelData{width=1,height=1}).CanPass);
            });
            check("Mia requests use one maximum nutrition minimum instead of source-specific requests",()=>
            {
                int nutrition=0;
                foreach(var level in catalog.levels)foreach(var plant in level.plants)
                {
                    int count=0;foreach(var rule in plant.rules)
                    {
                        Assert(rule.kind!="near_fertilizer"&&rule.kind!="worm");
                        if(rule.kind=="nutrition"){count++;nutrition++;Assert(rule.minNutrition==1||rule.minNutrition==3);}
                    }
                    Assert(count<=1);
                }
                Assert(nutrition==9&&catalog.levels[8].RequirementCount==13&&catalog.levels[9].RequirementCount==18);
            });
            check("Rebasing saved requirement totals preserves silver and gold without inflating partial scores",()=>
            {
                foreach(var pair in new[]{new[]{14,13},new[]{19,18}})
                {
                    for(int score=0;score<=pair[0];score++)
                    {
                        int rebased=GardenState.RebaseScore(score,pair[0],pair[1]);
                        Assert(GardenState.Rate(rebased,pair[1])==GardenState.Rate(score,pair[0]));
                        Assert(GardenState.RebaseScore(rebased,pair[1],pair[1])==rebased);
                    }
                }
            });
            int[] expected={9,18,30,36,24,3,14,26,23,1,4,2,4,4,2,34,8,4,4,1};
            Assert(catalog.levels.Length==expected.Length);
            for(int i=0;i<catalog.levels.Length;i++)
            {
                int index=i;
                check("Level "+catalog.levels[index].id+" all solutions and completion",()=>
                {
                    var L=catalog.levels[index];int count=GardenSolver.CountSolutions(L,out var solution);
                    Assert(count==expected[index]);var S=new GardenState(L);
                    foreach(var item in solution)Assert(S.Place(item.Key,item.Value));Assert(S.IsComplete);
                });
            }
            return passed;
        }
        private static LevelData Basic()=>new LevelData {id="test",width=3,height=3,plants=new[]{new PlantData{id="a"},new PlantData{id="b"}}};
        private static RequirementStatus Status(LevelData L,Dictionary<string,Cell> P,string id,string kind,string target=null)
            =>GardenRules.Evaluate(L,P,id,new RuleData{kind=kind,target=target});
        private static void Assert(bool value) {if(!value)throw new InvalidOperationException("Unexpected result.");}
        private static void Throws(Action action) {try{action();}catch(ArgumentException){return;}throw new InvalidOperationException("Expected invalid data to be rejected.");}
    }
}
