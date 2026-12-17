using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// One node = one box of dialogue (the graph version of ConversationData).
// No CreateAssetMenu on purpose - nodes are only created inside a DialogueGraph via the editor window.
public class DialogueNode : ScriptableObject
{
    [HideInInspector] public string guid;            // used by the graph editor to identify node views
    [HideInInspector] public Vector2 editorPosition; // where the node sits on the graph canvas

    [Header("Dialogue")]
    [TextArea(3, 10)]
    public string dialogue;
    public List<DialogueNodeOption> dialogueOptions = new List<DialogueNodeOption>();

    [Header("Actor")]
    public Actor actor;
    public int actorPortraitIndex;

    [Header("Audio to play when this node is active")]
    public AudioClip audioClip; // unused for now

    [Header("Events")]
    public UnityEvent onExecute;
    public UnityEvent onLeaveNode; // called when the player leaves this node (presses next or chooses an option)

    [Header("Flow")]
    // Where the conversation goes when the player presses "next" (and for options with no branch).
    // null = the conversation ends here.
    public DialogueNode nextNode;

    public bool HasDialogueOptions()
    {
        return dialogueOptions.Count > 0;
    }

    public Sprite GetDesiredPortrait()
    {
        if (actor == null || actor.actorSprites == null) return null;
        if (actorPortraitIndex < 0 || actorPortraitIndex >= actor.actorSprites.Count) return null;
        return actor.actorSprites[actorPortraitIndex];
    }

    public string GetActorName()
    {
        return actor != null ? actor.actorName : "";
    }

    public void InvokeOnExecute()
    {
        onExecute?.Invoke();
    }

    public void InvokeOnLeaveNode()
    {
        onLeaveNode?.Invoke();
    }
}

[Serializable]
public class DialogueNodeOption
{
    public string optionText;
    public UnityEvent onExecute;

    // Branch target. null = "fall through": the conversation just continues to the node's nextNode,
    // exactly like your old DialogueOption with a null nextConversation.
    public DialogueNode nextNode;

    public void InvokeOnExecute()
    {
        onExecute?.Invoke();
    }
}
