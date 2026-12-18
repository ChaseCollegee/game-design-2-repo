using UnityEditor.MPE;
using UnityEngine;

public class LayerTwoSceneManager : SceneManager
{
    public override void SetupScene()
    {
        if (!HasInteraction("Met Young Man"))
        {
            SpawnOrSetNPC("Young Man", 0, "Young Man Intro");
        }
        else
        {
            RemoveNPC("Young Man", true);
        }
    }
}
