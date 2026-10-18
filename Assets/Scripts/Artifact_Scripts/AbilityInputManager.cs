using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class AbilityInputManager : MonoBehaviour
{
    [SerializeField] AbilityManager abilityManager;
    [SerializeField] InputActionReference[] slotActions;
    [SerializeField] int slotCount = 10;

    // an arry of functions
    // Action<InputAction.CallbackContext>[] _handlers;

    void Awake()
    {
        slotActions = new InputActionReference[slotCount];
    }

    void OnEnable()
    {
        //_handlers = new Action<InputAction.CallbackContext>[slotActions.Length];
        foreach (InputActionReference slot in slotActions)
        {
            slot.action.performed += OnAbilityPressed;
        }
    }

    void OnDisable()
    {
        foreach (InputActionReference slot in slotActions)
        {
            slot.action.performed -= OnAbilityPressed;
        }
    }

    void OnAbilityPressed(InputAction.CallbackContext ctx)
    {
        int slotIndex = Array.IndexOf(slotActions, ctx.action);
        if (slotIndex >= 0)
        {
            abilityManager.UseSlot(slotIndex, ctx.ReadValue<Vector2>());
        }
    }
}
