using UnityEngine;
using UnityEngine.UI;

// Shows an ability slot's cooldown as a dark radial sweep over the artifact icon.
// The overlay starts fully covering the icon when the ability is used and unwinds
// clockwise until the ability is ready again.
public class ArtifactUICooldown : MonoBehaviour
{
    public AbilitySlot abilitySlot;

    [Header("Cooldown Overlay")]
    [Tooltip("Optional. Leave empty to create one automatically from this slot's icon.")]
    public Image cooldownOverlay;
    public Color overlayColor = new Color(0f, 0f, 0f, 0.65f);

    private float cooldownDuration;

    void Awake()
    {
        if (cooldownOverlay == null)
        {
            cooldownOverlay = CreateOverlay();
        }
        cooldownOverlay.fillAmount = 0f;
    }

    void OnEnable()
    {
        abilitySlot.OnAbilitySlotUsed += BeginCooldown;
    }

    void OnDisable()
    {
        abilitySlot.OnAbilitySlotUsed -= BeginCooldown;
    }

    void Update()
    {
        // Driven by the slot's ready time, so the overlay stays correct even if
        // this slot was hidden and shown again partway through a cooldown.
        float remaining = abilitySlot.readyTime - Time.time;
        if (cooldownDuration > 0f && remaining > 0f)
        {
            cooldownOverlay.fillAmount = Mathf.Clamp01(remaining / cooldownDuration);
        }
        else
        {
            cooldownOverlay.fillAmount = 0f;
        }
    }

    void BeginCooldown(float time)
    {
        cooldownDuration = time;
    }

    Image CreateOverlay()
    {
        Image icon = GetComponent<Image>();

        GameObject go = new GameObject("Cooldown Overlay", typeof(RectTransform), typeof(Image));
        RectTransform rect = (RectTransform)go.transform;
        rect.SetParent(transform, false);
        rect.SetSiblingIndex(0); // drawn above the icon, below the slot's text and READY box
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image overlay = go.GetComponent<Image>();
        overlay.sprite = icon != null ? icon.sprite : null; // potion-shaped sweep
        overlay.preserveAspect = icon != null && icon.preserveAspect;
        overlay.color = overlayColor;
        overlay.raycastTarget = false;
        overlay.type = Image.Type.Filled;
        overlay.fillMethod = Image.FillMethod.Radial360;
        overlay.fillOrigin = (int)Image.Origin360.Top;
        overlay.fillClockwise = false; // what is left of the shade unwinds clockwise from the top
        return overlay;
    }
}
