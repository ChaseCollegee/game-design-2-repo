using UnityEngine;

public class PlayerStats : MonoBehaviour, IDamageable
{
    public int hearts;

    public void TakeDamage(int dmg)
    {
        hearts -= dmg;
    }
}
