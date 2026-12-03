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

        // Launch upward while preserving horizontal velocity.
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            jumpVelocity
        );

        // Spawn a one-time jump dust burst.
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

        // Create wind particles that follow the player.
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

                // Stop gliding when left mouse button is released.
                if (!Input.GetMouseButton(0))
                    break;

                float dt = Time.fixedDeltaTime;

                elapsed += dt;

                // Track whether the player has left the ground.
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

                Vector2 v = rb.linearVelocity;

                // Calculate downward gravity acceleration.
                float gravityAcceleration = Mathf.Max(
                    0f,
                    -Physics2D.gravity.y * rb.gravityScale
                );

                float gravityStep =
                    gravityAcceleration * dt;

                // Predict velocity after the next gravity step.
                float predictedY = v.y - gravityStep;

                // Smoothly transition into glide speed.
                if (predictedY < -glideFallSpeed)
                {
                    float correctedY = Mathf.MoveTowards(
                        predictedY,
                        -glideFallSpeed,
                        glideBrake * dt
                    );

                    // Compensate for gravity.
                    v.y = correctedY + gravityStep;

                    // Preserve horizontal velocity.
                    rb.linearVelocity = v;
                }
            }
        }
        finally
        {
            // Stop wind emission when gliding ends.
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

                // Allow existing particles to fade naturally.
                Destroy(wind, 2f);
            }
        }
    }
}