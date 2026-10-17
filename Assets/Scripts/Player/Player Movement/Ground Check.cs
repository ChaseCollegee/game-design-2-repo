using UnityEngine;

// a simple cast to check if the player is on the ground.
// mostly used to check if the player ccan jump
// but can also be used for other stuff that might require the check.
public class GroundCheck : MonoBehaviour
{
    public bool isGrounded;

    [Header("Ground Check Settings")]
    public Vector2 halfExtents = new Vector2(0.43f, 0.21f);
    public Vector2 originDistance = new Vector2(0f, -0.89f);
    public LayerMask layerMask;
    public float angleInDegrees;

    void Update()
    {
        BoxCastGroundDetection();
    }

    public bool IsGrounded()
    {
        return isGrounded;
    }

    public bool BoxCastGroundDetection()
    {
        Vector2 origin = (Vector2)transform.position + originDistance;

        // OverlapBox takes the FULL size, so double the half extents
        isGrounded = Physics2D.OverlapBox(
            origin,
            halfExtents * 2f,
            angleInDegrees,
            layerMask
        ) != null;

        return isGrounded;
    }

    // Green when grounded, red when not
    private void OnDrawGizmos()
    {
        Vector3 origin = transform.position + (Vector3)originDistance;

        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.matrix = Matrix4x4.TRS(origin, Quaternion.Euler(0f, 0f, angleInDegrees), Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, (Vector3)(halfExtents * 2f));
    }
}