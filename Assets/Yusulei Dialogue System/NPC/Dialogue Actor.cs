using UnityEngine;

public class DialogueActor : MonoBehaviour, IInteractable
{
    public NPCDatabase npDatabase;
    public Actor actor;
    public DialogueGraphList dialogueGraphList;
    public bool useDialogueGraph = true;
    public Conversation conversation; // only use if not using dialogue graph
    public DialogueGraph dialogueGraph;
    public DialogueManagerSO dialogueManagerSO;

    // allows the player to interact with the dialogue actor 
    // and trigger a dialogue graph
    public bool Interact()
    {
        if (useDialogueGraph)
        {
            dialogueManagerSO.TriggerDialogueGraph(dialogueGraph);
            return true;
        }

        if (conversation == null || dialogueManagerSO == null) return false;
        dialogueManagerSO.TriggerDialogue(conversation);
        return true;
    }

    // gets the dialogue graph from the dialgoue graph dictionary in DialogueGraphList
    // and sets the dialogue actor's current dialogue graph to the one found.
    // if nothing is found, the dialogue graph will be set to null
    public void ChangeDialogue(string dialogueName)
    {
        Debug.Log("About to change dialogue");
        if (dialogueGraphList != null)
        {
            dialogueGraphList.TryGetGraph(dialogueName, out DialogueGraph graph);
            dialogueGraph = graph;
        }
        else
        {
            dialogueGraph = null;
        }
    }
}
