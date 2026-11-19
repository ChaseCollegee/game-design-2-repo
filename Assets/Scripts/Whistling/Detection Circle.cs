using System;
using DG.Tweening;
using UnityEngine;

public class DetectionCircle : MonoBehaviour
{
    [SerializeField] SpriteRenderer sprite;
    [SerializeField] float pulseScale = 1.2f;
    [SerializeField] float pulseTime = 0.4f;   // one grow (or one shrink)
    [SerializeField] int loops = 1;
    [SerializeField] float fadeTime = 0.25f;
    [Range(0, 1)]
    [SerializeField] float alpha = 1f;

    Vector3 baseScale;
    Transform target;
    Sequence seq;
    Action<DetectionCircle> onFinished;

    void Awake() => baseScale = transform.localScale;

    public void Play(Transform followTarget, float lifetime, Action<DetectionCircle> finished)
    {
        target = followTarget;
        onFinished = finished;

        transform.position = target.position;
        transform.localScale = baseScale;
        var c = sprite.color; c.a = alpha; sprite.color = c;

        seq?.Kill();

        // int loops = Mathf.Max(1, Mathf.RoundToInt(lifetime / pulseTime));
        // if (loops % 2 != 0) loops++; // even count so it ends back at base size

        seq = DOTween.Sequence()
            .Append(transform.DOScale(baseScale * pulseScale, pulseTime)
                .SetEase(Ease.InOutSine)
                .SetLoops(loops, LoopType.Yoyo))
            .Append(sprite.DOFade(0f, fadeTime))
            .OnComplete(Finish)
            .SetLink(gameObject); // auto-kill if this object is destroyed
    }

    void LateUpdate()
    {
        if (target == null) { Finish(); return; } // target died mid-pulse
        transform.position = target.position;
    }

    void Finish()
    {
        seq?.Kill();
        target = null;
        var cb = onFinished;
        onFinished = null;
        cb?.Invoke(this);
        gameObject.SetActive(false);
    }
}