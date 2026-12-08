using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GardenPuzzle.Presentation;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace GardenPuzzle.Editor
{
    public static class PlantGroundingChecks
    {
        private static IEnumerator current;
        private static int frame;
        private static readonly List<string> passed=new List<string>();
        private static readonly Dictionary<Texture,Texture2D> readable=new Dictionary<Texture,Texture2D>();
        private static readonly string[] Species={"gai","duong","cuc","xi","dau","oai","tulip","loa_ken","hoa_giay"};
        private static string Folder=>Path.GetFullPath(Path.Combine(Application.dataPath,"../Docs/Art/PlantGrounding"));

        [MenuItem("Garden Puzzle/Validate Plant Ground Contact")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying||current!=null)throw new InvalidOperationException("Enter Play Mode and run one grounding check at a time.");
            Directory.CreateDirectory(Folder);passed.Clear();frame=-1;current=Exercise();EditorApplication.update+=Step;
        }
        private static void Step()
        {
            EditorApplication.QueuePlayerLoopUpdate();if(frame==Time.frameCount)return;frame=Time.frameCount;
            try
            {
                if(current.MoveNext())return;current=null;EditorApplication.update-=Step;
                File.WriteAllLines(Path.Combine(Folder,"Checks.txt"),passed);Debug.Log("GARDEN_GROUNDING_CHECKS_PASSED: "+passed.Count);
            }
            catch(Exception error)
            {
                (current as IDisposable)?.Dispose();current=null;EditorApplication.update-=Step;
                File.WriteAllText(Path.Combine(Folder,"Checks.txt"),error.ToString());Debug.LogException(error);
            }
        }
        // Derive the contact point independently from the displayed source image's alpha pixels.
        public static void AssertGrounded(PlantArt art,float tolerance=2,float lift=0)
        {
            var image=art.Q<PlantFrameImage>();var source=image.image;
            if(!readable.TryGetValue(source,out var texture))
            {
                texture=new Texture2D(2,2,TextureFormat.RGBA32,false);
                texture.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(source)));readable.Add(source,texture);
            }
            var uv=image.uv;int left=Mathf.RoundToInt(uv.x*texture.width),bottom=Mathf.RoundToInt(uv.y*texture.height);
            int width=Mathf.RoundToInt(uv.width*texture.width),height=Mathf.RoundToInt(uv.height*texture.height);
            int minX=width,maxX=-1,minY=height;
            // Ignore only the Mia sheet's bottom gutter, where a following-row leaf can spill in.
            int gutter=source.name=="MiaFlowers-v1"?8:0;
            for(int y=gutter;y<height;y++)for(int x=0;x<width;x++)
            {
                if(texture.GetPixel(left+x,bottom+y).a<96f/255)continue;
                minX=Mathf.Min(minX,x);maxX=Mathf.Max(maxX,x);minY=Mathf.Min(minY,y);
            }
            if(maxX<0)throw new InvalidOperationException("No plant alpha pixels: "+art.Species);
            var rect=image.FrameRect;
            var foot=image.LocalToWorld(new Vector2(rect.x+(minX+maxX)*.5f/width*rect.width,rect.y+(height-1-minY)/(float)height*rect.height));
            var ground=art.LocalToWorld(new Vector2(art.layout.width*.5f,art.layout.height*311f/323.8f-lift));
            if(Vector2.Distance(foot,ground)>tolerance)
                throw new InvalidOperationException(art.Species+" "+art.Motion+" root misses ground by "+Vector2.Distance(foot,ground).ToString("F2")+"px");
        }
        private static IEnumerator Exercise()
        {
            var game=UnityEngine.Object.FindAnyObjectByType<GardenGame>();var doc=game.GetComponent<UIDocument>();var root=doc.rootVisualElement;
            var previous=doc.panelSettings.targetTexture;var mode=doc.panelSettings.scaleMode;float scale=doc.panelSettings.scale;
            bool background=Application.runInBackground;var texture=new RenderTexture(1920,1080,24);texture.Create();
            var overlay=new VisualElement();overlay.style.position=Position.Absolute;overlay.style.left=0;overlay.style.right=0;overlay.style.top=0;overlay.style.bottom=0;
            overlay.style.backgroundColor=(Color)new Color32(255,230,179,255);
            var font=Resources.Load<Font>("Garden/Fonts/Itim-Regular");overlay.style.unityFontDefinition=FontDefinition.FromFont(font);
            var samples=new List<PlantArt>();
            void Label(string text,float x,float y,float width,int size)
            {
                var label=new Label(text);label.style.position=Position.Absolute;label.style.left=x;label.style.top=y;label.style.width=width;label.style.height=50;label.style.fontSize=size;
                label.style.color=(Color)new Color32(61,59,88,255);label.style.unityTextAlign=TextAnchor.MiddleCenter;overlay.Add(label);
            }
            try
            {
                Application.runInBackground=true;doc.panelSettings.scaleMode=PanelScaleMode.ConstantPixelSize;doc.panelSettings.scale=1;doc.panelSettings.targetTexture=texture;root.Add(overlay);
                Label("GỐC CÂY CHẠM CÙNG MẶT ĐẤT · BỘ CŨ VÀ BỘ MIA",0,15,1920,36);
                string[] names={"Gai","Dương","Cúc","Xỉ","Dâu","Oải hương","Tulip","Loa kèn","Hoa giấy"};
                for(int row=0;row<3;row++)
                {
                    float top=150+row*290;
                    var lawn=new VisualElement();lawn.style.position=Position.Absolute;lawn.style.left=70;lawn.style.top=top-20;lawn.style.width=1780;lawn.style.height=180;
                    lawn.style.backgroundImage=Resources.Load<Texture2D>("Garden/Art/GrassLawn-v3");overlay.Add(lawn);
                    Label(row==0?"Chờ / đứng yên":row==1?"Đã thả đúng · vui":"Đã thả sai · không vui",0,top-85,1920,27);
                    for(int i=0;i<Species.Length;i++)
                    {
                        var art=new PlantArt(Species[i],row==0?0:row==1?1:-1,false,false);
                        art.style.position=Position.Absolute;art.style.left=100+i*195;art.style.top=top;art.style.width=132;art.style.height=132;overlay.Add(art);samples.Add(art);
                        var line=new VisualElement();line.style.position=Position.Absolute;line.style.left=95+i*195;line.style.top=top+132*311f/323.8f;line.style.width=142;line.style.height=1;
                        line.style.backgroundColor=(Color)new Color32(61,59,88,190);overlay.Add(line);Label(names[i],90+i*195,top+151,152,25);
                    }
                }
                yield return null;yield return null;yield return null;
                foreach(var art in samples){AssertGrounded(art);passed.Add(art.Species+": "+art.Mood+" expression contacts ground");}
                Capture(texture,"all-species-standing");
                foreach(var art in samples)art.SetDragging(true);
                yield return null;yield return null;
                foreach(var art in samples)AssertGrounded(art,2,8);
                passed.Add("All nine dragged poses share the same deliberate lift, including corrected single-pupil sprites");
                foreach(var art in samples)art.SetDragging(false);
                yield return null;yield return null;
                foreach(var art in samples)AssertGrounded(art);
                passed.Add("Releasing the drag restores the ground contact of every expression");
                foreach(var art in samples)art.RemoveFromHierarchy();samples.Clear();
                var observed=new HashSet<string>();
                for(int i=0;i<Species.Length;i++)
                {
                    var art=new PlantArt(Species[i]);art.style.position=Position.Absolute;art.style.left=100+i*195;art.style.top=400;art.style.width=132;art.style.height=132;overlay.Add(art);samples.Add(art);
                }
                float end=Time.realtimeSinceStartup+5.5f;
                while(Time.realtimeSinceStartup<end&&observed.Count<Species.Length)
                {
                    foreach(var art in samples)if(art.IsBlinking){AssertGrounded(art);observed.Add(art.Species);}
                    yield return null;
                }
                if(observed.Count!=Species.Length)throw new InvalidOperationException("Not all species blinked");
                passed.Add("All nine species keep contact while blinking and breathing around the root");
                foreach(var art in samples){art.React(true);}
                float settle=Time.realtimeSinceStartup+1.05f;while(Time.realtimeSinceStartup<settle)yield return null;
                foreach(var art in samples){AssertGrounded(art);if(art.IsCelebrating)throw new InvalidOperationException("Landing did not settle");}
                passed.Add("Happy drop reactions settle on the same ground after the bounded hop");
                foreach(var art in samples){art.React(false);}
                settle=Time.realtimeSinceStartup+1.05f;while(Time.realtimeSinceStartup<settle)yield return null;
                foreach(var art in samples)AssertGrounded(art);
                passed.Add("Unhappy drop reactions settle on the same ground");
            }
            finally
            {
                overlay.RemoveFromHierarchy();doc.panelSettings.targetTexture=previous;doc.panelSettings.scaleMode=mode;doc.panelSettings.scale=scale;Application.runInBackground=background;
                texture.Release();UnityEngine.Object.DestroyImmediate(texture);
                ReleaseReadbacks();
            }
        }
        public static void ReleaseReadbacks()
        {
            foreach(var image in readable.Values)UnityEngine.Object.DestroyImmediate(image);readable.Clear();
        }
        private static void Capture(RenderTexture target,string name)
        {
            var previous=RenderTexture.active;RenderTexture.active=target;var image=new Texture2D(target.width,target.height,TextureFormat.RGBA32,false);
            try { image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Folder,name+".png"),image.EncodeToPNG()); }
            finally { RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(image); }
        }
    }
}
