using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// Decides when the enemy attacks, which attack it uses, and deals the damage.
/// It never touches the Animator. EnemyAnimator listens to OnAttackStarted for that.
/// </summary>
public class EnemyAttack : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Attacks")]
    [SerializeField] private List<AttackData> attacks = new();
    [Tooltip("Minimum time between any two attacks, so attacks don't chain instantly.")]
    [SerializeField] private float globalCooldown = 0.5f;

    [Header("Hit Detection")]
    [Tooltip("Where the damage check is centered (e.g. an empty child in front of the enemy). Defaults to this transform.")]
    [SerializeField] private Transform hitPoint;
    [SerializeField] private LayerMask targetLayers;

    /// <summary>Fires with the attack's animationIndex when an attack begins.</summary>
    public event Action<int> OnAttackStarted;
    /// <summary>Fires when the current attack ends (animation event or failsafe).</summary>
    public event Action OnAttackFinished;

    public bool IsAttacking { get; private set; }

    private float[] cooldownTimers;
    private readonly List<int> validAttackIndices = new();
    private readonly Collider[] hitBuffer = new Collider[16];
    private readonly HashSet<IDamageable> damagedThisSwing = new();

    private AttackData currentAttack;
    private float globalTimer;
    private float attackTimer;

    public void SetTarget(Transform newTarget) => target = newTarget;

    private void Awake()
    {
        if (hitPoint == null)
            hitPoint = transform;

        cooldownTimers = new float[attacks.Count];
    }

    private void OnDisable()
    {
        // e.g. the enemy died mid-swing
        if (IsAttacking)
            FinishAttack();
    }

    private void Update()
    {
        TickCooldowns();

        if (IsAttacking)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
                FinishAttack(); // failsafe in case the animation event was skipped
            return;
        }

        if (target != null && globalTimer <= 0f)
            TryStartAttack();
    }

    private void TickCooldowns()
    {
        globalTimer -= Time.deltaTime;
        for (int i = 0; i < cooldownTimers.Length; i++)
            cooldownTimers[i] -= Time.deltaTime;
    }

    private void TryStartAttack()
    {
        float distance = Vector3.Distance(transform.position, target.position);

        // Collect every attack that's off cooldown and in range
        validAttackIndices.Clear();
        for (int i = 0; i < attacks.Count; i++)
        {
            if (attacks[i] != null && cooldownTimers[i] <= 0f && distance <= attacks[i].range)
                validAttackIndices.Add(i);
        }

        if (validAttackIndices.Count == 0)
            return;

        // Pick one at random
        int chosen = validAttackIndices[UnityEngine.Random.Range(0, validAttackIndices.Count)];
        StartAttack(chosen);
    }

    private void StartAttack(int index)
    {
        currentAttack = attacks[index];
        IsAttacking = true;
        attackTimer = currentAttack.maxDuration;
        cooldownTimers[index] = currentAttack.cooldown;
        globalTimer = globalCooldown;

        OnAttackStarted?.Invoke(currentAttack.animationIndex);
    }

    /// <summary>
    /// Call from an Animation Event on the impact frame (through EnemyAnimationEvents).
    /// </summary>
    public void DealDamage()
    {
        if (!IsAttacking || currentAttack == null)
            return;

        damagedThisSwing.Clear();
        int hitCount = Physics.OverlapSphereNonAlloc(
            hitPoint.position, currentAttack.hitRadius, hitBuffer, targetLayers);

        for (int i = 0; i < hitCount; i++)
        {
            // GetComponentInParent so hitting a child collider still finds the target.
            // The HashSet stops a target with several colliders from being hit twice.
            var damageable = hitBuffer[i].GetComponentInParent<IDamageable>();
            if (damageable != null && damagedThisSwing.Add(damageable))
                damageable.TakeDamage(currentAttack.damage);
        }
    }

    /// <summary>
    /// Call from an Animation Event at the end of the attack clip (through EnemyAnimationEvents).
    /// </summary>
    public void FinishAttack()
    {
        if (!IsAttacking)
            return;

        IsAttacking = false;
        currentAttack = null;
        OnAttackFinished?.Invoke();
    }

    private void OnDrawGizmosSelected()
    {
        // Yellow = attack start ranges, red = hit radius
        foreach (var attack in attacks)
        {
            if (attack == null) continue;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, attack.range);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(hitPoint != null ? hitPoint.position : transform.position, attack.hitRadius);
        }
    }
}
