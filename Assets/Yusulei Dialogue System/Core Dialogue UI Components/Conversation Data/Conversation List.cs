using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Yusulei Dialogue System/Dialogue/Conversation List")]
public class ConversationList : ScriptableObject
{
    public List<Conversation> conversationList = new List<Conversation>();
    public Dictionary<string, Conversation> conversationDict = new Dictionary<string, Conversation>();

    void OnValidate()
    {
        for (int i = 0; i < conversationList.Count; i++)
        {
            conversationDict.TryAdd(conversationList[i].conversationName, conversationList[i]);
        }
    }

    public Conversation GetConversation(string conversationName)
    {
        conversationDict.TryGetValue(conversationName, out Conversation conversation);
        return conversation;
    }
}
