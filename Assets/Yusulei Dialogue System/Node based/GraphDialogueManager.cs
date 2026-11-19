using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.Events;

//----------TO ADD----------
// make the continue button work with pressing E in player input (right now it requires a button)
//
// Graph-based version of your DialogueManager. Same structure, same method names,
// but it walks DialogueNodes instead of indexing into a Conversation listks.
public class GraphDialogueManager : MonoBehaviour
{
    public static GraphDialogueManager Instance { get; private set; }
    [Header("input")]
    [SerializeField] private InputModeManagerSO inputModes;
    private InputModeManager.Claim _claim;
    public InputActionReference inputNextDialogue;

    [Header("References")]
    public DialogueManagerSO dialogueManagerSO;
    public TypewriterEffect typeWriter;

    [Header("UI")]
    public GameObject dialoguePanel; // holds all the dialogue boxes and stuff
    public TextMeshProUGUI dialogueTextBox;
    public Image actorPortrait;
    public TextMeshProUGUI actorName;

    [Header("Options UI")]
    public GameObject optionsPanel;
    public GameObject optionPanelGroup; // the vertical group for the buttons
    public GameObject optionPrefab;
    public List<GameObject> optionButtons;

    [Header("State")]
    public bool inDialogue;

    [Header("Current Dialogue")]
    public DialogueGraph currentGraph;
    public DialogueNode currentNode;

    [Header("On enter dialogue")]
    public UnityEvent onEnterDialogue;
    public UnityEvent onExitDialogue;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnEnable()
    {
        dialogueManagerSO.OnTriggerDialogueGraph += TriggerDialogue;
        dialogueManagerSO.OnTriggerNextDialogue += NextDialogue;

        inputNextDialogue.action.performed += Next;
    }

    void OnDisable()
    {
        dialogueManagerSO.OnTriggerDialogueGraph -= TriggerDialogue;
        dialogueManagerSO.OnTriggerNextDialogue -= NextDialogue;

        inputNextDialogue.action.performed -= Next;
    }

    void Start()
    {
        // if (currentGraph != null)
        // {
        //     if (currentNode == null)
        //     {
        //         // start the whatever dialogue was already in the inspector
        //         // mainly used for testing. the else is more likely to run
        //         TriggerDialogue(currentGraph);  
        //     }
        //     else
        //     {
        //         // if the player was in a dialogue when the scene reloaded, restore it
        //         DisplayNode(currentGraph.entryNode);
        //     }
        // }

        // if the player was in a dialogue when the scene reloaded, restore it
        if (currentNode != null)
        {
            DisplayNode(currentNode);
        }
    }

    #region dialogue triggering/continuation
    public void TriggerDialogue(DialogueGraph graph)
    {
        if (graph == null || graph.entryNode == null)
        {
            Debug.LogWarning("Tried to trigger a DialogueGraph with no entry node");
            return;
        }

        onEnterDialogue?.Invoke();

        currentGraph = graph;
        dialoguePanel.SetActive(true);
        optionsPanel.SetActive(false);
        inDialogue = true;

        DisplayNode(graph.entryNode);
        _claim = inputModes.AcquireMap("Enter Dialogue"); // disable player input
    }

    // Shows a node's dialogue/actor/portrait, fires its event, and shows options if it has any.
    void DisplayNode(DialogueNode node)
    {
        currentNode = node;

        dialogueTextBox.text = node.dialogue;
        actorPortrait.sprite = node.GetDesiredPortrait();
        actorName.text = node.GetActorName();
        node.InvokeOnExecute();

        if (node.HasDialogueOptions())
        {
            InstantiateOptions();
        }
        else
        {
            optionsPanel.SetActive(false);
            DestroyOptions();
        }
        dialogueManagerSO.TriggerTypeWriterEffect(node.dialogue);
    }

    // put in usual next button ui or used in Player Input
    public void NextDialogue()
    {
        if (!inDialogue) return;

        if (typeWriter != null && typeWriter.IsTyping)
        {
            typeWriter.Skip();
            return;
        }

        if (currentNode.HasDialogueOptions())
        {
            // player must pick an option - make sure they're visible, then block normal advance
            InstantiateOptions();
            return;
        }
        Next();
    }

    public void Next()
    {
        if (currentNode == null || currentNode.nextNode == null)
        {
            // no next node connected = dialogue finished
            DialogueEnd();
            return;
        }
        DisplayNode(currentNode.nextNode);
    }

    public void Next(InputAction.CallbackContext ctx)
    {
        Debug.Log($"Next by {GetEntityId()} | phase {ctx.phase} | control {ctx.control} | interaction {ctx.interaction}");

        NextDialogue();
    }
    #endregion

    #region options
    // put in a button UI's event
    public void ChooseOption(int optionIndex)
    {
        Debug.Log("Chose option " + optionIndex);
        DialogueNodeOption option = currentNode.dialogueOptions[optionIndex];
        option.InvokeOnExecute();

        DestroyOptions();
        optionsPanel.SetActive(false);

        if (option.nextNode == null)
        {
            // this option doesn't branch - just continue along the node's Next connection
            Next();
            return;
        }
        DisplayNode(option.nextNode); // jump into the branch
    }

    public void InstantiateOptions()
    {
        // clear old option buttons
        if (optionButtons.Count > 0)
        {
            DestroyOptions();
        }

        if (currentNode.HasDialogueOptions())
        {
            optionsPanel.SetActive(true);

            for (int i = 0; i < currentNode.dialogueOptions.Count; i++)
            {
                int optionIndex = i;
                GameObject optionButton = Instantiate(optionPrefab, optionPanelGroup.transform);

                optionButton.GetComponentInChildren<TextMeshProUGUI>().text = currentNode.dialogueOptions[i].optionText;
                optionButton.GetComponent<Button>().onClick.AddListener(() => ChooseOption(optionIndex));

                optionButtons.Add(optionButton);
            }
        }
    }
    #endregion

    // this method runs when the player finishes a dialogue
    public void DialogueEnd()
    {
        inDialogue = false;
        currentGraph = null;
        currentNode = null;
        dialoguePanel.SetActive(false);
        optionsPanel.SetActive(false);
        DestroyOptions();

        _claim?.Release();
        _claim = null;

        onExitDialogue?.Invoke();
        dialogueManagerSO.TriggerDialogueEnd();

        Debug.Log("Dialogue Finished. Disabling.");
    }

    // destroys all the option buttons in the options panel and clears the list
    void DestroyOptions()
    {
        foreach (GameObject optionButton in optionButtons)
        {
            Destroy(optionButton);
        }
        optionButtons.Clear();
    }
}
