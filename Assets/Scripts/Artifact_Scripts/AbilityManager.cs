using UnityEngine;
using System;
using System.Collections.Generic;

public class AbilityManager : MonoBehaviour
{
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
        int emptySlot = -1;
        
        // find an empty slot
        for (int i = 0; i < slotCount; i++)
        {
            if (_slots[i] == null)
            {
                emptySlot = i;
                break;
            }
        }

        // if there's no empty slots, return
        if (emptySlot < 0) return false;

        _slots[emptySlot] = new AbilityInstance(def);
        OnAbilityChanged?.Invoke(emptySlot, _slots[emptySlot]);
        return true;
    }

    public void UseSlot(Vector2 aimDirection)
    {
        if (abilityInQueue == null) return;
        abilityInQueue.TryUse(new AbilityContext { Caster = gameObject, Runner = this, AimDirection = aimDirection});
    }

    public void AddAbilityToQueue(AbilitySlot def)
    {
        foreach (AbilitySlot slot in abilitySlots)
        {
            if (abilitySlots != null)
            {
                slot.AbilitySelected(false);
            }
        }

        if (abilityInQueue.definition == def)
        {
            abilityInQueue = null;
        }
        abilityInQueue = new AbilityInstance(def.abilityDefinition);
        def.AbilitySelected(true);
    }

    public AbilityInstance GetSlot(int i) => _slots[i];

}
