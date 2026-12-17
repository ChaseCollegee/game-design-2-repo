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

    // Add an Animation Event on the impact frame of each attack clip
    public void AnimEvent_DealDamage() => attack.DealDamage();

    // Add an Animation Event on the last frame of each attack clip
    public void AnimEvent_AttackFinished() => attack.FinishAttack();
}
