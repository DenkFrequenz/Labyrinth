using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Labyrinth.Editor
{
#if UNITY_ANDROID
    public sealed class LauncherFallback : UnityEditor.Android.IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 100;
        public void OnPostGenerateGradleAndroidProject(string projectPath)
        {
            // Unity 6000.7 no longer exposes legacy icon settings but still emits
            // a bitmap fallback, which is also read by APK installers.
            string root=Directory.GetParent(projectPath).FullName;
            var targets=Directory.GetFiles(root,"app_icon.png",SearchOption.AllDirectories);
            if(targets.Length==0)throw new BuildFailedException("Launcher bitmap fallback was not generated");
            foreach(string target in targets)File.Copy("Assets/Resources/AppIcon.png",target,true);
        }
    }
#endif
    public class Imports:AssetPostprocessor
    {
        public override uint GetVersion()=>3;
        void OnPreprocessTexture(){if(!assetPath.Contains("/Resources/"))return;var t=(TextureImporter)assetImporter;t.alphaIsTransparency=true;t.maxTextureSize=assetPath.Contains("/Illustrated/")?2048:1024;t.npotScale=TextureImporterNPOTScale.None;t.mipmapEnabled=!assetPath.Contains("/Icons/");t.filterMode=FilterMode.Trilinear;t.anisoLevel=8;t.textureCompression=assetPath.Contains("Treasures")?TextureImporterCompression.Uncompressed:TextureImporterCompression.CompressedHQ;}
        void OnPreprocessModel(){var t=(ModelImporter)assetImporter;t.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;t.materialLocation=ModelImporterMaterialLocation.InPrefab;t.globalScale=1;}
        void OnPreprocessAudio(){var importer=(AudioImporter)assetImporter;var settings=importer.defaultSampleSettings;settings.loadType=assetPath.EndsWith("/Score.ogg")?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad;settings.compressionFormat=AudioCompressionFormat.Vorbis;settings.quality=.85f;importer.defaultSampleSettings=settings;}
    }
    public static class Build
    {
        public static void Prepare()
        {
            PlayerSettings.companyName="DenkFrequenz";PlayerSettings.productName="Labyrinth";PlayerSettings.bundleVersion="1.0.0";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"de.denkfrequenz.labyrinth");PlayerSettings.Android.bundleVersionCode=1;
            PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel26;PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevel36;
            PlayerSettings.Android.applicationEntry=AndroidApplicationEntry.Activity;PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android,ManagedStrippingLevel.Low);
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;PlayerSettings.Android.renderOutsideSafeArea=false;
            PlayerSettings.runInBackground=false;PlayerSettings.SplashScreen.show=false;PlayerSettings.colorSpace=ColorSpace.Linear;
            PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;
            QualitySettings.antiAliasing=4;QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.High;QualitySettings.shadowDistance=30;
            PlayerSettings.Android.forceInternetPermission=false;PlayerSettings.Android.forceSDCardPermission=false;
            string dir="Assets/Resources";Directory.CreateDirectory(dir);
            if(!AssetDatabase.LoadAssetAtPath<Material>(dir+"/BaseSurface.mat"))AssetDatabase.CreateAsset(new Material(Shader.Find("Standard")),dir+"/BaseSurface.mat");
            var token=AssetDatabase.LoadAssetAtPath<Material>(dir+"/IconSurface.mat");if(!token){token=new Material(Shader.Find("Labyrinth/Token"));AssetDatabase.CreateAsset(token,dir+"/IconSurface.mat");}else{token.shader=Shader.Find("Labyrinth/Token");EditorUtility.SetDirty(token);}
            var flame=AssetDatabase.LoadAssetAtPath<Material>(dir+"/FlameSurface.mat");if(!flame){flame=new Material(Shader.Find("Labyrinth/CandleFlame"));AssetDatabase.CreateAsset(flame,dir+"/FlameSurface.mat");}
            QualitySettings.pixelLightCount=Mathf.Max(4,QualitySettings.pixelLightCount);
            var icon=AssetDatabase.LoadAssetAtPath<Texture2D>(dir+"/AppIcon.png");
            if(icon)
            {
                PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{icon},IconKind.Any);
