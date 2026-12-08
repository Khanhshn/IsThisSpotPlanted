using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GardenPuzzle.Core;
using GardenPuzzle.Presentation;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace GardenPuzzle.Editor
{
    public static class NutritionWaterChecks
    {
        private static IEnumerator current;
        private static int frame;
        private static readonly List<string> passed=new List<string>();
        private static string Folder=>Path.GetFullPath(Path.Combine(Application.dataPath,"../Docs/Art/NutritionWater"));
        [MenuItem("Garden Puzzle/Validate Nutrition And Water Clusters")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying||current!=null)throw new InvalidOperationException("Enter Play Mode and run one check at a time.");
            Directory.CreateDirectory(Folder);passed.Clear();frame=-1;current=Exercise();EditorApplication.update+=Step;
        }
        private static void Step()
        {
            EditorApplication.QueuePlayerLoopUpdate();if(frame==Time.frameCount)return;frame=Time.frameCount;
            try { if(current.MoveNext())return;current=null;EditorApplication.update-=Step;File.WriteAllLines(Path.Combine(Folder,"Checks.txt"),passed);Debug.Log("GARDEN_NUTRITION_WATER_CHECKS_PASSED: "+passed.Count); }
            catch(Exception error){(current as IDisposable)?.Dispose();current=null;EditorApplication.update-=Step;File.WriteAllText(Path.Combine(Folder,"Checks.txt"),error.ToString());Debug.LogException(error);}
        }
        private static LevelData Scenario()=>new LevelData
        {
            id="nutrition-preview",chapterId="mia",title="Dinh dưỡng và bờ ao",width=4,height=3,
            fertilizer=new[]{new Cell(1,1)},
            water=new[]{new Cell(2,0),new Cell(3,0),new Cell(2,1),new Cell(3,1),new Cell(0,2)},
            worms=new[]{new WormEdge{a=new Cell(1,0),b=new Cell(1,1)},new WormEdge{a=new Cell(1,1),b=new Cell(1,2)}},
            plants=new[]{new PlantData{id="a",name="Tulip",species="tulip",quote="Một góc vườn đủ đầy.",rules=new[]{new RuleData{kind="nutrition",minNutrition=2}}},
                new PlantData{id="b",name="Cúc",species="cuc",quote="Chỉ cần một chút dinh dưỡng.",rules=new[]{new RuleData{kind="nutrition",minNutrition=1}}},
                new PlantData{id="c",name="Dương",species="duong",quote="Tớ muốn một góc phía Đông.",rules=new[]{new RuleData{kind="east"}}}}
        };
        private static IEnumerator Exercise()
        {
            var game=UnityEngine.Object.FindAnyObjectByType<GardenGame>();var doc=game.GetComponent<UIDocument>();var root=doc.rootVisualElement;
            int original=game.ValidationLevelIndex;var previous=doc.panelSettings.targetTexture;bool background=Application.runInBackground;
            var textures=new List<RenderTexture>();var rt=NewTexture(1920,1080);textures.Add(rt);
            Application.runInBackground=true;doc.panelSettings.targetTexture=rt;
            var scenario=Scenario();
            try
            {
                game.ValidationLoadScenario(scenario);yield return null;yield return null;yield return null;
                Require(root.Q<Label>(className:"nutrition-value").text=="—/3","Waiting plant has a fictitious nutrient value");
                Require(root.Q<Label>(className:"nutrition-caption").text.Contains("≥2/3"),"Minimum requirement missing from meter");
                passed.Add("Waiting plant shows its minimum without earning nutrient points");
                Drag(root,root.Q("plant-a"),root.Q("cell-3-2").worldBound.center);yield return null;yield return null;
                Require(Value(root)=="0/3"&&game.ValidationState.SatisfiedRequirements==0,"Plain grass supplied nutrition");
                Drag(root,root.Q("cell-3-2"),root.Q("cell-2-2").worldBound.center);yield return null;yield return null;
                Require(Value(root)=="1/3"&&game.ValidationState.SatisfiedRequirements==0,"Diagonal fertilizer neighbour is not 1/3, or met a 2/3 requirement");
                Capture(rt,"diagonal-one-of-three");passed.Add("Plain grass is 0/3; diagonal fertilizer neighbour is 1/3 and cannot satisfy 2/3");
                Drag(root,root.Q("cell-2-2"),root.Q("cell-0-1").worldBound.center);yield return null;yield return null;
                Require(Value(root)=="3/3"&&game.ValidationState.SatisfiedRequirements==1,"Worm and nearby fertilizer did not cap at 3/3");
                passed.Add("Worm edge plus neighbouring fertilizer supplies 3/3 and exceeds a 2/3 minimum");
                Drag(root,root.Q("cell-0-1"),root.Q("cell-1-1").worldBound.center);yield return null;yield return null;
                Require(game.ValidationState.At(new Cell(1,1))=="a"&&Value(root)=="3/3","Fertilizer cannot be planted or is below 3/3");
                Require(root.Q("cell-1-1").Q("terrain-fertilizer")!=null,"Planted fertilizer lost its dark soil");
                passed.Add("Fertilizer itself accepts the plant and supplies 3/3 while retaining dark soil");
                float settle=Time.realtimeSinceStartup+1;while(Time.realtimeSinceStartup<settle)yield return null;
                Capture(rt,"fertilizer-three-of-three");
                Drag(root,root.Q("cell-1-1"),root.Q("cell-2-0").worldBound.center);yield return null;yield return null;
                Require(game.ValidationState.At(new Cell(1,1))=="a","Water accepted the plant or removed its previous placement");
                passed.Add("A blocked water drop preserves the plant on fertilizer");
                Drag(root,root.Q("plant-b"),root.Q("cell-2-2").worldBound.center);yield return null;yield return null;
                Require(Value(root)=="1/3"&&game.ValidationState.SatisfiedRequirements==2,"A 1/3 requirement does not score independently");
                Drag(root,root.Q("plant-c"),root.Q("cell-3-2").worldBound.center);yield return null;yield return null;
                Require(Value(root)=="0/3"&&root.Q<Label>(className:"nutrition-caption").text.Contains("không yêu cầu")&&game.ValidationState.IsComplete,"Optional nutrient requirement changed an existing positional rule");
                passed.Add("1/3 earns one objective; a plant without a nutrient requirement retains its original rule");
                foreach(var size in new[]{new Vector2Int(1920,1080),new Vector2Int(1024,768),new Vector2Int(2560,1080)})
                {
                    var target=NewTexture(size.x,size.y);textures.Add(target);doc.panelSettings.targetTexture=target;yield return null;yield return null;yield return null;
                    var meter=root.Q("nutrition-meter").worldBound;var inspector=root.Q(className:"inspector").worldBound;
                    Require(Inside(inspector,meter),"Nutrition meter escapes its card");
                    var title=root.Q<Label>(className:"plant-name");Require(title.worldBound.xMin<meter.xMin,"Meter covers the selected name");
                    Capture(target,"cluster-"+size.x+"x"+size.y);CheckWaterPixels(target,root,new[]{new Vector2Int(2,0),new Vector2Int(3,0)},"horizontal");
                    CheckWaterPixels(target,root,new[]{new Vector2Int(2,0),new Vector2Int(2,1)},"vertical");
                    CheckWaterPixels(target,root,new[]{new Vector2Int(2,0),new Vector2Int(3,1)},"four-cell intersection");
                    passed.Add(size.x+"x"+size.y+": meter fits; horizontal, vertical and 2x2 water joins have no shoreline or grass seam");
                }
                doc.panelSettings.targetTexture=rt;yield return null;yield return null;
                var start=root.Q("cell-3-2").worldBound.center;var hover=root.Q("cell-1-2").worldBound.center;
                using(var down=PointerDownEvent.GetPooled(new Event{type=EventType.MouseDown,button=0,mousePosition=start}))root.Q("cell-3-2").SendEvent(down);
                using(var move=PointerMoveEvent.GetPooled(new Event{type=EventType.MouseDrag,button=0,mousePosition=hover}))root.SendEvent(move);
                yield return null;yield return null;
                foreach(var cell in scenario.water)Require(root.Q("cell-"+cell.x+"-"+cell.y).resolvedStyle.borderTopWidth==0,"Dragging reveals an internal water-cell border");
                CheckWaterPixels(rt,root,new[]{new Vector2Int(2,0),new Vector2Int(3,1)},"dragging 2x2 join");
                using(var escape=KeyDownEvent.GetPooled('\0',KeyCode.Escape,EventModifiers.None))root.SendEvent(escape);
                yield return null;yield return null;
                Require(game.ValidationState.At(new Cell(3,2))=="c","Cancelling the drag changed the board");
                passed.Add("Dragging keeps water grid borders hidden and Escape preserves placement");
                scenario.plants[0].rules[0].minNutrition=3;game.ValidationLoadScenario(scenario);yield return null;yield return null;
                Drag(root,root.Q("plant-a"),root.Q("cell-1-1").worldBound.center);yield return null;yield return null;
                Require(Value(root)=="3/3"&&game.ValidationState.SatisfiedRequirements==1,"3/3 minimum cannot be satisfied");
                passed.Add("A 3/3 nutrient request is supported and scores once");
                scenario.water=new[]{new Cell(2,0),new Cell(3,0),new Cell(2,1)};game.ValidationLoadScenario(scenario);yield return null;yield return null;yield return null;
                CheckWaterPixels(rt,root,new[]{new Vector2Int(2,0),new Vector2Int(3,0)},"L-shape horizontal");
                CheckWaterPixels(rt,root,new[]{new Vector2Int(2,0),new Vector2Int(2,1)},"L-shape vertical");
                CheckWaterPixels(rt,root,new[]{new Vector2Int(3,1),new Vector2Int(3,1)},"L-shape missing cell",false);
                Capture(rt,"L-shaped-water");passed.Add("L-shaped water shares its two joins without filling the missing cell");
                scenario.water=new[]{new Cell(2,0),new Cell(3,1)};game.ValidationLoadScenario(scenario);yield return null;yield return null;yield return null;
                CheckWaterPixels(rt,root,new[]{new Vector2Int(2,0),new Vector2Int(3,1)},"diagonal separation",false);
                Capture(rt,"diagonal-water-separated");passed.Add("Diagonal-only water cells remain separate");
            }
            finally
            {
                game.ValidationLoadLevel(original);doc.panelSettings.targetTexture=previous;Application.runInBackground=background;
                foreach(var texture in textures){texture.Release();UnityEngine.Object.DestroyImmediate(texture);}
            }
        }
        private static string Value(VisualElement root)=>root.Q<Label>(className:"nutrition-value").text;
        private static void Drag(VisualElement root,VisualElement source,Vector2 target)
        {
            Require(source!=null,"Drag source missing");
            using(var down=PointerDownEvent.GetPooled(new Event{type=EventType.MouseDown,button=0,mousePosition=source.worldBound.center}))source.SendEvent(down);
            using(var move=PointerMoveEvent.GetPooled(new Event{type=EventType.MouseDrag,button=0,mousePosition=target}))root.SendEvent(move);
            using(var up=PointerUpEvent.GetPooled(new Event{type=EventType.MouseUp,button=0,mousePosition=target}))root.SendEvent(up);
        }
        private static void CheckWaterPixels(RenderTexture target,VisualElement root,Vector2Int[] cells,string name,bool water=true)
        {
            var point=(root.Q("cell-"+cells[0].x+"-"+cells[0].y).worldBound.center+root.Q("cell-"+cells[1].x+"-"+cells[1].y).worldBound.center)*.5f;
            var previous=RenderTexture.active;RenderTexture.active=target;var image=new Texture2D(target.width,target.height,TextureFormat.RGBA32,false);
            try
            {
                image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);image.Apply();
                int x=Mathf.RoundToInt(point.x/root.worldBound.width*target.width),y=target.height-1-Mathf.RoundToInt(point.y/root.worldBound.height*target.height);
                for(int offset=-2;offset<=2;offset++)
                {
                    var pixel=image.GetPixel(x+offset,y);bool blue=pixel.g>.6f&&pixel.b>.55f&&pixel.g>pixel.r+.05f&&pixel.b>pixel.r+.05f;
                    Require(blue==water,name+" has an unexpected seam pixel "+pixel);
                }
            }
            finally {RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(image);}
        }
        private static bool Inside(Rect outer,Rect inner)=>inner.xMin>=outer.xMin&&inner.xMax<=outer.xMax&&inner.yMin>=outer.yMin&&inner.yMax<=outer.yMax;
        private static void Require(bool value,string message){if(!value)throw new InvalidOperationException(message);}
        private static RenderTexture NewTexture(int w,int h){var rt=new RenderTexture(w,h,24);rt.Create();return rt;}
        private static void Capture(RenderTexture rt,string name)
        {
            var previous=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(rt.width,rt.height,TextureFormat.RGBA32,false);
            try { image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Folder,name+".png"),image.EncodeToPNG()); }
            finally {RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(image);}
        }
    }
}
