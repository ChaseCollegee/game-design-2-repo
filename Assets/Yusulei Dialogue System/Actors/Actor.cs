using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Actor", menuName = "Yusulei Dialogue System/Actors/Actor")]
public class Actor : ScriptableObject
{
    public DialogueActor dialogueActor;
    public ActorList actorList;
    public string actorName;
    public List<Sprite> actorSprites;

    void OnValidate()
    {
        actorName = name;
        if (actorList != null) actorList.AddActor(this);
    }

    public DialogueActor GetDialogueActor()
    {
        return dialogueActor;
    }
}
