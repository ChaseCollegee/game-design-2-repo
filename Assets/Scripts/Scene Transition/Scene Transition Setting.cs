using UnityEngine;

/// <summary>
/// A destination: which scene to load and which spawn point to arrive at.
/// Create one asset per destination and share it between any teleporters that go there.
/// </summary>
[CreateAssetMenu(fileName = "New Scene Transition", menuName = "Scene Transition/Scene Transition Setting")]
public class SceneTransitionSetting : ScriptableObject
{
    [Tooltip("Exact scene name. The scene must be added to Build Profiles / Build Settings.")]
    [SerializeField] private string sceneName;

    [SerializeField] private SpawnPointID spawnPoint;

    public string SceneName => sceneName;
    public SpawnPointID SpawnPoint => spawnPoint;

    /// <summary>Starts the transition to this destination.</summary>
    public void Go() => SceneLoader.Instance.TransitionTo(this);

#if UNITY_EDITOR
    // Warns in the Console if the scene name has a typo or isn't in the build list.
    void OnValidate()
    {
        if (string.IsNullOrEmpty(sceneName)) return;

        foreach (var scene in UnityEditor.EditorBuildSettings.scenes)
        {
            if (scene.enabled &&
                System.IO.Path.GetFileNameWithoutExtension(scene.path) == sceneName)
                return;
        }
        Debug.LogWarning($"'{name}': scene '{sceneName}' isn't enabled in the build scene list.", this);
    }
#endif
}
