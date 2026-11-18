using UnityEngine;

[CreateAssetMenu(fileName = "New NPC Data", menuName = "NPC Data")]
public class NPCData : ScriptableObject
{
    public NPCDatabase npcDatabase;
    void OnValidate()
    {
        if (npcDatabase != null)
        {
            npcDatabase.AddNPC(this);
        }
    }

    public GameObject npcPrefab;
    public string npcName;
}
