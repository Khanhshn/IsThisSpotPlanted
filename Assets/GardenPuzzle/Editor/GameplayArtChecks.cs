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
    public static class GameplayArtChecks
    {
        private static IEnumerator current;
        private static int lastFrame, movieFrame;
        private static readonly List<string> passed=new List<string>();
        private static string Folder=>Path.GetFullPath(Path.Combine(Application.dataPath,"../Docs/Art/GameplayPreview"));
        public static bool IsRunning=>current!=null;
        [MenuItem("Garden Puzzle/Validate Drag Eye Fix")]
        public static void ValidateDragEyeFix()
        {
            var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/GardenPuzzle/Resources/Garden/Art/PlantDragEyes-v2.png");
            Require(importer!=null,"Corrected drag sprite import is missing");
            importer.npotScale=TextureImporterNPOTScale.None;importer.alphaIsTransparency=true;
            importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.maxTextureSize=2048;importer.wrapMode=TextureWrapMode.Clamp;importer.SaveAndReimport();
            var corrected=Resources.Load<Texture2D>("Garden/Art/PlantDragEyes-v2");
            var original=Resources.Load<Texture2D>("Garden/Art/PlantExpressions-v1");
            Require(corrected!=null && corrected.width==corrected.height*2,"Expected two square corrected drag frames");
            foreach(string species in new[]{"gai","duong","cuc"})
            {
                var art=new PlantArt(species,0,false,false);var body=art.Q<PlantFrameImage>();
                Require(body.image==original,"Waiting pose changed for "+species);
                art.SetDragging(true);
                Require(art.Motion==PlantMotion.Dragged,"Dragging pose missing for "+species);
                Require(body.image==(species=="cuc"?original:corrected),"Wrong drag texture for "+species);
                if(species!="cuc")Require(body.uv==new Rect(species=="gai"?0:.5f,0,.5f,1),"Wrong corrected drag frame for "+species);
                art.SetDragging(false);Require(body.image==original,"Release did not restore original atlas for "+species);
            }
            Directory.CreateDirectory(Folder);
            File.WriteAllText(Path.Combine(Folder,"DragEyeFixChecks.txt"),"Passed: cactus and sunflower select corrected single-pupil drag frames; daisy and all waiting/released poses keep the original atlas.\n");
            Debug.Log("GARDEN_DRAG_EYE_FIX_PASSED");
        }
        [MenuItem("Garden Puzzle/Validate Garden Art And Motion")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying||current!=null)throw new InvalidOperationException("Enter Play Mode and run one art check at a time.");
            Directory.CreateDirectory(Folder);Directory.CreateDirectory(Path.Combine(Folder,"Frames"));
            passed.Clear();movieFrame=0;lastFrame=Time.frameCount;current=Exercise();EditorApplication.update+=Step;
        }
        private static void Step()
        {
            EditorApplication.QueuePlayerLoopUpdate();if(Time.frameCount==lastFrame)return;lastFrame=Time.frameCount;
            try
            {
                if(current.MoveNext())return;
                current=null;EditorApplication.update-=Step;File.WriteAllLines(Path.Combine(Folder,"Checks.txt"),passed);
                File.WriteAllText(Path.Combine(Folder,"Frames","FrameCount.txt"),movieFrame.ToString());
                Debug.Log("GARDEN_ART_CHECKS_PASSED: "+passed.Count);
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
            int original=game.ValidationLevelIndex;var originalTexture=doc.panelSettings.targetTexture;
            bool background=Application.runInBackground;Application.runInBackground=true;
            var textures=new List<RenderTexture>();
            try
            {
                foreach(var size in new[]{new Vector2Int(1920,1080),new Vector2Int(1024,768),new Vector2Int(2560,1080)})
                {
                    var rt=NewTexture(size.x,size.y);textures.Add(rt);doc.panelSettings.targetTexture=rt;
                    game.ValidationLoadLevel(9);yield return null;yield return null;yield return null;
                    var board=root.Q(className:"board");
                    Require(root.Q("plant-tray").worldBound.xMax<board.worldBound.xMin,"Left plants overlap widest board");
                    Require(root.Q("plant-tray-right").worldBound.xMin>board.worldBound.xMax,"Right plants overlap widest board");
                    foreach(var name in new[]{"confirmation-book","plant-tray","plant-tray-right","game-menu"})
                        Require(Inside(root.worldBound,root.Q(name).worldBound),name+" outside viewport");
                    Capture(rt,"layout-"+size.x+"x"+size.y);
                    passed.Add(size.x+"x"+size.y+": widest grid, both waiting zones and notebook fit");
                }
                var movie=NewTexture(960,540);textures.Add(movie);doc.panelSettings.targetTexture=movie;
                game.ValidationLoadLevel(5);yield return null;yield return null;yield return null;
                var flower=root.Q("plant-hoa_giay-1").Q<PlantArt>();
                Require(flower!=null,"Generated bougainvillea sprite missing");
                Require(root.Q("plant-tray-right").childCount>0,"Right waiting zone has no plants");
                float until=Time.realtimeSinceStartup+5;bool blink=false;
                while(Time.realtimeSinceStartup<until&&!blink){blink=flower.IsBlinking;yield return null;}
                Require(blink,"Waiting plant never blinked");passed.Add("Waiting plants blink on the live unscaled animation clock");
                Caption(root,"CHỜ · Đung đưa và chớp mắt");
                foreach(var wait in Record(movie,1.2f))yield return wait;

                var wrong=root.Q("cell-0-0").worldBound.center;
                DragStart(root,root.Q("plant-hoa_giay-1"),wrong);yield return null;yield return null;
                Require(root.Q(className:"drag-ghost").Q<PlantArt>().Motion==PlantMotion.Dragged,"Dragged pose missing");
                Caption(root,"KÉO · Nhấc lên và nghiêng theo chuột");
                foreach(var wait in Record(movie,1.1f))yield return wait;
                DragEnd(root,wrong);yield return null;
                Require(game.ValidationState.Positions["hoa_giay-1"].Equals(new Cell(0,0)),"Valid but unhappy placement was rejected");
                Require(root.Q<PlantArt>("board-art-hoa_giay-1").Motion==PlantMotion.Unhappy,"Unhappy drop reaction missing");
                Capture(movie,"unhappy");Caption(root,"CHƯA VỪA Ý · Giữ cây trên ô đất, báo yêu cầu chưa đạt");
                foreach(var wait in Record(movie,1.1f))yield return wait;
                passed.Add("Dragged pose and valid-but-unsatisfied drop reaction work");

                var oldCell=game.ValidationState.Positions["hoa_giay-1"];
                var blocked=root.Q("cell-0-1").worldBound.center;
                DragStart(root,root.Q("cell-0-0"),blocked);yield return null;DragEnd(root,blocked);yield return null;
                Require(game.ValidationState.Positions["hoa_giay-1"].Equals(oldCell),"Dropping on water moved or removed the plant");
                Require(root.Q<PlantArt>("board-art-hoa_giay-1").Motion==PlantMotion.Unhappy,"Invalid drop gave no reaction");
                passed.Add("Blocked drop preserves placement and gives a short rejection reaction");

                var good=root.Q("cell-2-2").worldBound.center;
                DragStart(root,root.Q("cell-0-0"),good);yield return null;DragEnd(root,good);yield return null;
                Require(root.Q<PlantArt>("board-art-hoa_giay-1").IsCelebrating,"Satisfied drop did not celebrate");
                Capture(movie,"happy");Caption(root,"VỪA Ý · Nảy vui và đổi biểu cảm");
                foreach(var wait in Record(movie,1.2f))yield return wait;
                Require(!root.Q<PlantArt>("board-art-hoa_giay-1").IsCelebrating,"Happy reaction did not stop");
                passed.Add("Satisfied drop celebrates once, settles and keeps its happy face");

                var adjacent=root.Q("cell-2-1").worldBound.center;
                DragStart(root,root.Q("plant-tulip-1"),adjacent);yield return null;DragEnd(root,adjacent);yield return null;
                Require(root.Q<PlantArt>("board-art-hoa_giay-1").Motion==PlantMotion.Unhappy,"New neighbour did not update bougainvillea feedback");
                passed.Add("A new neighbour updates the reaction of a previously happy plant");
                var right=root.Q("plant-tray-right");
                DragStart(root,root.Q("cell-2-1"),right.worldBound.center);yield return null;DragEnd(root,right.worldBound.center);yield return null;
                Require(!game.ValidationState.Positions.ContainsKey("tulip-1"),"Right waiting zone did not remove plant");
                passed.Add("Dragging back to the right waiting zone removes the plant");

                DragStart(root,root.Q("cell-2-2"),adjacent);yield return null;
                using(var key=KeyDownEvent.GetPooled('\0',KeyCode.Escape,EventModifiers.None))root.SendEvent(key);
                yield return null;Require(root.Q(className:"drag-ghost")==null,"Escape left a drag ghost behind");
                Require(game.ValidationState.Positions["hoa_giay-1"].Equals(new Cell(2,2)),"Escape changed placement");
                passed.Add("Escape restores the picked-up plant without changing the board");

                var still=new PlantArt("hoa_giay",1,true,false){style={width=120,height=120}};root.Add(still);yield return null;
                Require(!still.IsCelebrating,"Disabled animations still celebrated");
                var body=still.Q<PlantFrameImage>();float angle=body.style.rotate.value.angle.value;
                foreach(var wait in Wait(.3f))yield return wait;
                Require(Mathf.Approximately(angle,body.style.rotate.value.angle.value),"Disabled animation still moved");
                still.RemoveFromHierarchy();passed.Add("Animation opt-out holds the sprite still");

                doc.panelSettings.targetTexture=textures[0];game.ValidationLoadLevel(5);yield return null;yield return null;
                Capture(textures[0],"gameplay-1920x1080");
            }
            finally
            {
                game.ValidationLoadLevel(original);doc.panelSettings.targetTexture=originalTexture;
                foreach(var rt in textures){rt.Release();UnityEngine.Object.DestroyImmediate(rt);}
                Application.runInBackground=background;
            }
        }
        private static RenderTexture NewTexture(int width,int height) {var rt=new RenderTexture(width,height,24);rt.Create();return rt;}
        private static void DragStart(VisualElement root,VisualElement source,Vector2 destination)
        {
            using(var down=PointerDownEvent.GetPooled(new Event{type=EventType.MouseDown,button=0,mousePosition=source.worldBound.center}))source.SendEvent(down);
            using(var move=PointerMoveEvent.GetPooled(new Event{type=EventType.MouseDrag,button=0,mousePosition=destination}))root.SendEvent(move);
        }
        private static void DragEnd(VisualElement root,Vector2 destination)
        {
            using(var up=PointerUpEvent.GetPooled(new Event{type=EventType.MouseUp,button=0,mousePosition=destination}))root.SendEvent(up);
        }
        private static IEnumerable<object> Wait(float seconds)
        {
            float until=Time.realtimeSinceStartup+seconds;while(Time.realtimeSinceStartup<until)yield return null;
        }
        private static IEnumerable<object> Record(RenderTexture rt,float seconds)
        {
            float until=Time.realtimeSinceStartup+seconds,next=0;
            while(Time.realtimeSinceStartup<until)
            {
                if(Time.realtimeSinceStartup>=next){Capture(rt,"Frames/"+(movieFrame++).ToString("0000"));next=Time.realtimeSinceStartup+.1f;}
                yield return null;
            }
        }
        private static void Caption(VisualElement root,string text)
        {
            root.Q("motion-caption")?.RemoveFromHierarchy();
            var caption=new Label(text){name="motion-caption",pickingMode=PickingMode.Ignore};
            caption.style.position=Position.Absolute;caption.style.left=20;caption.style.top=88;
            caption.style.fontSize=24;caption.style.backgroundColor=PlantArt.Hex("FFE6B3");caption.style.color=PlantArt.Hex("3D3B58");root.Add(caption);
        }
        private static bool Inside(Rect outer,Rect inner)=>inner.xMin>=outer.xMin-2&&inner.yMin>=outer.yMin-2&&inner.xMax<=outer.xMax+2&&inner.yMax<=outer.yMax+2;
        private static void Require(bool condition,string message) {if(!condition)throw new InvalidOperationException(message);}
        private static void Capture(RenderTexture rt,string name)
        {
            var original=RenderTexture.active;RenderTexture.active=rt;
            var image=new Texture2D(rt.width,rt.height,TextureFormat.RGBA32,false);image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();
            File.WriteAllBytes(Path.Combine(Folder,name+".png"),image.EncodeToPNG());RenderTexture.active=original;UnityEngine.Object.DestroyImmediate(image);
        }
    }
}
