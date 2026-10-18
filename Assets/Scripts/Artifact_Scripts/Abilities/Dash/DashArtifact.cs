using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Dash")]
public class DashArtifact : AbilityDefinition
{
    public float force = 20f;
    public Vector3 oneDirectionTest;

    public override void Activate(AbilityContext ctx)
    {
        Debug.Log("Caster = " + ctx.Caster.name);
        if (ctx.Caster.TryGetComponent(out Rigidbody2D rb))
        {
            Debug.Log("Is rb null?");
            Debug.Log("Direction = " + ctx.AimDirection);
            Debug.Log("total force = " + ctx.AimDirection * force);
            //rb.AddForce(oneDirectionTest * force, ForceMode.Impulse);
            rb.AddForce(ctx.AimDirection * force, ForceMode2D.Impulse);
            Debug.Log("Dash Activated2");            
        }
        else
        {
            Debug.Log("Rb was null.");
        }

    }
}