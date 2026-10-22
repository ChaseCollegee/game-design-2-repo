using UnityEngine;
using System.Collections.Generic;

public abstract class InteractionRequirementBase : MonoBehaviour
{
    [Header("references")]
    public InteractionListSO interactionListSO;

    [Header("interaction requirements")]
    public List<InteractionData> requiredInteractions = new List<InteractionData>();
    public List<InteractionData> mustNotHaveInteractions = new List<InteractionData>();

    public bool MetRequirements()
    {
        if (!HasRequiredInteractions()) return false;
        if (!HasRequiredMustNotHaveInteractions()) return false;
        return true;
    }

    #region interaction requirements
    public bool HasRequiredInteractions()
    {
        if (requiredInteractions.Count == 0) return true;
        foreach(InteractionData interaction in requiredInteractions)
        {
            if (!interactionListSO.HasInteraction(interaction))
            {
                Debug.LogWarning("Player did not meet requirements for OnEnterStartDialogue because they did not have the interaction " + interaction.interactionID);
                return false;
            }
        }
        return true;
    }

    public bool HasRequiredMustNotHaveInteractions()
    {
        if (mustNotHaveInteractions.Count == 0) return true;
        foreach(InteractionData interaction in mustNotHaveInteractions)
        {
            if (interactionListSO.HasInteraction(interaction))
            {
                Debug.LogWarning("Player has an interaction they should not have for this OnEnterStartDialogue.");
                return false;
            }
        }
        return true;
    }
    #endregion
}

[System.Serializable]
public class ItemAmount
{
    // public BaseItem item;
    // public int amount = 1;
}