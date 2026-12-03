using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[CreateAssetMenu(menuName = "Abilities/Teleport")]
public class TeleportArtifact : AbilityDefinition
{
    [Header("Destination")]
    public SceneTransitionSetting destination;

    [Header("Visual Effects")]
    [SerializeField] private TeleportVFX vfx = new TeleportVFX();

    [Header("Timing")]
    [SerializeField, Min(0f)]
    private float channelDuration = 3f;

    [SerializeField, Min(0f)]
    private float departureDuration = 0.25f;

    [SerializeField, Min(0f)]
    private float arrivalDuration = 0.5f;

    private static bool isTeleporting;

    public override void Activate(AbilityContext ctx)
    {
        if (ctx.Caster == null || destination == null)
            return;

        SceneLoader loader = SceneLoader.Instance;

        if (isTeleporting || loader.IsTransitioning)
            return;

        loader.StartCoroutine(
            TeleportRoutine(ctx.Caster, loader)
        );
    }

    private IEnumerator TeleportRoutine(
        GameObject player,
        SceneLoader loader)
    {
        isTeleporting = true;

        Movement movement = player.GetComponent<Movement>();
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        // Save original movement and physics settings.
        bool wasMovementEnabled =
            movement != null && movement.enabled;

        RigidbodyConstraints2D originalConstraints =
            rb != null ? rb.constraints : RigidbodyConstraints2D.None;

        GameObject charge = null;
        GameObject departure = null;
        GameObject arrival = null;

        float originalTimeScale = Time.timeScale;
        bool ownsPause = false;

        try
        {
            // 1. Disable player movement during channeling.
            if (movement != null)
            {
                movement.enabled = false;
            }

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
                rb.constraints = RigidbodyConstraints2D.FreezeAll;
            }

            // 2. Start charging particles.
            charge = vfx.PlayCharge(
                player.transform.position
            );

            if (charge != null)
            {
                charge.transform.SetParent(
                    player.transform,
                    true
                );
            }

            float elapsed = 0f;

            // 3. Channel while holding left click.
            while (elapsed < channelDuration)
            {
                if (player == null ||
                    loader.IsTransitioning)
                {
                    yield break;
                }

                // Cancel when left click is released.
                if (!IsHoldingMouse())
                {
                    Debug.Log("Teleport cancelled.");
                    yield break;
                }

                yield return null;

                elapsed += Time.deltaTime;
            }

            // Final validation before teleporting.
            if (player == null ||
                loader.IsTransitioning ||
                !IsHoldingMouse())
            {
                yield break;
            }

            Debug.Log("Teleport channel completed.");

            // 4. Remove charging particles.
            vfx.Cleanup(charge);
            charge = null;

            // Freeze gameplay during departure.
            originalTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            ownsPause = true;

            // 5. Play departure particles.
            departure = vfx.PlayDeparture(
                player.transform.position
            );

            yield return new WaitForSecondsRealtime(
                departureDuration
            );

            if (player == null || loader.IsTransitioning)
                yield break;

            // Restore original player settings before
            // handing control to SceneLoader.
            if (rb != null)
            {
                rb.constraints = originalConstraints;
                rb.linearVelocity = Vector2.zero;
            }

            if (movement != null)
            {
                movement.enabled = wasMovementEnabled;
            }

            Time.timeScale = originalTimeScale;
            ownsPause = false;

            // 6. Teleport to destination.
            destination.Go();

            yield return null;

            while (loader.IsTransitioning)
            {
                yield return null;
            }

            vfx.Cleanup(departure);
            departure = null;

            // 7. Find the player in the destination scene.
            GameObject newPlayer =
                GameObject.FindWithTag("Player");

            if (newPlayer == null)
                yield break;

            // Freeze gameplay during arrival.
            originalTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            ownsPause = true;

            // 8. Play arrival particles.
            arrival = vfx.PlayArrival(
                newPlayer.transform.position
            );

            yield return new WaitForSecondsRealtime(
                arrivalDuration
            );
        }
        finally
        {
            // Clean up particle effects.
            vfx.Cleanup(charge);
            vfx.Cleanup(departure);
            vfx.Cleanup(arrival);

            // Restore physics if channeling was cancelled.
            if (rb != null)
            {
                rb.constraints = originalConstraints;
            }

            // Restore player movement.
            if (movement != null)
            {
                movement.enabled = wasMovementEnabled;
            }

            // Restore gameplay time.
            if (ownsPause)
            {
                Time.timeScale = originalTimeScale;
            }

            isTeleporting = false;
        }
    }

    private bool IsHoldingMouse()
    {
        return Mouse.current != null &&
               Mouse.current.leftButton.isPressed;
    }
}