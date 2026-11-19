using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GotInteractionNotifierTest : MonoBehaviour
{
    public InteractionListSO interactionListSO;
    public TextMeshProUGUI interactionText;

    void OnEnable()
    {
        interactionListSO.AddInteractionEvent += UpdateText;
    }

    void OnDisable()
    {
        interactionListSO.AddInteractionEvent -= UpdateText;
    }

    public void UpdateText(InteractionData interaction)
    {
        interactionText.text = "Added " + interaction.interactionID;
    }

}
