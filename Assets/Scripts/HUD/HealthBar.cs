using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth _targetHealth;
    [SerializeField] private Image _mainFill;
    [SerializeField] private Image _chipFill;

    [Header("Chip Damage Settings")]
    [SerializeField] private float _chipDelay = 0.35f;
    [SerializeField] private float _chipDuration = 0.4f;
    [SerializeField] private Ease _chipEase = Ease.OutCubic;

    [Header("Heal Settings")]
    [SerializeField] private float _healDuration = 0.25f;

    private Tween _chipTween;
    private Tween _mainTween;

    private void OnEnable()
    {
        Subscribe(_targetHealth);
    }

    private void OnDisable()
    {
        Unsubscribe();
        KillActiveTweens();
    }

    public void Start()
    {
        if (_targetHealth != null)
        {
            // Set initial hp appearance
            float initialRatio = _targetHealth.CurrentHealth / _targetHealth.MaxHealth;
            _mainFill.fillAmount = initialRatio;
            _chipFill.fillAmount = initialRatio;
        }
    }

    /// <summary>
    /// Health bar's smooth fill in/out UI behavior for when hp is modified.
    /// </summary>
    /// <param name="current">Current HP value</param>
    /// <param name="max">Maximum HP value</param>
    private void HandleHealthChanged(float current, float max)
    {
        float targetRatio = Mathf.Clamp01(current / max);
        KillActiveTweens();

        if (targetRatio < _mainFill.fillAmount)     
        {
            // damage
            // snap main bar, afterwards delay and smoothly unfill the chip bar
            _mainFill.fillAmount = targetRatio;
            _chipTween = _chipFill.DOFillAmount(targetRatio, _chipDuration).SetDelay(_chipDelay).SetEase(_chipEase);
        }
        else    
        {
            // healing
            // snap chip bar to target, and smoothly fill the main bar up
            _chipFill.fillAmount = targetRatio;
            _mainTween = _mainFill.DOFillAmount(targetRatio, _healDuration).SetEase(Ease.OutQuad);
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
        _chipTween?.Kill();
        _mainTween?.Kill();
    }
}