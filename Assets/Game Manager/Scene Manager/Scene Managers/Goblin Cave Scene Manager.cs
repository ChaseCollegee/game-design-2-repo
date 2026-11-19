using UnityEngine;

public class GoblinCaveSceneManager : SceneManager
{
    public override void SetupScene()
    {
        if (HasInteraction("Saved Eerie Woman"))
        {
            RemoveNPC(0); // remove the eerie woman
        }
    }
}
