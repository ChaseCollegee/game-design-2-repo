using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

// Visual representation of one DialogueNode on the canvas.
// Fields are BOUND to the node sub-asset via SerializedObject, so edits are
// saved automatically, support undo, and stay in sync with the Inspector.
public class DialogueNodeView : UnityEditor.Experimental.GraphView.Node
{
    public DialogueNode node;
    public Port inputPort;
    public Port nextPort;

    private readonly DialogueGraphView graphView;
    private readonly SerializedObject serializedNode;
    private VisualElement optionsContainer;
    private readonly List<Port> optionPorts = new List<Port>(); // index-aligned with node.dialogueOptions

    public DialogueNodeView(DialogueNode node, DialogueGraphView graphView)
    {
        this.node = node;
        this.graphView = graphView;
        serializedNode = new SerializedObject(node);

        viewDataKey = node.guid; // lets the GraphView find this view via GetNodeByGuid
        style.width = 280;

        // flow ports
        inputPort = InstantiatePort(Orientation.Horizontal, Direction.Input, Port.Capacity.Multi, typeof(bool));
        inputPort.portName = "In";
        inputContainer.Add(inputPort);

        nextPort = InstantiatePort(Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(bool));
        nextPort.portName = "Next";
        nextPort.userData = null; // Next port carries no option index
        outputContainer.Add(nextPort);

        BuildFields();
        BuildOptionsSection();

        UpdateTitle();
        UpdateEntryVisual();

        // base call on purpose: don't record an undo step just for loading the saved position
        base.SetPosition(new Rect(node.editorPosition, Vector2.zero));

        RefreshExpandedState();
        RefreshPorts();
    }

    // ---------- UI construction ----------

    private void BuildFields()
    {
        var actorField = new ObjectField("Actor") { objectType = typeof(Actor), allowSceneObjects = false };
        actorField.BindProperty(serializedNode.FindProperty("actor"));
        actorField.RegisterValueChangedCallback(_ => UpdateTitle());

        var portraitField = new IntegerField("Portrait Index");
        portraitField.BindProperty(serializedNode.FindProperty("actorPortraitIndex"));

        var audioField = new ObjectField("Audio") { objectType = typeof(AudioClip), allowSceneObjects = false };
        audioField.BindProperty(serializedNode.FindProperty("audioClip"));

        var dialogueLabel = new Label("Dialogue");
        dialogueLabel.style.marginTop = 4;
        dialogueLabel.style.unityFontStyleAndWeight = FontStyle.Bold;

        var dialogueField = new TextField { multiline = true };
        dialogueField.style.whiteSpace = WhiteSpace.Normal;
        dialogueField.BindProperty(serializedNode.FindProperty("dialogue"));

        extensionContainer.Add(actorField);
        extensionContainer.Add(portraitField);
        extensionContainer.Add(audioField);
        extensionContainer.Add(dialogueLabel);
        extensionContainer.Add(dialogueField);
    }

    private void BuildOptionsSection()
    {
        var header = new VisualElement();
        header.style.flexDirection = FlexDirection.Row;
        header.style.marginTop = 6;

        var label = new Label("Options");
        label.style.flexGrow = 1;
        label.style.unityFontStyleAndWeight = FontStyle.Bold;

        var addButton = new Button(AddOption) { text = "+" };

        header.Add(label);
        header.Add(addButton);

        optionsContainer = new VisualElement();

        extensionContainer.Add(header);
        extensionContainer.Add(optionsContainer);

        for (int i = 0; i < node.dialogueOptions.Count; i++)
        {
            BuildOptionRow(i);
        }
    }

private void BuildOptionRow(int index)
{
    var row = new VisualElement();
    row.style.flexDirection = FlexDirection.Row;
    row.style.alignItems = Align.Center;
    row.style.maxWidth = Length.Percent(100);

    var textField = new TextField { multiline = true };
    textField.style.flexGrow = 1;
    textField.style.flexShrink = 1;   // UIElements defaults this to 0
    textField.style.minWidth = 0;     // min-width:auto blocks shrinking
    textField.style.whiteSpace = WhiteSpace.Normal;  // wrap instead of run off
    textField.BindProperty(serializedNode.FindProperty("dialogueOptions")
        .GetArrayElementAtIndex(index)
        .FindPropertyRelative("optionText"));

    // the inner input element lays out separately and needs the same treatment
    VisualElement input = textField.Q(TextField.textInputUssName);
    if (input != null)
    {
        input.style.minWidth = 0;
        input.style.flexShrink = 1;
        input.style.whiteSpace = WhiteSpace.Normal;
    }

    var removeButton = new Button(() => RemoveOption(index)) { text = "X" };
    removeButton.style.flexShrink = 0;  // never squash the button

    Port port = InstantiatePort(Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(bool));
    port.portName = "";
    port.userData = index;
    port.style.flexShrink = 0;          // or the port itself gets squashed to nothing

    optionPorts.Add(port);

    row.Add(textField);
    row.Add(removeButton);
    row.Add(port);
    optionsContainer.Add(row);
}

