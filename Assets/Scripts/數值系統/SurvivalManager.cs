using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class SurvivalManager : MonoBehaviour
{
    [Header("飽食度設定")]
    [SerializeField] private float maxHunger = 100f;
    [SerializeField] private float currentHunger = 100f;
    [SerializeField] private float hungerDrainPerSecond = 1.5f;

    [Header("狀態")]
    [SerializeField] private bool isAlive = true;
    [SerializeField] private float survivalTime;

    public float CurrentHunger => currentHunger;
    public float MaxHunger => maxHunger;
    public float HungerNormalized => maxHunger > 0f ? currentHunger / maxHunger : 0f;
    public float SurvivalTime => survivalTime;
    public bool IsAlive => isAlive;

    public event Action<float, float> OnHungerChanged;
    public event Action OnStarved;

    private void Start()
    {
        currentHunger = Mathf.Clamp(currentHunger, 0f, maxHunger);
        OnHungerChanged?.Invoke(currentHunger, maxHunger);

        if (speciesData != null)
        {
            ApplySpeciesData(speciesData, true);
        }
    }

    private void Update()
    {
        if (!isAlive) return;

        survivalTime += Time.deltaTime;
        DrainHunger(hungerDrainPerSecond * Time.deltaTime);
    }

    public void DrainHunger(float amount)
    {
        if (!isAlive || amount <= 0f) return;

        currentHunger = Mathf.Max(0f, currentHunger - amount);
        OnHungerChanged?.Invoke(currentHunger, maxHunger);

        if (currentHunger <= 0f)
        {
            isAlive = false;
            Debug.Log("[生存測試] 飽食度歸零 -> 觸發 OnStarved（生存失敗）");
            OnStarved?.Invoke();
        }
    }

    public void RestoreHunger(float amount)
    {
        if (!isAlive || amount <= 0f) return;
    
        currentHunger = Mathf.Min(maxHunger, currentHunger + amount);
        Debug.Log($"[生存] 吃到食物恢復 +{amount:F0}，目前飽食度: {currentHunger:F0}/{maxHunger:F0}");
        OnHungerChanged?.Invoke(currentHunger, maxHunger);
    }

    public void SetDrainMultiplier(float multiplier)
    {
        hungerDrainPerSecond = Mathf.Max(0f, hungerDrainPerSecond * multiplier);
    }

    [Header("鳥種設定（選填）")]
    [SerializeField] private BirdSpeciesData speciesData;
    
    public void ApplySpeciesData(BirdSpeciesData data, bool resetHunger = true)
    {
        if (data == null) return;
        speciesData = data;
        maxHunger = data.maxHunger;
        hungerDrainPerSecond = data.hungerDrainPerSecond;
    
        if (resetHunger)
            currentHunger = maxHunger;
    }
}
