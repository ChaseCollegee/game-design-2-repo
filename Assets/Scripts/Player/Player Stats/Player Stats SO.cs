using System;
using UnityEngine;

// ACCESS PLAYER STATS METHOD WITHOUT DIRECTLY
// REFERENCING THE GAME OBJECT ITSELF
[CreateAssetMenu(fileName = "Player Stats", menuName = "Player Stats SO")]
public class PlayerStatsSO : ScriptableObject
{
    public Func<bool> OnPlayerDead;
    public event Action<int> OnPlayerTakeDamage;

    public bool PlayerDead()
    {
        return OnPlayerDead.Invoke();
    }

    public void PlayerTakeDamage(int dmg)
    {
        OnPlayerTakeDamage?.Invoke(dmg);
    }
}
