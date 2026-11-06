using UnityEngine;

// this script handles how the scene changes as the player progresses throug the game.
// most of these changes come from receiving Interaction Datas.
// example: if the player has met a suspicious person and received the
// "Met Suspicious Figure" interaction, then the suspicious person will be removed from the scene.
public class LayerOneSceneManager : SceneManager
{
    public override void SetupScene()
    {
        // if the person has the "Met Suspicious Figure" interaction flag,
        // remove the suspicious person.

        if (HasInteraction("Met Suspicious Figure"))
        {
            RemoveNPC("Prototype NPC", true);
        }
    }
}
