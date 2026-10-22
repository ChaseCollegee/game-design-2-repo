using UnityEngine;

public class ArtifactPickup : MonoBehaviour
{
    [SerializeField] private AbilityDefinition _artifact;

    void OnTriggerEnter2D(Collider2D other) 
    {
        // find the ability manager on the player and add the artifact that
        // this script is holding
        Debug.Log("touched " + other.gameObject.name);
        if (other.CompareTag("Player"))
        {
            Debug.Log("Picked up artifact");
            other.GetComponentInParent<AbilityManager>().TryAdd(_artifact);
            //destory root object
            Destroy(gameObject.transform.root.gameObject);            
        }

    }
}
