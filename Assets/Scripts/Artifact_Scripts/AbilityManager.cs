using UnityEngine;
using System;
using System.Collections.Generic;

public class AbilityManager : MonoBehaviour
{
    [Header("Caster fields")]
    public GameObject caster;

    [Header("Misc")]
    public ArtifactDatabase database;
    [SerializeField] int slotCount = 10;
    AbilityInstance[] _slots;
    [SerializeField] AbilityDefinition[] startingAbilities;
    public AbilityInstance abilityInQueue;

    [Header("UI Elements")]
    public List<AbilitySlot> abilitySlots;

    // an event that'll be used to update the ability UI (if we make one)
    public event Action<int, AbilityInstance> OnAbilityChanged;

    void Awake()
    {
        _slots = new AbilityInstance[slotCount];
        caster = GameObject.FindWithTag("Player");
    }

    void Start()
    {
        for (int i = 0; i < startingAbilities.Length; i++)
        {
            TryAdd(startingAbilities[i]);
        }
    }

    // add an ability to the hotbar (_slots)
    public bool TryAdd(AbilityDefinition def)
    {
        foreach (AbilitySlot slot in abilitySlots)
        {
            if (slot.abilityDefinition == def)
            {
                slot.gameObject.SetActive(true);
                slot.Unlocked();
                return true;
            }
        }
        return false;
        // int emptySlot = -1;
        
        // // find an empty slot
        // for (int i = 0; i < slotCount; i++)
        // {
        //     if (_slots[i] == null)
        //     {
        //         emptySlot = i;
        //         break;
        //     }
        // }

        // // if there's no empty slots, return
        // if (emptySlot < 0) return false;

        // _slots[emptySlot] = new AbilityInstance(def);
        // OnAbilityChanged?.Invoke(emptySlot, _slots[emptySlot]);
        // return true;
    }

    public void UseSlot(Vector2 aimDirection)
    {
        if (abilityInQueue == null || abilityInQueue.definition == null)
        {
            return;
        }
        abilityInQueue.TryUse(new AbilityContext { Caster = caster, Runner = this, AimDirection = aimDirection});
    }

    public void AddAbilityToQueue(AbilitySlot slot)
    {
        if (slot == null || slot.abilityDefinition == null)
        {
            Debug.LogWarning("AddAbilityToQueue: slot or its abilityDefinition is null", this);
            return;
        }

        // Check this BEFORE changing anything, and safely handle "nothing queued"
        bool pressedSameAbility = abilityInQueue != null &&
                                abilityInQueue.definition == slot.abilityDefinition;

        // Clear every slot's highlight
        foreach (AbilitySlot s in abilitySlots)
        {
            if (s != null) s.AbilitySelected(false); // was checking the list, not the slot
        }

        // Locked, or pressed the same key again -> deselect
        if (!slot.unlocked || pressedSameAbility)
        {
            abilityInQueue = null;
            return;
        }

        abilityInQueue = new AbilityInstance(slot.abilityDefinition);
        slot.AbilitySelected(true);
    }
}
