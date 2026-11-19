using UnityEngine;

public class RockAttack : MonoBehaviour
{
    public Vector2 spawnDirection = Vector2.left;
    public GameObject caster;
    public Rigidbody2D rockRb;
    public float rockSpeed;
    public float lifeSpan = 3f;

    // force the rock to move left
    void Start()
    {
        rockRb.AddForce(new Vector2(spawnDirection.x, spawnDirection.y) * rockSpeed, ForceMode2D.Impulse);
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
