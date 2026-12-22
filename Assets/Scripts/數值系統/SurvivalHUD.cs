using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SurvivalHUD : MonoBehaviour
{
    [Header("資料來源")]
    [SerializeField] private SurvivalManager survivalManager;

    [Header("UI 進度條（拖入各 Bar 底下負責填滿的 Image）")]
    [SerializeField] private Image healthFill;     // 對應 Health Bar（生存值）
    [SerializeField] private Image hydrationFill;  // 對應 Well-fed（缺水值）
    [SerializeField] private Image hungerFill;     // 對應 Physical strength（飢餓值）

    [Header("平滑過渡")]
    [SerializeField] private bool smoothLerp = true;
    [SerializeField] private float lerpSpeed = 10f;

    private float _targetHealth = 1f;
    private float _targetHydration = 1f;
    private float _targetHunger = 1f;

    private void Awake()
    {
        if (survivalManager == null)
            survivalManager = FindFirstObjectByType<SurvivalManager>();
    }

    private void OnEnable()
    {
        if (survivalManager == null) return;

        survivalManager.OnHealthChanged += HandleHealthChanged;
        survivalManager.OnHydrationChanged += HandleHydrationChanged;
        survivalManager.OnHungerChanged += HandleHungerChanged;

        SyncImmediate();
    }

    private void OnDisable()
    {
        if (survivalManager == null) return;

        survivalManager.OnHealthChanged -= HandleHealthChanged;
        survivalManager.OnHydrationChanged -= HandleHydrationChanged;
        survivalManager.OnHungerChanged -= HandleHungerChanged;
    }

    private void Update()
    {
        if (!smoothLerp) return;

        UpdateFill(healthFill, _targetHealth);
        UpdateFill(hydrationFill, _targetHydration);
        UpdateFill(hungerFill, _targetHunger);
    }

    private void HandleHealthChanged(float current, float max)
    {
        _targetHealth = max > 0f ? Mathf.Clamp01(current / max) : 0f;
        if (!smoothLerp && healthFill != null) healthFill.fillAmount = _targetHealth;
    }

    private void HandleHydrationChanged(float current, float max)
    {
        _targetHydration = max > 0f ? Mathf.Clamp01(current / max) : 0f;
        if (!smoothLerp && hydrationFill != null) hydrationFill.fillAmount = _targetHydration;
    }

    private void HandleHungerChanged(float current, float max)
    {
        _targetHunger = max > 0f ? Mathf.Clamp01(current / max) : 0f;
        if (!smoothLerp && hungerFill != null) hungerFill.fillAmount = _targetHunger;
    }

    private void SyncImmediate()
    {
        _targetHealth = Mathf.Clamp01(survivalManager.HealthNormalized);
        _targetHydration = Mathf.Clamp01(survivalManager.HydrationNormalized);
        _targetHunger = Mathf.Clamp01(survivalManager.HungerNormalized);

        if (healthFill != null) healthFill.fillAmount = _targetHealth;
        if (hydrationFill != null) hydrationFill.fillAmount = _targetHydration;
        if (hungerFill != null) hungerFill.fillAmount = _targetHunger;
    }

    private void UpdateFill(Image img, float target)
    {
        if (img == null) return;
        img.fillAmount = Mathf.Lerp(img.fillAmount, target, Time.deltaTime * lerpSpeed);
    }
}