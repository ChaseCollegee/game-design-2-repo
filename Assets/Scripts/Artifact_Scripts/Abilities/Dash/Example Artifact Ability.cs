using UnityEditor.Experimental;
using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/ForceField")]
public class ForceField : AbilityDefinition
{
    public GameObject forceFieldPrefab;
    public override void Activate(AbilityContext ctx)
    {
        if (forceFieldPrefab == null) return;
        Instantiate(forceFieldPrefab, ctx.Caster.transform.position, Quaternion.identity);
    }
}
