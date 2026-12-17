using UnityEngine;
using UnityEngine.Events;

public class PlayerStats : MonoBehaviour, IDamageable
{
    public UnityEvent OnPlayerDead;
    public UnityEvent OnPlayerTakeDamage;

    public static PlayerStats instance { get; private set; }
    public PlayerStatsSO playerStatsSO;
    public int currentHearts;
    public float elapsedInvincibleTime = 0f;

    void Awake()
    {
        //singleton and dontdestroy
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            Debug.Log("Duplicate PlayerStats destroyed");
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        if (playerStatsSO == null) return;
        currentHearts = playerStatsSO.hearts;
    }

    void OnEnable()
    {
        playerStatsSO.OnPlayerDead += PlayerDead;
        playerStatsSO.OnGetHearts += GetHearts;
        playerStatsSO.OnInflictDamage += TakeDamage;
    }

    void OnDisable()
    {
        playerStatsSO.OnPlayerDead -= PlayerDead;
        playerStatsSO.OnGetHearts -= GetHearts;
        playerStatsSO.OnInflictDamage -= TakeDamage;
    }

    public void TakeDamage(int dmg)
    {
        if (Time.time < elapsedInvincibleTime || currentHearts <= 0) return;
        currentHearts -= dmg;
        if (currentHearts > 10)
        {
            currentHearts = 10;
            playerStatsSO.PlayerHealthChange(currentHearts);
            return;
        }
        elapsedInvincibleTime = Time.time + playerStatsSO.invincibilityTime;
        playerStatsSO.PlayerHealthChange(dmg);
        OnPlayerTakeDamage.Invoke();

        if (PlayerDead())
        {
            OnPlayerDead.Invoke();
            currentHearts = 10;
            playerStatsSO.PlayerHealthChange(currentHearts);
            // playerStatsSO.PlayerDead();
        }
    }

    public int GetHearts()
    {
        return currentHearts;
    }

    public bool PlayerDead()
    {
        return currentHearts <= 0;
    }
}
