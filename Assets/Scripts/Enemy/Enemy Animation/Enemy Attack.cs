using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Decides when the enemy attacks, which attack it uses, and deals the damage.
/// It never touches the Animator. EnemyAnimator listens to OnAttackStarted for that.
/// </summary>
public class EnemyAttack : MonoBehaviour
{
    public enum PhysicsMode { TwoD, ThreeD }

    [Header("Physics")]
    [Tooltip("TwoD for Collider2D/Rigidbody2D games, ThreeD for Collider/Rigidbody games.")]
    [SerializeField] private PhysicsMode physicsMode = PhysicsMode.TwoD;

    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Attacks")]
    [SerializeField] private List<AttackData> attacks = new();
    [Tooltip("Minimum time between any two attacks, so attacks don't chain instantly.")]
    [SerializeField] private float globalCooldown = 0.5f;

    [Header("Hit Detection")]
    [Tooltip("Where the damage check is centered (e.g. an empty child in front of the enemy). Defaults to this transform.")]
    [SerializeField] private List<Transform> hitPoints;
    [SerializeField] private LayerMask targetLayers;

    [Header("Movement")]
    [SerializeField] private MovementBlocker movementBlocker;

    /// <summary>Fires with the attack's animationIndex when an attack begins.</summary>
    public event Action<int> OnAttackStarted;
    /// <summary>Fires when the current attack ends (animation event or failsafe).</summary>
    public event Action OnAttackFinished;

    public bool IsAttacking { get; private set; }

    /// <summary>True while the hit window is open and the attack can damage things.</summary>
    public bool IsHitWindowOpen { get; private set; }

    private float[] cooldownTimers;
    private readonly List<int> validAttackIndices = new();
    private readonly HashSet<IDamageable> damagedThisSwing = new();

    // 2D hit detection
    private readonly List<Collider2D> hitResults2D = new();
    private ContactFilter2D hitFilter2D;

    // 3D hit detection
    private readonly Collider[] hitBuffer3D = new Collider[16];

    private AttackData currentAttack;
    private float globalTimer;
    private float attackTimer;

    public void SetTarget(Transform newTarget) => target = newTarget;

