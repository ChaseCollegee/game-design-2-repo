using UnityEngine;
using UnityEngine.InputSystem;
using System;

/// <summary>
/// This class focuses on taking on input from the Player.
/// </summary>
public class AbilityInputManager : MonoBehaviour
{
    [SerializeField] AbilityManager abilityManager;
    [SerializeField] InputActionReference[] slotActions;
    [SerializeField] int slotCount = 10;

    // an arry of functions
    // Action<InputAction.CallbackContext>[] _handlers;

    void Awake()
    {
        // slotActions = new InputActionReference[slotCount];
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
        // Debug.Log("KEY 1 INPUT DETECTED!");
        int slotIndex = Array.FindIndex(slotActions, s => s.action.id == ctx.action.id);
        if (slotIndex >= 0)
        {
            Vector2 facing = new Vector2(Mathf.Sign(transform.localScale.x), 0f);
            abilityManager.UseSlot(slotIndex, facing);
        }
    }
}
