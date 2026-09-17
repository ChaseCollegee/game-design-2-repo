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

    public bool HasDialogueOptions()
    {
        return dialogueOptions.Count > 0;
    }

    public Sprite GetDesiredPortrait()
    {
        Sprite sprite = actor.actorSprites[actorPortraitIndex];
        if (sprite == null) return null;
        return actor.actorSprites[actorPortraitIndex];
    }

    public string GetActorName()
    {
        return actor.actorName;
    }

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

    public void InvokeOnExecute()
    {
        onExecute?.Invoke();
    }
}
