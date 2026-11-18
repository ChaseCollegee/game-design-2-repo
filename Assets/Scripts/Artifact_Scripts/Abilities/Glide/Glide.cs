using UnityEngine;
using System.Collections;

/// <summary>
/// Launches the player upward, then caps how fast they can fall so they glide down slowly.
/// Gravity is never changed, so nothing can get "stuck" if the glide is interrupted
/// (scene change, ability used twice, runner disabled, etc.).
/// </summary>
[CreateAssetMenu(menuName = "Abilities/Glide")]
public class Glide : AbilityDefinition
{
    [Header("Launch")]
    [Tooltip("Upward speed applied when the ability is used.")]
    [SerializeField] private float jumpVelocity = 12f;

    [Header("Glide")]
    [Tooltip("Maximum downward speed while gliding. Lower = slower, floatier fall.")]
    [SerializeField, Min(0f)] private float glideFallSpeed = 1.5f;

    [Tooltip("How quickly a fast fall is slowed down to Glide Fall Speed (units/sec²). " +
             "Higher = snappier, lower = smoother.")]
    [SerializeField, Min(0f)] private float glideBrake = 30f;

    [Tooltip("How long the glide lasts in seconds. It also ends early when the player lands.")]
    [SerializeField, Min(0f)] private float glideDuration = 3f;

    [Tooltip("Safety: cancel if the player hasn't left the ground after this many seconds " +
             "(e.g. a ceiling right above them).")]
    [SerializeField, Min(0f)] private float leaveGroundTimeout = 0.25f;

    private static readonly WaitForFixedUpdate WaitFixed = new WaitForFixedUpdate();

    public override void Activate(AbilityContext ctx)
    {
        if (ctx.Caster == null || ctx.Runner == null) return;

        Rigidbody2D rb = ctx.Caster.GetComponent<Rigidbody2D>();
        GroundCheck ground = ctx.Caster.GetComponentInChildren<GroundCheck>(); // also finds it on a child

        if (rb == null || ground == null)
        {
            Debug.LogWarning($"{name}: caster needs a Rigidbody2D and a GroundCheck.", ctx.Caster);
            return;
        }

        ctx.Runner.StartCoroutine(GlideRoutine(rb, ground));
    }

    private IEnumerator GlideRoutine(Rigidbody2D rb, GroundCheck ground)
    {
        Debug.Log("the rb for glider ability belongs to " + rb.name);
        // Launch upward (normal gravity handles the rise)
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpVelocity);

        float elapsed = 0f;
        bool hasLeftGround = false;

        while (elapsed < glideDuration)
        {
            yield return WaitFixed;
            if (rb == null) yield break; // player was destroyed

            elapsed += Time.fixedDeltaTime;

            if (!ground.isGrounded)
            {
                hasLeftGround = true;
            }
            else if (hasLeftGround || elapsed > leaveGroundTimeout)
            {
                yield break; // landed, or never managed to take off
            }

            // Only slow the player down when falling faster than the glide speed.
            // Rising and slow falls are left to normal gravity.
            Vector2 v = rb.linearVelocity;
            if (v.y < -glideFallSpeed)
            {
                v.y = Mathf.MoveTowards(v.y, -glideFallSpeed, glideBrake * Time.fixedDeltaTime);
                rb.linearVelocity = v;
            }
        }
    }
}