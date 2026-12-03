using UnityEngine;
using System;

// Base class for all abilities
public abstract class AbilityDefinition : ScriptableObject
{
    public string id;
    public Sprite icon;
    public float cooldown = 1f;
    public event Action OnAbilityUsed;

    void OnValidate()
    {
        id = name;
    }

    public abstract void Activate(AbilityContext ctx);
}

public struct AbilityContext
{
    public GameObject Caster;
    public MonoBehaviour Runner;   // for StartCoroutine, since SOs can't run coroutines
    public Vector3 AimDirection;
}
