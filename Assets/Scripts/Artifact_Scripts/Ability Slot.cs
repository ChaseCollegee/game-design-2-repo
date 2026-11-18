using System;
using TMPro;
using Unity.Hierarchy.Editor;
using UnityEngine;
using UnityEngine.InputSystem;

public class AbilitySlot : MonoBehaviour
{
    [Header("Cooldown")]
    public event Action OnAbilitySlotUsed;
    public bool onCoolDown;

    [Header("State")]
    public InputActionReference slotAction;
    public AbilityManager abilityManager;
    public AbilityDefinition abilityDefinition;
    public bool unlocked = false;

    [Header("UI Elements")]
    public GameObject self;
    public GameObject selectedBorder;
    public ArtifactUICooldown artifactUICooldown;

    void Awake()
    {
        self = gameObject;
        if (unlocked == false)
        {
            self.SetActive(false);
        }
    }

    void OnEnable()
    {
        if (slotAction == null) return;
        slotAction.action.performed += AddAbilityToQueue;
    }

    void OnDisable()
    {
        if (slotAction == null) return;
        slotAction.action.performed -= AddAbilityToQueue;
    }

    public void AddAbilityToQueue()
    {
        abilityManager.AddAbilityToQueue(this);
    }

    public void AddAbilityToQueue(InputAction.CallbackContext context)
    {
        if (self.activeSelf == false) return;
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
            Unlocked();
        }
        else
        {
            selectedBorder.SetActive(false);
        }
    }

    public void Unlocked()
    {
        unlocked = true;
        self.SetActive(true);
    }

    public void AbilityUsed()
    {
        OnAbilitySlotUsed?.Invoke();
        onCoolDown = true;
    }
}
