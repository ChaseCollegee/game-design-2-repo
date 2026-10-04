using UnityEngine;

// SERVES THE SAME PURPOSE AS InteractionRequirementToSetActive
// except it enables/disables a specfic game object so that it
// can be enabled/disabled if an interaction is added.
// the root object itself is not enabled/disabled
public class EnableWithInteraction : InteractionRequirementBase
{
    public GameObject objectToBeEnabled;
    [SerializeField] bool setInactiveIfMetRequirements = false;
    void Start()
    {
        RequirementMetCheck();
    }

    void OnEnable()
    {
        interactionListSO.OnInteractionAdded += RequirementMetCheck;
    }

    void OnDisable()
    {
        interactionListSO.OnInteractionAdded -= RequirementMetCheck;
    }

    public void RequirementMetCheck()
    {
        if (MetRequirements())
        {
            Debug.Log("Met requirements");
            objectToBeEnabled.SetActive(!setInactiveIfMetRequirements);
        }

        if (!MetRequirements())
        {
            Debug.Log("Did not meet requirements");
            objectToBeEnabled.SetActive(false);
        }
    }
}