    // ---------- option add/remove ----------

    private void AddOption()
    {
        serializedNode.Update();
        SerializedProperty list = serializedNode.FindProperty("dialogueOptions");
        list.arraySize++;

        // Unity copies the previous element into new ones - clear it out
        SerializedProperty element = list.GetArrayElementAtIndex(list.arraySize - 1);
        element.FindPropertyRelative("optionText").stringValue = "New Option";
        element.FindPropertyRelative("nextNode").objectReferenceValue = null;
        SerializedProperty calls = element.FindPropertyRelative("onExecute")
            ?.FindPropertyRelative("m_PersistentCalls")
            ?.FindPropertyRelative("m_Calls");
        if (calls != null) calls.arraySize = 0;

        serializedNode.ApplyModifiedProperties();
        RebuildOptions();
    }

    private void RemoveOption(int index)
    {
        serializedNode.Update();
        SerializedProperty list = serializedNode.FindProperty("dialogueOptions");
        if (index < 0 || index >= list.arraySize) return;

        list.DeleteArrayElementAtIndex(index);
        serializedNode.ApplyModifiedProperties();
        RebuildOptions();
    }

    // Rebuilds all option rows + ports from data, then restores their edges.
    public void RebuildOptions()
    {
        foreach (Port port in optionPorts)
        {
            graphView.RemovePortEdgesSilently(port);
        }
        optionPorts.Clear();
        optionsContainer.Clear();

        serializedNode.Update();
        for (int i = 0; i < node.dialogueOptions.Count; i++)
        {
            BuildOptionRow(i);
        }

        graphView.RestoreOptionEdges(this);
        RefreshExpandedState();
        RefreshPorts();
    }

    public Port GetOptionPort(int index)
    {
        if (index < 0 || index >= optionPorts.Count) return null;
        return optionPorts[index];
    }

    // ---------- data writes (called by the GraphView on edge changes) ----------

    public void SetNextNode(DialogueNode target)
    {
        serializedNode.Update();
        serializedNode.FindProperty("nextNode").objectReferenceValue = target;
        serializedNode.ApplyModifiedProperties();
    }

    public void SetOptionNext(int index, DialogueNode target)
    {
        serializedNode.Update();
        SerializedProperty list = serializedNode.FindProperty("dialogueOptions");
        if (index < 0 || index >= list.arraySize) return;
        list.GetArrayElementAtIndex(index).FindPropertyRelative("nextNode").objectReferenceValue = target;
        serializedNode.ApplyModifiedProperties();
    }

    // ---------- misc ----------

    public override void SetPosition(Rect newPos)
    {
        base.SetPosition(newPos);
        Undo.RecordObject(node, "Move Dialogue Node");
        node.editorPosition = newPos.position;
        EditorUtility.SetDirty(node);
    }

    public override void OnSelected()
    {
        base.OnSelected();
        // show the node in the Inspector so UnityEvents (onExecute) can be edited there
        Selection.activeObject = node;
    }

    public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
    {
        evt.menu.AppendAction("Set as Entry Node", _ => graphView.SetEntryNode(this));
        evt.menu.AppendSeparator();
        base.BuildContextualMenu(evt);
    }

    public void UpdateTitle()
    {
        title = node.actor != null ? node.actor.actorName : "Dialogue Node";
    }

    public void UpdateEntryVisual()
    {
        bool isEntry = graphView.Graph != null && graphView.Graph.entryNode == node;
        titleContainer.style.backgroundColor = isEntry
            ? new StyleColor(new Color(0.17f, 0.4f, 0.2f))
            : new StyleColor(StyleKeyword.Null);
    }
}
