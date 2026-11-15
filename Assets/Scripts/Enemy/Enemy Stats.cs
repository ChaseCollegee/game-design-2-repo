using UnityEngine;

// not sure if we actually need this
// since enemies serve more as obstacles than things you fight
public class EnemyStats : MonoBehaviour, IDetectable
{
    public float detectionRange; // how close the player must be for the enemy to chase
    public EnemyState currentState;

    void Update()
    {
        
    }

    // IDetectable is here so that it may detect anything with EnemyStats
    public void OnWhistleDetected(Vector3 whistleOrigin)
    {
        
    }
}

public enum EnemyState
{
    Idle,
    Patrolling,
    Chasing,
    Dead, // not sure if this will be used
    Hold, // stunned, confused, stuck, (stop the enemy from moving)
}
