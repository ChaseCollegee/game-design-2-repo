using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "Conversation", menuName = "Yusulei Dialogue System/Dialogue/New Conversation")]
public class Conversation : ScriptableObject
{
    [TextArea(2, 10)]
    public string conversationName;
    
    // each conversation data is 1 box of dialogue. together, it creates a conversation
    public List<ConversationData> conversationDataList = new List<ConversationData>();
    public ConversationData GetConversationData(int index)
    {
        return conversationDataList[index];
    }
}


[Serializable]
public class ConversationData
{
    [Header("Dialogue")]
    [TextArea(3, 10)]
    public string dialogue;
    public List<DialogueOption> dialogueOptions = new List<DialogueOption>();

    [Header("Actor")]
    public Actor actor;
    public int actorPortraitIndex;

    [Header("Audio to play when this conversation data is active")]
    public AudioClip audioClip; //unused for now

    [Header("Events")]
    public UnityEvent onExecute;

    // checks if a conversation node has dialogue options
    public bool HasDialogueOptions()
    {
        return dialogueOptions.Count > 0;
    }

    // returns the desired portrait of the actor for this conversation data
    public Sprite GetDesiredPortrait()
    {
        Sprite sprite = actor.actorSprites[actorPortraitIndex];
        if (sprite == null) return null;
        return actor.actorSprites[actorPortraitIndex];
    }

    // returns the name of the actor for this conversation data
    public string GetActorName()    
    {
        return actor.actorName;
    }

    // invokes the onExecute event for this conversation data
    public void InvokeOnExecute()
    {
        onExecute?.Invoke();
    }
}

[Serializable]
public class DialogueOption
{
    public string optionText;
    public UnityEvent onExecute;
    public Conversation nextConversation;

    // if the player clicks this dialogue option, invoke this event
    public void InvokeOnExecute()
    {
        onExecute?.Invoke();
    }
}
