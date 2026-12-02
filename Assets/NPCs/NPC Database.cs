using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New NPC Database", menuName = "NPC Database")]
public class NPCDatabase : ScriptableObject
{
    public List<Actor> npcList = new List<Actor>();
    public Dictionary<string, Actor> npcDictionary = new Dictionary<string, Actor>();

    // adds an npc to the dictionary if it doesn't already exist
    public void AddNPC(Actor Actor)
    {
        if (!npcDictionary.ContainsKey(Actor.actorName))
        {
            npcDictionary.Add(Actor.actorName, Actor);
            npcList.Add(Actor);
        }
    }

    public Actor GetNPC(string npcName)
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
