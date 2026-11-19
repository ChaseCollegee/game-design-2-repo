using System;
using UnityEngine;

// ACCESS PLAYER STATS METHOD WITHOUT DIRECTLY
// REFERENCING THE GAME OBJECT ITSELF
[CreateAssetMenu(fileName = "Player Stats", menuName = "Player Stats SO")]
public class PlayerStatsSO : ScriptableObject
{
    public Func<bool> OnPlayerDead;
    public event Action<int> OnPlayerHealthChange;
    public Func<int> OnGetHearts;
    public event Action<int> OnInflictDamage;

    public int hearts = 10;
    public float invincibilityTime = 1f;

    public bool PlayerDead()
    {
        return OnPlayerDead.Invoke();
    }

    public void PlayerHealthChange(int dmg)
    {
        OnPlayerHealthChange?.Invoke(dmg);
    }

    public int GetHearts()
    {
        return OnGetHearts.Invoke();
    }

    public void InflictDamage(int dmg)
    {
        OnInflictDamage?.Invoke(dmg);
    }
}
