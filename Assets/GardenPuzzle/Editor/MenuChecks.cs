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
    public static class MenuChecks
    {
        private static IEnumerator run;
        private static int frame;
        private static readonly List<string> passed = new List<string>();
        private static string Folder => Path.GetFullPath(Path.Combine(Application.dataPath, "../Docs/AI/MenuPreview"));
        [MenuItem("Garden Puzzle/Validate Reference Menu")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying || run != null)throw new InvalidOperationException("Enter Play Mode; run one check at a time.");
            passed.Clear();frame = Time.frameCount;run = Exercise();EditorApplication.update += Step;
        }
        private static void Step()
        {
            EditorApplication.QueuePlayerLoopUpdate();
            if(frame == Time.frameCount)return;frame = Time.frameCount;
            try
            {
                if(run.MoveNext())return;
                run = null;EditorApplication.update -= Step;
                File.WriteAllLines(Path.Combine(Folder, "Checks.txt"), passed);
                Debug.Log("GARDEN_MENU_CHECKS_PASSED: " + passed.Count);
            }
            catch(Exception error)
            {
                (run as IDisposable)?.Dispose();run = null;EditorApplication.update -= Step;
                File.WriteAllText(Path.Combine(Folder, "Checks.txt"), error.ToString());Debug.LogException(error);
            }
        }
        private static IEnumerator Exercise()
        {
            Directory.CreateDirectory(Folder);
            var game = UnityEngine.Object.FindAnyObjectByType<GardenGame>();
            var doc = game.GetComponent<UIDocument>();var root = doc.rootVisualElement;
            var originalTexture = doc.panelSettings.targetTexture;
            var oldBackground = Application.runInBackground;
            string saved = PlayerPrefs.GetString("GardenPuzzle.MenuV1", "");
            int progress = PlayerPrefs.GetInt("GardenPuzzle.ProgressV2.Completed", 0);
            int originalCount = game.ValidationState.Positions.Count;
            var textures = new List<RenderTexture>();
            Application.runInBackground = true;
            try
            {
                foreach(var size in new[]{new Vector2Int(1920,1080),new Vector2Int(1024,768),new Vector2Int(2560,1080)})
                {
                    var texture = new RenderTexture(size.x, size.y, 24);texture.Create();textures.Add(texture);doc.panelSettings.targetTexture = texture;
                    yield return null;yield return null;yield return null;
                    Require(root.Q("resume") != null, "Home menu missing");
                    foreach(string name in new[]{"resume","menu-credits","menu-settings","menu-exit","menu-help"})
                        Require(Inside(root.worldBound,root.Q(name).worldBound), "Home control outside viewport: " + name);
                    Capture(texture, "home-" + size.x + "x" + size.y);
                    Press(root,"menu-settings");yield return null;yield return null;
                    Require(root.Q("settings-sheet") != null, "Settings did not open via keyboard");
                    foreach(string name in new[]{"settings-sheet","settings-confirm","settings-defaults","menu-back"})
                        Require(Inside(root.worldBound,root.Q(name).worldBound), "Settings control outside viewport: " + name);
                    Capture(texture,"settings-" + size.x + "x" + size.y);
                    Escape(root);yield return null;yield return null;
                    passed.Add(size.x + "x" + size.y + ": home, settings, all actions inside viewport; Escape returns home");
                }
                doc.panelSettings.targetTexture = textures[0];yield return null;yield return null;
                Press(root,"menu-settings");yield return null;yield return null;
                Press(root,"settings-tab-2");yield return null;yield return null;
                var master = root.Q<SliderInt>("master-volume");int originalVolume = master.value;master.value = 37;
                Press(root,"settings-tab-3");yield return null;yield return null;
                Require(root.Q<Toggle>("click-to-plant") != null, "Controls tab missing");Capture(textures[0],"controls");
                Press(root,"settings-tab-2");yield return null;yield return null;
                Require(root.Q<SliderInt>("master-volume").value == 37,"Draft was lost on tab change");
                Capture(textures[0],"audio");
                Escape(root);yield return null;yield return null;
                Press(root,"menu-settings");yield return null;yield return null;
                Press(root,"settings-tab-2");yield return null;yield return null;
                Require(root.Q<SliderInt>("master-volume").value == originalVolume,"Back saved an unconfirmed setting");
                passed.Add("Tabs retain drafts; Back discards unconfirmed changes");
                root.Q<SliderInt>("master-volume").value = 37;
                int effects = root.Q<SliderInt>("effects-volume").value;
                Press(root,"settings-confirm");yield return null;yield return null;
                Require(Mathf.Abs(game.GetComponent<AudioSource>().volume - .16f*.37f*effects/100f)<.0001f,"Confirmed volume was not applied");
                Require(PlayerPrefs.GetString("GardenPuzzle.MenuV1").Contains("37"),"Confirmed setting not persisted");
                passed.Add("Confirm applies audio volume and persists preferences");
                Press(root,"menu-settings");yield return null;yield return null;
                Press(root,"settings-tab-1");yield return null;yield return null;
                var choice = root.Q<DropdownField>("frame-limit");choice.index = 2;
                Capture(textures[0],"video");
                Press(root,"settings-confirm");yield return null;yield return null;
                Require(Application.targetFrameRate == 120,"FPS choice was not applied");
                passed.Add("Video dropdown applies selected frame limit");
                Press(root,"menu-settings");yield return null;yield return null;
                Press(root,"reset-progress");yield return null;yield return null;
                Press(root,"cancel-reset");yield return null;yield return null;
                Require(PlayerPrefs.GetInt("GardenPuzzle.ProgressV2.Completed",0) == progress,"Cancel reset changed progress");
                Require(game.ValidationState.Positions.Count == originalCount,"Menu navigation changed the board");
                passed.Add("Cancel reset and menu navigation preserve progress and board");
                // Restore the user's values through the same Confirm flow.
                Press(root,"settings-tab-2");yield return null;yield return null;
                root.Q<SliderInt>("master-volume").value = originalVolume;
                Press(root,"settings-tab-1");yield return null;yield return null;
                root.Q<DropdownField>("frame-limit").index = ReadOriginalFpsIndex(saved);
                Press(root,"settings-confirm");yield return null;yield return null;
                Press(root,"menu-credits");yield return null;yield return null;Capture(textures[0],"credits");
                Escape(root);yield return null;yield return null;
                Press(root,"menu-help");yield return null;yield return null;Capture(textures[0],"help");
                Escape(root);yield return null;yield return null;
                Press(root,"resume");yield return null;yield return null;
                Require(root.Q("chapter-map") != null,"Play did not open the chapter map");
                Press(root,"chapter-continue");yield return null;yield return null;
                Require(root.Q("paper-menu") == null,"Play did not close menu");
                Require(root.Q(className:"game-viewport").resolvedStyle.display != DisplayStyle.None,"Play did not reveal the garden");
                passed.Add("Credits, help, keyboard Back and Play navigation work");
                foreach(var button in root.Query<Button>().ToList())if(button.text == "Menu") {Submit(button);break;}
                yield return null;yield return null;
            }
            finally
            {
                if(string.IsNullOrEmpty(saved))PlayerPrefs.DeleteKey("GardenPuzzle.MenuV1");else PlayerPrefs.SetString("GardenPuzzle.MenuV1",saved);
                PlayerPrefs.Save();doc.panelSettings.targetTexture = originalTexture;
                foreach(var texture in textures){texture.Release();UnityEngine.Object.DestroyImmediate(texture);}
                Application.runInBackground = oldBackground;
            }
        }
        [Serializable] private sealed class OriginalSettings { public int fps = 60; }
        private static int ReadOriginalFpsIndex(string saved)
        {
            int fps = string.IsNullOrEmpty(saved) ? 60 : JsonUtility.FromJson<OriginalSettings>(saved).fps;
            return fps == 30 ? 0 : fps == 120 ? 2 : 1;
        }
        private static void Submit(Button button)
        {
            button.Focus();using(var evt = NavigationSubmitEvent.GetPooled())button.SendEvent(evt);
        }
        private static void Press(VisualElement root,string name)
        {
            var button = root.Q<Button>(name);Require(button != null,"Missing button " + name);Submit(button);
        }
        private static void Escape(VisualElement root)
        {
            using(var evt = KeyDownEvent.GetPooled('\0',KeyCode.Escape,EventModifiers.None))root.SendEvent(evt);
        }
        private static bool Inside(Rect outer,Rect inner) => inner.xMin >= outer.xMin-2 && inner.yMin >= outer.yMin-2 && inner.xMax <= outer.xMax+2 && inner.yMax <= outer.yMax+2;
        private static void Require(bool condition,string message) {if(!condition)throw new InvalidOperationException(message);}
        private static void Capture(RenderTexture texture,string name)
        {
            var original = RenderTexture.active;RenderTexture.active = texture;
            var image = new Texture2D(texture.width,texture.height,TextureFormat.RGBA32,false);
            image.ReadPixels(new Rect(0,0,texture.width,texture.height),0,0);image.Apply();
            File.WriteAllBytes(Path.Combine(Folder,name + ".png"),image.EncodeToPNG());
            RenderTexture.active = original;UnityEngine.Object.DestroyImmediate(image);
        }
    }
}
