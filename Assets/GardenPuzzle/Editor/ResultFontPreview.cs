using System;
using System.Collections;
using System.IO;
using GardenPuzzle.Presentation;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace GardenPuzzle.Editor
{
    public static class ResultFontPreview
    {
        private static IEnumerator current;
        private static int frame;
        private static string Folder=>Path.GetFullPath(Path.Combine(Application.dataPath,"../Docs/Art/ResultFonts"));

        [MenuItem("Garden Puzzle/Preview Vietnamese Result Fonts")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying||current!=null)throw new InvalidOperationException("Enter Play Mode and run one font preview at a time.");
            Directory.CreateDirectory(Folder);frame=-1;current=CaptureOptions();EditorApplication.update+=Step;
        }
        private static void Step()
        {
            EditorApplication.QueuePlayerLoopUpdate();if(frame==Time.frameCount)return;frame=Time.frameCount;
            try { if(current.MoveNext())return;current=null;EditorApplication.update-=Step;Debug.Log("GARDEN_RESULT_FONT_PREVIEW_SAVED"); }
            catch(Exception error){(current as IDisposable)?.Dispose();current=null;EditorApplication.update-=Step;Debug.LogException(error);}
        }
        private static IEnumerator CaptureOptions()
        {
            var game=UnityEngine.Object.FindAnyObjectByType<GardenGame>();var doc=game.GetComponent<UIDocument>();
            var previous=doc.panelSettings.targetTexture;bool background=Application.runInBackground;
            var previousMode=doc.panelSettings.scaleMode;float previousScale=doc.panelSettings.scale;
            var texture=new RenderTexture(1600,1100,24);texture.Create();
            var overlay=new VisualElement{name="result-font-preview"};
            overlay.style.position=Position.Absolute;overlay.style.left=0;overlay.style.right=0;overlay.style.top=0;overlay.style.bottom=0;
            overlay.style.backgroundColor=(Color)new Color32(255,230,179,255);
            var regular=Resources.Load<Font>("Garden/Fonts/Itim-Regular");
            overlay.style.unityFontDefinition=FontDefinition.FromFont(regular);
            Label Text(string value,float x,float y,float width,float height,int size,Font font,Color color,float outline=0)
            {
                var label=new Label(value);label.style.position=Position.Absolute;label.style.left=x;label.style.top=y;label.style.width=width;label.style.height=height;
                label.style.marginTop=0;label.style.marginBottom=0;label.style.paddingTop=0;label.style.paddingBottom=0;
                label.style.fontSize=size;label.style.unityFontDefinition=FontDefinition.FromFont(font);label.style.color=color;
                label.style.unityTextAlign=TextAnchor.MiddleCenter;label.style.unityTextOutlineColor=(Color)new Color32(61,59,88,255);label.style.unityTextOutlineWidth=outline;
                return label;
            }
            Color ink=new Color32(61,59,88,255);
            overlay.Add(Text("CHỌN PHÔNG CHỮ CHO MÀN KẾT QUẢ",40,25,1520,65,40,regular,ink));
            overlay.Add(Text("Cùng cỡ chữ, màu sắc và độ dày viền • Kết xuất trực tiếp trong Unity",40,88,1520,45,25,regular,ink));
            string[] names={"A · Baloo 2 ExtraBold — đề xuất","B · Coiny","C · Be Vietnam Pro ExtraBold","D · Itim"};
            string[] paths={"Assets/GardenPuzzle/Resources/Garden/Fonts/Baloo2-ExtraBold.ttf","Assets/GardenPuzzle/Editor/FontOptions/Coiny-Regular.ttf","Assets/GardenPuzzle/Editor/FontOptions/BeVietnamPro-ExtraBold.ttf","Assets/GardenPuzzle/Resources/Garden/Fonts/Itim-Regular.ttf"};
            try
            {
                for(int i=0;i<4;i++)
                {
                    var font=AssetDatabase.LoadAssetAtPath<Font>(paths[i]);if(font==null)throw new InvalidOperationException("Missing font: "+paths[i]);
                    font.RequestCharactersInTexture("Hoàn hảo! Đã hoàn thành! Ă Â Đ Ê Ô Ơ Ư ă â đ ê ô ơ ư",56,FontStyle.Normal);
                    foreach(char c in "Hoàn hảo!Đã hoàn thành!")if(!char.IsWhiteSpace(c)&&!font.HasCharacter(c))throw new InvalidOperationException("Missing glyph "+c+" in "+names[i]);
                    float x=40+i%2*780,y=160+i/2*450;
                    var card=new VisualElement();card.style.position=Position.Absolute;card.style.left=x;card.style.top=y;card.style.width=740;card.style.height=420;
                    card.style.backgroundColor=(Color)new Color32(249,224,177,255);card.style.borderTopWidth=2;card.style.borderBottomWidth=5;card.style.borderLeftWidth=2;card.style.borderRightWidth=3;
                    card.style.borderTopColor=ink;card.style.borderBottomColor=ink;card.style.borderLeftColor=ink;card.style.borderRightColor=ink;
                    card.style.borderTopLeftRadius=15;card.style.borderTopRightRadius=15;card.style.borderBottomLeftRadius=15;card.style.borderBottomRightRadius=15;
                    overlay.Add(card);card.Add(Text(names[i],15,16,710,42,28,regular,ink));
                    card.Add(Text("Hoàn hảo!",15,70,710,120,56,font,new Color32(255,180,0,255),3));
                    card.Add(Text("Đã hoàn thành!",15,190,710,120,56,font,new Color32(255,240,204,255),3));
                    card.Add(Text("Ă Â Đ Ê Ô Ơ Ư  ·  ă â đ ê ô ơ ư",15,330,710,55,28,font,ink));
                }
                Application.runInBackground=true;doc.panelSettings.scaleMode=PanelScaleMode.ConstantPixelSize;doc.panelSettings.scale=1;
                doc.panelSettings.targetTexture=texture;doc.rootVisualElement.Add(overlay);
                yield return null;yield return null;yield return null;
                var active=RenderTexture.active;RenderTexture.active=texture;var image=new Texture2D(1600,1100,TextureFormat.RGBA32,false);
                try { image.ReadPixels(new Rect(0,0,1600,1100),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Folder,"comparison.png"),image.EncodeToPNG()); }
                finally { RenderTexture.active=active;UnityEngine.Object.DestroyImmediate(image); }
            }
            finally { overlay.RemoveFromHierarchy();doc.panelSettings.targetTexture=previous;doc.panelSettings.scaleMode=previousMode;doc.panelSettings.scale=previousScale;Application.runInBackground=background;texture.Release();UnityEngine.Object.DestroyImmediate(texture); }
        }
    }
}
