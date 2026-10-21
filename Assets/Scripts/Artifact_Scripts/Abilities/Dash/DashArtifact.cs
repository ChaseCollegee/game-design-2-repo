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
            Debug.Log("Rigidbody2D found!");
            Debug.Log("Dash direction: " + ctx.AimDirection);

            rb.AddForce(
                ctx.AimDirection.normalized * force,
                ForceMode2D.Impulse
            );

            Debug.Log("Dash force applied!");
        }
        else
        {
            Debug.LogError("No Rigidbody2D found on " + ctx.Caster.name);
        }
    }
}
