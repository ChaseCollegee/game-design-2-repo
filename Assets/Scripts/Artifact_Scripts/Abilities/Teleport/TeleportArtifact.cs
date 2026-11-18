using JetBrains.Annotations;
using Unity.VectorGraphics;
using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Teleport")]
public class TeleportArtifact : AbilityDefinition
{
    public SceneTransitionSetting sceneTransition;
    public override void Activate(AbilityContext ctx)
    {
        sceneTransition.Go();
    }
}