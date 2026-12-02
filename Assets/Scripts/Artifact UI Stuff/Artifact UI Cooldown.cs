using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ArtifactUICooldown : MonoBehaviour
{
    public AbilitySlot abilitySlot;
    public TextMeshProUGUI text;
    private float elapsedTime = 0f;

    void OnEnable()
    {
        abilitySlot.OnAbilitySlotUsed += InvokeBeginSlotCooldown;
    }

    void OnDisable()
    {
        abilitySlot.OnAbilitySlotUsed -= InvokeBeginSlotCooldown;
    }

    public IEnumerator BeginSlotCooldown(float time)
    {
        string baseText = text.text;
        float elapsed = 0f;         

        while (elapsed < time)
        {
            elapsed += Time.deltaTime;
            int secondsLeft = Mathf.CeilToInt(time - elapsed);
            text.text = $"{baseText} ({secondsLeft})";
            yield return null;
        }

        text.text = baseText;
    }

    public void InvokeBeginSlotCooldown(float time)
    {
        StopAllCoroutines();
        text.text = text.text.Substring(0, 1);
        StartCoroutine(BeginSlotCooldown(time));
    }
}
