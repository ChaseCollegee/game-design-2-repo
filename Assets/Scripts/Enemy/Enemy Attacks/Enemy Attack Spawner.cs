using UnityEngine;
using System.Collections;

public class EnemyAttackSpawner : MonoBehaviour
{
    public bool spawnOnStart = false;
    public bool spawnRandomly = false;
    [Tooltip("Only used if spawnRandomly is false")]
    public float usualSpawnRate = 2f;
    public float minSpawnRate = 3f;
    public float maxSpawnRate = 6f;
    public GameObject objectToSpawn;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    public void Spawn()
    {
        if (!spawnOnStart) return;
        Instantiate(objectToSpawn, transform.position, transform.rotation);
    }

    public IEnumerator SpawnRoutine()
    {
        while (true)
        {
            if (!spawnRandomly)
            {
                yield return new WaitForSeconds(usualSpawnRate);
                Spawn();                
            }
            else
            {
                yield return new WaitForSeconds(Random.Range(minSpawnRate, maxSpawnRate));
                Spawn();
            }
        }
    }

}
