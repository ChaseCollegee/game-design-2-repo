using UnityEngine;
using UnityEngine.Events;

public class ArtifactPickup : MonoBehaviour
{
    public UnityEvent OnPickup;
    [SerializeField] private AbilityDefinition _artifact;

    void OnTriggerEnter2D(Collider2D other) 
    {
        // find the ability manager on the player and add the artifact that
        // this script is holding
        Debug.Log("touched " + other.gameObject.name);
        if (other.CompareTag("Player"))
        {
            Debug.Log("Picked up artifact");
            AbilityManager abilityManager = FindAnyObjectByType<AbilityManager>();
            abilityManager.TryAdd(_artifact);
            //destory root object
            OnPickup.Invoke();    
            Destroy(gameObject.transform.parent.gameObject);        
        }
    }
}
