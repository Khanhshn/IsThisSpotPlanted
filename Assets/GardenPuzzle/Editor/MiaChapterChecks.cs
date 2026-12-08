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
    public static class MiaChapterChecks
    {
        private const string Progress="GardenPuzzle.ProgressV2.";
        private static IEnumerator current;
        private static int lastFrame;
        private static readonly List<string> passed=new List<string>();
        private static string Folder=>Path.GetFullPath(Path.Combine(Application.dataPath,"../Docs/Art/MiaChapter"));

        [MenuItem("Garden Puzzle/Validate Mia Chapter")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying||current!=null)throw new InvalidOperationException("Enter Play Mode and run one check at a time.");
            foreach(string file in new[]{"MiaFlowers-v1","MiaGardenMap-v1"})
            {
                var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/GardenPuzzle/Resources/Garden/Art/"+file+".png");
                if(importer==null)throw new InvalidOperationException("Missing chapter image: "+file);
                importer.npotScale=TextureImporterNPOTScale.None;importer.alphaIsTransparency=true;
                importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;
                importer.maxTextureSize=2048;importer.wrapMode=TextureWrapMode.Clamp;importer.SaveAndReimport();
            }
            Directory.CreateDirectory(Folder);passed.Clear();lastFrame=Time.frameCount;
            current=Exercise();EditorApplication.update+=Step;
        }
        private static void Step()
        {
            EditorApplication.QueuePlayerLoopUpdate();if(Time.frameCount==lastFrame)return;lastFrame=Time.frameCount;
            try
            {
                if(current.MoveNext())return;
                current=null;EditorApplication.update-=Step;File.WriteAllLines(Path.Combine(Folder,"Checks.txt"),passed);
                Debug.Log("MIA_CHAPTER_CHECKS_PASSED: "+passed.Count);
            }
            catch(Exception error)
            {
                (current as IDisposable)?.Dispose();current=null;EditorApplication.update-=Step;
                File.WriteAllText(Path.Combine(Folder,"Checks.txt"),error.ToString());Debug.LogException(error);
            }
        }
        private static IEnumerator Exercise()
        {
            var game=UnityEngine.Object.FindAnyObjectByType<GardenGame>();var doc=game.GetComponent<UIDocument>();var root=doc.rootVisualElement;
            bool hadCompleted=PlayerPrefs.HasKey(Progress+"Completed"),hadLast=PlayerPrefs.HasKey(Progress+"LastLevel");
            int savedCompleted=PlayerPrefs.GetInt(Progress+"Completed",0),savedLast=PlayerPrefs.GetInt(Progress+"LastLevel",0);
            int legacyUnlocked=PlayerPrefs.GetInt("GardenPuzzle.ProgressV1.Unlocked",-1),legacyLast=PlayerPrefs.GetInt("GardenPuzzle.ProgressV1.LastLevel",-1);
            bool background=Application.runInBackground;var previous=doc.panelSettings.targetTexture;var textures=new List<RenderTexture>();
            var catalog=JsonUtility.FromJson<LevelCatalog>(Resources.Load<TextAsset>("Garden/Levels").text);catalog.Validate();
            var savedScores=new Dictionary<string,int?>();
            foreach(var level in catalog.levels)foreach(string part in new[]{"Score.","ScoreTotal."}){string key=Progress+part+level.id;savedScores[key]=PlayerPrefs.HasKey(key)?PlayerPrefs.GetInt(key):(int?)null;}
            Application.runInBackground=true;
            try
            {
                Reload(game,0,0);yield return null;yield return null;
                Require(catalog.ChapterLevels("mia").Count==10&&catalog.ChapterLevels("sue").Count==10,"Expected two chapters of ten levels");
                foreach(var size in new[]{new Vector2Int(1920,1080),new Vector2Int(1024,768),new Vector2Int(2560,1080)})
                {
                    var rt=NewTexture(size.x,size.y);textures.Add(rt);doc.panelSettings.targetTexture=rt;
                    yield return null;yield return null;Press(root,"resume");yield return null;yield return null;
                    Require(root.Q("chapter-map")!=null,"Play did not open the folded garden map");
                    Require(root.Query(className:"chapter-node").ToList().Count==10,"Map must have ten nodes");
                    Require(root.Q<Button>("map-level-01").enabledSelf&&!root.Q<Button>("map-level-02").enabledSelf,"Fresh progress locks are wrong");
                    Require(!root.Q<Button>("chapter-prev").enabledSelf&&root.Q<Button>("chapter-next").enabledSelf,"Chapter arrows have incorrect boundaries");
                    foreach(var node in root.Query(className:"chapter-node").ToList())Require(Inside(root.worldBound,node.worldBound),"Map node outside viewport");
                    Require(Inside(root.worldBound,root.Q("chapter-continue").worldBound),"Map action outside viewport");
                    Capture(rt,"map-"+size.x+"x"+size.y);
                    var firstMap=root.Q("chapter-map");float restingX=firstMap.worldBound.x;
                    Press(root,"chapter-next");yield return null;
                    Require(root.Query("chapter-map").ToList().Count==2,"Outgoing and incoming maps should coexist during the slide");
                    var pondMap=root.Q("chapter-map");
                    Require(pondMap.worldBound.x>restingX,"Next chapter should slide in from the right");
                    double deadline=EditorApplication.timeSinceStartup+2;
                    while(root.Query("chapter-map").ToList().Count==2&&EditorApplication.timeSinceStartup<deadline)yield return null;
                    yield return null;
                    Require(root.Query("chapter-map").ToList().Count==1&&Mathf.Abs(pondMap.worldBound.x-restingX)<2,"Next chapter did not settle in the viewport");
                    Require(pondMap.Q<Label>(className:"chapter-title").text=="Hồ nhỏ của Sue"&&pondMap.Query(className:"pond-node").ToList().Count==10,
                        "Sue map did not render ten markers on the pond trail");
                    Require(!root.Q<Button>("map-level-01").enabledSelf&&!root.Q<Button>("chapter-continue").enabledSelf,"Preview unlocked a level");
                    Require(root.Q<Button>("chapter-prev").enabledSelf&&!root.Q<Button>("chapter-next").enabledSelf,"Sue arrow boundaries are wrong");
                    Capture(rt,Path.Combine("..","SuePond","ban-do-"+size.x+"x"+size.y));
                    Press(root,"chapter-prev");yield return null;
                    Require(root.Q("chapter-map").worldBound.x<restingX,"Previous chapter should slide in from the left");
                    deadline=EditorApplication.timeSinceStartup+2;
                    while(root.Query("chapter-map").ToList().Count==2&&EditorApplication.timeSinceStartup<deadline)yield return null;
                    Require(root.Query("chapter-map").ToList().Count==1&&root.Q("chapter-map").Q(className:"pond-node")==null,"Previous chapter did not settle on Mia");
                    Press(root,"chapter-back");yield return null;yield return null;
                    passed.Add(size.x+"x"+size.y+": both chapter maps fit, arrows slide both ways, and locked levels remain locked");
                }
                doc.panelSettings.targetTexture=textures[0];Press(root,"resume");yield return null;yield return null;
                Press(root,"map-level-01");yield return null;yield return null;
                Require(game.ValidationLevelIndex==0&&root.Q("paper-menu")==null,"Map level entry failed");
                foreach(var wait in Solve(game,root,catalog.levels[0]))yield return wait;
                Press(root,"finish");yield return null;yield return null;
                Require(PlayerPrefs.GetInt(Progress+"Completed")==1,"Completion was not saved");
                Press(root,"result-next");yield return null;yield return null;
                Require(game.ValidationLevelIndex==1,"Next level did not advance within the chapter");
                game.enabled=false;game.enabled=true;yield return null;yield return null;
                Require(game.ValidationLevelIndex==1,"Last played level did not survive reload");
                Press(root,"resume");yield return null;yield return null;
                Require(root.Q<Button>("map-level-02").enabledSelf&&!root.Q<Button>("map-level-03").enabledSelf,"Reloaded progress unlocks the wrong nodes");
                Require(root.Q("map-level-01").ClassListContains("completed"),"Completed node has no completion state");
                Capture(textures[0],"map-first-complete");passed.Add("Solving level 01 saves progress, opens 02 and persists across component reload");

                game.ValidationLoadLevel(2);yield return null;yield return null;
                var source=root.Q("plant-duong-2");
                using(var down=PointerDownEvent.GetPooled(new Event{type=EventType.MouseDown,button=0,mousePosition=source.worldBound.center}))source.SendEvent(down);
                using(var up=PointerUpEvent.GetPooled(new Event{type=EventType.MouseUp,button=0,mousePosition=source.worldBound.center}))root.SendEvent(up);
                Require(root.Q<Label>(className:"plant-name").text=="Dương cà vạt","Same-species selection did not show the correct accessory name");
                Require(root.Q("plant-duong-1").Q<Image>("accessory-green-bow")!=null&&source.Q<Image>("accessory-teal-tie")!=null,"Duplicate plants do not have distinct accessories");
                var destination=root.Q("cell-0-1").worldBound.center;
                using(var down=PointerDownEvent.GetPooled(new Event{type=EventType.MouseDown,button=0,mousePosition=source.worldBound.center}))source.SendEvent(down);
                using(var move=PointerMoveEvent.GetPooled(new Event{type=EventType.MouseDrag,button=0,mousePosition=destination}))root.SendEvent(move);
                yield return null;
                Require(root.Q(className:"drag-ghost").Q<Image>("accessory-teal-tie")!=null,"Plant lost its accessory while dragging");
                using(var up=PointerUpEvent.GetPooled(new Event{type=EventType.MouseUp,button=0,mousePosition=destination}))root.SendEvent(up);
                yield return null;yield return null;
                Require(root.Q("board-art-duong-2").Q<Image>("accessory-teal-tie")!=null,"Planted sunflower lost its accessory");
                Capture(textures[0],"accessories-selection");
                passed.Add("Duplicate sunflower identity stays distinct in the tray, inspector, drag and board");

                Reload(game,9,9);yield return null;yield return null;Press(root,"resume");yield return null;yield return null;
                Capture(textures[0],"map-nine-complete");Press(root,"map-level-10");yield return null;yield return null;
                Require(game.ValidationState.Level.plants.Length==8,"Finale must contain eight individual plants");
                foreach(var size in new[]{new Vector2Int(1920,1080),new Vector2Int(1024,768),new Vector2Int(2560,1080)})
                {
                    var rt=NewTexture(size.x,size.y);textures.Add(rt);doc.panelSettings.targetTexture=rt;
                    yield return null;yield return null;yield return null;
                    foreach(var trayName in new[]{"plant-tray","plant-tray-right"})
                    {
                        var tray=root.Q(trayName);
                        foreach(var card in tray.Query(className:"plant-card").ToList())
                        {
                            Require(Inside(tray.worldBound,card.worldBound),"Eight-plant waiting tray overflow");
                            Require(!card.Q<PlantArt>().worldBound.Overlaps(root.Q("confirmation-book").worldBound),"Notebook hides a waiting plant");
                            Require(!card.Q<PlantArt>().worldBound.Overlaps(root.Q(className:"inspector").worldBound),"Requirement panel hides a waiting plant");
                        }
                    }
                    foreach(var name in new[]{"confirmation-book","game-menu","game-map"})Require(Inside(root.worldBound,root.Q(name).worldBound),"Finale UI outside viewport");
                    foreach(var plant in catalog.levels[9].plants)
                        if(!string.IsNullOrEmpty(plant.accessory))
                        {
                            var art=root.Q("plant-"+plant.id).Q<PlantArt>();
                            Require(Inside(art.worldBound,art.Q<Image>("accessory-"+plant.accessory).worldBound),"Accessory does not fit its waiting plant: "+plant.name);
                        }
                    Capture(rt,"level-10-"+size.x+"x"+size.y);passed.Add(size.x+"x"+size.y+": all eight waiting plants and ten-level HUD fit");
                }
                doc.panelSettings.targetTexture=textures[0];yield return null;yield return null;
                foreach(var wait in Solve(game,root,catalog.levels[9]))yield return wait;
                Require(game.ValidationState.Positions.ContainsKey("duong-1")&&game.ValidationState.Positions.ContainsKey("duong-2")&&game.ValidationState.Positions.ContainsKey("cuc-3"),"Repeated species overwrite another instance");
                Require(root.Q<Label>(className:"progress-count").text=="18 / 18","Finale progress is not 18/18");
                Capture(textures[0],"level-10-complete");Press(root,"finish");yield return null;yield return null;
                Require(PlayerPrefs.GetInt(Progress+"Completed")==10,"Chapter completion was not persisted");
                Require(root.Q<Button>("result-next").text=="Sang chương 2","Mia finale does not unlock chapter two");
                Press(root,"result-map");yield return null;yield return null;
                Require(root.Q("chapter-map")!=null&&root.Q<Label>(className:"chapter-progress").text=="10 / 10 luống hoàn thành","Chapter ending did not return to a completed map");
                Require(root.Query(className:"chapter-star").ToList().Count==10,"Completed map must have ten stickers");
                Capture(textures[0],"map-complete");passed.Add("Finale has independent 2 sunflowers and 3 daisies, satisfies 18/18 requirements and returns to the ten-star chapter map");
                game.enabled=false;game.enabled=true;yield return null;yield return null;Press(root,"resume");yield return null;yield return null;
                Require(root.Q<Label>(className:"chapter-progress").text=="10 / 10 luống hoàn thành","Finished chapter was lost after reload");
                Require(PlayerPrefs.GetInt("GardenPuzzle.ProgressV1.Unlocked",-1)==legacyUnlocked&&PlayerPrefs.GetInt("GardenPuzzle.ProgressV1.LastLevel",-1)==legacyLast,"Legacy prototype progress was changed");
                passed.Add("Completed chapter survives reload and the original V1 prototype save stays untouched");
            }
            finally
            {
                game.enabled=false;
                foreach(var item in savedScores){if(item.Value.HasValue)PlayerPrefs.SetInt(item.Key,item.Value.Value);else PlayerPrefs.DeleteKey(item.Key);}
                if(hadCompleted)PlayerPrefs.SetInt(Progress+"Completed",savedCompleted);else PlayerPrefs.DeleteKey(Progress+"Completed");
                if(hadLast)PlayerPrefs.SetInt(Progress+"LastLevel",savedLast);else PlayerPrefs.DeleteKey(Progress+"LastLevel");PlayerPrefs.Save();
                doc.panelSettings.targetTexture=previous;game.enabled=true;Application.runInBackground=background;
                foreach(var rt in textures){rt.Release();UnityEngine.Object.DestroyImmediate(rt);}
            }
        }
        private static void Reload(GardenGame game,int completed,int level)
        {
            game.enabled=false;PlayerPrefs.SetInt(Progress+"Completed",completed);PlayerPrefs.SetInt(Progress+"LastLevel",level);PlayerPrefs.Save();game.enabled=true;
        }
        private static IEnumerable<object> Solve(GardenGame game,VisualElement root,LevelData level)
        {
            GardenSolver.CountSolutions(level,out var solution,1);Require(solution!=null,"Unsolvable chapter level");
            foreach(var item in solution)
            {
                var source=root.Q("plant-"+item.Key);var destination=root.Q("cell-"+item.Value.x+"-"+item.Value.y).worldBound.center;
                using(var down=PointerDownEvent.GetPooled(new Event{type=EventType.MouseDown,button=0,mousePosition=source.worldBound.center}))source.SendEvent(down);
                using(var move=PointerMoveEvent.GetPooled(new Event{type=EventType.MouseDrag,button=0,mousePosition=destination}))root.SendEvent(move);
                using(var up=PointerUpEvent.GetPooled(new Event{type=EventType.MouseUp,button=0,mousePosition=destination}))root.SendEvent(up);
                yield return null;yield return null;
            }
            Require(game.ValidationState.IsComplete&&root.Q<Button>("finish").enabledSelf,"Solved chapter level cannot confirm");
        }
        private static void Submit(Button button){Require(button!=null,"Button missing");button.Focus();using(var evt=NavigationSubmitEvent.GetPooled())button.SendEvent(evt);}
        private static void Press(VisualElement root,string name)=>Submit(root.Q<Button>(name));
        private static bool Inside(Rect p,Rect c)=>c.xMin>=p.xMin-2&&c.xMax<=p.xMax+2&&c.yMin>=p.yMin-2&&c.yMax<=p.yMax+2;
        private static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
        private static RenderTexture NewTexture(int w,int h){var rt=new RenderTexture(w,h,24);rt.Create();return rt;}
        private static void Capture(RenderTexture rt,string name)
        {
            var previous=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(rt.width,rt.height,TextureFormat.RGBA32,false);
            image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Folder,name+".png"),image.EncodeToPNG());
            RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(image);
        }
    }
}
