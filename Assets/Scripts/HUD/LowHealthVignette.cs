using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class LowHealthVignette : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth _targetHealth;
    [SerializeField] private Image _vignetteImage;

    [Header("Pulse Settings")]
    [SerializeField, Range(0f, 1f)] private float _lowHealthThreshold = 0.25f;
    [SerializeField, Range(0f, 1f)] private float _minAlpha = 0.15f;
    [SerializeField, Range(0f, 1f)] private float _maxAlpha = 0.45f;
    [SerializeField] private float _pulseDuration = 0.6f;
    [SerializeField] private float _fadeOutDuration = 0.3f;

    private Tween _vignetteTween;
    private bool _isLowHealth;

    private void OnEnable()
    {
        Subscribe(_targetHealth);
    }

    private void OnDisable()
    {
        Unsubscribe();
        KillActiveTweens();
    }

    private void Start()
    {
        SetAlpha(0f);

        if (_targetHealth != null)
        {
            HandleHealthChanged(_targetHealth.CurrentHealth, _targetHealth.MaxHealth);
        }
    }

    /// <summary>
    /// Observer pattern: Subscribes the UI's HandleHealthChanged behavior to the PlayerHealth.cs script.
    /// </summary>
    /// <param name="playerHealth">PlayerHealth reference</param>
    private void Subscribe(PlayerHealth playerHealth)
    {
        if (_targetHealth != null)
        {
            playerHealth.OnHealthChanged += HandleHealthChanged;
        }
    }
    private void Unsubscribe()
    {
        if (_targetHealth != null)
        {
            _targetHealth.OnHealthChanged -= HandleHealthChanged;
        }
    }
    private void KillActiveTweens()
    {
        _vignetteTween?.Kill();
    }

    /// <summary>
    /// Calculates if the vignette should start pulsing or fade out based on current health.
    /// </summary>
    /// <param name="current">Current HP value.</param>
    /// <param name="max">Maximum HP value.</param>
    private void HandleHealthChanged(float current, float max)
    {
        float healthRatio = Mathf.Clamp01(current / max);
        bool shouldPulse = healthRatio > 0f && healthRatio <= _lowHealthThreshold;

        // Return if we're pulsing alrdy
        if (shouldPulse == _isLowHealth) return;
        _isLowHealth = shouldPulse;

        _vignetteTween?.Kill();

        if (_isLowHealth)
        {
            StartPulse();
        }
        else
        {
            _vignetteTween = _vignetteImage.DOFade(0f, _fadeOutDuration).SetEase(Ease.OutQuad);
        }
    }

    private void StartPulse()
    {
        _vignetteTween = _vignetteImage.DOFade(_maxAlpha, _pulseDuration * 0.5f)
            .SetEase(Ease.OutQuad)
            .OnComplete(LoopPulse);
    }

    private void LoopPulse()
    {
        _vignetteTween = _vignetteImage.DOFade(_minAlpha, _pulseDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }

    private void SetAlpha(float alpha)
    {
        Color color = _vignetteImage.color;
        color.a = alpha;
        _vignetteImage.color = color;
    }
}