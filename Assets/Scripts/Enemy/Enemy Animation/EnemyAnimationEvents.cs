using UnityEngine;

/// <summary>
/// Put this on the same GameObject as the Animator (often the child model).
/// Animation Events in your attack clips call these methods, which pass them on to EnemyAttack.
/// </summary>
public class EnemyAnimationEvents : MonoBehaviour
{
    [SerializeField] private EnemyAttack attack;

    private void Awake()
    {
        if (attack == null)
            attack = GetComponentInParent<EnemyAttack>();
    }

    // Hit window: damage is checked every frame between these two events
    public void AnimEvent_StartHitWindow() => attack.StartHitWindow();
    public void AnimEvent_EndHitWindow() => attack.EndHitWindow();

    // Single-frame alternative for quick attacks: one check on the impact frame
    public void AnimEvent_DealDamage() => attack.DealDamage();

    // Add an Animation Event on the last frame of each attack clip
    public void AnimEvent_AttackFinished() => attack.FinishAttack();

    public void AnimEvent_SpawnAttackPrefab() => attack.SpawnAttackPrefab();
}
