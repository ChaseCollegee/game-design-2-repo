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
        while(elapsedTime < time)
        {
            text.text += "(" + ((int) (time - elapsedTime)).ToString() + ")";
            yield return null;
        }
        yield break;
    }

    public void InvokeBeginSlotCooldown(float time)
    {
        StopAllCoroutines();
        StartCoroutine(BeginSlotCooldown(time));
    }
}
