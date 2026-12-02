using JetBrains.Annotations;
using Unity.VectorGraphics;
using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Teleport")]
public class TeleportArtifact : AbilityDefinition
{
    public SceneTransitionSetting destination;
    public override void Activate(AbilityContext ctx)
    {
        destination.Go();
    }
}