using UnityEngine;

[System.Serializable]
public class AbilityInstance
{
    public string abilityName;
    public AbilityDefinition definition { get; }
    public float _readyTime;
    public AbilityInstance(AbilityDefinition definition)
    {
        this.definition = definition;
        abilityName = definition.name;
    }

    public bool IsReady => Time.time >= _readyTime;
    public float CooldownRemaining => _readyTime - Time.time;

    public bool TryUse(AbilityContext ctx)
    {
        if (!IsReady)
        {
            Debug.Log("Ability not ready");
            return false;
        }

        definition.Activate(ctx);
        Debug.Log("Ability used");
        // _readyTime = Time.time + definition.cooldown;
        return true;
    }
}
