using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

// this is good if you're only working in one scene.
// if working in multiple scenes, i would advise to have a scriptable object
// containing a list of all actors in the project.
// refer to Dialogue Graph List to see how it's done
public class SceneSetup : MonoBehaviour
{
    public List<DialogueActor> dialogueActors;
    public InteractionListSO interactionListSO;
    public ActorList actorList;
    public TextMeshProUGUI testText;
    int amountOfTimesSetupSceneCalled = 0;

    void OnEnable()
    {
        Application.logMessageReceived += HandleLog;
        interactionListSO.OnInteractionAdded += SetupScene;
    }

    void OnDisable()
    {
        Application.logMessageReceived -= HandleLog;
        interactionListSO.OnInteractionAdded -= SetupScene;
    }

    void HandleLog(string message, string stackTrace, LogType type)
    {
        if (type == LogType.Exception || type == LogType.Error)
            testText.text = $"<color=red>{message}</color>\n{stackTrace}";
    }

    void Start()
    {
        SetupScene();
    }

    public void SetupScene()
    {
        amountOfTimesSetupSceneCalled++;

        if (interactionListSO == null)
        {
            testText.text = $"interactionListSO is null! ({amountOfTimesSetupSceneCalled})";
            return;
        }

        DialogueActor kokobo = FindNPC("Kokobo");
        if (kokobo == null)
        {
            testText.text = $"Kokobo not found — dialogueActors count: {dialogueActors?.Count ?? -1} ({amountOfTimesSetupSceneCalled})";
            return;
        }
        
        if (interactionListSO.HasInteraction("Game Started"))
        {
            kokobo.ChangeDialogue("Open Shop Dialogue");
            testText.text = $"Changed to Open Shop Dialogue ({amountOfTimesSetupSceneCalled})";
        }

        // Beat Game checked FIRST so it wins — see note below
        if (interactionListSO.HasInteraction("Beat Game"))
        {
            kokobo.ChangeDialogue("Game Beaten Dialogue");
            testText.text = $"Changed to Game Beaten Dialogue ({amountOfTimesSetupSceneCalled})";
        }
    }

    DialogueActor FindNPC(string actorName)
    {
        if (dialogueActors == null) return null;

        foreach (DialogueActor actor in dialogueActors)
        {
            if (actor == null || actor.actor == null) continue;   // survives null entries
            if (actor.actor.actorName == actorName) return actor;
        }
        return null;
    }
}
