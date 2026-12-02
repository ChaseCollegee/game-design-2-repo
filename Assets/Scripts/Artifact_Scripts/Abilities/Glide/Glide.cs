
using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName = "Abilities/Glide")]
public class Glide : AbilityDefinition
{
    [Header("Launch")]
    [SerializeField] private float jumpVelocity = 12f;

    [Header("Glide")]
    [SerializeField, Min(0f)] private float glideFallSpeed = 1.5f;
    [SerializeField, Min(0f)] private float glideBrake = 30f;
    [SerializeField, Min(0f)] private float glideDuration = 3f;
    [SerializeField, Min(0f)] private float leaveGroundTimeout = 0.25f;

    [Header("Particle Effects")]
    [SerializeField] private GameObject jumpDustPrefab;
    [SerializeField] private GameObject glideWindPrefab;

    [Tooltip("Local offset from the player to their feet.")]
    [SerializeField] private Vector2 particleOffset =
        new Vector2(0f, -0.5f);

    private static readonly WaitForFixedUpdate WaitFixed =
        new WaitForFixedUpdate();

    public override void Activate(AbilityContext ctx)
    {
        if (ctx.Caster == null || ctx.Runner == null)
            return;

        Rigidbody2D rb =
            ctx.Caster.GetComponent<Rigidbody2D>();

        GroundCheck ground =
            ctx.Caster.GetComponentInChildren<GroundCheck>();

        if (rb == null || ground == null)
        {
            Debug.LogWarning(
                $"{name}: Rigidbody2D or GroundCheck missing."
            );
            return;
        }

        ctx.Runner.StartCoroutine(
            GlideRoutine(rb, ground)
        );
    }

    private IEnumerator GlideRoutine(
        Rigidbody2D rb,
        GroundCheck ground)
    {
        Transform player = rb.transform;

        // Launch upward
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            jumpVelocity
        );

        // Spawn a one-time dust burst
        if (jumpDustPrefab != null)
        {
            Vector3 dustPosition =
                player.TransformPoint(particleOffset);

            Instantiate(
                jumpDustPrefab,
                dustPosition,
                Quaternion.identity
            );
        }

        // Create wind that follows the player
        GameObject wind = null;

        if (glideWindPrefab != null)
        {
            wind = Instantiate(
                glideWindPrefab,
                player
            );

            wind.transform.localPosition = particleOffset;
            wind.transform.localRotation = Quaternion.identity;

            ParticleSystem ps =
                wind.GetComponent<ParticleSystem>();

            if (ps != null)
                ps.Play();
        }

        float elapsed = 0f;
        bool hasLeftGround = false;

        try
        {
            while (true)
            {
                yield return WaitFixed;

                if (rb == null || ground == null)
                    yield break;

                elapsed += Time.fixedDeltaTime;

                if (!ground.isGrounded)
                {
                    hasLeftGround = true;
                }
                else if (
                    hasLeftGround ||
                    elapsed > leaveGroundTimeout)
                {
                    break;
                }

                // Glide continues until landing,
                // even if glideDuration has passed.
                Vector2 v = rb.linearVelocity;

                if (v.y < -glideFallSpeed)
                {
                    v.y = Mathf.MoveTowards(
                        v.y,
                        -glideFallSpeed,
                        glideBrake * Time.fixedDeltaTime
                    );

                    rb.linearVelocity = v;
                }
            }
        }
        finally
        {
            // Stop emitting wind when glide ends
            if (wind != null)
            {
                ParticleSystem[] systems =
                    wind.GetComponentsInChildren<ParticleSystem>();

                foreach (ParticleSystem ps in systems)
                {
                    ps.Stop(
                        true,
                        ParticleSystemStopBehavior.StopEmitting
                    );
                }

                // Allow existing particles to fade
                Destroy(wind, 2f);
            }
        }
    }
}
