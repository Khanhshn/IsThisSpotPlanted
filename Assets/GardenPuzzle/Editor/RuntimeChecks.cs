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
    public static class RuntimeChecks
    {
        private static IEnumerator current;
        private static int lastFrame;
        public static bool IsRunning => current != null;
        private static readonly List<string> passed=new List<string>();
        [Serializable] private sealed class Report { public string status;public string engine;public string[] checks;public string error; }
        private static string ReportPath=>Path.GetFullPath(Path.Combine(Application.dataPath,"../Docs/AI/RuntimeChecks.json"));

        [MenuItem("Garden Puzzle/Run Play Mode Checks")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter Play Mode first.");
            if(current!=null)throw new InvalidOperationException("Checks are already running.");
            passed.Clear();lastFrame=Time.frameCount;current=Exercise();EditorApplication.update+=Step;
        }
        private static void Step()
        {
            // Editor updates can outpace UI layout; advance checks once per rendered frame.
            EditorApplication.QueuePlayerLoopUpdate();
            if(Time.frameCount==lastFrame)return;
            lastFrame=Time.frameCount;
            try
            {
                if(current.MoveNext())return;
                current=null;EditorApplication.update-=Step;
                Save("passed",null);Debug.Log("GARDEN_RUNTIME_CHECKS_PASSED: "+passed.Count);
            }
            catch(Exception error)
            {
                (current as IDisposable)?.Dispose();current=null;EditorApplication.update-=Step;
                Save("failed",error.ToString());Debug.LogException(error);
            }
        }
        private static void Save(string status,string error)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));
            File.WriteAllText(ReportPath,JsonUtility.ToJson(new Report{status=status,engine=Application.unityVersion,checks=passed.ToArray(),error=error},true));
        }
        private static IEnumerator Exercise()
        {
            var game=UnityEngine.Object.FindAnyObjectByType<GardenGame>();
            if(game==null)throw new InvalidOperationException("Game is not running.");
            var catalog=JsonUtility.FromJson<LevelCatalog>(Resources.Load<TextAsset>("Garden/Levels").text);
            int original=game.ValidationLevelIndex;
            var document=game.GetComponent<UIDocument>();
            var previousTexture=document.panelSettings.targetTexture;
            var preview=new RenderTexture(1600,900,0);preview.Create();
            var background=Application.runInBackground;
            Application.runInBackground=true;
            document.panelSettings.targetTexture=preview;
            try
            {
                for(int i=0;i<catalog.levels.Length;i++)
                {
                    game.ValidationLoadLevel(i);yield return null;yield return null;
                    var root=game.GetComponent<UIDocument>().rootVisualElement;
                    var notebook=root.Q("confirmation-book");
                    var inspector=root.Q(className:"inspector");
                    var finish=root.Q<Button>("finish");
                    Require(notebook!=null&&inspector!=null,"Paper dock is missing");
                    Require(inspector.worldBound.xMax<notebook.worldBound.xMin,"Notebook must be right of requirement cards");
                    Require(!finish.enabledSelf,"Confirm must be disabled on an unsolved level");
                    var level=catalog.levels[i];
                    if(level.chapterId=="sue")
                    {
                        var waiting=root.Q("plant-tray");var footprint=root.Q(className:"board").worldBound;
                        Require(root.Q("plant-tray-right")==null&&waiting.worldBound.yMin>=footprint.yMax-2,
                            "Pond plants must wait together below the board");
                        var spots=waiting.Query(className:"pond-waiting-spot").ToList();
                        Require(spots.Count==level.plants.Length&&Inside(root.worldBound,waiting.worldBound,2),"Waiting spots do not fit all pond plants");
                        foreach(var spot in spots)
                            Require(Inside(waiting.worldBound,spot.worldBound,2)&&spot.worldBound.xMin>inspector.worldBound.xMax&&
                                spot.worldBound.xMax<notebook.worldBound.xMin,"Waiting spot outside the central meadow");
                        if(level.id=="sue-04")Capture(preview,"ho-04-bo-co");
                        if(level.id=="sue-10")Capture(preview,"ho-10-cay-cho");
                    }
                    GardenSolver.CountSolutions(level,out var solution,1);
                    foreach(var item in solution)
                    {
                        var source=root.Q("plant-"+item.Key);
                        var target=root.Q("cell-"+item.Value.x+"-"+item.Value.y);
                        var hit=level.chapterId=="sue"?root.panel.Pick(source.worldBound.center):source;
                        Require(hit==source,"Waiting plant is covered by another control: "+item.Key);
                        Drag(root,hit,target.worldBound.center);
                        yield return null;
                        Require(game.ValidationState.Positions.TryGetValue(item.Key,out var at)&&at.Equals(item.Value),"Drag placement failed for "+item.Key+" in "+catalog.levels[i].id);
                        passed.Add("Level "+catalog.levels[i].id+": drag "+item.Key+" to "+item.Value);
                        var planted=catalog.levels[i].FindPlant(item.Key);
                        if(!planted.IsPad&&GardenRules.PlantHappy(game.ValidationState.Level,game.ValidationState.Positions,planted))
                            Require(root.Q<PlantArt>("board-art-"+item.Key).IsCelebrating,"Satisfied plant did not celebrate");
                    }
                    yield return null;
                    Require(game.ValidationState.IsComplete,"Completion failed in level "+catalog.levels[i].id);
                    Require(root.Q<Button>("finish").enabledSelf,"Confirm did not enable on completion");
                    var waitUntil=EditorApplication.timeSinceStartup+1.1;
                    while(EditorApplication.timeSinceStartup<waitUntil)yield return null;
                    foreach(var art in root.Query<PlantArt>().ToList())Require(!art.IsCelebrating,"Celebration did not stop");
                    var board=root.Q(className:"board");
                    foreach(var cell in root.Query(className:"cell").ToList())
                        Require(Inside(board.worldBound,cell.worldBound,2),"Cell outside board in level "+catalog.levels[i].id);
                    var footer=root.Q(className:"footer");
                    Require(Inside(root.worldBound,footer.worldBound,2),"Footer outside viewport in level "+catalog.levels[i].id);
                    passed.Add("Level "+catalog.levels[i].id+": complete and layout inside viewport");
                    passed.Add("Level "+catalog.levels[i].id+": paper dock, confirmation gate and finite celebration");
                    var first=catalog.levels[i].plants[0].id;
                    var from=game.ValidationState.Positions[first];
                    bool isPad=catalog.levels[i].FindPlant(first).IsPad;
                    var occupied=root.Q(isPad?"pad-handle-"+first:"cell-"+from.x+"-"+from.y);
                    if(catalog.levels[i].id=="sue-01")
                    {
                        Capture(preview,"ho-01");
                        var alternate=new Cell(from.x,1-from.y);
                        Drag(root,occupied,root.Q("cell-"+alternate.x+"-"+alternate.y).worldBound.center);
                        yield return null;yield return null;
                        Require(game.ValidationState.PadAt(alternate)==first&&game.ValidationState.At(alternate)=="l"
                            &&game.ValidationState.At(from)==null,"Moving lily did not carry Lan ý");
                        var undo=root.Q<Button>("undo");undo.Focus();
                        using(var click=NavigationSubmitEvent.GetPooled())undo.SendEvent(click);
                        yield return null;yield return null;
                        Require(game.ValidationState.IsComplete&&game.ValidationState.At(from)=="l","Undo did not restore both stacked plants");
                        occupied=root.Q("pad-handle-"+first);
                        passed.Add("Lily handle moves both occupants and undo restores the stack");
                    }
                    if(catalog.levels[i].id=="sue-10")Capture(preview,"ho-10");
                    string passenger=isPad?game.ValidationState.At(from):null;
                    var tray=root.Q("plant-tray");
                    Drag(root,occupied,new Vector2(tray.worldBound.xMax-20,tray.worldBound.center.y));
                    yield return null;
                    Require(!game.ValidationState.Positions.ContainsKey(first),"Drag back to tray failed in level "+catalog.levels[i].id);
                    if(passenger!=null)Require(!game.ValidationState.Positions.ContainsKey(passenger),"Lily returned without its passenger");
                    passed.Add("Level "+catalog.levels[i].id+": drag back to tray");
                }
            }
            finally
            {
                document.panelSettings.targetTexture=previousTexture;
                preview.Release();UnityEngine.Object.DestroyImmediate(preview);
                Application.runInBackground=background;
                if(game!=null)game.ValidationLoadLevel(original);
            }
        }
        private static void Capture(RenderTexture target,string name)
        {
            var folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../Docs/Art/SuePond"));
            Directory.CreateDirectory(folder);
            var previous=RenderTexture.active;RenderTexture.active=target;
            var image=new Texture2D(target.width,target.height,TextureFormat.RGBA32,false);
            try
            {
                image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                image.Apply();
                File.WriteAllBytes(Path.Combine(folder,name+".png"),image.EncodeToPNG());
            }
            finally {RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(image);}
        }
        private static void Drag(VisualElement root,VisualElement source,Vector2 destination)
        {
            var start=source.worldBound.center;
            using(var down=PointerDownEvent.GetPooled(new Event{type=EventType.MouseDown,button=0,mousePosition=start}))source.SendEvent(down);
            using(var move=PointerMoveEvent.GetPooled(new Event{type=EventType.MouseDrag,button=0,mousePosition=destination}))root.SendEvent(move);
            using(var up=PointerUpEvent.GetPooled(new Event{type=EventType.MouseUp,button=0,mousePosition=destination}))root.SendEvent(up);
        }
        private static bool Inside(Rect parent,Rect child,float tolerance)=>child.xMin>=parent.xMin-tolerance&&child.xMax<=parent.xMax+tolerance&&child.yMin>=parent.yMin-tolerance&&child.yMax<=parent.yMax+tolerance;
        private static void Require(bool okay,string message){if(!okay)throw new InvalidOperationException(message);}
    }
}
