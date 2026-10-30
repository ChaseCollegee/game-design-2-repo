using UnityEngine;

public class MovingPlatform2D : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private Vector2 moveOffset = new Vector2(5f, 0f);
    [SerializeField] private float speed = 3f;

    private Vector2 startPos;
    private Vector2 targetPos;
    private bool movingToTarget = true;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Ensure Rigidbody2D is set to Kinematic
        rb.bodyType = RigidbodyType2D.Kinematic;

        startPos = rb.position;
        targetPos = startPos + moveOffset;
    }

    void FixedUpdate()
    {
        // Determine destination
        Vector2 currentTarget = movingToTarget ? targetPos : startPos;

        // Move smoothly using physics time step
        Vector2 newPos = Vector2.MoveTowards(rb.position, currentTarget, speed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);

        // Switch direction when destination is reached
        if (rb.position == currentTarget)
        {
            movingToTarget = !movingToTarget;
        }
    }
}