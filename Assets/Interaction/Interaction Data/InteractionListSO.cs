using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

[CreateAssetMenu(menuName = "Interactions/Interaction List", fileName = "Interaction List")]
public class InteractionListSO : ScriptableObject
{
    public event Action OnInteractionAdded;
    public event Action<InteractionData> AddInteractionEvent;
    public event Action<string> AddInteractionByStringIDEvent;
    public event Func<InteractionData, bool> HasInteractionEvent;
    public event Func<string, bool> HasInteractionByStringIDEvent;

    // updates the scene after adding an interaction
    public void InvokeOnInteractionAdded()
    {
        //Debug.Log("Is OnInteractionAdded empty? " + (OnInteractionAdded == null));
        OnInteractionAdded?.Invoke();
    }

    public void InvokeAddInteractionEvent(InteractionData interactionData)
    {
        AddInteractionEvent?.Invoke(interactionData);
        InvokeOnInteractionAdded();
        //Debug.Log($"Event subscribers: {AddInteractionEvent?.GetInvocationList().Length ?? 0}");
    }

    public void InvokeAddInteractionEvent(string interactionID)
    {
        AddInteractionByStringIDEvent?.Invoke(interactionID);
        //Debug.Log($"Event subscribers: {AddInteractionByStringIDEvent?.GetInvocationList().Length ?? 0}");
    }

    #region interaction data storage
    [Header("Interaction Data (general data that exists that player may or may not have)")]
    public List<InteractionData> interactionDataList = new List<InteractionData>();
    [SerializeField] private Dictionary<string, InteractionData> interactionDataDict = new Dictionary<string, InteractionData>();
    [SerializeField] private HashSet<InteractionData> interactionDataSet = new HashSet<InteractionData>();

    // when creating a new interaction data, automatically add it to the library of interaction datas
    // this gets called in an InteractionData scriptable object's OnValidate method.
    public void StoreInteractionData(InteractionData interactionData)
    {
        if (interactionData == null) return;
        if (interactionDataDict.ContainsKey(interactionData.interactionID)) return;
        if (interactionDataList.Contains(interactionData)) return; // ENSURES WE DONT ADD DUPLICATES TO THE LIST
        interactionDataList.Add(interactionData);
        interactionDataDict.TryAdd(interactionData.interactionID, interactionData);
        interactionDataSet.Add(interactionData);
    }

    public void InitializeInteractionDataDict()
    {
        interactionDataDict.Clear();
        foreach(InteractionData interaction in interactionDataList)
        {
            interactionDataDict.TryAdd(interaction.interactionID, interaction);
            interactionDataSet.Add(interaction);
        }
        //Debug.Log($"Interaction list count: {interactionDataDict.Count}");
    }
    #endregion

    //use if want to add interaction via singular InteractionData
    public void AddToInteractionDataList(InteractionData interactionData)
    {
        Debug.Log("Adding interaction: " + interactionData.interactionID);
        if(interactionData == null) return;
        if (HasInteraction(interactionData.interactionID)) return;


        
        InvokeAddInteractionEvent(interactionData);
        InvokeOnInteractionAdded(); //updates current scene after adding an interaction
    }

    //use if want to add multiple interactions via a list of InteractionData
    public void AddInteractionsToList(List<InteractionData> interactionList)
    {
        foreach(InteractionData interactionID in interactionList)
        {
            if(HasInteraction(interactionID.interactionID)) continue;
            AddToInteractionDataList(interactionID);
        }
        InvokeOnInteractionAdded();
    }

    //use if want to add interaction via string list
    public void AddInteractionsToList(List<string> interactionList)
    {
        foreach(string interactionID in interactionList)
        {
            if(HasInteraction(interactionID)) continue;
            AddToInteractionDataList(interactionID);
        }
        InvokeOnInteractionAdded();
    }

    //use if want to add singular interaction via string
    public void AddToInteractionDataList(string interactionName)
    {
        if(HasInteraction(interactionName)) return;
        InvokeAddInteractionEvent(GetInteractionData(interactionName)); //
        InvokeAddInteractionEvent(interactionName); //
        InvokeOnInteractionAdded();
    }    

    //checks if the player has the interaction via string
    public bool HasInteraction(string interactionname)
    {
        // return interactionDict.ContainsKey(interactionname);
        bool hasInteraction = HasInteractionByStringIDEvent?.Invoke(interactionname) ?? false;
        return hasInteraction; 
        //?? false || 
                //interactionDataSet.Contains(interactionDataDict[interactionname]);
    }

    //checks if the player has an interaction via interactiondata
    //this is mainly used in unity events where you can only pass in an InteractionData object
    public bool HasInteraction(InteractionData interactionData)
    {
        //Debug.Log("checking if player has the interaction " + interactionData.interactionID);
        bool hasInteraction = HasInteractionEvent?.Invoke(interactionData) ?? false;
        // if (!hasInteraction)
        // {
        //     Debug.LogWarning("Player does not have the interaction " + interactionData.interactionID);
        // }
        // else
        // {
        //     Debug.Log("Player has the interaction " + interactionData.interactionID);
        // }
        return HasInteractionEvent?.Invoke(interactionData) ?? false;
    }

    //used mainly in Unity Events like in dialogue
    //its main usage as of 1/13/2026 is:
    //determining if the player can enter a teleporter based on their interactions
    //and if they can't, play a specific dialogue conversation that says
    //they cant enter the teleporter
    public bool HasInteractions(List<InteractionData> interactionList)
    {
        //Debug.Log("Interaction list count: " + interactionList.Count);
        if(interactionList.Count == 0 || interactionList == null) return true;
        foreach(InteractionData interaction in interactionList)
        {
            if(!HasInteractionByStringIDEvent?.Invoke(interaction.interactionID) ?? false) return false;
        }
        return true;
    }
    
    // gets an interaction data from all posssible interaction datas (not just player)
    // mainly used to check HasInteraction
    public InteractionData GetInteractionData(string interactionID)
    {
        return interactionDataDict[interactionID];
    }
}
