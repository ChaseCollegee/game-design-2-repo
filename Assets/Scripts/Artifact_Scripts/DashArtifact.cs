using UnityEngine;

public class DashArtifact : Artifact
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void GrantAbility(AbilityManager abilities)
    {
        abilities.UnlockDash();
    }

    public override void UseAbility()
    {
        Debug.Log("DASHING");
    }
}
