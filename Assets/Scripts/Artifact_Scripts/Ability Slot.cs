using UnityEngine;
using UnityEngine.InputSystem;

public class AbilitySlot : MonoBehaviour
{
    public AbilityManager abilityManager;
    public AbilityDefinition abilityDefinition;

    [Header("UI Elements")]
    public GameObject selectedBorder;

    public void AddAbilityToQueue()
    {
        abilityManager.AddAbilityToQueue(this);
    }

    public void AddAbilityToQueue(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            abilityManager.AddAbilityToQueue(this);
        }
    }

    public void AbilitySelected(bool selected)
    {
        if (selected)
        {
            selectedBorder.SetActive(true);
        }
        else
        {
            selectedBorder.SetActive(false);
        }
    }
}
