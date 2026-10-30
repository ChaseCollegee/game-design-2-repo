using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Teleport")]
public class TeleportArtifact : AbilityDefinition
{
    public override void Activate(AbilityContext ctx)
    {
        GameObject player = ctx.Caster;

        PlayerCheckpoint checkpoint =
            player.GetComponent<PlayerCheckpoint>();

        if (checkpoint == null)
            return;

        // sets checkpoitn
        if (!checkpoint.HasCheckpoint)
        {
            checkpoint.SetCheckpoint();
            return;
        }

        CharacterController controller =
            player.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;
        // teleports then resets checkpoint
        player.transform.position = checkpoint.Position;

        if (controller != null)
            controller.enabled = true;

        checkpoint.ClearCheckpoint();
    }
}