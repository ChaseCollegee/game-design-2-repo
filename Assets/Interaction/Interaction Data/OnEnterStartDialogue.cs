using System.Collections.Generic;
// using PixelCrushers.DialogueSystem;
using UnityEngine;

// requires no input requirements like E to start dialogue
public class OnEnterStartDialogue : InteractionRequirementBase
{
    [TextArea(2, 10)]
    public string dialogueName;

    [Header("play count")]
    public bool hasMaxPlayCount = false;
    public int maxPlayCount = 1;
    public int currentPlayCount;
    void OnTriggerEnter(Collider collision)
    {
        if (currentPlayCount >= maxPlayCount && hasMaxPlayCount) return;
        Debug.Log("Entered the collider" + collision.gameObject.name);
        if(MetRequirements() && collision.CompareTag("Player"))
        {
            Debug.Log("Entered the collider" + collision.gameObject.name);
            Debug.Log("Met requirements");
            // DialogueManager.StartConversation(dialogueName);
            currentPlayCount++;
        }
    }
}
