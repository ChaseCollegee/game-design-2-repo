using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

[CreateAssetMenu(fileName = "New Dialogue Manager", menuName = "Yusulei Dialogue System/Dialogue Manager")]
public class DialogueManagerSO : ScriptableObject
{
    public event Action<Conversation> OnTriggerDialogue;
    public event Action<DialogueGraph> OnTriggerDialogueGraph;
    public event Action OnTriggerNextDialogue;
    public event Action<string> OnTriggerTypeWriterEffect;
    public event Action OnDialogueEnd;
    public void TriggerDialogue(Conversation conversation)
    {  
        OnTriggerDialogue?.Invoke(conversation);
    }

    public void TriggerDialogueGraph(DialogueGraph graph)
    {
        OnTriggerDialogueGraph?.Invoke(graph);
    }

    public void TriggerNextDialuge()
    {
        OnTriggerNextDialogue?.Invoke();
    }

    public void TriggerTypeWriterEffect(string text)
    {
        OnTriggerTypeWriterEffect?.Invoke(text);
    }

    public void TriggerDialogueEnd()
    {
        OnDialogueEnd?.Invoke();
    }
}
