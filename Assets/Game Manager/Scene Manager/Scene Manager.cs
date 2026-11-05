using UnityEngine;
using System.Collections.Generic;

// THERE SHOULD ONLY BE ONE OF THESE PER SCENE
public abstract class SceneManager : MonoBehaviour
{
    public DialogueGraphList dialogueList;
    public NPCDatabase npcDatabase;
    public InteractionListSO interactionList;
    public List<GameObject> Objects = new List<GameObject>();
    public List<GameObject> NPCSpawnLocations = new List<GameObject>();
    public List<GameObject> SpawnedNPCReferences = new List<GameObject>();
    public List<GameObject> Cutscenes = new List<GameObject>();

    void Awake()
    {
        SetupScene();
    }

    void OnEnable()
    {
        interactionList.OnInteractionAdded += OnStoryChanged;
    }

    void OnDisable()
    {
        interactionList.OnInteractionAdded -= OnStoryChanged;
    }

    #region Interaction List Methods (adding and checking)

    // // used in script (like in SceneSetup scripts)
    public bool HasInteraction(string interactionData)
    {
        return interactionList.HasInteraction(interactionData);
        // InteractionData interaction = interactionList.GetInteractionData(interactionData);
        // return interactionDataSet.Contains(interaction) || interactions.Contains(interaction);
    }
    #endregion


    public void EnableObject(string objectName, bool t)
    {
        foreach(GameObject obj in Objects)
        {
            if(obj.name == objectName)
            {
                Debug.Log($"changing active state of {obj.name} to {t}");
                obj.SetActive(t);
                return;
            }
        }
    }

    public void EnableCutscene(string cutsceneName, bool t)
    {
        if(InteractionManager.instance.HasInteraction(cutsceneName)) t = false;
        foreach (GameObject obj in Cutscenes)
        {
            if (obj.name == cutsceneName)
            {
                obj.SetActive(t);
                return;
            }
        }

    }

    public abstract void SetupScene();
    public void OnStoryChanged()
    {
        SetupScene();
        Debug.Log("Updating scene");
    }
    
    public void MakeObjectAppear(int objectIndex, bool appear)
    {
        Objects[objectIndex].SetActive(appear);
    }

    #region single parameter overridden MakeObjectAppear methods
    public void MakeObjectAppear(int objectIndex)
    {
        MakeObjectAppear(objectIndex, true);
    }

    public void MakeObjectDisappear(int objectIndex)
    {
        MakeObjectAppear(objectIndex, false);
    }
    #endregion

    #region story scene manager so spawning methods
    // spawn an npc and dont spawn it anywhere or give it a dialogue
    // used for one-time spawning npcs (like in the middle of a dialogue)
    // this method subscribes to StorySceneManagerSO's onSpawnNPC event. 
    public void SpawnOrSetNPC(string npcName, int spawnLocationIndex)
    {
        SpawnOrSetNPC(npcName, spawnLocationIndex, null);
    }

    #endregion

    // puts an npc in the scene if they do not already exist
    // if the npc already exists, it will instead set their spawn
    public void SpawnOrSetNPC(string npcName, int spawnLocationIndex, string conversation)
    {
        GameObject npcInScene = GetNPCInScene(npcName);
        if(npcInScene != null)
        {
            Debug.Log("found a dupe npc. relocating.");
            SetNpcLocation(npcInScene, spawnLocationIndex, conversation);
            return;
        }

        if (spawnLocationIndex == -1)
        {
            GameObject noSpawnNPC = Instantiate(npcDatabase.GetNPC(npcName).npcPrefab, new Vector3(0, 100, 0), Quaternion.identity);
            SpawnedNPCReferences.Add(noSpawnNPC);
            return;
        }

        GameObject npc = Instantiate(npcDatabase.GetNPC(npcName).npcPrefab, NPCSpawnLocations[spawnLocationIndex].transform.position, Quaternion.identity);
        DialogueActor npcDialogueActor = npc.GetComponentInChildren<DialogueActor>();
        
        npc.name = npcName;
        if(conversation != null && npcDialogueActor != null) npcDialogueActor.dialogueGraph = dialogueList.GetDialogueGraph(conversation);
        SpawnedNPCReferences.Add(npc);
        Debug.Log($"Spawned in {npc.name}");
    }

    public void SetNPCFacingDirection(string npcName, bool faceRight)
    {
        GameObject npc = GetNPCInScene(npcName);
        if (npc != null)
        {
            if (faceRight)
            {
                // x scale = 1 (right)
                npc.transform.localScale = new Vector3(Mathf.Abs(npc.transform.localScale.x), npc.transform.localScale.y, npc.transform.localScale.z);
            }
            else
            {
                // x scale = -1 (left)
                npc.transform.localScale = new Vector3(-Mathf.Abs(npc.transform.localScale.x), npc.transform.localScale.y, npc.transform.localScale.z);
            }
            return;
        }
    }

    // gets/returns an npc in the scene
    // if they are in the reference list it will return theme
    // as long as theyir npcData in NPCComponent exists
    // if it doesn't exist, move on to the next npc
    // in short, it only returns npcs in the scene that don't have null npcData
    public GameObject GetNPCInScene(string npcName)
    {
        foreach(GameObject npcInScene in SpawnedNPCReferences)
        {
            if(npcInScene.name == npcName)
            {
                return npcInScene;
            }
        }
        return null;
    }

    public bool NPCExistsInScene(string npcName)
    {
        return GetNPCInScene(npcName) != null;
    }

    //sets the npc spawn location and change their dialogue (since they will most likely have their dialogue changed)
    public void SetNpcLocation(GameObject npc, int spawnLocationIndex, string conversation)
    {
        npc.transform.position = NPCSpawnLocations[spawnLocationIndex].transform.position;
        Debug.Log($"Set {npc.name}'s spawn location to {spawnLocationIndex} instead of recreating them.");
    }



    //removes an npc from the scene if they exist
    public void RemoveNPC(string name, bool destroy)
    {
        GameObject npcInScene = GetNPCInScene(name);

        if(npcInScene == null)
        {
            Debug.Log($"Couldn't find {name} in scene.");
            return;
        }
        
        if (!destroy)
        {
            npcInScene.SetActive(false);
            Debug.Log($"Removed {name} from scene.");
            return;
        }
        else
        {
            SpawnedNPCReferences.Remove(npcInScene);
            Destroy(npcInScene);
            Debug.Log($"Removed {name} from scene.");
            return;
        }
    }
    
    public void MoveNPCInScene(string npcName, int spawnLocationIndex)
    {
        foreach (GameObject npc in SpawnedNPCReferences)
        {
            if (npc.name == npcName)
            {
                npc.transform.position = NPCSpawnLocations[spawnLocationIndex].transform.position;
            }
        }
    }

    public void RemoveNPC(int index)
    {
        SpawnedNPCReferences.RemoveAt(index);
        Destroy(SpawnedNPCReferences[index]);
    }
    
    public void RemoveAllNPCs()
    {
        if (SpawnedNPCReferences.Count == 0) return;
        for(int i = SpawnedNPCReferences.Count-1; i >= 0; i--)
        {
            Debug.Log($"Removing NPC: {SpawnedNPCReferences[i].name}");
            RemoveNPC(i);
        }
    }
}
