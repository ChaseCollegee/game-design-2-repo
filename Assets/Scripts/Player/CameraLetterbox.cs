using UnityEngine;

/// <summary>
/// Keeps the camera showing the same area of the world on every screen
/// by fitting its viewport to a fixed aspect ratio (16:9 by default).
/// Wider screens get black bars left and right; taller screens get bars top and bottom.
/// Put this on the same GameObject as the gameplay Camera.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraLetterbox : MonoBehaviour
{
    [Tooltip("Width divided by height of the area the game should always show.")]
    [SerializeField] private float targetAspect = 16f / 9f;

    [Tooltip("Colour of the bars outside the game area.")]
    [SerializeField] private Color barColor = Color.black;

    private Camera cam;
    private int lastWidth;
    private int lastHeight;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        CreateBackdrop();
        ApplyViewport();
    }

    private void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            ApplyViewport();
        }
    }

    // A camera that renders nothing but fills the whole screen with barColor,
    // drawn before the main camera so the bars are clean instead of leftover pixels.
    private void CreateBackdrop()
    {
        GameObject backdropObject = new GameObject("Letterbox Backdrop");
        backdropObject.transform.SetParent(transform, false);

        Camera backdrop = backdropObject.AddComponent<Camera>();
        backdrop.clearFlags = CameraClearFlags.SolidColor;
        backdrop.backgroundColor = barColor;
        backdrop.cullingMask = 0;
        backdrop.depth = cam.depth - 1;
        backdrop.orthographic = true;
        backdrop.rect = new Rect(0f, 0f, 1f, 1f);
    }

    private void ApplyViewport()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;
        if (lastWidth <= 0 || lastHeight <= 0) return;

        float screenAspect = (float)lastWidth / lastHeight;

        if (screenAspect > targetAspect)
        {
            // Screen is wider than the target: bars on the left and right.
            float width = targetAspect / screenAspect;
            cam.rect = new Rect((1f - width) / 2f, 0f, width, 1f);
        }
        else
        {
            // Screen is taller than the target: bars on the top and bottom.
            float height = screenAspect / targetAspect;
            cam.rect = new Rect(0f, (1f - height) / 2f, 1f, height);
        }
    }
}
