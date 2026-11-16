using UnityEngine;

// not sure if we actually need this
// since enemies serve more as obstacles than things you fight
[CreateAssetMenu(fileName = "New Enemy Stats", menuName = "Enemy Stats")]
public class EnemyStats : ScriptableObject
{
    [Header("Range")]
    public float whistleDetectionRange; // how close the player must be while whistling to force the enemy to detect them
    public float sneakDetectionRange; // how close the player must be while sneaking for the enemy to detect them
    
    [Header("Movement")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 5f;
    public float loseInterestTime = 3f;

    [Header("Pursuit")]
    public bool stopAtLedges = true;



    // IDetectable is here so that it may detect anything with EnemyStats
    public void OnWhistleDetected(Vector3 whistleOrigin)
    {
        
    }
}

// not being used but keeping jusst in case
public enum EnemyState
{
    Idle,
    Patrolling,
    Chasing,
    Dead, // not sure if this will be used
    Hold, // stunned, confused, stuck, (stop the enemy from moving)
}
