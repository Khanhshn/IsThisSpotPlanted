using System;
using System.IO;
using System.Text;
using GardenPuzzle.Core;
using GardenPuzzle.Validation;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

namespace GardenPuzzle.Editor
{
    public static class GardenProjectSetup
    {
        private const string ScenePath="Assets/GardenPuzzle/Scenes/Garden.unity";
        private const string ResourcesPath="Assets/GardenPuzzle/Resources/Garden";

        [InitializeOnLoadMethod]
        private static void Initialize()
        {
            EditorApplication.delayCall+=()=>
            {
                if(Application.isBatchMode||File.Exists(ScenePath)||EditorApplication.isPlayingOrWillChangePlaymode)return;
                if(SceneManager.GetActiveScene().isDirty) {Debug.Log("GardenPuzzle: use Garden Puzzle > Prepare Project when ready to create the startup scene.");return;}
                Prepare();
            };
        }

        [MenuItem("Garden Puzzle/Prepare Project")]
        public static void Prepare()
        {
            Directory.CreateDirectory("Assets/GardenPuzzle/Scenes");
            var panel=AssetDatabase.LoadAssetAtPath<PanelSettings>(ResourcesPath+"/GardenPanel.asset");
            if(panel==null)
            {
                panel=ScriptableObject.CreateInstance<PanelSettings>();panel.scaleMode=PanelScaleMode.ScaleWithScreenSize;
                panel.referenceResolution=new Vector2Int(1440,900);
                panel.themeStyleSheet=AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ResourcesPath+"/DefaultTheme.tss");
                AssetDatabase.CreateAsset(panel,ResourcesPath+"/GardenPanel.asset");
            }
            panel.screenMatchMode=PanelScreenMatchMode.MatchWidthOrHeight;panel.match=1f;EditorUtility.SetDirty(panel);
            if(!File.Exists(ScenePath))
            {
                if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                var camera=new GameObject("Main Camera").AddComponent<Camera>();camera.tag="MainCamera";
                camera.orthographic=true;camera.transform.position=new Vector3(0,0,-10);
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(1,0.965f,0.867f);
                EditorSceneManager.SaveScene(scene,ScenePath);
            }
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
            PlayerSettings.companyName="Garden Puzzle";PlayerSettings.productName="Vuon Co Cho Chua";
            PlayerSettings.defaultScreenWidth=1440;PlayerSettings.defaultScreenHeight=900;
            PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(ScenePath);
            Debug.Log("GARDEN_PROJECT_PREPARED: "+Application.unityVersion);
        }

        [MenuItem("Garden Puzzle/Validate Rules")]
        public static void ValidateRules()
        {
            var source=Resources.Load<TextAsset>("Garden/Levels");
            if(source==null)throw new InvalidOperationException("Level catalog missing.");
            var catalog=JsonUtility.FromJson<LevelCatalog>(source.text);
            var results=DomainChecks.Run(catalog);
            foreach(var result in results)Debug.Log("GARDEN_CHECK_PASS: "+result);
            Debug.Log("GARDEN_CHECKS_PASSED: "+results.Count);
        }

        [MenuItem("Garden Puzzle/Build Windows")]
        public static void ValidateAndBuild()
        {
            Prepare();ValidateRules();Directory.CreateDirectory("Builds/Windows");
            var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=new[]{ScenePath},target=BuildTarget.StandaloneWindows64,
                locationPathName="Builds/Windows/GardenPuzzle.exe",options=BuildOptions.None});
            if(result.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Windows build failed: "+result.summary.result);
            Debug.Log("GARDEN_BUILD_SUCCEEDED: "+result.summary.totalSize+" bytes");
        }

        [MenuItem("Garden Puzzle/Record Runtime Layout")]
        public static void RecordRuntimeLayout()
        {
            var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();
            if(doc==null)throw new InvalidOperationException("Run the game first.");
            var report=new StringBuilder();var panel=doc.panelSettings;
            report.AppendLine($"mode={panel.scaleMode}, match={panel.match}, reference={panel.referenceResolution}, scale={panel.scale}");
            Action<VisualElement,int> visit=null;
            visit=(element,depth)=>
            {
                if(depth>4)return;
                report.AppendLine(new string(' ',depth*2)+element.GetType().Name+" "+string.Join(" ",element.GetClasses())+
                    " rect="+element.worldBound+" font="+element.resolvedStyle.fontSize+" shrink="+element.resolvedStyle.flexShrink+
                    (element is Label label?" text="+label.text.Replace("\n"," "):""));
                foreach(var child in element.Children())visit(child,depth+1);
            };
            visit(doc.rootVisualElement,0);
            string output=Path.GetFullPath(Path.Combine(Application.dataPath,"../../garden-work/runtime-layout.txt"));
            File.WriteAllText(output,report.ToString());Debug.Log("GARDEN_RUNTIME_LAYOUT_RECORDED");
        }
    }
}
