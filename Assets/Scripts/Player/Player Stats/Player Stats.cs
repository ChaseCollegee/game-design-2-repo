using UnityEngine;
using UnityEngine.Events;

public class PlayerStats : MonoBehaviour, IDamageable
{
    public UnityEvent OnPlayerDead;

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

        if (PlayerDead())
        {
            OnPlayerDead.Invoke();
            // playerStatsSO.PlayerDead();
        }
    }

    public bool PlayerDead()
    {
        return currentHearts <= 0;
    }
}
