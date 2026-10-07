using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public interface IDetectable
{
    void OnWhistleDetected(Vector3 whistleOrigin);
}

public class Whistle : MonoBehaviour
{
    [SerializeField] float radius = 40f;
    [SerializeField] float cooldown = 2f;
    [SerializeField] LayerMask detectableMask;
    [SerializeField] AudioSource whistleAudio;
    [SerializeField] bool whistling;

    readonly Collider[] hits = new Collider[64];
    float nextWhistleTime;

    void Update()
    {
        // if (whistling && Time.time >= nextWhistleTime)
        // {
        //     nextWhistleTime = Time.time + cooldown;
        // }

        if (Input.GetKeyDown(KeyCode.H) && Time.time >= nextWhistleTime)
        {
            DoWhistle();
            nextWhistleTime = Time.time + cooldown;
        }
    }

    // use this method in the Player Input component.
    public void DoWhistle(InputAction.CallbackContext context)
    {
        if (context.performed && Time.time >= nextWhistleTime)
        {
            DoWhistle();
        }
    }

    void DoWhistle()
    {
        whistleAudio?.Play();

        int count = Physics.OverlapSphereNonAlloc(
            transform.position, radius, hits, detectableMask,
            QueryTriggerInteraction.Collide);

        for (int i = 0; i < count; i++)
        {
            // GetComponentInParent in case the collider is on a child object
            var detectable = hits[i].GetComponentInParent<IDetectable>();
            detectable?.OnWhistleDetected(transform.position);
        }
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