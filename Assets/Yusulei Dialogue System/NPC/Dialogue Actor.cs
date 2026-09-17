using UnityEngine;

public class DialogueActor : MonoBehaviour, IInteractable
{
    public Actor actor;
    public DialogueGraphList dialogueGraphList;
    public bool useDialogueGraph = true;
    public Conversation conversation; // only use if not using dialogue graph
    public DialogueGraph dialogueGraph;
    public DialogueManagerSO dialogueManagerSO;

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

    public void ChangeDialogue(string dialogueName)
    {
        Debug.Log("About to change dialogue");
        if (dialogueGraphList != null)
        {
            Debug.Log("Dialogue list was not null. continuing");
            dialogueGraphList.TryGetGraph(dialogueName, out DialogueGraph graph);
            dialogueGraph = graph;
            Debug.Log("Dialogue graph: " + graph + ". in actuality, it became " + dialogueGraph);
        }
    }
}
