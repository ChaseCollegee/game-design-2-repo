
using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName = "Abilities/Dash")]
public class DashArtifact : AbilityDefinition
{
    [Header("Dash Settings")]
    public float force = 20f;

    [Header("Particle Effects")]
    public ParticleSystem dustPrefab;
    public ParticleSystem dashEffectPrefab;

    [Header("After Image Settings")]
    public float afterImageDuration = 0.25f;
    public float afterImageInterval = 0.04f;
    public float afterImageFadeTime = 0.3f;
    public Color afterImageColor = new Color(0.3f, 0.8f, 1f, 0.6f);

    public override void Activate(AbilityContext ctx)
    {
        if (!ctx.Caster.TryGetComponent(out Rigidbody2D rb))
        {
            Debug.LogError("Rigidbody2D not found!");
            return;
        }

        // Apply dash impulse
        Vector2 direction = ctx.AimDirection.normalized;
        rb.AddForce(direction * force, ForceMode2D.Impulse);

        // Spawn dust
        if (dustPrefab != null)
        {
            ParticleSystem dust = Instantiate(
                dustPrefab,
                ctx.Caster.transform.position,
                Quaternion.identity
            );

            dust.Play();
        }

        // Spawn dash burst
        if (dashEffectPrefab != null)
        {
            ParticleSystem effect = Instantiate(
                dashEffectPrefab,
                ctx.Caster.transform.position,
                Quaternion.identity
            );

            effect.Play();
        }

        // Start after-images
        SpriteRenderer sr =
            ctx.Caster.GetComponentInChildren<SpriteRenderer>();

        if (sr != null && ctx.Runner != null)
        {
            ctx.Runner.StartCoroutine(AfterImageRoutine(sr, ctx.Runner));
        }
    }

    private IEnumerator AfterImageRoutine(
        SpriteRenderer sr,
        MonoBehaviour runner)
    {
        float elapsed = 0f;
        float interval = Mathf.Max(0.01f, afterImageInterval);

        while (elapsed < afterImageDuration)
        {
            if (sr == null)
                yield break;

            CreateAfterImage(sr, runner);

            elapsed += interval;
            yield return new WaitForSeconds(interval);
        }
    }

    private void CreateAfterImage(SpriteRenderer original, MonoBehaviour runner)
    {
        GameObject ghost = new GameObject("Dash AfterImage");

        ghost.transform.position = original.transform.position;
        ghost.transform.rotation = original.transform.rotation;
        ghost.transform.localScale = original.transform.lossyScale;

        SpriteRenderer ghostRenderer =
            ghost.AddComponent<SpriteRenderer>();

        ghostRenderer.sprite = original.sprite;
        ghostRenderer.color = afterImageColor;
        ghostRenderer.flipX = original.flipX;
        ghostRenderer.flipY = original.flipY;
        ghostRenderer.sortingLayerID = original.sortingLayerID;
        ghostRenderer.sortingOrder = original.sortingOrder - 1;

        runner.StartCoroutine(FadeAfterImage(ghostRenderer));
    }

    private IEnumerator FadeAfterImage(SpriteRenderer ghost)
    {
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, afterImageFadeTime);
        Color startColor = ghost.color;

        while (elapsed < duration)
        {
            if (ghost == null)
                yield break;

            elapsed += Time.deltaTime;

            Color color = ghost.color;
            color.a = Mathf.Lerp(
                startColor.a,
                0f,
                Mathf.Clamp01(elapsed / duration)
            );
            ghost.color = color;

            yield return null;
        }

        if (ghost != null)
            Destroy(ghost.gameObject);
    }
}
