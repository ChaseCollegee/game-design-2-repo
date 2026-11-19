using System.Collections.Generic;
// using PixelCrushers.DialogueSystem;
using UnityEngine;

// requires no input requirements like E to start dialogue
public class OnEnterStartDialogue : InteractionRequirementBase
{
    public DialogueManagerSO dialogueGraphManager;
    public DialogueGraph dialogue;

    [Header("play count")]
    public int maxPlayCount = 1;
    public int currentPlayCount;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (currentPlayCount >= maxPlayCount) return;
        Debug.Log("Entered the collider" + collision.gameObject.name);
        if(MetRequirements() && collision.CompareTag("Player"))
        {
            dialogueGraphManager.TriggerDialogueGraph(dialogue);
            currentPlayCount++;
        }
    }
}
