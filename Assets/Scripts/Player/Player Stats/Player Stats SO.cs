using System;
using UnityEngine;

// ACCESS PLAYER STATS METHOD WITHOUT DIRECTLY
// REFERENCING THE GAME OBJECT ITSELF
[CreateAssetMenu(fileName = "Player Stats", menuName = "Player Stats SO")]
public class PlayerStatsSO : ScriptableObject
{
    public Func<bool> OnPlayerDead;
    public event Action<int> OnPlayerTakeDamage;
    public Func<int> OnGetHearts;

    public int hearts = 10;
    public float invincibilityTime = 1f;

    public bool PlayerDead()
    {
        return OnPlayerDead.Invoke();
    }

    public void PlayerTakeDamage(int dmg)
    {
        OnPlayerTakeDamage?.Invoke(dmg);
    }

    public int GetHearts()
    {
        return OnGetHearts.Invoke();
    }
}
