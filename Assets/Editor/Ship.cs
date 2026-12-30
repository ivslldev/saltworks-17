using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
using UnityEditor.Build.Reporting;

public static class Ship {
    const string scene="Assets/Wharf.unity";
    [MenuItem("Tools/Prepare")]
    static void Prepare(){
        var level=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        EditorSceneManager.SaveScene(level,scene);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scene,true)};
        PlayerSettings.companyName="Foamline";
        PlayerSettings.productName="Saltworks 17";
        PlayerSettings.defaultScreenWidth=1600;
        PlayerSettings.defaultScreenHeight=900;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.runInBackground=true;
        PlayerSettings.resizableWindow=true;
        PlayerSettings.usePlayerLog=true;
        AssetDatabase.SaveAssets();
    }
    [MenuItem("Tools/Ship")]
    static void Launch(){
        if(!File.Exists(scene))Prepare();
        var report=BuildPipeline.BuildPlayer(new[]{scene},"Build/Saltworks.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        Debug.Log("BUILD END "+report.summary.result+" "+report.summary.totalTime);
    }
    [MenuItem("Tools/Ship Fullscreen")]
    public static void LaunchFullscreen(){
        var originalMode=PlayerSettings.fullScreenMode;
        var originalNative=PlayerSettings.defaultIsNativeResolution;
        var originalTitle=PlayerSettings.productName;
        try{
            // Keep Unity's saved window preferences independent between editions.
            PlayerSettings.productName="Saltworks 17 Fullscreen";
            PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;
            PlayerSettings.defaultIsNativeResolution=true;
            Directory.CreateDirectory("Fullscreen");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=new[]{scene},
                locationPathName="Fullscreen/SaltworksFullscreen.exe",
                target=BuildTarget.StandaloneWindows64,
                extraScriptingDefines=new[]{"SALT_FULLSCREEN"}
            });
            Debug.Log("FULLSCREEN BUILD END "+report.summary.result+" "+report.summary.totalTime);
            if(report.summary.result!=BuildResult.Succeeded)
                throw new System.InvalidOperationException(report.summary.result.ToString());
        }finally{
            PlayerSettings.fullScreenMode=originalMode;
            PlayerSettings.defaultIsNativeResolution=originalNative;
            PlayerSettings.productName=originalTitle;
            AssetDatabase.SaveAssets();
        }
    }
}
