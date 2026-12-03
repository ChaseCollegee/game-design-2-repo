using UnityEngine;

[System.Serializable]
public class TeleportVFX
{
    [Header("Particle Prefabs")]
    [SerializeField] private GameObject chargePrefab;
    [SerializeField] private GameObject departurePrefab;
    [SerializeField] private GameObject arrivalPrefab;

    [Header("Position")]
    [SerializeField] private Vector3 particleOffset = Vector3.zero;

    public GameObject PlayCharge(Vector3 position)
    {
        return SpawnEffect(chargePrefab, position);
    }

    public GameObject PlayDeparture(Vector3 position)
    {
        return SpawnEffect(departurePrefab, position);
    }

    public GameObject PlayArrival(Vector3 position)
    {
        return SpawnEffect(arrivalPrefab, position);
    }

    public void Cleanup(GameObject effect)
    {
        if (effect != null)
        {
            Object.Destroy(effect);
        }
    }

    private GameObject SpawnEffect(
        GameObject prefab,
        Vector3 position)
    {
        if (prefab == null)
            return null;

        GameObject effect = Object.Instantiate(
            prefab,
            position + particleOffset,
            Quaternion.identity
        );

        ParticleSystem[] systems =
            effect.GetComponentsInChildren<ParticleSystem>();

        foreach (ParticleSystem ps in systems)
        {
            var main = ps.main;

            // Particles continue playing when gameplay is paused.
            main.useUnscaledTime = true;

            ps.Play();
        }

        return effect;
    }
}