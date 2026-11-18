using UnityEngine;

public class PurificationNode : InteractionRequirementBase, IInteractable
{    
    [Header("Interaction to add")]
    public InteractionData interationData;
    //Reference to global object, feel free to change
    [SerializeField] private PurificationManager purificationScript;
    [SerializeField] private int purificationAdded = 0;



    private bool purified = false;

    void Awake()
    {
        if (purified || interactionListSO.HasInteraction(interationData))
        {
            gameObject.SetActive(false);
        }

        if (purificationScript == null)
        {
            purificationScript = FindAnyObjectByType<PurificationManager>();
        }
    }

    //Adds to global purification level, check if purified already before using this
    void increasePurification()
    {
        purificationScript.updatePurification(purificationAdded);
    }

    public bool Interact()
    {
        if (!purified)
        {
            increasePurification();
            purified = true;
            interactionListSO.AddToInteractionDataList(interationData);
            return true;
        }
        return false;
    }
}