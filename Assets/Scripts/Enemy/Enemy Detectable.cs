using UnityEngine;
using System;
public class EnemyDetectable : MonoBehaviour, IDetectable
{
    public event Action OnWhistleDetectedNearEnemy;
    public EnemyStats enemyStats;
    public void OnWhistleDetected(Vector3 whistleOrigin)
    {
        float distanceToWhistle = Mathf.Abs(Vector2.Distance(transform.position, whistleOrigin));
        if (distanceToWhistle <= enemyStats.whistleDetectionRange)
        {
            Debug.Log("distance = " + distanceToWhistle);
            OnWhistleDetectedNearEnemy?.Invoke();
        }
    }
}
