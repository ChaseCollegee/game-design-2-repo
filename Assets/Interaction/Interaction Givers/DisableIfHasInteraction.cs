using UnityEngine;

public class DisableIfHasInteraction : MonoBehaviour
{
    public InteractionData interactionData;
    public InteractionListSO interactionListSO;

    void Start()
    {
        if (interactionListSO.HasInteraction(interactionData))
        {
            gameObject.SetActive(false);
        }
    }
}