#if UNITY_ANDROID
                foreach(var kind in new[]{UnityEditor.Android.AndroidPlatformIconKind.Adaptive})
                {
                    var icons=PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android,kind);
                    foreach(var slot in icons)
                    {
                        var layers=new Texture2D[slot.maxLayerCount];
                        if(kind==UnityEditor.Android.AndroidPlatformIconKind.Adaptive)
                        {
                            layers[0]=AssetDatabase.LoadAssetAtPath<Texture2D>(dir+"/AppIconBackground.png");
                            layers[1]=AssetDatabase.LoadAssetAtPath<Texture2D>(dir+"/AppIconForeground.png");
                            if(layers.Length>2)layers[2]=AssetDatabase.LoadAssetAtPath<Texture2D>(dir+"/AppIconMonochrome.png");
                        }
                        else layers[0]=icon;
                        if(layers.Any(t=>!t))throw new BuildFailedException("Missing launcher icon layer");
                        slot.SetTextures(layers);
                    }
                    PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android,kind,icons);
                }
#endif
            }
            Directory.CreateDirectory("Assets/Scenes");var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);EditorSceneManager.SaveScene(scene,"Assets/Scenes/Labyrinth.unity");EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Labyrinth.unity",true)};AssetDatabase.SaveAssets();
        }
        public static void Android()
        {
            Prepare();RuleChecks.Run();Directory.CreateDirectory("Builds");
            var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/Labyrinth.unity"},locationPathName="Builds/Labyrinth-1.0.0.apk",target=BuildTarget.Android,options=BuildOptions.None});
            if(result.summary.result!=BuildResult.Succeeded)throw new BuildFailedException(result.summary.result.ToString());
            Debug.Log("LABYRINTH_ANDROID_OK bytes="+result.summary.totalSize);
        }
        public static void Proof()
        {
            Prepare();RuleChecks.Run();
            int width=Environment.GetEnvironmentVariable("LABYRINTH_PROOF_WIDE")=="1"?2340:1920;
            var assembly=typeof(EditorWindow).Assembly;var gameViewType=assembly.GetType("UnityEditor.GameView");var window=EditorWindow.GetWindow(gameViewType);window.position=new Rect(0,0,width+20,1160);
            var sizesType=assembly.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizesType);var instance=singleton.GetProperty("instance").GetValue(null);
            var currentGroup=sizesType.GetProperty("currentGroup").GetValue(instance);var groupType=currentGroup.GetType();var sizeType=assembly.GetType("UnityEditor.GameViewSize");var sizeEnum=assembly.GetType("UnityEditor.GameViewSizeType");
            var constructor=sizeType.GetConstructor(new[]{sizeEnum,typeof(int),typeof(int),typeof(string)});var fixedSize=constructor.Invoke(new[]{Enum.ToObject(sizeEnum,1),(object)width,1080,"Labyrinth proof"});
            groupType.GetMethod("AddCustomSize").Invoke(currentGroup,new[]{fixedSize});int total=(int)groupType.GetMethod("GetTotalCount").Invoke(currentGroup,null);
            gameViewType.GetProperty("selectedSizeIndex").SetValue(window,total-1);window.Focus();EditorApplication.isPlaying=true;
        }
    }
    public static class RuleChecks
    {
        static int assertions;
        static void Check(bool value,string label){assertions++;if(!value)throw new Exception("RULE CHECK FAILED: "+label);}
        public static void Run()
        {
            assertions=0;
            foreach(Mode mode in Enum.GetValues(typeof(Mode)))for(int players=2;players<=4;players++)for(int seed=1;seed<=20;seed++)
            {
                var g=Match.Create(mode,players-1,1,seed);g.Validate();Check(g.board.Count(t=>t.fixedTile)==(mode==Mode.Classic?16:9),"fixed count");
                var loose=g.board.Concat(new[]{g.spare}).Where(t=>!t.fixedTile).ToArray();
                Func<Tile,int> exits=t=>Enumerable.Range(0,4).Count(i=>(t.exits&(1<<i))!=0);
                Check(loose.Count(t=>exits(t)==3)==(mode==Mode.Classic?6:7),"original T piece count");
                if(mode==Mode.Junior){Check(loose.Count(t=>exits(t)==4)==4,"four reversible crossings");Check(loose.Count(t=>t.exits==5||t.exits==10)==2,"two junior straights");Check(loose.Where(t=>t.treasure>=0).All(t=>exits(t)==3),"seven junior picture T pieces");}
                if(players>2)Check(g.pawns[1].home==g.size-1&&g.pawns[2].home==g.size*g.size-1,"clockwise turns");
                var ids=g.board.Concat(new[]{g.spare}).Select(t=>t.id).OrderBy(i=>i).ToArray();
                for(int e=0;e<g.EdgeCount;e++)
                {
                    var a=g.Copy();int[] line=a.Line(e);a.pawns[0].position=line.Last();a.pawns[1].position=line[0];var fixedBefore=a.board.Where(t=>t.fixedTile).Select(t=>t.id).ToArray();
                    Check(a.Shift(e,seed%4),"legal shift");Check(a.pawns[0].position==line[0],"wrap pawn");Check(a.pawns[1].position==line[1],"slide pawn");
                    Check(a.board.Where(t=>t.fixedTile).Select(t=>t.id).SequenceEqual(fixedBefore),"fixed immovable");Check(a.board.Concat(new[]{a.spare}).Select(t=>t.id).OrderBy(i=>i).SequenceEqual(ids),"tile conservation");
                    a.stage=Stage.Shift;Check(!a.Shift(a.Opposite(e),0),"no reversal");a.Validate();
                }
                var round=JsonUtility.FromJson<Match>(JsonUtility.ToJson(g));round.Validate();Check(round.board.Select(t=>t.exits).SequenceEqual(g.board.Select(t=>t.exits)),"save roundtrip");
            }
            var c=Match.Create(Mode.Classic,1,1,3);Check(!c.Move(c.pawns[0].position),"classic must shift");
            var hidden=c.Copy();var baseline=Opponent.Choose(hidden);Array.Reverse(hidden.pawns[1].cards);Array.Reverse(hidden.pawns[0].cards,1,hidden.pawns[0].cards.Length-1);var oblivious=Opponent.Choose(hidden);Check(baseline.edge==oblivious.edge&&baseline.rotation==oblivious.rotation&&baseline.to==oblivious.to,"AI ignores hidden cards");
            var home=Match.Create(Mode.Classic,1,1,6);home.pawns[0].found=home.pawns[0].cards.Length;home.stage=Stage.Move;Check(home.Move(home.pawns[0].home)&&home.stage==Stage.Finished,"classic return home wins");
            for(int crosses=0;crosses<=4;crosses++){var variant=Match.Create(Mode.Junior,1,1,20,crosses);Check(variant.board.Concat(new[]{variant.spare}).Count(t=>t.exits==15)==crosses,"junior original reversible cards");}
            var j=Match.Create(Mode.Junior,1,1,4);j.pawns[0].position=j.FindTreasure(j.Target(0));Check(j.CanDirectJunior,"junior original direct target");Check(j.Move(j.pawns[0].position),"junior skip shift at target");Check(j.pawns[0].found==1&&j.sharedIndex==1,"one shared prize");
            var f=Match.Create(Mode.Junior,1,1,7);f.sharedIndex=11;f.pawns[0].found=6;f.pawns[1].found=5;f.pawns[1].position=f.FindTreasure(f.Target(1));f.turn=1;f.Move(f.pawns[1].position);Check(f.stage==Stage.Finished&&f.winners.Length==2,"junior tie no home return");
            foreach(Mode mode in Enum.GetValues(typeof(Mode)))
            {
                var g=Match.Create(mode,1,1,123);int turns=0;while(g.stage!=Stage.Finished&&turns++<450){var d=Opponent.Choose(g);Check(d.edge<0||g.Shift(d.edge,d.rotation),"AI shift legal");Check(g.Move(d.to),"AI move legal");g.Validate();}
                Check(g.stage==Stage.Finished,"AI completes "+mode);Debug.Log("AI_GAME "+mode+" turns="+turns);
            }
            Debug.Log("LABYRINTH_RULES_OK assertions="+assertions);
        }
    }
}
