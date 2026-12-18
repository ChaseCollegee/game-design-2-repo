using UnityEngine;

// this script handles how the scene changes as the player progresses throug the game.
// most of these changes come from receiving Interaction Datas.
// example: if the player has met a suspicious person and received the
// "Met Suspicious Figure" interaction, then the suspicious person will be removed from the scene.
public class LayerOneSceneManager : SceneManager
{
    public override void SetupScene()
    {
        if (HasInteraction("Saved Eerie Woman"))
        {
            SpawnOrSetNPC("Eerie Woman", 0, "Eerie Woman Camp 1");
            SetNPCFacingDirection("Eerie Woman", false); // her sprite naturally faces left, so making it false turns her right
        }

        if (HasInteraction("Met Young Man"))
        {
            SpawnOrSetNPC("Young Man", 1, "Young Man Camp 1");
        }

    }
}
