using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(BoxCollider2D))]
public class OnEnterDimLights : MonoBehaviour
{
    public Light2D globalLight;
    private float defaultLightLevel;
    public float desiredLightLevel;
    public bool inside;

    void Awake()
    {
        defaultLightLevel = globalLight.intensity;
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        globalLight.intensity = desiredLightLevel;
        inside = true;
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        globalLight.intensity = defaultLightLevel;
        inside = false;
    }
}
