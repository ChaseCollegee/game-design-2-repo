using UnityEngine;

/// <summary>
/// Place on an empty GameObject where the player should appear when arriving in this scene.
/// </summary>
public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private SpawnPointID id;

    // Awake (not Start) so the position is written before SceneLoader reads it
    // right after the scene finishes loading.
    void Awake()
    {
        if (id == null)
        {
            Debug.LogWarning($"SpawnPoint '{name}' has no SpawnPointID assigned.", this);
            return;
        }
        id.Register(transform.position);
    }

    void OnDestroy()
    {
        if (id != null) id.Unregister();
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 0.6f);
    }
}
