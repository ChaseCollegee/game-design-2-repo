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
    [Header("Patrol")]
    [SerializeField] public float patrolSpeed = 2f;
    [Tooltip("Seconds the enemy pauses at each end of its patrol.")]
    [SerializeField] public float patrolWaitTime = 1f;

    [Header("Chase")]
    [SerializeField] public float chaseSpeed = 4f;
    [Tooltip("The enemy starts chasing when the player is this close.")]
    [SerializeField] public float detectionRange = 5f;
    [Tooltip("The enemy gives up when the player is farther away than this. Keep it bigger than Detection Range.")]
    [SerializeField] public float loseRange = 8f;

    [Header("Return")]
    [SerializeField] public float returnSpeed = 3f;

    [Header("Jumping")]
    [SerializeField] public bool canJump = true;
    [SerializeField] public float jumpForce = 8f;
    [Tooltip("Minimum seconds between jumps (lower = jumps more often).")]
    [SerializeField] public float jumpCooldown = 1f;

    [Header("Visuals")]
    [Tooltip("set true if the enemy's original sprite facing direction is left. right otherwise")]
    public bool facesLeft;
    [Tooltip("Flip the enemy's X scale to face the direction it's moving.")]
    [SerializeField] public bool flipSprite = true;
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
