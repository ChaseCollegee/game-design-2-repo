using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class AbilitySlot : MonoBehaviour
{
    [Header("Cooldown")]
    public bool onCoolDown;
    public event Action<float> OnAbilitySlotUsed;
    public float readyTime;

    [Header("State")]
    public InputActionReference slotAction;
    public AbilityManager abilityManager;
    public AbilityDefinition abilityDefinition;
    public bool unlocked = false;

    [Header("UI Elements")]
    public GameObject self;
    public GameObject selectedBorder;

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
        abilityDefinition.OnAbilityUsed += AbilityUsed;
    }

    void OnDisable()
    {
        if (slotAction == null) return;
        slotAction.action.performed -= AddAbilityToQueue;
        abilityDefinition.OnAbilityUsed -= AbilityUsed;
    }

    void Update()
    {
        if (onCoolDown)
        {
            if (Time.time >= readyTime)
            {
                onCoolDown = false;
            }
        }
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
        OnAbilitySlotUsed?.Invoke(abilityDefinition.cooldown);
        onCoolDown = true;
        readyTime = Time.time + abilityDefinition.cooldown;
    }

    public void CooldownComplete()
    {
        onCoolDown = false;
    }
}
