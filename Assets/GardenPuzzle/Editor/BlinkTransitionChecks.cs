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
    public static class BlinkTransitionChecks
    {
        [Serializable] private sealed class Sample
        {
            public string species;public int size;public int closed,opened,frames,maxStep,colorMaxStep,minFoot=9999,maxFoot=-1;
            [NonSerialized] public PlantArt art;[NonSerialized] public int previousFoot=-1,previousColor=-1;[NonSerialized] public bool blinking;
        }
        [Serializable] private sealed class Report {public string status;public Sample[] samples;public string error;}
        private static IEnumerator current;
        private static int frame;
        private static string Folder=>Path.GetFullPath(Path.Combine(Application.dataPath,"../Docs/Art/BlinkTransitions"));
        [MenuItem("Garden Puzzle/Capture Blink Transitions")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying||current!=null)throw new InvalidOperationException("Enter Play Mode and run one blink capture at a time.");
            Directory.CreateDirectory(Folder);frame=-1;current=Exercise();EditorApplication.update+=Step;
        }
        private static void Step()
        {
            EditorApplication.QueuePlayerLoopUpdate();if(frame==Time.frameCount)return;frame=Time.frameCount;
            try{if(current.MoveNext())return;current=null;EditorApplication.update-=Step;Debug.Log("GARDEN_BLINK_TRANSITION_CAPTURE_FINISHED");}
            catch(Exception error){(current as IDisposable)?.Dispose();current=null;EditorApplication.update-=Step;Debug.LogException(error);}
        }
        private static IEnumerator Exercise()
        {
            var doc=UnityEngine.Object.FindAnyObjectByType<GardenGame>().GetComponent<UIDocument>();var root=doc.rootVisualElement;
            var previous=doc.panelSettings.targetTexture;var mode=doc.panelSettings.scaleMode;float scale=doc.panelSettings.scale;bool background=Application.runInBackground;
            var target=new RenderTexture(1800,620,24);target.Create();var pixels=new Texture2D(1800,620,TextureFormat.RGBA32,false);
            var overlay=new VisualElement();overlay.style.position=Position.Absolute;overlay.style.left=0;overlay.style.right=0;overlay.style.top=0;overlay.style.bottom=0;
            overlay.style.backgroundColor=Color.white;var samples=new List<Sample>();
            string[] species={"gai","duong","cuc","xi","dau","oai","tulip","loa_ken","hoa_giay"};
            try
            {
                Application.runInBackground=true;doc.panelSettings.scaleMode=PanelScaleMode.ConstantPixelSize;doc.panelSettings.scale=1;doc.panelSettings.targetTexture=target;root.Add(overlay);
                int row=0;foreach(int size in new[]{94,116,128})
                {
                    for(int i=0;i<species.Length;i++)
                    {
                        var art=new PlantArt(species[i]);art.style.position=Position.Absolute;art.style.left=35+i*195;art.style.top=45+row*190;art.style.width=size;art.style.height=size;overlay.Add(art);
                        var label=new Label(species[i]+" · "+size);label.style.position=Position.Absolute;label.style.left=25+i*195;label.style.top=180+row*190;label.style.fontSize=17;label.style.color=Color.black;overlay.Add(label);
                        samples.Add(new Sample{species=species[i],size=size,art=art});
                    }
                    row++;
                }
                yield return null;yield return null;yield return null;
                float end=Time.realtimeSinceStartup+6;int captures=0;
                while(Time.realtimeSinceStartup<end)
                {
                    var active=RenderTexture.active;RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,1800,620),0,0);pixels.Apply();RenderTexture.active=active;
                    var data=pixels.GetPixels32();bool edge=false;
                    foreach(var sample in samples)
                    {
                        var rect=sample.art.worldBound;int foot=-1,colorFoot=-1;
                        for(int y=Mathf.FloorToInt(rect.yMin+rect.height*.73f);y<Mathf.CeilToInt(rect.yMax+9);y++)
                            for(int x=Mathf.FloorToInt(rect.xMin-4);x<Mathf.CeilToInt(rect.xMax+4);x++)
                            {
                                var c=data[(619-y)*1800+x];
                                if(c.b>c.g+8&&c.r<200&&c.g<200)foot=Mathf.Max(foot,y);
                                if(c.g>c.r+7&&c.g>c.b+10)colorFoot=Mathf.Max(colorFoot,y);
                            }
                        if(foot<0)throw new InvalidOperationException("No foot-outline pixels for "+sample.species);
                        if(sample.previousFoot>=0)sample.maxStep=Mathf.Max(sample.maxStep,Math.Abs(foot-sample.previousFoot));
                        if(sample.previousColor>=0&&colorFoot>=0)sample.colorMaxStep=Mathf.Max(sample.colorMaxStep,Math.Abs(colorFoot-sample.previousColor));
                        sample.previousColor=colorFoot;
                        sample.previousFoot=foot;sample.minFoot=Mathf.Min(sample.minFoot,foot);sample.maxFoot=Mathf.Max(sample.maxFoot,foot);sample.frames++;
                        bool blink=sample.art.IsBlinking;
                        if(blink!=sample.blinking){if(blink)sample.closed++;else sample.opened++;edge=true;sample.blinking=blink;}
                    }
                    if(edge&&captures<12){File.WriteAllBytes(Path.Combine(Folder,"transition-"+(captures++).ToString("00")+".png"),pixels.EncodeToPNG());}
                    yield return null;
                }
                bool passed=true;foreach(var sample in samples)if(sample.closed==0||sample.opened==0||sample.maxStep>2)passed=false;
                File.WriteAllText(Path.Combine(Folder,"Report.json"),JsonUtility.ToJson(new Report{status=passed?"passed":"failed",samples=samples.ToArray()},true));
            }
            finally
            {
                overlay.RemoveFromHierarchy();doc.panelSettings.targetTexture=previous;doc.panelSettings.scaleMode=mode;doc.panelSettings.scale=scale;Application.runInBackground=background;
                target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(pixels);
            }
        }
    }
}
