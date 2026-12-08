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
    public static class ScoringChecks
    {
        private const string Prefix="GardenPuzzle.ProgressV2.";
        private static IEnumerator current;
        private static int lastFrame;
        private static readonly List<string> passed=new List<string>();
        private static string Folder=>Path.GetFullPath(Path.Combine(Application.dataPath,"../Docs/Art/Scoring"));

        [MenuItem("Garden Puzzle/Validate Silver Gold Scoring")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying||current!=null)throw new InvalidOperationException("Enter Play Mode and run one scoring check at a time.");
            Directory.CreateDirectory(Folder);passed.Clear();lastFrame=Time.frameCount;current=Exercise();EditorApplication.update+=Step;
        }
        private static void Step()
        {
            EditorApplication.QueuePlayerLoopUpdate();if(Time.frameCount==lastFrame)return;lastFrame=Time.frameCount;
            try
            {
                if(current.MoveNext())return;
                current=null;EditorApplication.update-=Step;File.WriteAllLines(Path.Combine(Folder,"Checks.txt"),passed);
                Debug.Log("GARDEN_SCORING_CHECKS_PASSED: "+passed.Count);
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
            var catalog=JsonUtility.FromJson<LevelCatalog>(Resources.Load<TextAsset>("Garden/Levels").text);
            var saved=new Dictionary<string,int?>();SaveKey(saved,Prefix+"Completed");SaveKey(saved,Prefix+"LastLevel");
            foreach(var level in catalog.levels){SaveKey(saved,Prefix+"Score."+level.id);SaveKey(saved,Prefix+"ScoreTotal."+level.id);}
            int legacy=PlayerPrefs.GetInt("GardenPuzzle.ProgressV1.Unlocked",-1);
            bool background=Application.runInBackground;var previous=doc.panelSettings.targetTexture;var textures=new List<RenderTexture>();
            var main=NewTexture(1920,1080);textures.Add(main);doc.panelSettings.targetTexture=main;Application.runInBackground=true;
            try
            {
                foreach(var level in catalog.levels)PlayerPrefs.DeleteKey(Prefix+"Score."+level.id);
                Reload(game,0,0);yield return null;yield return null;
                game.ValidationLoadLevel(2);yield return null;yield return null;
                Drag(root,root.Q("plant-duong-1"),root.Q("cell-0-0").worldBound.center);yield return null;yield return null;
                Require(game.ValidationState.SatisfiedRequirements==1&&game.ValidationState.TotalRequirements==4&&!root.Q<Button>("finish").enabledSelf,"Below one third must not pass");
                passed.Add("1/4 requirements keeps Confirm disabled");

                Reload(game,1,1);yield return null;yield return null;Press(root,"resume");yield return null;yield return null;
                Require(root.Q("map-level-01").Q(className:"gold-star")!=null,"A previously perfect V2 completion lost its gold migration");
                Press(root,"map-level-02");yield return null;yield return null;
                Drag(root,root.Q("plant-duong-1"),root.Q("cell-0-0").worldBound.center);yield return null;yield return null;
                Require(game.ValidationState.Positions.Count==1&&game.ValidationState.SatisfiedRequirements==1&&game.ValidationState.TotalRequirements==3,"Expected one of three requirements with only one plant placed");
                Require(root.Q<Button>("finish").enabledSelf&&root.Q<Label>(className:"progress-count").text=="1 / 3","Exact one-third confirmation failed");
                Press(root,"finish");yield return null;yield return null;
                Require(root.Q<Label>(className:"result-rating").text=="SAO BẠC"&&root.Q<Label>(className:"result-score-count").text=="1 / 3","Partial pass did not show a silver result");
                Require(PlayerPrefs.GetInt(Prefix+"Score.mia-02")==1&&PlayerPrefs.GetInt(Prefix+"Completed")==2,"Silver pass did not save or unlock the next level");
                passed.Add("Exactly 1/3 passes with two plants still in the tray, awards silver and unlocks the next level");
                foreach(var step in ResultLayouts(doc,root,textures,"silver"))yield return step;
                doc.panelSettings.targetTexture=main;yield return null;yield return null;
                Press(root,"result-next");yield return null;yield return null;
                Require(game.ValidationLevelIndex==2,"Silver Next did not enter the next level");
                Press(root,"game-map");yield return null;yield return null;
                Require(root.Q("map-level-02").Q(className:"silver-star")!=null,"Map did not show the saved silver star");
                Capture(main,"map-silver");passed.Add("Silver Next and map marker work");

                Press(root,"map-level-02");yield return null;yield return null;
                foreach(var step in Solve(game,root,catalog.levels[1]))yield return step;
                Press(root,"finish");yield return null;yield return null;
                Require(root.Q<Label>(className:"result-rating").text=="SAO VÀNG"&&root.Q<Label>(className:"result-score-count").text=="3 / 3","100% did not award perfect gold");
                Require(PlayerPrefs.GetInt(Prefix+"Score.mia-02")==3,"Gold did not upgrade the saved score");
                passed.Add("3/3 requirements upgrades silver to perfect gold");
                foreach(var step in ResultLayouts(doc,root,textures,"gold"))yield return step;
                doc.panelSettings.targetTexture=main;yield return null;yield return null;
                Press(root,"result-retry");yield return null;yield return null;
                Press(root,"game-map");yield return null;yield return null;
                Require(root.Q("map-level-02").Q(className:"gold-star")!=null,"Map did not upgrade the silver marker to gold");
                Capture(main,"map-gold");
                Press(root,"map-level-02");yield return null;yield return null;
                Require(game.ValidationState.Positions.Count==0,"Map did not resume the clean replay board");
                Drag(root,root.Q("plant-duong-1"),root.Q("cell-0-0").worldBound.center);yield return null;yield return null;
                Press(root,"finish");yield return null;yield return null;
                Require(root.Q<Label>(className:"result-rating").text=="SAO BẠC"&&PlayerPrefs.GetInt(Prefix+"Score.mia-02")==3,"Lower replay score erased gold or misreported the current run");
                Press(root,"result-retry");yield return null;yield return null;
                Require(game.ValidationState.Positions.Count==0&&!root.Q<Button>("finish").enabledSelf&&PlayerPrefs.GetInt(Prefix+"Score.mia-02")==3,"Retry did not reset the board while preserving best score");
                passed.Add("A lower replay stays silver for that run, preserves best gold, and Retry starts a clean board");
                game.enabled=false;game.enabled=true;yield return null;yield return null;Press(root,"resume");yield return null;yield return null;
                Require(root.Q("map-level-02").Q(className:"gold-star")!=null,"Best gold did not survive reload");
                passed.Add("Best score and gold star survive component reload");

                Reload(game,9,9);yield return null;yield return null;Press(root,"resume");yield return null;yield return null;Press(root,"map-level-10");yield return null;yield return null;
                GardenSolver.CountSolutions(catalog.levels[9],out var finalSolution,1);
                foreach(var item in finalSolution)
                {
                    if(game.ValidationState.CanPass)break;
                    Drag(root,root.Q("plant-"+item.Key),root.Q("cell-"+item.Value.x+"-"+item.Value.y).worldBound.center);yield return null;yield return null;
                }
                Require(game.ValidationState.Positions.Count<8&&game.ValidationState.Rating==LevelRating.Silver,"Finale should permit a partial silver pass");
                Press(root,"finish");yield return null;yield return null;Capture(main,"chapter-end-silver");
                Require(root.Q<Button>("result-next").text=="Sang chương 2","Silver finale did not unlock chapter two");
                Press(root,"result-next");yield return null;yield return null;
                Require(root.Q<Label>(className:"chapter-title").text=="Hồ nhỏ của Sue"&&root.Q<Button>("map-level-01").enabledSelf
                    &&!root.Q<Button>("map-level-02").enabledSelf,"Chapter two map did not open with only its first level unlocked");
                Press(root,"chapter-prev");yield return null;yield return null;
                double slideDeadline=EditorApplication.timeSinceStartup+2;
                while(root.Query("chapter-map").ToList().Count==2&&EditorApplication.timeSinceStartup<slideDeadline)yield return null;
                Require(root.Query("chapter-map").ToList().Count==1,"Returning to the Mia map did not finish the slide");
                Require(root.Q<Label>(className:"chapter-progress").text=="10 / 10 luống hoàn thành"&&root.Q("map-level-10").Q(className:"silver-star")!=null,"Silver finale failed to complete the chapter");
                Capture(main,"map-chapter-silver");passed.Add("A partial silver finale completes the chapter and records a silver level-ten marker");
                Require(PlayerPrefs.GetInt(Prefix+"ScoreTotal.mia-10")==18,"Updated requirement denominator was not saved with the score");
                foreach(int index in new[]{8,9})
                {
                    string key=Prefix+"Score."+catalog.levels[index].id;
                    PlayerPrefs.DeleteKey(Prefix+"ScoreTotal."+catalog.levels[index].id);
                    int oldTotal=index==8?14:19;PlayerPrefs.SetInt(key,oldTotal-1);
                    Reload(game,10,index);yield return null;yield return null;Press(root,"resume");yield return null;yield return null;
                    Require(root.Q("map-level-"+(index+1).ToString("00")).Q(className:"silver-star")!=null,"A legacy partial score was promoted to gold");
                    PlayerPrefs.SetInt(key,oldTotal);Reload(game,10,index);yield return null;yield return null;Press(root,"resume");yield return null;yield return null;
                    Require(root.Q("map-level-"+(index+1).ToString("00")).Q(className:"gold-star")!=null,"A legacy perfect score lost gold");
                    passed.Add("Level "+(index+1)+": legacy silver stays silver and legacy gold stays gold after requirement merging");
                }
                Require(PlayerPrefs.GetInt("GardenPuzzle.ProgressV1.Unlocked",-1)==legacy,"Legacy prototype save was changed");
            }
            finally
            {
                game.enabled=false;
                foreach(var item in saved){if(item.Value.HasValue)PlayerPrefs.SetInt(item.Key,item.Value.Value);else PlayerPrefs.DeleteKey(item.Key);}PlayerPrefs.Save();
                doc.panelSettings.targetTexture=previous;game.enabled=true;Application.runInBackground=background;
                foreach(var rt in textures){rt.Release();UnityEngine.Object.DestroyImmediate(rt);}
            }
        }
        private static IEnumerable<object> ResultLayouts(UIDocument doc,VisualElement root,List<RenderTexture> textures,string rating)
        {
            foreach(var size in new[]{new Vector2Int(1920,1080),new Vector2Int(1024,768),new Vector2Int(2560,1080)})
            {
                var rt=NewTexture(size.x,size.y);textures.Add(rt);doc.panelSettings.targetTexture=rt;yield return null;yield return null;yield return null;
                foreach(string name in new[]{"result-next","result-retry","result-map"})Require(Inside(root.worldBound,root.Q(name).worldBound),"Result action outside viewport: "+name);
                Require(Inside(root.worldBound,root.Q(className:"result-star").worldBound),"Result star outside viewport");
                Capture(rt,rating+"-"+size.x+"x"+size.y);passed.Add(rating+" result fits "+size.x+"x"+size.y);
            }
        }
        private static IEnumerable<object> Solve(GardenGame game,VisualElement root,LevelData level)
        {
            GardenSolver.CountSolutions(level,out var solution,1);Require(solution!=null,"Missing solution");
            foreach(var item in solution){Drag(root,root.Q("plant-"+item.Key),root.Q("cell-"+item.Value.x+"-"+item.Value.y).worldBound.center);yield return null;yield return null;}
            Require(game.ValidationState.IsComplete,"Full solution did not satisfy all plants");
        }
        private static void Reload(GardenGame game,int complete,int level){game.enabled=false;PlayerPrefs.SetInt(Prefix+"Completed",complete);PlayerPrefs.SetInt(Prefix+"LastLevel",level);PlayerPrefs.Save();game.enabled=true;}
        private static void SaveKey(Dictionary<string,int?> saved,string key)=>saved[key]=PlayerPrefs.HasKey(key)?PlayerPrefs.GetInt(key):(int?)null;
        private static void Drag(VisualElement root,VisualElement source,Vector2 destination)
        {
            using(var down=PointerDownEvent.GetPooled(new Event{type=EventType.MouseDown,button=0,mousePosition=source.worldBound.center}))source.SendEvent(down);
            using(var move=PointerMoveEvent.GetPooled(new Event{type=EventType.MouseDrag,button=0,mousePosition=destination}))root.SendEvent(move);
            using(var up=PointerUpEvent.GetPooled(new Event{type=EventType.MouseUp,button=0,mousePosition=destination}))root.SendEvent(up);
        }
        private static void Press(VisualElement root,string name){var button=root.Q<Button>(name);Require(button!=null,"Missing button: "+name);button.Focus();using(var evt=NavigationSubmitEvent.GetPooled())button.SendEvent(evt);}
        private static RenderTexture NewTexture(int w,int h){var rt=new RenderTexture(w,h,24);rt.Create();return rt;}
        private static bool Inside(Rect p,Rect c)=>c.xMin>=p.xMin-2&&c.xMax<=p.xMax+2&&c.yMin>=p.yMin-2&&c.yMax<=p.yMax+2;
        private static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
        private static void Capture(RenderTexture rt,string name)
        {
            var previous=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(rt.width,rt.height,TextureFormat.RGBA32,false);
            image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Folder,name+".png"),image.EncodeToPNG());
            RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(image);
        }
    }
}
