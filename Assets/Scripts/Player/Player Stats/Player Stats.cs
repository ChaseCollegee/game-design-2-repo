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
        if (Time.time < elapsedInvincibleTime || currentHearts <= 0) return;
        currentHearts -= dmg;
        elapsedInvincibleTime = Time.time + playerStatsSO.invincibilityTime;
        playerStatsSO.PlayerTakeDamage();

        if (currentHearts <= 0)
        {
            playerStatsSO.PlayerDead();
        }
    }

    public bool PlayerDead()
    {
        return currentHearts <= 0;
    }
}
