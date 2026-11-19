using System.Collections.Generic;
using UnityEngine;

// One DialogueGraph asset = one entire branching conversation.
// Nodes are stored as sub-assets inside this asset (created via the graph editor window).
[CreateAssetMenu(fileName = "Dialogue Graph", menuName = "Yusulei Dialogue System/Dialogue/New Dialogue Graph")]
public class DialogueGraph : ScriptableObject
{
    public DialogueGraphList list;
    [TextArea(2, 10)]
    public string conversationName;

    // The node the conversation starts from. Set via right-click > "Set as Entry Node" in the graph editor.
    public DialogueNode entryNode;

    // All nodes in this graph. Managed by the editor window - avoid editing by hand.
    public List<DialogueNode> nodes = new List<DialogueNode>();

    void OnValidate()
    {
        conversationName = name;
        if (list != null)
        {
            list.RegisterGraph(this);
        }
    }
}
