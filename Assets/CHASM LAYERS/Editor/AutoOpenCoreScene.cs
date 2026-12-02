#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

/// <summary>
/// Editor-only helper: whenever you open a level scene in the Editor,
/// the Core scene is opened next to it automatically.
/// Put this file inside a folder named "Editor" (e.g. Assets/Scripts/Editor/).
/// </summary>
[InitializeOnLoad]
public static class AutoOpenCoreScene
{
    // Change this to where your Core scene actually is
    private const string CoreScenePath = "Assets/CHASM LAYERS/Editor/Core.unity";

    // Set to false (or use the menu item) to turn this off temporarily
    private const string PrefKey = "AutoOpenCoreScene.Enabled";

    static AutoOpenCoreScene()
    {
        EditorSceneManager.sceneOpened += OnSceneOpened;
    }

    [MenuItem("Tools/Auto-Open Core Scene")]
    private static void Toggle()
    {
        EditorPrefs.SetBool(PrefKey, !EditorPrefs.GetBool(PrefKey, true));
    }

    [MenuItem("Tools/Auto-Open Core Scene", true)]
    private static bool ToggleValidate()
    {
        Menu.SetChecked("Tools/Auto-Open Core Scene", EditorPrefs.GetBool(PrefKey, true));
        return true;
    }

    private static void OnSceneOpened(Scene scene, OpenSceneMode mode)
    {
        if (!EditorPrefs.GetBool(PrefKey, true)) return;
        if (mode != OpenSceneMode.Single) return;                   // only when a scene replaced everything
        if (scene.path == CoreScenePath) return;                     // opened Core itself
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        // Wait until Unity has finished opening the scene, then add Core next to it
        EditorApplication.delayCall += () =>
        {
            if (UnityEngine.SceneManagement.SceneManager.GetSceneByPath(CoreScenePath).isLoaded) return;

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(CoreScenePath) == null)
            {
                UnityEngine.Debug.LogWarning($"AutoOpenCoreScene: no scene at '{CoreScenePath}'. Update CoreScenePath.");
                return;
            }

            EditorSceneManager.OpenScene(CoreScenePath, OpenSceneMode.Additive);
            // The level stays the active scene, so new objects you create go into the level, not Core
        };
    }
}
#endif
