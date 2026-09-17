using System;
using System.Collections.Generic;
using UnityEngine;

// should seriously be renamed
// gives an item and or interaction data to the player if they interact with it
public class Interactable : MonoBehaviour, IInteractable
{
    public bool setInactiveAfterUse;
    [Header("Scriptable Objects")]
    // public ItemNotificationManagerSO itemNotificationManagerSO;

    [Header("Interaction fields")]
    public InteractionListSO interactionListSO;
    public List<InteractionData> interactionsToAdd;


    [Header("Where the item comes from")]
    public bool inInteractableArea = false;

    [Header("Interact counter fields")]
    public int maxInteractions = 1;
    public int currentInteractions = 0;
    public bool canStillInteract = true;
    //Item rarities = Common, Uncommon, Rare, Pristine, Legendary, Primordial

    void OnEnable()
    {
        canStillInteract = !AlreadyInteracted();
    }

    void Start()
    {
        if (!canStillInteract && setInactiveAfterUse) gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider collision)
    {
        Debug.Log("In interactable");
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("In interactable are from interactable script");
            inInteractableArea = true;
        }
    }

    void OnTriggerExit(Collider collision)
    {
        inInteractableArea = false;
    }

    //give the player items upon interacting
    public bool Interact()
    {
        if (AlreadyInteracted()) return false;
        foreach (InteractionData interaction in interactionsToAdd)
        {
            interactionListSO.InvokeAddInteractionEvent(interaction);
            currentInteractions++;
            if (setInactiveAfterUse) gameObject.SetActive(false);
            return true;
        }
        return false;
        #region old
        // Debug.Log("begin interact");
        // if(!inInteractableArea || AlreadyInteracted()) return false;
        // Debug.Log("pass interact");
        // // actually gives the item
        // if (canStillInteract && itemDropList.Count > 0 && !DialogueManager.isConversationActive) //interact once to get the items
        // {
        //     for(int  i = 0; i < itemDropList.Count; i++)
        //     {
        //         InteractableInfo item  = itemDropList[i];
        //         if (item.item == null) continue;

        //         // unlockEquipmentSO.InvokeOnUnlockItem(item.item, item.quantity);
        //         // itemNotificationManagerSO.ItemNotificationTriggered(item.item.GetItemName(), item.quantity, item.item.itemRarity);
                
        //         Debug.Log($"Succesfully gave {itemDropList[i].item.id} to player");
        //     }
        //     canStillInteract = currentInteractions < maxInteractions ? true : false;
        //     currentInteractions++;
        // }

        // // adds interaction (to prevent getting dupe items)
        // if(currentInteractions <= timesNeededToInteract && interactionsToAdd.Count != 0)
        // {
        //     Debug.Log("pass the third if-statement");
        //     foreach(InteractionData interaction in interactionsToAdd)
        //     {
        //         interactionListSO.AddToInteractionDataList(interaction);
        //         Debug.Log("chest gave key");
        //     }   
        // }
        // Debug.Log("Interacted with " + gameObject.name);
        // gameObject.SetActive(!setInactiveAfterUse);
        // OnInteract?.Invoke();
        // return true;
        #endregion
    }

    // checks if the player has already interacted
    public bool AlreadyInteracted()
    {
        bool alreadyInteracted = interactionListSO.HasInteractions(interactionsToAdd) && currentInteractions >= maxInteractions;
        return alreadyInteracted;
    }
}

[Serializable]
public class InteractableInfo
{
    
}
