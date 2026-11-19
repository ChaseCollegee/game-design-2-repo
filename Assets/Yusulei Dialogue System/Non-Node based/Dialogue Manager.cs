using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class DialogueManager : MonoBehaviour
{
    public static DialogueManager instance;
    [Header("input")]
    public InputActionReference inputNextDialogue; // the input action that Next() should subscribe to
                                                   // lets us press 'E' to trigger next dialogue

    [Header("References")]
    public DialogueManagerSO dialogueManagerSO;
    public TypewriterEffect typeWriterEffect;
    public AudioSource audioSource;

    [Header("UI")]
    public GameObject dialoguePanel; // holds all the dialogue boxes and stuff
    public TextMeshProUGUI dialogueTextBox;
    public Image actorPortrait;
    public TextMeshProUGUI actorName;

    [Header("Options UI")]
    public GameObject optionsPanel;
    public GameObject optionPanelGroup; // the vertical group for the buttons
    public GameObject optionPrefab; // has a button that calls 
    public List<GameObject> optionButtons;

    [Header("State")]
    public bool inDialogue;

    [Header("Current Dialogue")]
    public Conversation currentConversation;
    public int currentIndex = 0;

    void Awake()
    {
        //singleton and dontdestroyonload
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
    }
    
    void OnEnable()
    {
        // dialogueManagerSO.OnTriggerDialogue += TriggerDialogue;
        // dialogueManagerSO.OnTriggerNextDialogue += NextDialogue;
        
        inputNextDialogue.action.performed += Next;
    }

    void OnDisable()
    {
        // dialogueManagerSO.OnTriggerDialogue -= TriggerDialogue;
        // dialogueManagerSO.OnTriggerNextDialogue -= NextDialogue;

        inputNextDialogue.action.performed -= Next;
    }

    #region dialogue triggering/continuation
    
    // display the dialogue ui
    // also plays the first dialogue index    
    void DisplayDialogue(ConversationData conversation)
    {
        dialogueTextBox.text = conversation.dialogue;
        actorPortrait.sprite = conversation.GetDesiredPortrait();
        actorName.text = conversation.GetActorName();
        conversation.InvokeOnExecute();
        
        audioSource.PlayOneShot(conversation.audioClip);

        if (conversation.HasDialogueOptions())
        {
            InstantiateOptions();
        }
        else
        {
            optionsPanel.SetActive(false);
            DestroyOptions();
        }
        dialogueManagerSO.TriggerTypeWriterEffect(conversation.dialogue);
    }

    // triggers the next dialogue in the current conversation
    // mainly used when the player clicks on a player option
    // and needs to be redirected to another branch
    public void TriggerDialogue(Conversation conversation)
    {
        currentIndex = 0;
        currentConversation = conversation;

        dialoguePanel.SetActive(true);
        optionsPanel.SetActive(false);
        inDialogue = true;

        ConversationData convData = currentConversation.GetConversationData(currentIndex);
        DisplayDialogue(convData);
    }

    // put in usual next button ui or used in Player Input.
    // Triggers the next dialogue in the current conversation
    public void NextDialogue()
    {
        if (!inDialogue) return;

        if (typeWriterEffect != null && typeWriterEffect.IsTyping)
        {
            typeWriterEffect.Skip();
            return;
        }

        if (currentConversation.GetConversationData(currentIndex).HasDialogueOptions())
        {
            InstantiateOptions();
            return;
        }
        Next();
    }
    
    public void Next()
    {
        if (!inDialogue) return;
        if (currentIndex + 1 >= currentConversation.conversationDataList.Count)
        {
            // dialogue finished
            DisableDialogue();
            return;
        }
        currentIndex += 1;
        ConversationData convData = currentConversation.GetConversationData(currentIndex);
        DisplayDialogue(convData);
    }

    public void Next(InputAction.CallbackContext context)
    {
        NextDialogue();
    }
    #endregion

    #region options
    // put in a button UI's event
    public void ChooseOption(int optionIndex)
    {
        Debug.Log("Chose option " + optionIndex);
        DialogueOption option = currentConversation.GetConversationData(currentIndex).dialogueOptions[optionIndex];
        option.InvokeOnExecute();
        if (option.nextConversation == null)
        {
            // this option doesn't branch into another conversation
            Next();
            return;
        }
        TriggerDialogue(option.nextConversation); // trigger the new branch of dialogue
    }

    public void InstantiateOptions()
    {
        // clear old option buttons
        if (optionButtons.Count > 0)
        {
            DestroyOptions();
        }

        // instantiate buttons when initially arriving at a choice
        if (currentConversation.GetConversationData(currentIndex).HasDialogueOptions())
        {
            optionsPanel.SetActive(true);

            for (int i = 0 ; i < currentConversation.GetConversationData(currentIndex).dialogueOptions.Count; i++)
            {
                int optionIndex = i;
                GameObject optionButton = Instantiate(optionPrefab, optionPanelGroup.transform);
                
                optionButton.GetComponentInChildren<TextMeshProUGUI>().text = currentConversation.GetConversationData(currentIndex).dialogueOptions[i].optionText; // set the button's text
                optionButton.GetComponent<Button>().onClick.AddListener(() => ChooseOption(optionIndex)); // set the button's event
                
                optionButtons.Add(optionButton);
            }
            return;
        }            
    }

    void DestroyOptions()
    {
        foreach (GameObject optionButton in optionButtons)
        {
            Destroy(optionButton);
        }
        optionButtons.Clear();
    }
    #endregion
    public void DisableDialogue()
    {
        inDialogue = false;    
        currentConversation = null;
        dialoguePanel.SetActive(false);
        optionsPanel.SetActive(false);
        DestroyOptions();

        Debug.Log("Dialogue Finished. Disabling.");
    }

}
