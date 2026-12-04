using UnityEngine;

public class PersistentEnemy : MonoBehaviour
{
    public AllEnemyPositionStates allEnemyPositionStates;
    public UniqueID uid;

    void Awake()
    {
        
        if (allEnemyPositionStates.TryGet(uid.ID, out EnemySnapshot snap))
        {
            gameObject.transform.position = snap.position;
            Debug.Log("Found enemy position for " + uid.ID + " at " + snap.position);
        }
        else
        {
            Debug.Log("Couldn't find enemy position for " + uid.ID);
        }

        
    }

    void OnDestroy()
    {
        allEnemyPositionStates.Save(uid.ID, new EnemySnapshot{
            position = gameObject.transform.root.position
        });
    }
}
