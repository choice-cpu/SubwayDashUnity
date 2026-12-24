using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SetupScene
{
    [MenuItem("Tools/Build Runner Scene")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var go = new GameObject("SubwayRunner");
        go.AddComponent<SubwayRunner>();
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true) };
        AssetDatabase.SaveAssets();
        Debug.Log("BUILD_OK");
    }

    [MenuItem("Tools/Play Runner")]
    public static void AutoPlay()
    {
        EditorApplication.delayCall += () => {
            if (!EditorApplication.isPlaying) EditorApplication.isPlaying = true;
        };
    }
}
