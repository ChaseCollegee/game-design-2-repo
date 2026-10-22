using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -10f);
    [SerializeField] private float smoothTime = 0.15f;

    [Header("Vertical Limits")]
    [SerializeField] private bool lockY = false;   // never move vertically
    [SerializeField] private float minY = -100f;   // floor
    [SerializeField] private float maxY = 10f;     // ceiling threshold

    private Vector3 velocity;
    private float fixedY;

    private void Start()
    {
        fixedY = transform.position.y;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + offset;

        desired.y = lockY
            ? fixedY
            : Mathf.Clamp(desired.y, minY, maxY);

        transform.position = Vector3.SmoothDamp(
            transform.position, desired, ref velocity, smoothTime);
    }
}