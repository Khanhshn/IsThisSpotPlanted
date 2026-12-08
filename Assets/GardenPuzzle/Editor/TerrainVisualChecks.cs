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
    public static class TerrainVisualChecks
    {
        private static IEnumerator current;
        private static int lastFrame;
        private static readonly List<string> passed=new List<string>();
        private static string Folder=>Path.GetFullPath(Path.Combine(Application.dataPath,"../Docs/Art/TerrainRefresh"));

        [MenuItem("Garden Puzzle/Validate Terrain Tiles")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying||current!=null)throw new InvalidOperationException("Enter Play Mode; run one terrain check at a time.");
            foreach(var file in new[]{"GrassLawn-v3","WaterTile-v2","FertileSoil-v2","WormHead-v1","ProgressStickers-v1"})
            {
                var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/GardenPuzzle/Resources/Garden/Art/"+file+".png");
                if(importer==null)throw new InvalidOperationException("Terrain image missing: "+file);
                importer.npotScale=TextureImporterNPOTScale.None;importer.alphaIsTransparency=true;
                importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;
                importer.maxTextureSize=file=="WaterTile-v2"||file=="FertileSoil-v2"?512:1024;
                importer.wrapMode=TextureWrapMode.Clamp;importer.SaveAndReimport();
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
                Debug.Log("GARDEN_TERRAIN_CHECKS_PASSED: "+passed.Count);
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
            var rt=new RenderTexture(1920,1080,24);rt.Create();doc.panelSettings.targetTexture=rt;Application.runInBackground=true;
            var catalog=JsonUtility.FromJson<LevelCatalog>(Resources.Load<TextAsset>("Garden/Levels").text);
            try
            {
                for(int index=0;index<catalog.levels.Length;index++)
                {
                    game.ValidationLoadLevel(index);yield return null;yield return null;yield return null;
                    Require(root.Q(className:"stage-hint")==null,"Instruction lines remain below the bed");
                    Require(root.Q(className:"environment-name")==null,"Terrain labels remain");
                    var level=catalog.levels[index];
                    var lawn=root.Q(className:"garden-lawn");
                    bool pond=level.chapterId=="sue";
                    if(pond)
                    {
                        Require(lawn==null&&root.Q("garden-frame")==null,"Pond is still enclosed in a planting bed");
                        var backdrop=root.Q(className:"garden-backdrop");
                        Require(backdrop.style.backgroundImage.value.texture==Resources.Load<Texture2D>("Garden/Art/SuePondBackdrop-v2"),"Pond meadow backdrop missing");
                    }
                    else Require(lawn?.style.backgroundImage.value.texture==Resources.Load<Texture2D>("Garden/Art/GrassLawn-v3"),"Continuous grass texture missing");
                    for(int y=0;y<level.height;y++)for(int x=0;x<level.width;x++)
                    {
                        var at=new Cell(x,y);var slot=root.Q("cell-"+x+"-"+y);
                        bool water=LevelData.Has(level.water,at),fertilizer=LevelData.Has(level.fertilizer,at);
                        if(!level.IsPlantable(at)&&!water&&!fertilizer)
                        {
                            Require(slot.Q(className:"terrain-tile")==null,"Rock still has a soil tile");
                            Require(slot.Q("terrain-rock")!=null,"Rock artwork missing");
                            Require(slot.resolvedStyle.backgroundColor.a==0,"Rock still has a filled square background");
                        }
                        else
                        {
                            string kind=water?"water":fertilizer?"fertilizer":"soil";
                            string texture=fertilizer?"FertileSoil-v2":null;
                            var tile=slot.Q("terrain-"+kind);
                            Require(tile!=null,"Terrain layer missing at "+at);
                            Require(texture==null?tile.style.backgroundImage.value.texture==null:tile.style.backgroundImage.value.texture==Resources.Load<Texture2D>("Garden/Art/"+texture),"Wrong terrain artwork at "+at);
                            Require(slot.Q("terrain-rock")==null,"Unexpected object on a water/soil tile");
                        }
                    }
                    if(index==0||index==catalog.levels.Length-1)Capture(rt,"level-"+(index+1).ToString("00"));
                    passed.Add("Level "+level.id+": "+(pond?"unframed meadow and pond":"framed garden and lawn")+" match terrain data");
                }
            }
            finally
            {
                game.ValidationLoadLevel(original);doc.panelSettings.targetTexture=previous;Application.runInBackground=background;
                rt.Release();UnityEngine.Object.DestroyImmediate(rt);
            }
        }
        private static void Require(bool condition,string message) {if(!condition)throw new InvalidOperationException(message);}
        private static void Capture(RenderTexture rt,string name)
        {
            var previous=RenderTexture.active;RenderTexture.active=rt;
            var image=new Texture2D(rt.width,rt.height,TextureFormat.RGBA32,false);
            image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Folder,name+".png"),image.EncodeToPNG());
            RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(image);
        }
    }
}
