using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;


public interface IDetectable
{
    Transform transform { get; }
    void OnWhistleDetected(Vector3 whistleOrigin);
}

public class Whistle : MonoBehaviour
{
    [Header("Keybind")]
    [SerializeField] InputActionReference whistleAction;

    [Header("Whistle Settings")]
    [SerializeField] float radius = 40f;
    [SerializeField] float cooldown = 2f;
    [SerializeField] LayerMask detectableMask;
    [SerializeField] ContactFilter2D filter;
    [SerializeField] AudioSource whistleAudio;
    [SerializeField] bool whistling;
    public float elapsedWhistleTime;

    [Header("Detected")]
    public List<IDetectable> detectedObjects = new List<IDetectable>();
    public GameObject detectionEffectPrefab;
    ObjectPool<DetectionCircle> detectionCirclePool;
    [SerializeField] float circleLifetime = 2f;
    [SerializeField] List<Collider2D> hits;

    void Awake()
    {
        detectionCirclePool = new ObjectPool<DetectionCircle>(
            createFunc: () => Instantiate(detectionEffectPrefab, transform).GetComponent<DetectionCircle>(),
            actionOnGet: c => c.gameObject.SetActive(true),
            actionOnRelease: c => c.gameObject.SetActive(false),
            actionOnDestroy: c => Destroy(c.gameObject)
        );

        // makes sure we only detect triggers
        filter = new ContactFilter2D();
        filter.SetLayerMask(detectableMask);
        filter.useTriggers = true;
    }

    void OnEnable()
    {
        whistleAction.action.performed += DoWhistle;
    }

    void OnDisable()
    {
        whistleAction.action.performed -= DoWhistle;
    }

    void Update()
    {
        // if (whistling && Time.time >= nextWhistleTime)
        // {
        //     nextWhistleTime = Time.time + cooldown;
        // }

        // sets cooldown on whistling
        if (whistling)
        {
            elapsedWhistleTime += Time.deltaTime;
            if (elapsedWhistleTime >= cooldown)
            {
                whistling = false;
                elapsedWhistleTime = 0f;
            }
            return;
        }
    }

    // use this method in the Player Input component.
    public void DoWhistle(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            DoWhistle();
        }
    }

    void DoWhistle()
    {
        if (whistling) return;
        hits.Clear();
        detectedObjects.Clear();

        whistleAudio?.Play();
        whistling = true;
        detectedObjects.Clear();
        Debug.Log("Called dowhistle");

        int count = Physics2D.OverlapCircle(transform.position, radius, filter, hits);

        for (int i = 0; i < count; i++)
        {
            if (hits[i].GetComponentInParent<IDetectable>() is not IDetectable detectable)
                continue;

            if (detectedObjects.Contains(detectable))
                continue;

            detectable.OnWhistleDetected(transform.position);
            detectedObjects.Add(detectable);
            Detected(detectable);
        }
    }

    void Detected(IDetectable detectable)
    {
        // if for whatever reeason there is a script that implements IDetectable
        // and is not a part of Detectable, just ignore it
        // if (detectable is not Detectable detectableObject) return;

        Debug.Log("Detected: " + detectable);
        var circle = detectionCirclePool.Get();
        circle.Play(detectable.transform, circleLifetime, detectionCirclePool.Release);
    }

    // Draw a gizmo in the editor to visualize the whistle radius
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 1f, 0.15f);
        Gizmos.DrawSphere(transform.position, radius);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}