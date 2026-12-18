using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class InflictDamage : MonoBehaviour
{
    [Range(-10, 10)]
    public int damage = 1;

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            IDamageable damageable = other.GetComponentInParent<IDamageable>();
            if (damageable == null) return;
            damageable?.TakeDamage(damage);
        }
    }
}
