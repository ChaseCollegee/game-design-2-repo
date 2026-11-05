using JetBrains.Annotations;
using Unity.VectorGraphics;
using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Teleport")]
public class TeleportArtifact : AbilityDefinition
{
    private GameObject checkpoint;
    private void OnEnable()
    {
        checkpoint = GameObject.Find("SPAWN");
    }
     

    public override void Activate(AbilityContext ctx)
    {
        GameObject player = ctx.Caster;

        CharacterController controller =
            player.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        if (checkpoint != null)
        {
            player.transform.position = checkpoint.transform.position;
        } 
        else
        {
            
        }

        if (controller != null)
            controller.enabled = true;

    }
}