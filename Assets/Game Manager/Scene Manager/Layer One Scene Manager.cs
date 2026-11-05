using UnityEngine;

public class LayerOneSceneManager : SceneManager
{
    public override void SetupScene()
    {
        // if the person has the "Met Suspicious Person" interaction flag,
        // remove the suspicious person.

        if (HasInteraction("Met Suspicious Figure"))
        {
            RemoveNPC("Prototype NPC", true);
        }
    }
}
