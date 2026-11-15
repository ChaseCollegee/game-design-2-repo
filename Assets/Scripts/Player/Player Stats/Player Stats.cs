using UnityEngine;

public class PlayerStats : MonoBehaviour, IDamageable
{
    public PlayerStatsSO playerStatsSO;
    public int hearts = 10;

    void OnEnable()
    {
        playerStatsSO.OnPlayerDead += PlayerDead;
        playerStatsSO.OnPlayerTakeDamage += TakeDamage;
    }

    void OnDisable()
    {
        playerStatsSO.OnPlayerDead -= PlayerDead;
        playerStatsSO.OnPlayerTakeDamage += TakeDamage;
    }

    public void TakeDamage(int dmg)
    {
        hearts -= dmg;
    }

    public bool PlayerDead()
    {
        return hearts <= 0;
    }
}
