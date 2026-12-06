using UnityEngine;
using UnityEngine.AI;

public class PersistentEnemy : MonoBehaviour
{
    public AllEnemyPositionStates allEnemyPositionStates;
    public UniqueID uid;

    void Awake()
    {
        if (!allEnemyPositionStates.TryGet(uid.ID, out EnemySnapshot snap))
        {
            Debug.Log("Couldn't find enemy position for " + uid.ID);
            return;
        }

        if (TryGetComponent(out NavMeshAgent agent))
        {
            agent.Warp(snap.position);
        }
        else if (TryGetComponent(out CharacterController cc))
        {
            cc.enabled = false;
            transform.position = snap.position;
            cc.enabled = true;
        }
        else
        {
            transform.position = snap.position;
        }

        Debug.Log("Restored " + uid.ID + " at " + snap.position);
    }

    void OnDestroy()
    {
        allEnemyPositionStates.Save(uid.ID, new EnemySnapshot
        {
            position = transform.position   // not transform.root!
        });
        Debug.Log("Saving " + uid.ID + " at " + transform.position);
    }
}