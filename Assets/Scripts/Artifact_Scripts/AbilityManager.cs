using UnityEngine;
using System;
using System.Collections.Generic;

public class AbilityManager : MonoBehaviour
{
    [SerializeField] int slotCount = 10;
    AbilityInstance[] _slots;
    [SerializeField] AbilityDefinition[] startingAbilities;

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

    // add an ability to the hotbat (_slots)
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

    public void UseSlot(int index, Vector2 aimDirection)
    {
        if (index < 0 || index >= slotCount || _slots[index] == null) return;
        _slots[index].TryUse(new AbilityContext { Caster = gameObject, Runner = this, AimDirection = aimDirection});
    }

    public AbilityInstance GetSlot(int i) => _slots[i];

}
