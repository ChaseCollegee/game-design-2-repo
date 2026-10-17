using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Dash")]
public class DashArtifact : AbilityDefinition
{
    public float force = 20f;

    public override void Activate(AbilityContext ctx)
    {
        if (ctx.Caster.TryGetComponent(out Rigidbody rb))
            rb.AddForce(ctx.AimDirection * force, ForceMode.Impulse);
    }
}