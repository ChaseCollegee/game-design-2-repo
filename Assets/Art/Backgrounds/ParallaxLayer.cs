using UnityEngine;

/// <summary>
/// Put one of these on each background layer (a GameObject with a SpriteRenderer).
///
/// parallaxX / parallaxY:
///   0   = layer is fixed in the world (moves like the foreground / gameplay layer)
///   1   = layer moves exactly with the camera (looks infinitely far away, e.g. sky)
///   0.1 - 0.3 = near background, 0.5 - 0.8 = mid/far background
///
/// The layer's position is calculated from the camera's ABSOLUTE position every frame,
/// so it looks correct no matter where the player spawns or how the camera got there.
/// Place each layer in the editor where it should appear when the camera is centred on it.
///
/// If infiniteX is on, two copies of the sprite are spawned to the left and right,
/// and the layer snaps by whole sprite widths so it never runs out.
/// </summary>
[DisallowMultipleComponent]
[DefaultExecutionOrder(1000)] // LateUpdate after most camera/follow scripts to avoid jitter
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

    // Where the layer was placed in the editor. Never changes at runtime.
    private Vector3 homePosition;
    private float spriteWidth;

    private void Awake()
    {
        homePosition = transform.position;
    }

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

        UpdatePosition(); // snap immediately so the very first frame is already correct
    }

    private void LateUpdate()
    {
        UpdatePosition();
    }

    private void UpdatePosition()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }
        Vector3 cam = cameraTransform.position;

        // When the camera is centred on the home position, the layer sits exactly at home.
        // As the camera moves away, the layer follows by the parallax fraction.
        float x = homePosition.x + (cam.x - homePosition.x) * parallaxX;
        float y = homePosition.y + (cam.y - homePosition.y) * parallaxY;

        if (infiniteX && spriteWidth > 0f)
        {
            // Jump by whole sprite widths so the middle copy is always the one nearest the camera.
            // Works in one step even if the camera teleported many widths away.
            x += Mathf.Round((cam.x - x) / spriteWidth) * spriteWidth;
        }

        transform.position = new Vector3(x, y, homePosition.z);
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
