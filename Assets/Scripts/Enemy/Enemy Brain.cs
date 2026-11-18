using UnityEngine;

public class EnemyBrain : MonoBehaviour
{
    public EnemyDetectable detectable;
    public EnemyMovement movement;

    void OnEnable()
    {
        detectable.OnWhistleDetectedNearEnemy += movement.ForceChase;
    }

    void OnDisable()
    {
        detectable.OnWhistleDetectedNearEnemy -= movement.ForceChase;
    }

    void OnDestroy()
    {
        detectable.OnWhistleDetectedNearEnemy -= movement.ForceChase;
    }
}
