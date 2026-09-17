using UnityEngine;

// game objects should start as active first
public class InteractionRequirementToSetActive : InteractionRequirementBase
{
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
            gameObject.SetActive(!setInactiveIfMetRequirements);
        }

        if (!MetRequirements())
        {
            Debug.Log("Did not meet requirements");
            gameObject.SetActive(false);
        }
    }
}
