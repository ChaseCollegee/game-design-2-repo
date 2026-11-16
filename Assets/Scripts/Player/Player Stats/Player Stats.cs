using UnityEngine;

public class PlayerStats : MonoBehaviour, IDamageable
{
    public PlayerStatsSO playerStatsSO;
    public int currentHearts;
    public float elapsedInvincibleTime = 0f;

    void Awake()
    {
        if (playerStatsSO == null) return;
        currentHearts = playerStatsSO.hearts;
    }

    void OnEnable()
    {
        playerStatsSO.OnPlayerDead += PlayerDead;
    }

    void OnDisable()
    {
        playerStatsSO.OnPlayerDead -= PlayerDead;
    }

    public void TakeDamage(int dmg)
    {
        elapsedInvincibleTime = 0f;
        
        if (Time.time < elapsedInvincibleTime || currentHearts <= 0) return;
        
        elapsedInvincibleTime = Time.time + elapsedInvincibleTime;
        currentHearts -= dmg;
        playerStatsSO.PlayerTakeDamage();
    }

    public bool PlayerDead()
    {
        return currentHearts <= 0;
    }
}
