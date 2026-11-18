
using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName = "Abilities/Glide")]
public class Glide : AbilityDefinition
{
    [Header("Jump Settings")]
    [SerializeField] private float jumpVelocity = 12f;
    [SerializeField] private float gravity = 20f;

    [Header("Glide Settings")]
    [SerializeField] private float glideGravity = 3f;
    [SerializeField] private float glideDuration = 3f;

    public override void Activate(AbilityContext ctx)
    {
        Rigidbody2D rb = ctx.Caster.GetComponent<Rigidbody2D>();

        if (rb == null || ctx.Runner == null)
            return;

        ctx.Runner.StartCoroutine(GlideRoutine(rb, ctx));
    }

    private IEnumerator GlideRoutine(Rigidbody2D rb, AbilityContext ctx)
    {
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;

        // Initial jump velocity
        Vector2 velocity = rb.linearVelocity;
        velocity.y = jumpVelocity;
        rb.linearVelocity = velocity;

        float elapsed = 0f;
        bool hasLeftGround = false;

        while (true)
        {
            bool grounded = ctx.Caster.GetComponent<GroundCheck>().IsGrounded();

            // Prevent ending immediately after jumping
            if (!grounded)
                hasLeftGround = true;

            // End only after duration AND landing
            if (elapsed >= glideDuration &&
                hasLeftGround &&
                grounded)
            {
                break;
            }

            float currentGravity = rb.linearVelocity.y > 0f
                ? gravity
                : glideGravity;

            rb.AddForce(
                Vector2.down * currentGravity * rb.mass,
                ForceMode2D.Force
            );

            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        rb.gravityScale = originalGravity;
    }


}
