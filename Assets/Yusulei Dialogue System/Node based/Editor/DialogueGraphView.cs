using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

// The canvas itself. Handles node creation/deletion, edge connections,
// entry node selection, and writing everything back to the DialogueGraph asset.
public class DialogueGraphView : GraphView
{
    private readonly DialogueGraph graph;
    public DialogueGraph Graph => graph;

    public DialogueGraphView(DialogueGraph graph)
    {
        this.graph = graph;

        style.backgroundColor = new Color(0.125f, 0.125f, 0.125f);

        SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);
        this.AddManipulator(new ContentDragger());
        this.AddManipulator(new SelectionDragger());
        this.AddManipulator(new RectangleSelector());

        graphViewChanged = OnGraphViewChanged;

        PopulateView();
    }

    // ---------- building the view from the asset ----------

    private void PopulateView()
    {
        graph.nodes.RemoveAll(n => n == null); // safety against broken sub-assets

        foreach (DialogueNode node in graph.nodes)
        {
            EnsureGuid(node);
            AddElement(new DialogueNodeView(node, this));
        }

        foreach (DialogueNodeView view in nodes.OfType<DialogueNodeView>().ToList())
        {
            RestoreNextEdge(view);
            RestoreOptionEdges(view);
        }
    }

    private void EnsureGuid(DialogueNode node)
    {
        if (string.IsNullOrEmpty(node.guid))
        {
            node.guid = GUID.Generate().ToString();
            EditorUtility.SetDirty(node);
        }
    }

    public DialogueNodeView FindNodeView(DialogueNode node)
    {
        if (node == null) return null;
        return GetNodeByGuid(node.guid) as DialogueNodeView;
    }

    private void RestoreNextEdge(DialogueNodeView view)
    {
        if (view.node.nextNode == null) return;
        DialogueNodeView target = FindNodeView(view.node.nextNode);
        if (target == null) return;
        AddEdgeSilently(view.nextPort, target.inputPort);
    }

    public void RestoreOptionEdges(DialogueNodeView view)
    {
        for (int i = 0; i < view.node.dialogueOptions.Count; i++)
        {
            DialogueNode next = view.node.dialogueOptions[i].nextNode;
            if (next == null) continue;

            DialogueNodeView target = FindNodeView(next);
            Port port = view.GetOptionPort(i);
            if (target == null || port == null) continue;

            AddEdgeSilently(port, target.inputPort);
        }
    }

    // add/remove edges WITHOUT triggering graphViewChanged (used when rebuilding from data)
    public void AddEdgeSilently(Port output, Port input)
    {
        Edge edge = output.ConnectTo(input);
        AddElement(edge);
    }

    public void RemovePortEdgesSilently(Port port)
    {
        foreach (Edge edge in port.connections.ToList())
        {
            edge.input?.Disconnect(edge);
            edge.output?.Disconnect(edge);
            RemoveElement(edge);
        }
    }

    // ---------- graph interaction ----------

    public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
    {
        return ports.ToList()
            .Where(p => p.direction != startPort.direction && p.node != startPort.node)
            .ToList();
    }

    public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
    {
        if (evt.target is GraphView)
        {
            Vector2 graphPosition = contentViewContainer.WorldToLocal(evt.mousePosition);
            evt.menu.AppendAction("Add Dialogue Node", _ => CreateNode(graphPosition));
            evt.menu.AppendSeparator();
        }
        base.BuildContextualMenu(evt);
    }

    private void CreateNode(Vector2 position)
    {
        DialogueNode node = ScriptableObject.CreateInstance<DialogueNode>();
        node.name = "Dialogue Node";
        node.guid = GUID.Generate().ToString();
        node.editorPosition = position;

        Undo.RegisterCreatedObjectUndo(node, "Add Dialogue Node");
        Undo.RecordObject(graph, "Add Dialogue Node");

        graph.nodes.Add(node);
        if (graph.entryNode == null) graph.entryNode = node;

        AssetDatabase.AddObjectToAsset(node, graph); // store the node INSIDE the graph asset
        EditorUtility.SetDirty(graph);
        AssetDatabase.SaveAssets();

        AddElement(new DialogueNodeView(node, this));
        RefreshEntryVisuals();
    }

    private GraphViewChange OnGraphViewChanged(GraphViewChange change)
    {
        // removals first: a re-dragged edge shows up as one removal + one creation in the same change
        if (change.elementsToRemove != null)
        {
            foreach (GraphElement element in change.elementsToRemove)
            {
                if (element is Edge edge) OnEdgeRemoved(edge);
            }
            foreach (GraphElement element in change.elementsToRemove)
            {
                if (element is DialogueNodeView view) DeleteNodeAsset(view);
            }
        }

        if (change.edgesToCreate != null)
        {
            foreach (Edge edge in change.edgesToCreate)
            {
                OnEdgeCreated(edge);
            }
        }

        EditorUtility.SetDirty(graph);
        AssetDatabase.SaveAssets();
        return change;
    }

    private void OnEdgeCreated(Edge edge)
    {
        var source = edge.output?.node as DialogueNodeView;
        var target = edge.input?.node as DialogueNodeView;
        if (source == null || target == null) return;

        // option ports carry their option index in userData; the Next port carries null
        if (edge.output.userData is int optionIndex)
            source.SetOptionNext(optionIndex, target.node);
        else
            source.SetNextNode(target.node);
    }

    private void OnEdgeRemoved(Edge edge)
    {
        var source = edge.output?.node as DialogueNodeView;
        if (source == null || source.node == null) return;

        if (edge.output.userData is int optionIndex)
            source.SetOptionNext(optionIndex, null);
        else
            source.SetNextNode(null);
    }

    private void DeleteNodeAsset(DialogueNodeView view)
    {
        DialogueNode node = view.node;
        if (node == null) return;

        Undo.RecordObject(graph, "Delete Dialogue Node");
        graph.nodes.Remove(node);
        if (graph.entryNode == node)
            graph.entryNode = graph.nodes.Count > 0 ? graph.nodes[0] : null;

        // scrub any lingering references from other nodes
        foreach (DialogueNode other in graph.nodes)
        {
            if (other == null) continue;
            bool changed = false;

            if (other.nextNode == node)
            {
                Undo.RecordObject(other, "Delete Dialogue Node");
                other.nextNode = null;
                changed = true;
            }
            foreach (DialogueNodeOption option in other.dialogueOptions)
            {
                if (option.nextNode == node)
                {
                    if (!changed) Undo.RecordObject(other, "Delete Dialogue Node");
                    option.nextNode = null;
                    changed = true;
                }
            }
            if (changed) EditorUtility.SetDirty(other);
        }

        Undo.DestroyObjectImmediate(node); // removes the sub-asset (undo-able)
        EditorUtility.SetDirty(graph);
        RefreshEntryVisuals();
    }

    // ---------- entry node ----------

    public void SetEntryNode(DialogueNodeView view)
    {
        Undo.RecordObject(graph, "Set Entry Node");
        graph.entryNode = view.node;
        EditorUtility.SetDirty(graph);
        RefreshEntryVisuals();
    }

    public void RefreshEntryVisuals()
    {
        foreach (DialogueNodeView view in nodes.OfType<DialogueNodeView>())
        {
            view.UpdateEntryVisual();
        }
    }
}
