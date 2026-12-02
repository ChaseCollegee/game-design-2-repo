using UnityEngine;
using UnityEngine.InputSystem;
using System;

/// <summary>
/// This class focuses on taking on input from the Player.
/// </summary>
public class AbilityInputManager : MonoBehaviour
{
    static AbilityInputManager instance;
    [SerializeField] AbilityManager abilityManager;
    [SerializeField] InputActionReference[] slotActions;
    [SerializeField] int slotCount = 10;

    // an arry of functions
    // Action<InputAction.CallbackContext>[] _handlers;

    void Awake()
    {
        //singleton
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
        instance = this;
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

    // left click
    void OnAbilityPressed(InputAction.CallbackContext ctx)
    {
        Vector2 facing = new Vector2(Mathf.Sign(abilityManager.caster.transform.localScale.x), 0f);
        abilityManager.UseSlot(facing);
    }
}
