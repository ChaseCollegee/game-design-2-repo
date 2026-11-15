using UnityEngine;

/// <summary>
/// Basic 2D enemy movement: patrols around its start point, chases the player when they get close,
/// and walks back home when the player gets far enough away. Can jump over ground-layer obstacles.
///
/// Setup:
///  1. Add this to an enemy that has a Collider2D (a Rigidbody2D is added automatically).
///  2. Set "Ground Layer" to your ground/wall layer. Don't put the enemy itself on that layer.
///  3. Tag your player "Player", or drag the player into the "Player" slot.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class EnemyMovement : MonoBehaviour
{
    public enum State { Patrol, Chase, Return }

    [Header("Target")]
    [Tooltip("Leave empty to find the object with the player tag automatically.")]
    [SerializeField] private Transform player;
    [SerializeField] private string playerTag = "Player";

    [Header("Patrol")]
    [SerializeField] private float patrolSpeed = 2f;
    [Tooltip("How far left and right of the start position the enemy walks.")]
    [SerializeField] private float patrolDistance = 3f;
    [Tooltip("Seconds the enemy pauses at each end of its patrol.")]
    [SerializeField] private float patrolWaitTime = 1f;

    [Header("Chase")]
    [SerializeField] private float chaseSpeed = 4f;
    [Tooltip("The enemy starts chasing when the player is this close.")]
    [SerializeField] private float detectionRange = 5f;
    [Tooltip("The enemy gives up when the player is farther away than this. Keep it bigger than Detection Range.")]
    [SerializeField] private float loseRange = 8f;
    [Tooltip("The enemy also gives up if it gets this far from its start point. 0 = no limit.")]
    [SerializeField] private float maxChaseDistanceFromHome = 0f;
    [Tooltip("The enemy stops moving when it's this close to the player (horizontally), so it doesn't jitter.")]
    [SerializeField] private float stopDistance = 0.5f;

    [Header("Return")]
    [SerializeField] private float returnSpeed = 3f;
    [Tooltip("How close to the start point counts as 'home'.")]
    [SerializeField] private float homeTolerance = 0.1f;

    [Header("Jumping")]
    [SerializeField] private bool canJump = true;
    [SerializeField] private float jumpForce = 8f;
    [Tooltip("Minimum seconds between jumps (lower = jumps more often).")]
    [SerializeField] private float jumpCooldown = 1f;
    [Tooltip("Layer(s) the enemy stands on and jumps over.")]
    [SerializeField] private LayerMask groundLayer;
    [Tooltip("How far in front of the enemy to look for obstacles.")]
    [SerializeField] private float obstacleCheckDistance = 0.3f;

    [Header("Visuals")]
    [Tooltip("Flip the enemy's X scale to face the direction it's moving.")]
    [SerializeField] private bool flipSprite = true;

    /// <summary>What the enemy is doing right now. Handy for hooking up animations.</summary>
    public State CurrentState { get; private set; } = State.Patrol;

    private Rigidbody2D rb;
    private Collider2D col;
    private Vector2 homePosition;
    private int patrolDirection = 1;
    private float waitTimer;
    private float lastJumpTime = -Mathf.Infinity;

    // Unity 6 renamed velocity to linearVelocity, so this works on both.
    private Vector2 Velocity
    {
#if UNITY_6000_0_OR_NEWER
        get => rb.linearVelocity;
        set => rb.linearVelocity = value;
#else
        get => rb.velocity;
        set => rb.velocity = value;
#endif
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        rb.freezeRotation = true; // stop the enemy from tipping over
    }

    private void Start()
    {
        homePosition = transform.position;

        if (player == null)
        {
            GameObject found = GameObject.FindGameObjectWithTag(playerTag);
            if (found != null) player = found.transform;
            else Debug.LogWarning($"{name}: No object tagged '{playerTag}' found. The enemy will only patrol.", this);
        }
    }

    private void FixedUpdate()
    {
        UpdateState();

        float moveDirection = 0f;
        float speed = 0f;

        switch (CurrentState)
        {
            case State.Patrol:
                moveDirection = GetPatrolDirection();
                speed = patrolSpeed;
                break;

            case State.Chase:
                moveDirection = GetDirectionTo(player.position.x, stopDistance);
                speed = chaseSpeed;
                break;

            case State.Return:
                moveDirection = GetDirectionTo(homePosition.x, homeTolerance);
                speed = returnSpeed;
                if (moveDirection == 0f) CurrentState = State.Patrol; // made it home
                break;
        }

        Velocity = new Vector2(moveDirection * speed, Velocity.y);

        if (moveDirection != 0f)
        {
            Face(moveDirection);
            TryJump(moveDirection);
        }
    }

    // ---------------- State logic ----------------

    private void UpdateState()
    {
        if (player == null)
        {
            if (CurrentState == State.Chase) CurrentState = State.Return;
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        float distanceFromHome = Vector2.Distance(transform.position, homePosition);
        bool tooFarFromHome = maxChaseDistanceFromHome > 0f && distanceFromHome > maxChaseDistanceFromHome;

        switch (CurrentState)
        {
            case State.Patrol:
            case State.Return:
                if (distanceToPlayer <= detectionRange && !tooFarFromHome)
                {
                    CurrentState = State.Chase;
                    waitTimer = 0f;
                }
                break;

            case State.Chase:
                if (distanceToPlayer > loseRange || tooFarFromHome)
                    CurrentState = State.Return;
                break;
        }
    }

    private float GetPatrolDirection()
    {
        // Pausing at the end of the patrol
        if (waitTimer > 0f)
        {
            waitTimer -= Time.fixedDeltaTime;
            return 0f;
        }

        float targetX = homePosition.x + patrolDirection * patrolDistance;
        bool reachedEnd = patrolDirection > 0 ? transform.position.x >= targetX
                                              : transform.position.x <= targetX;

        // Turn around at the end of the patrol, or at a wall we can't jump over
        bool blocked = !canJump && IsObstacleAhead(patrolDirection);

        if (reachedEnd || blocked)
        {
            patrolDirection *= -1;
            waitTimer = patrolWaitTime;
            return 0f;
        }

        return patrolDirection;
    }

    /// <summary>Returns -1, 0 or 1 to move toward targetX. Returns 0 when within tolerance.</summary>
    private float GetDirectionTo(float targetX, float tolerance)
    {
        float difference = targetX - transform.position.x;
        if (Mathf.Abs(difference) <= tolerance) return 0f;
        return Mathf.Sign(difference);
    }

    // ---------------- Jumping ----------------

    private void TryJump(float moveDirection)
    {
        if (!canJump) return;
        if (Time.time < lastJumpTime + jumpCooldown) return;
        if (!IsGrounded() || !IsObstacleAhead(moveDirection)) return;

        Velocity = new Vector2(Velocity.x, jumpForce);
        lastJumpTime = Time.time;
    }

    private bool IsGrounded()
    {
        Bounds b = col.bounds;
        Vector2 boxCenter = new Vector2(b.center.x, b.min.y);
        Vector2 boxSize = new Vector2(b.size.x * 0.9f, 0.1f);
        return Physics2D.OverlapBox(boxCenter, boxSize, 0f, groundLayer) != null;
    }

    private bool IsObstacleAhead(float direction)
    {
        Bounds b = col.bounds;
        // A box a bit shorter than the enemy, so it ignores the floor it's standing on
        Vector2 boxSize = new Vector2(b.size.x * 0.5f, b.size.y * 0.7f);
        float distance = b.extents.x * 0.5f + obstacleCheckDistance;
        return Physics2D.BoxCast(b.center, boxSize, 0f, Vector2.right * direction, distance, groundLayer).collider != null;
    }

    // ---------------- Visuals ----------------

    private void Face(float direction)
    {
        if (!flipSprite) return;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(direction);
        transform.localScale = scale;
    }

    // Shows the ranges in the Scene view when the enemy is selected
    private void OnDrawGizmosSelected()
    {
        Vector2 home = Application.isPlaying ? homePosition : (Vector2)transform.position;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, loseRange);

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(home + Vector2.left * patrolDistance, home + Vector2.right * patrolDistance);

        if (maxChaseDistanceFromHome > 0f)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(home, maxChaseDistanceFromHome);
        }
    }
}