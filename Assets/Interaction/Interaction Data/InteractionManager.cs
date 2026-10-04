using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    public static InteractionManager instance;
    public InteractionListSO interactionListSO;
    // public List<string> OneTimeInteractions = new List<string>(); //things like chests opened
    // public Dictionary<string, bool> oneTimeInteractionDict = new Dictionary<string, bool>();
    [Header("Interactions")]
    public List<InteractionData> interactions = new List<InteractionData>();
    [SerializeField] private HashSet<InteractionData> interactionDataSet = new HashSet<InteractionData>();

    void Awake()
    {
        // interactionListSO.InitializePlayerinteractionListSO(); --NOT NEEDED--
        if (instance == null)
        { 
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        interactionListSO.InitializeInteractionDataDict();
    }

    void OnEnable()
    {
        interactionListSO.AddInteractionEvent += AddInteractionToList;
        interactionListSO.AddInteractionByStringIDEvent += AddInteractionToList;
        interactionListSO.HasInteractionByStringIDEvent += HasInteraction;
        interactionListSO.HasInteractionEvent += HasInteraction;
    }

    void OnDisable()
    {
        interactionListSO.AddInteractionEvent -= AddInteractionToList;
        interactionListSO.AddInteractionByStringIDEvent -= AddInteractionToList;
        interactionListSO.HasInteractionByStringIDEvent -= HasInteraction;
        interactionListSO.HasInteractionEvent -= HasInteraction;
    }

    #region Interaction List Methods (adding and checking)
    // directly add an interaction data
    public void AddInteractionToList(InteractionData interactionData)
    {
        if (interactionData == null || HasInteraction(interactionData.interactionID)) return;
        interactions.Add(interactionData);
        interactionDataSet.Add(interactionData);
        Debug.Log("Added interaction: " + interactionData.interactionID);
    }

    // add an interaction data by searching by string
    // shouldn't be used very much but useful if there will eventually come a time for it
    public void AddInteractionToList(string interactionName)
    {
        if (HasInteraction(interactionName)) return;
        interactions.Add(interactionListSO.GetInteractionData(interactionName));
        interactionDataSet.Add(interactionListSO.GetInteractionData(interactionName));
        Debug.Log("Added interaction: " + interactionName);
    }

    //use if want to add multiple interactions via a list of InteractionData
    public void AddInteractionsToList(List<InteractionData> interactionList)
    {
        foreach(InteractionData interactionID in interactionList)
        {
            if(HasInteraction(interactionID.interactionID)) continue;
            AddInteractionToList(interactionID);
        }
        interactionListSO.InvokeOnInteractionAdded();
    }

    // used in script (like in SceneSetup scripts)
    public bool HasInteraction(string interactionData)
    {
        InteractionData interaction = interactionListSO.GetInteractionData(interactionData);
        Debug.Log("Interaction was: " + interaction.interactionID);
        return interactionDataSet.Contains(interaction) || interactions.Contains(interaction);
    }

    // returns true if player has the interaction
    // used in stuff like UnityEvents or the OnStartDialogue script or teleporters
    public bool HasInteraction(InteractionData interaction)
    {
        return interactionDataSet.Contains(interaction) || interactions.Contains(interaction);
    }


    #endregion

    #region Initializing stuff

    //puts the stuff in interactions (a list) into the interactionDataSet (a hashset)
    public void InitializePlayerinteractionListSO()
    {
        interactionDataSet.Clear();
        foreach(InteractionData interaction in interactions)
        {
            interactionDataSet.Add(interaction);
        }
        interactionListSO.InvokeOnInteractionAdded();
    }

    //clears the list and hashset containing interactiondata
    public void ClearPlayerinteractionListSO()
    {
        interactionDataSet.Clear();
        interactions.Clear();
        interactionListSO.InvokeOnInteractionAdded();
    }

    #endregion

    public void UpdateInteraction()
    {
        interactionListSO.InvokeOnInteractionAdded();
    }

    void Start()
    {
        interactionListSO.InvokeOnInteractionAdded();
    }
}
