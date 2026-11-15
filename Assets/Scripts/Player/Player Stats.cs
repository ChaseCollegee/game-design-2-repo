using UnityEngine;

public class PlayerStats : MonoBehaviour, IDamageable
{
    public int hearts = 10;

    public void TakeDamage(int dmg)
    {
        hearts -= dmg;
    }
}
