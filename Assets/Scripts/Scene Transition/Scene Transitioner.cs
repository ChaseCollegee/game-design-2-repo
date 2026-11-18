using UnityEngine;

/// <summary>
/// Trigger zone (door, teleporter, room edge) that sends the player to a destination.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class SceneTransitioner : MonoBehaviour
{
    [SerializeField] private SceneTransitionSetting destination;
    [SerializeField] private string playerTag = "Player";

    // Runs when the component is first added: makes the collider a trigger automatically.
    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (destination == null || !other.CompareTag(playerTag)) return;
        destination.Go();
    }
}
