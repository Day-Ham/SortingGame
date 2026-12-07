using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Small looping pulse for a UI Image (scale and optional alpha), driven by
/// Update instead of DOTween so it can't be stopped by DOKill/KillAll.
/// Attach it to the Image's GameObject, or assign a target RectTransform.
/// </summary>
public class UIPulse : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private RectTransform target;

    [Header("Pulse")]
    [SerializeField] private float pulseScale = 1.08f;
    [SerializeField] private float duration = 0.8f;
    [SerializeField] private bool useUnscaledTime = true;
    [SerializeField] private bool playOnEnable = true;

    [Header("Alpha (optional)")]
    [SerializeField] private bool pulseAlpha;
    [Range(0f, 1f)]
    [SerializeField] private float minAlpha = 0.65f;

    private Vector3 baseScale;
    private Image image;
    private float baseAlpha;
    private float phase;
    private bool isPulsing;

    private void Awake()
    {
        if (target == null)
            target = GetComponent<RectTransform>();

        if (target != null)
        {
            baseScale = target.localScale;
            image = target.GetComponent<Image>();
        }

        if (image != null)
            baseAlpha = image.color.a;
    }

    private void OnEnable()
    {
        if (playOnEnable)
            Play();
    }

    private void OnDisable()
    {
        Stop();
    }

    private void Update()
    {
        if (!isPulsing || target == null)
            return;

        float delta = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        phase += delta * (Mathf.PI / Mathf.Max(0.01f, duration));

        // 0 at the start, 1 at the peak, back to 0.
        float t = (1f - Mathf.Cos(phase)) * 0.5f;

        target.localScale = baseScale * Mathf.Lerp(1f, pulseScale, t);

        if (pulseAlpha && image != null)
        {
            Color color = image.color;
            color.a = Mathf.Lerp(baseAlpha, minAlpha, t);
            image.color = color;
        }
    }

    public void Play()
    {
        if (target == null)
            return;

        phase = 0f;
        isPulsing = true;

        // Start from the resting state.
        target.localScale = baseScale;
        if (pulseAlpha && image != null)
        {
            Color color = image.color;
            color.a = baseAlpha;
            image.color = color;
        }
    }

    public void Stop()
    {
        isPulsing = false;

        if (target != null)
            target.localScale = baseScale;

        if (image != null)
        {
            Color color = image.color;
            color.a = baseAlpha;
            image.color = color;
        }
    }
}
