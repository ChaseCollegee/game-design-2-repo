using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New NPC Database", menuName = "NPC Database")]
public class NPCDatabase : ScriptableObject
{
    public Dictionary<string, NPCData> npcDictionary = new Dictionary<string, NPCData>();

    // adds an npc to the dictionary if it doesn't already exist
    public void AddNPC(NPCData npcData)
    {
        if (!npcDictionary.ContainsKey(npcData.npcName))
        {
            npcDictionary.Add(npcData.npcName, npcData);
        }
    }

    public NPCData GetNPC(string npcName)
    {
        if (npcDictionary.ContainsKey(npcName))
        {
            return npcDictionary[npcName];
        }
        else
        {
            Debug.LogWarning($"NPC with name {npcName} not found in the database.");
            return null;
        }
    }
}
