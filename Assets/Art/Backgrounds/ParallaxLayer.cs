using UnityEngine;

/// <summary>
/// Put one of these on each background layer (a GameObject with a SpriteRenderer).
///
/// parallaxX / parallaxY:
///   0   = layer is fixed in the world (moves like the foreground / gameplay layer)
///   1   = layer moves exactly with the camera (looks infinitely far away, e.g. sky)
///   0.1 - 0.3 = near background, 0.5 - 0.8 = mid/far background
///
/// If infiniteX is on, two copies of the sprite are spawned to the left and right,
/// and the layer leapfrogs forward/backward so it never runs out.
/// </summary>
[DisallowMultipleComponent]
public class ParallaxLayer : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Camera to follow. Defaults to Camera.main if left empty.")]
    [SerializeField] private Transform cameraTransform;

    [Header("Parallax Strength")]
    [Range(0f, 1f)] [SerializeField] private float parallaxX = 0.5f;
    [Range(0f, 1f)] [SerializeField] private float parallaxY = 0f;

    [Header("Looping")]
    [Tooltip("Repeat this layer endlessly on the X axis.")]
    [SerializeField] private bool infiniteX = true;

    [Tooltip("Automatically spawn left/right copies of the sprite for seamless looping. " +
             "Turn off if you already placed copies or use a Tiled SpriteRenderer.")]
    [SerializeField] private bool autoSpawnNeighbors = true;

    private Vector3 startPosition;
    private Vector3 cameraStartPosition;
    private float spriteWidth;

    private void Start()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (cameraTransform == null)
        {
            Debug.LogError($"{name}: ParallaxLayer has no camera assigned and no Camera.main found.", this);
            enabled = false;
            return;
        }

        startPosition = transform.position;
        cameraStartPosition = cameraTransform.position;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            spriteWidth = sr.bounds.size.x;
            if (infiniteX && autoSpawnNeighbors)
            {
                SpawnNeighbor(sr, -1);
                SpawnNeighbor(sr, 1);
            }
        }
        else if (infiniteX)
        {
            Debug.LogWarning($"{name}: infiniteX needs a SpriteRenderer with a sprite to measure width. Looping disabled.", this);
            infiniteX = false;
        }
    }

    // LateUpdate so we move AFTER the camera has moved this frame (no jitter).
    private void LateUpdate()
    {
        Vector3 camDelta = cameraTransform.position - cameraStartPosition;

        // How far this layer should move along with the camera.
        float moveX = camDelta.x * parallaxX;
        float moveY = camDelta.y * parallaxY;

        transform.position = new Vector3(
            startPosition.x + moveX,
            startPosition.y + moveY,
            startPosition.z);

        if (infiniteX && spriteWidth > 0f)
        {
            // Camera's position relative to this layer's "home" position.
            float camRelative = cameraTransform.position.x - transform.position.x;

            if (camRelative > spriteWidth)
                startPosition.x += spriteWidth;
            else if (camRelative < -spriteWidth)
                startPosition.x -= spriteWidth;
        }
    }

    private void SpawnNeighbor(SpriteRenderer source, int direction)
    {
        GameObject copy = new GameObject($"{name}_Loop_{(direction < 0 ? "Left" : "Right")}");
        copy.transform.SetParent(transform, false);

        // Local offset must undo parent scale so the copy sits exactly one width away.
        float localOffset = spriteWidth / Mathf.Max(Mathf.Abs(transform.lossyScale.x), 0.0001f);
        copy.transform.localPosition = new Vector3(localOffset * direction, 0f, 0f);

        SpriteRenderer sr = copy.AddComponent<SpriteRenderer>();
        sr.sprite = source.sprite;
        sr.color = source.color;
        sr.flipX = source.flipX;
        sr.flipY = source.flipY;
        sr.sharedMaterial = source.sharedMaterial;
        sr.sortingLayerID = source.sortingLayerID;
        sr.sortingOrder = source.sortingOrder;
        sr.drawMode = source.drawMode;
        if (source.drawMode != SpriteDrawMode.Simple)
            sr.size = source.size;
    }
}