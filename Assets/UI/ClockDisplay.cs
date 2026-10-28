using UnityEngine;

public class ClockDisplay : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag your Clock Hand UI object here")]
    public RectTransform clockHand;

    [Header("Rotation Settings")]
    [Tooltip("Starting angle at the beginning of the day (0 progress)")]
    public float startAngle = 0f;

    [Tooltip("Ending angle at the end of the day (1 progress). Negative is clockwise.")]
    public float endAngle = -360f;

    private void Update()
    {
        // Guard check to make sure the TimeManager exists
        if (TimeManager.Instance == null) return;

        // Fetch the progress (0.0 to 1.0) from your singleton TimeManager
        float progress = TimeManager.Instance.getDayProgress();

        // Linearly interpolate between start and end angles based on progress
        float currentAngle = Mathf.Lerp(startAngle, endAngle, progress);

        // Apply the rotation to the hand's RectTransform along the Z-axis (2D UI plane)
        if (clockHand != null)
        {
            clockHand.localRotation = Quaternion.Euler(0f, 0f, currentAngle);
        }
    }
}