    private void Awake()
    {
        target = FindAnyObjectByType<PlayerStats>().transform;

        if (hitPoints.Count == 0)
        {
            hitPoints.Add(transform);
        }

        cooldownTimers = new float[attacks.Count];

        // Only hit colliders on the Target Layers. Explicit layer masks in queries
        // ignore the Layer Collision Matrix, so Player/Enemy not colliding is fine.
        hitFilter2D = new ContactFilter2D();
        hitFilter2D.SetLayerMask(targetLayers);
        hitFilter2D.useTriggers = true; // also hit trigger colliders (e.g. a hurtbox)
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

    private void LateUpdate()
    {
        // LateUpdate runs after the Animator, so a HitPoint on an animated bone
        // is checked at its current pose for this frame.
        if (IsHitWindowOpen && IsAttacking)
            CheckHits();
    }

    private void TickCooldowns()
    {
        globalTimer -= Time.deltaTime;
        for (int i = 0; i < cooldownTimers.Length; i++)
            cooldownTimers[i] -= Time.deltaTime;
    }

    private float DistanceToTarget()
    {
        // In 2D, ignore Z so sprite sorting depth doesn't affect the range check
        return physicsMode == PhysicsMode.TwoD
            ? Vector2.Distance(transform.position, target.position)
            : Vector3.Distance(transform.position, target.position);
    }

    private void TryStartAttack()
    {
        float distance = DistanceToTarget();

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

        if (movementBlocker != null)
        {
            if (currentAttack.stopsMovement)
            {
                movementBlocker.Block(this);
            }
            else
            {
                movementBlocker.Unblock(this);
            }

        }

        // New swing: everyone can be hit once again
        damagedThisSwing.Clear();

        OnAttackStarted?.Invoke(currentAttack.animationIndex);
    }

    [SerializeField] private Transform prefabSpawnPoint;
    public void SpawnAttackPrefab()
    {
        if (currentAttack == null || currentAttack.spawnPrefab == null)
        {
            return;
        }

        Transform origin = prefabSpawnPoint != null ? prefabSpawnPoint : transform;

        int spawnIndex = currentAttack.spawnHitPointIndex;
        if (spawnIndex >= 0 && spawnIndex < hitPoints.Count && hitPoints[spawnIndex] != null)
        {
            origin = hitPoints[spawnIndex];
        }

        Vector3 position = origin.TransformPoint(currentAttack.spawnOffset);
        Transform parent = currentAttack.parentToSpawnPoint ? origin : null;

        Instantiate(currentAttack.spawnPrefab, position, origin.rotation, parent);
    }

    /// <summary>
    /// Opens the hit window: damage is checked every frame until EndHitWindow.
    /// Call from an Animation Event where the swing becomes dangerous (through EnemyAnimationEvents).
    /// </summary>
    public void StartHitWindow()
    {
        if (!IsAttacking || currentAttack == null)
            return;

        IsHitWindowOpen = true;
        CheckHits(); // check right away so very short windows still register
    }

    /// <summary>
    /// Closes the hit window. Call from an Animation Event where the swing stops being dangerous.
    /// </summary>
    public void EndHitWindow()
    {
        IsHitWindowOpen = false;
    }

    /// <summary>
    /// Single-frame check, for quick attacks that only need one moment of impact.
    /// Call from an Animation Event on the impact frame (through EnemyAnimationEvents).
    /// </summary>
    public void DealDamage()
    {
        if (!IsAttacking || currentAttack == null)
            return;

        CheckHits();
    }

    /// <summary>
    /// Damages everything in the hit circle that hasn't already been hit this swing.
    /// </summary>
    private void CheckHits()
    {
        List<int> indices = currentAttack.hitPointIndices;

        // No indices set: use the first hit point, like before
        if (indices == null || indices.Count == 0)
        {
            CheckHitsAt(hitPoints[0]);
            return;
        }

        foreach (int index in indices)
        {
            if (index < 0 || index >= hitPoints.Count)
            {
                Debug.LogWarning($"{currentAttack.name} uses hit point {index}, but {name} only has {hitPoints.Count}.", this);
                continue;
            }

            CheckHitsAt(hitPoints[index]);
        }
    }

    private void CheckHitsAt(Transform point)
    {
        if (physicsMode == PhysicsMode.TwoD)
        {
            int hitCount = Physics2D.OverlapCircle(
                point.position, currentAttack.hitRadius, hitFilter2D, hitResults2D);

            for (int i = 0; i < hitCount; i++)
                TryDamage(hitResults2D[i]);
        }
        else
        {
            int hitCount = Physics.OverlapSphereNonAlloc(
                point.position, currentAttack.hitRadius, hitBuffer3D, targetLayers,
                QueryTriggerInteraction.Collide);

            for (int i = 0; i < hitCount; i++)
                TryDamage(hitBuffer3D[i]);
        }
    }


    private void TryDamage(Component hitCollider)
    {
        // GetComponentInParent so hitting a child collider still finds the target.
        // The HashSet stops a target with several colliders from being hit twice.
        var damageable = hitCollider.GetComponentInParent<IDamageable>();
        if (damageable != null && damagedThisSwing.Add(damageable))
            damageable.TakeDamage(currentAttack.damage);
    }

    /// <summary>
    /// Call from an Animation Event at the end of the attack clip (through EnemyAnimationEvents).
    /// </summary>
    public void FinishAttack()
    {
        if (movementBlocker != null)
        {
            movementBlocker.Unblock(this);
        }

        if (!IsAttacking)
            return;

        IsAttacking = false;
        IsHitWindowOpen = false; // in case EndHitWindow was skipped
        currentAttack = null;
        OnAttackFinished?.Invoke();
    }

    private void OnDrawGizmosSelected()
    {
        // While playing and attacking: show only the current attack's hit points.
        // Bright red = hit window open (dangerous), dark red = closed.
        if (Application.isPlaying && currentAttack != null)
        {
            Gizmos.color = IsHitWindowOpen ? Color.red : new Color(0.4f, 0f, 0f);

            List<int> indices = currentAttack.hitPointIndices;
            if (indices == null || indices.Count == 0)
            {
                // No indices set: the attack uses the first hit point
                if (hitPoints.Count > 0 && hitPoints[0] != null)
                    Gizmos.DrawWireSphere(hitPoints[0].position, currentAttack.hitRadius);
            }
            else
            {
                foreach (int index in indices)
                {
                    if (index >= 0 && index < hitPoints.Count && hitPoints[index] != null)
                        Gizmos.DrawWireSphere(hitPoints[index].position, currentAttack.hitRadius);
                }
            }
            return;
        }

        // Otherwise: yellow = attack start ranges, red = hit radius at every hit point
        foreach (var attack in attacks)
        {
            if (attack == null) continue;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, attack.range);

            Gizmos.color = Color.red;
            foreach (Transform point in hitPoints)
            {
                if (point == null) continue;
                Gizmos.DrawWireSphere(point.position, attack.hitRadius);
            }
        }
    }
}