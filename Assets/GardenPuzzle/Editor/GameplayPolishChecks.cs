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
    public static class GameplayPolishChecks
    {
        private static IEnumerator current;
        private static int lastFrame;
        private static readonly List<string> passed=new List<string>();
        private static string Folder=>Path.GetFullPath(Path.Combine(Application.dataPath,"../Docs/Art/GameplayPolish"));

        [MenuItem("Garden Puzzle/Validate Gameplay Polish")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying||current!=null)throw new InvalidOperationException("Enter Play Mode first; run one check at a time.");
            foreach(var file in new[]{"GrassLawn-v3","WormHead-v1","ProgressStickers-v1"})
            {
                var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/GardenPuzzle/Resources/Garden/Art/"+file+".png");
                importer.npotScale=TextureImporterNPOTScale.None;importer.alphaIsTransparency=file!="GrassLawn-v3";
                importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;
                importer.maxTextureSize=1024;importer.wrapMode=TextureWrapMode.Clamp;importer.SaveAndReimport();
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
                Debug.Log("GARDEN_POLISH_CHECKS_PASSED: "+passed.Count);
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
            int original=game.ValidationLevelIndex;bool background=Application.runInBackground;var previous=doc.panelSettings.targetTexture;
            var textures=new List<RenderTexture>();Application.runInBackground=true;
            var rt=NewTexture(1920,1080);textures.Add(rt);doc.panelSettings.targetTexture=rt;
            var catalog=JsonUtility.FromJson<LevelCatalog>(Resources.Load<TextAsset>("Garden/Levels").text);
            try
            {
                for(int index=0;index<catalog.levels.Length;index++)
                {
                    game.ValidationLoadLevel(index);yield return null;yield return null;yield return null;
                    foreach(var css in new[]{"layers","layer-chip","compass","waiting-caption","plant-caption","cell-name","eyebrow","dock-title","book-line","book-status"})
                        Require(root.Q(className:css)==null,"Redundant UI remains: "+css);
                    var inspector=root.Q(className:"inspector");
                    Require(inspector.Q<PlantArt>()==null,"Portrait remains in the requirement panel");
                    var requests=inspector.Q(className:"requests");
                    Require(requests.resolvedStyle.backgroundColor.g>inspector.resolvedStyle.backgroundColor.g,"Requirement list has no lighter region");
                    foreach(var cell in root.Query(className:"cell").ToList())Require(cell.resolvedStyle.borderTopColor.a==0,"Cell border visible at rest");
                    Require(root.Q<Label>(className:"progress-count").text=="0 / "+catalog.levels[index].RequirementCount,"Wrong initial requirement count");
                    if(catalog.levels[index].worms.Length>0)Require(root.Q("worm-head")!=null,"Earthworm character head missing");
                    if(index==6||index==9)Capture(rt,"level-"+(index+1).ToString("00")+"-idle");
                    var source=root.Q("plant-"+catalog.levels[index].plants[0].id);
                    var target=root.Q("cell-0-0");
                    StartDrag(root,source,target.worldBound.center);yield return null;yield return null;
                    Require(root.Q(className:"board").ClassListContains("is-dragging"),"Drag grid did not appear");
                    var outline=root.Q("light-0-0")??target;
                    Require(outline.resolvedStyle.borderTopWidth<=1.1f&&outline.resolvedStyle.borderTopColor.a>0,"Drag border is absent or too thick");
                    if(index==3 || index==5)
                    {
                        Capture(rt,"light-regions-level-"+(index+1).ToString("00"));
                        var cue=target.Q(className:"light-drop-cue");
                        Require(target.resolvedStyle.backgroundColor.a==0,"Drop target overpaints a light region");
                        Require((cue.resolvedStyle.display==DisplayStyle.Flex)==target.ClassListContains("drop-target"),"Light region drop cue disagrees with pointer state");
                        bool horizontal=index==5;
                        var first=root.Q("light-0-0");
                        var next=root.Q(horizontal?"light-1-0":"light-0-1");
                        if(horizontal)
                            Require(Mathf.Abs(first.worldBound.xMax-next.worldBound.xMin)<.05f&&first.resolvedStyle.borderRightColor.a==0&&next.resolvedStyle.borderLeftColor.a==0,"Horizontal shade junction shows a gap or border");
                        else
                            Require(Mathf.Abs(first.worldBound.yMax-next.worldBound.yMin)<.05f&&first.resolvedStyle.borderBottomColor.a==0&&next.resolvedStyle.borderTopColor.a==0,
                                "Vertical shade junction shows a gap or border: ends "+first.worldBound.yMax+" / "+next.worldBound.yMin+", alpha "+first.resolvedStyle.borderBottomColor.a+" / "+next.resolvedStyle.borderTopColor.a);
                        var sunny=root.Q("light-2-0");
                        var below=root.Q("light-2-1");
                        Require(Mathf.Abs(sunny.worldBound.yMax-below.worldBound.yMin)<.05f&&sunny.resolvedStyle.borderBottomColor.a==0&&below.resolvedStyle.borderTopColor.a==0,"Vertical sunlight junction shows a gap or border");
                        Require(sunny.resolvedStyle.borderRightColor.a>0,"Sunlight perimeter is missing during drag");
                        passed.Add("Level "+(index+1)+": connected shade and sun meet flush with hidden inner borders while dragging");
                    }
                    if(index==9)Capture(rt,"level-10-drag");
                    using(var up=PointerUpEvent.GetPooled(new Event{type=EventType.MouseUp,button=0,mousePosition=target.worldBound.center}))root.SendEvent(up);
                    yield return null;yield return null;
                    Require(!root.Q(className:"board").ClassListContains("is-dragging"),"Drag grid remained after release");
                    var selected=game.ValidationState.Level.FindPlant(catalog.levels[index].plants[0].id);
                    Require(root.Q<Label>(className:"plant-name").text==selected.name,"Selected name missing in requirement panel");
                    Require(root.Q<Label>(className:"progress-count").text==game.ValidationState.SatisfiedRequirements+" / "+catalog.levels[index].RequirementCount,"Progress count does not track fulfilled requirements");
                    passed.Add("Level "+(index+1)+": minimal panels, continuous grass, happy progress, thin borders only while dragging");
                }
                game.ValidationLoadLevel(9);yield return null;yield return null;
                GardenSolver.CountSolutions(catalog.levels[9],out var solution,1);
                foreach(var item in solution)
                {
                    var destination=root.Q("cell-"+item.Value.x+"-"+item.Value.y).worldBound.center;
                    StartDrag(root,root.Q("plant-"+item.Key),destination);
                    using(var up=PointerUpEvent.GetPooled(new Event{type=EventType.MouseUp,button=0,mousePosition=destination}))root.SendEvent(up);
                    yield return null;yield return null;
                }
                Require(root.Q<Label>(className:"progress-count").text=="18 / 18"&&root.Q<Button>("finish").enabledSelf,"Completed progress did not reach 18/18");
                Capture(rt,"level-10-complete");passed.Add("All 18 requirements enable perfect confirmation");
                foreach(var size in new[]{new Vector2Int(1024,768),new Vector2Int(2560,1080)})
                {
                    var layout=NewTexture(size.x,size.y);textures.Add(layout);doc.panelSettings.targetTexture=layout;
                    game.ValidationLoadLevel(9);yield return null;yield return null;yield return null;
                    foreach(var name in new[]{"confirmation-book","plant-tray","plant-tray-right","game-menu"})
                        Require(Inside(root.worldBound,root.Q(name).worldBound),"Layout outside viewport: "+name);
                    Capture(layout,"layout-"+size.x+"x"+size.y);passed.Add(size.x+"x"+size.y+": panels and waiting plants fit");
                }
                doc.panelSettings.targetTexture=rt;game.ValidationLoadLevel(0);yield return null;yield return null;
                var samples=new List<PlantArt>();var observed=new HashSet<string>();
                foreach(string species in new[]{"duong","tulip","cuc","loa_ken","hoa_giay"})
                {
                    var art=new PlantArt(species){style={position=Position.Absolute,left=420+samples.Count*130,top=650,width=132,height=132}};
                    root.Add(art);samples.Add(art);
                }
                float until=Time.realtimeSinceStartup+5.5f;
                while(Time.realtimeSinceStartup<until&&observed.Count<5)
                {
                    foreach(var art in samples)if(art.IsBlinking)
                    {
                        PlantGroundingChecks.AssertGrounded(art);
                        observed.Add(art.Species);
                    }
                    yield return null;
                }
                Require(observed.Count==5,"Not all five chapter species blinked");
                foreach(var art in samples)art.RemoveFromHierarchy();
                passed.Add("All five chapter species blink on the live clock with authored atlas baseline shifts compensated; happy closed-eye faces stay stable");
                GameplayArtChecks.ValidateDragEyeFix();passed.Add("Corrected single-pupil sunflower and cactus drag sprites preserved");
            }
            finally
            {
                PlantGroundingChecks.ReleaseReadbacks();
                game.ValidationLoadLevel(original);doc.panelSettings.targetTexture=previous;Application.runInBackground=background;
                foreach(var texture in textures){texture.Release();UnityEngine.Object.DestroyImmediate(texture);}
            }
        }
        private static RenderTexture NewTexture(int w,int h){var rt=new RenderTexture(w,h,24);rt.Create();return rt;}
        private static bool Inside(Rect p,Rect c)=>c.xMin>=p.xMin-2&&c.xMax<=p.xMax+2&&c.yMin>=p.yMin-2&&c.yMax<=p.yMax+2;
        private static void StartDrag(VisualElement root,VisualElement source,Vector2 destination)
        {
            using(var down=PointerDownEvent.GetPooled(new Event{type=EventType.MouseDown,button=0,mousePosition=source.worldBound.center}))source.SendEvent(down);
            using(var move=PointerMoveEvent.GetPooled(new Event{type=EventType.MouseDrag,button=0,mousePosition=destination}))root.SendEvent(move);
        }
        private static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
        private static void Capture(RenderTexture rt,string name)
        {
            var previous=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(rt.width,rt.height,TextureFormat.RGBA32,false);
            image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Folder,name+".png"),image.EncodeToPNG());
            RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(image);
        }
    }
}
