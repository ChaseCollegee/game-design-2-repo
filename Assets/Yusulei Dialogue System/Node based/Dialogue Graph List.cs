using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Dialogue Graph List", menuName = "Yusulei Dialogue System/Dialogue Graph List")]
public class DialogueGraphList : ScriptableObject
{
    public List<DialogueGraph> graphs = new List<DialogueGraph>(); // for debugging
    private Dictionary<string, DialogueGraph> _graphDict;
    public Dictionary<string, DialogueGraph> graphDict
    {
        get
        {
            if (_graphDict == null)
            {
                RebuildGraphDict();
            }
            return _graphDict;
        }
    }

    public void RebuildGraphDict()
    {
        _graphDict = new Dictionary<string, DialogueGraph>();
        _graphDict.Clear();
        foreach (DialogueGraph graph in graphs)
        {
            if (graph == null) continue;

            if (_graphDict.ContainsKey(graph.conversationName)) continue;

            _graphDict.TryAdd(graph.conversationName, graph);
        }
    }

    public void RegisterGraph(DialogueGraph graph)
    {
        graphDict.TryAdd(graph.conversationName, graph);
        if (graphs.Contains(graph)) return;
        graphs.Add(graph);
    }

    public DialogueGraph GetDialogueGraph(string dialogueName)
    {
        DialogueGraph graph = graphDict[dialogueName];
        Debug.Log("Found graph: " + graph);
        return graphDict[dialogueName];
    }

    public void TryGetGraph(string dialogueName, out DialogueGraph graph)
    {
        if (graphDict.TryGetValue(dialogueName.Trim(), out graph))
        {
            Debug.Log("Found graph: " + graph);
        }
        else
        {
            Debug.LogWarning("Dialogue graph not found: " + dialogueName);
        }
    }

}
