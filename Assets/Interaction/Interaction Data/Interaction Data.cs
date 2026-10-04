using UnityEngine;

[CreateAssetMenu(menuName = "Interactions/Interaction Data", fileName = "InteractionData")]
public class InteractionData : ScriptableObject
{
    public InteractionListSO interactionListSO;

#if UNITY_EDITOR
    void OnValidate()
    {
        interactionID = name;
        if (interactionListSO != null)
        {
            interactionListSO.StoreInteractionData(this);
        }
    }
#endif

    public string interactionID;

    [TextArea(3, 10)]
    public string interactionDescription;
}
