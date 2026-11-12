using UnityEngine;
using System.Collections.Generic;
using System;
public class GiveInteraction : MonoBehaviour, IInteractable
{
    public InteractionListSO interactionManager;
    public List<InteractionData> interactionsToGive;

    public bool Interact()
    {
        if (interactionManager == null)
        {
            Debug.LogError("Interaction Manager is not assigned.");
            return false;
        }
        
        // AddInteractionToList triggers an event that causes the scene to update.
        // after adding the interaciton, the scene will update accordingly and change
        // depending on what interaction was added.
        interactionManager.AddInteractionsToList(interactionsToGive);
        return true;
    }

}
