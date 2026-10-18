using UnityEngine;

public class ArtifactPickup : MonoBehaviour
{
    [SerializeField] private AbilityDefinition _artifact;

    void OnTriggerEnter2D(Collider2D other) 
    {
        // find the ability manager on the player and add the artifact that
        // this script is holding
        other.GetComponentInParent<AbilityManager>().TryAdd(_artifact);
        Destroy(gameObject);
    }
}
