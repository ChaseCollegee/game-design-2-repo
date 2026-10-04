using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Actor List", menuName = "Yusulei Dialogue System/Actors/Actor List")]
public class ActorList : ScriptableObject
{
    public List<Actor> actors = new List<Actor>();
    public Dictionary<string, Actor> actorDict = new Dictionary<string, Actor>();

    void OnValidate()
    {
        for (int i = 0; i < actors.Count; i++)
        {
            actorDict.TryAdd(actors[i].actorName, actors[i]);
        }
    }


    public void AddActor(Actor actor)
    {
        if (ActorAlreadyInList(actor)) return;
        actors.Add(actor);
    }

    bool ActorAlreadyInList(Actor actor)
    {
        for (int i = 0; i < actors.Count; i++)
        {
            if (actors[i] == actor)
            {
                return true;
            }
        }
        return false;
    }

    public Actor GetActor(string actorName)
    {
        actorDict.TryGetValue(actorName, out Actor actor);
        return actor;
    }

}
