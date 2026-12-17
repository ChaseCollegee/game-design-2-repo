using UnityEngine;

// for enemy animations duh
public class EnemyAnimator : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Leave empty to auto-find an Animator on this object or its children.")]
    [SerializeField] private Animator animator;

    [Header("Settings")]
    [Tooltip("Smoothing time for the Speed parameter, so blend trees transition smoothly.")]
    [SerializeField] private float speedDampTime = 0.1f;

    private EnemyMovement movement;
    private EnemyAttack attack;

    // Cached parameter hashes (faster than passing strings every frame)
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int AttackIndexHash = Animator.StringToHash("AttackIndex");

    private void Awake()
    {
        movement = GetComponent<EnemyMovement>();
        attack = GetComponent<EnemyAttack>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        attack.OnAttackStarted += PlayAttack;
    }

    private void OnDisable()
    {
        attack.OnAttackStarted -= PlayAttack;
    }

    private void Update()
    {
        animator.SetFloat(SpeedHash, movement.rb.linearVelocity.x, speedDampTime, Time.deltaTime);
        animator.SetBool(IsGroundedHash, movement.IsGrounded());
    }

    /// <param name="attackIndex">Which attack to play. Matches the AttackIndex conditions in the Animator Controller.</param>
    private void PlayAttack(int attackIndex)
    {
        animator.SetInteger(AttackIndexHash, attackIndex); // set the index BEFORE the trigger
        animator.SetTrigger(AttackHash);
    }
}
