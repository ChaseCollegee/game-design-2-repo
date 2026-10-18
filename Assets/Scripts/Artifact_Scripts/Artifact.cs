using UnityEngine;

/// <summary>
/// This Class represents the overall collection of artifacts. 
/// </summary>
public abstract class Artifact : MonoBehaviour
{
    public abstract void GrantAbility(AbilityManager player);

    private void OnTriggerEnter(Collider other)
    {
        // PlayerAbilities player = other.GetComponentInParent<PlayerAbilities>();

        // if (player == null) return;

        // GrantAbility(player);
        // Destroy(gameObject);
    }

}
