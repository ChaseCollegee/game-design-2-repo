using UnityEngine;

public class RockAttack : MonoBehaviour
{
    public GameObject caster;
    public Rigidbody2D rockRb;
    public float rockSpeed;
    public float lifeSpan = 3f;

    // force the rock to move left
    void Start()
    {
        rockRb.AddForce(new Vector2(-1, rockRb.linearVelocityY) * rockSpeed, ForceMode2D.Impulse);
    }

    void Update()
    {
        lifeSpan -= Time.deltaTime;
        if (lifeSpan <= 0)
        {
            Destroy(gameObject);
        }
    }
}
