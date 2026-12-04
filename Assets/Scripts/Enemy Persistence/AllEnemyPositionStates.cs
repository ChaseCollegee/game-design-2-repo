using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "AllEnemyPositionStates", menuName = "AllEnemyPositionStates", order = 1)]
public class AllEnemyPositionStates : ScriptableObject
{
    public Dictionary<string, EnemySnapshot> enemyPositions;

    private readonly Dictionary<string, EnemySnapshot> enemies = new();

    public void Save(string id, EnemySnapshot snap) => enemies[id] = snap;
    public bool TryGet(string id, out EnemySnapshot snap) => enemies.TryGetValue(id, out snap);
    public void Clear() => enemies.Clear(); // call on New Game / boot



}

public struct EnemySnapshot
{
    public Vector3 position;
}
