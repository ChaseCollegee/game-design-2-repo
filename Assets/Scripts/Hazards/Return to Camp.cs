using UnityEngine;

// a temporary script that brings the player back to a given spawn point
// (used in the prototype as a kill block kind of thing)
[RequireComponent(typeof(BoxCollider2D))]
public class ReturntoCamp : MonoBehaviour
{
    public Vector2 campSpawnPoint = new Vector2(0, 1.5f);

    void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.transform.root.position = campSpawnPoint;
        }
    }
}
