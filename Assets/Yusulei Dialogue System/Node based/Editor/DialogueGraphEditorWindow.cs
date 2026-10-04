using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

// MUST live inside a folder named "Editor" (e.g. Assets/Scripts/Dialogue/Editor/).
// Double-click any DialogueGraph asset in the Project window to open it here.
public class DialogueGraphEditorWindow : EditorWindow
{
    [SerializeField] private DialogueGraph graph; // survives domain reloads
    private DialogueGraphView graphView;

    [OnOpenAsset]
    public static bool OnOpenAsset(EntityId instanceID, int line)
    {
        if (EditorUtility.EntityIdToObject(instanceID) is DialogueGraph asset)
        {
            Open(asset);
            return true;
        }
        return false;
    }

    public static void Open(DialogueGraph graph)
    {
        DialogueGraphEditorWindow window = GetWindow<DialogueGraphEditorWindow>("Dialogue Graph");
        window.graph = graph;
        window.Rebuild();
    }

    private void CreateGUI()
    {
        Rebuild();
    }

    private void OnEnable()
    {
        Undo.undoRedoPerformed += OnUndoRedo;
    }

    private void OnDisable()
    {
        Undo.undoRedoPerformed -= OnUndoRedo;
    }

    private void OnUndoRedo()
    {
        // rebuild the whole view so undo/redo never desyncs the canvas from the data
        Rebuild();
    }

    private void Rebuild()
    {
        rootVisualElement.Clear();

        if (graph == null)
        {
            rootVisualElement.Add(new Label("  Double-click a Dialogue Graph asset to edit it, nya~"));
            return;
        }

        graphView = new DialogueGraphView(graph);
        graphView.StretchToParentSize();
        rootVisualElement.Add(graphView);

        // toolbar on top
        Toolbar toolbar = new Toolbar();
        toolbar.Add(new Label("  " + graph.name + "  "));
        toolbar.Add(new ToolbarButton(() => graphView.FrameAll()) { text = "Frame All" });
        toolbar.Add(new ToolbarButton(Rebuild) { text = "Refresh" });
        rootVisualElement.Add(toolbar);
    }
}
