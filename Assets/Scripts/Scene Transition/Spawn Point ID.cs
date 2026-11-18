using UnityEngine;

/// <summary>
/// Identifies a spawn location. The SpawnPoint in the destination scene writes its
/// position into this asset when that scene loads, and SceneLoader reads it afterwards.
/// </summary>
[CreateAssetMenu(fileName = "New Spawn Point ID", menuName = "Scene Transition/Spawn Point ID")]
public class SpawnPointID : ScriptableObject
{
    [Tooltip("Written at runtime by the SpawnPoint using this ID. Don't set by hand.")]
    [SerializeField] private Vector2 position;

    public Vector2 Position => position;

    /// <summary>True while a SpawnPoint using this ID exists in a loaded scene.</summary>
    public bool HasActiveSpawnPoint { get; private set; }

    public void Register(Vector2 worldPosition)
    {
        position = worldPosition;
        HasActiveSpawnPoint = true;
    }

    public void Unregister()
    {
        HasActiveSpawnPoint = false;
    }
}
