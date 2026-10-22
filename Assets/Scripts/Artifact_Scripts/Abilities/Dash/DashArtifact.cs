using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Dash")]
public class DashArtifact : AbilityDefinition
{
    public float force = 20f;
    public Vector3 oneDirectionTest;

    public override void Activate(AbilityContext ctx)
    {
        Debug.Log("Dash Activate called!");

        if (ctx.Caster.TryGetComponent(out Rigidbody2D rb))
        {
            rb.AddForce(ctx.AimDirection * force, ForceMode2D.Impulse);
        }
        else
        {
            Debug.LogError("No Rigidbody2D found on " + ctx.Caster.name);
        }
    }
}
