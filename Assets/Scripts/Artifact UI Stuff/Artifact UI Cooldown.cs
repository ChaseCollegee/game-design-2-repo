using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ArtifactUICooldown : MonoBehaviour
{
    public TextMeshProUGUI text;
    private float elapsedTime = 0f;

    public IEnumerator BeginSlotCooldown(float time)
    {
        while(elapsedTime < time)
        {
            text.text = ((int) (time - elapsedTime)).ToString();
            yield return null;
        }
    }
}
