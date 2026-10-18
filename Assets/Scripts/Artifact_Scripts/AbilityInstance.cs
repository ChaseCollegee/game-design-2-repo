using UnityEngine;

public class AbilityInstance
{
    public AbilityDefinition definition { get; }
    float _readyTime;
    public AbilityInstance(AbilityDefinition definition)
    {
        this.definition = definition;
    }

    public bool IsReady => Time.time >= _readyTime;
    public float CooldownRemaining => _readyTime - Time.time;

    public bool TryUse(AbilityContext ctx)
    {
        if (!IsReady) return false;

        definition.Activate(ctx);
        _readyTime = Time.time + definition.cooldown;
        return true;
    }
}
