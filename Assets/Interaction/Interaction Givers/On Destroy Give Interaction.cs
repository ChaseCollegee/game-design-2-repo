using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class OnDestroyGiveInteraction : MonoBehaviour
{
    public InteractionListSO interactionList;
    public List<InteractionData> interactionsToGive;

    void OnDestroy()
    {
        GiveInteractions();
    }

    void GiveInteractions()
    {
        interactionList.AddInteractionsToList(interactionsToGive);
        Debug.Log("Gave interaction " + interactionsToGive[0].interactionID);
    }
}
