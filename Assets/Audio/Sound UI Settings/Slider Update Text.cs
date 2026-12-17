using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderUpdateText : MonoBehaviour
{
    public TextMeshProUGUI text;

    public void UpdateText(float value)
    {
        // converts decibels to percentage
        // 20 is part of decibel formula
        // db = 20 * log10(value)
        value = Mathf.RoundToInt(value * 100f);
        text.text = ((int)value).ToString();
    }
}
