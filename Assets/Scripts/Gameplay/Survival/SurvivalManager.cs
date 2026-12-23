using System;
using UnityEngine;

public class SurvivalManager : MonoBehaviour
{
    [Header("生存值（Health Bar）")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;

    [Header("缺水值（Well-fed）")]
    [SerializeField] private float maxHydration = 100f;
    [SerializeField] private float currentHydration = 100f;
    [SerializeField] private float hydrationDrainPerSecond = 100f / 180f;

    [Header("飢餓／飽食度（Physical strength）")]
    [SerializeField] private float maxHunger = 100f;
    [SerializeField] private float currentHunger = 100f;
    [SerializeField] private float hungerDrainPerSecond = 100f / 180f;

    [Header("缺水／飢餓扣血速率")]
    [SerializeField] private float starvationDamagePerSecond = 5f;
    [SerializeField] private float dehydrationDamagePerSecond = 5f;

    [Header("鳥種設定（選填）")]
    [SerializeField] private BirdSpeciesData speciesData;

    [Header("狀態")]
    [SerializeField] private bool isAlive = true;
    [SerializeField] private float survivalTime;

    public string DeathReason { get; private set; } = "Starved";
    public float EatRestoreMultiplier => speciesData != null ? speciesData.eatRestoreMultiplier : 1f;
    public int MissionCountMultiplier => speciesData != null ? speciesData.missionCountMultiplier : 1;
    private float _hungerMultiplier = 1f, _hydrationMultiplier = 1f;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public float HealthNormalized => maxHealth > 0f ? currentHealth / maxHealth : 0f;

    public float CurrentHydration => currentHydration;
    public float MaxHydration => maxHydration;
    public float HydrationNormalized => maxHydration > 0f ? currentHydration / maxHydration : 0f;

    public float CurrentHunger => currentHunger;
    public float MaxHunger => maxHunger;
    public float HungerNormalized => maxHunger > 0f ? currentHunger / maxHunger : 0f;

    public float SurvivalTime => survivalTime;
    public bool IsAlive => isAlive;

    public event Action<float, float> OnHealthChanged;
    public event Action<float, float> OnHydrationChanged;
    public event Action<float, float> OnHungerChanged;
    public event Action OnStarved;
    public event Action<float, string> OnDamageTaken;

    private void Start()
    {
        if (speciesData != null)
        {
            ApplySpeciesData(speciesData, true);
        }

        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        currentHydration = Mathf.Clamp(currentHydration, 0f, maxHydration);
        currentHunger = Mathf.Clamp(currentHunger, 0f, maxHunger);

        NotifyAll();
    }

    private void Update()
    {
        if (!isAlive) return;

        survivalTime += Time.deltaTime;

        DrainHydration(hydrationDrainPerSecond * _hydrationMultiplier * Time.deltaTime);
        DrainHunger(hungerDrainPerSecond * _hungerMultiplier * Time.deltaTime);

        if (currentHunger <= 0f)
        {
            DamageHealth(starvationDamagePerSecond * Time.deltaTime, "Starved");
        }

        if (currentHydration <= 0f)
        {
            DamageHealth(dehydrationDamagePerSecond * Time.deltaTime, "Dehydrated");
        }
    }

    public void DamageHealth(float amount, string reason = "Collision")
    {
        if (!isAlive || amount <= 0f) return;

        float previousHealth = currentHealth;
        currentHealth = Mathf.Max(0f, currentHealth - amount);
        OnDamageTaken?.Invoke(previousHealth - currentHealth, reason);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0f)
        {
            DeathReason = reason;
            isAlive = false;
            OnStarved?.Invoke();
        }
    }

    public void RestoreHealth(float amount)
    {
        if (!isAlive || amount <= 0f) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void DrainHydration(float amount)
    {
        if (!isAlive || amount <= 0f) return;

        currentHydration = Mathf.Max(0f, currentHydration - amount);
        OnHydrationChanged?.Invoke(currentHydration, maxHydration);
    }

    public void RestoreHydration(float amount)
    {
        if (!isAlive || amount <= 0f) return;

        currentHydration = Mathf.Min(maxHydration, currentHydration + amount);
        OnHydrationChanged?.Invoke(currentHydration, maxHydration);
    }

    public void DrainHunger(float amount)
    {
        if (!isAlive || amount <= 0f) return;

        currentHunger = Mathf.Max(0f, currentHunger - amount);
        OnHungerChanged?.Invoke(currentHunger, maxHunger);
    }

    public void RestoreHunger(float amount)
    {
        if (!isAlive || amount <= 0f) return;

        currentHunger = Mathf.Min(maxHunger, currentHunger + amount);
        OnHungerChanged?.Invoke(currentHunger, maxHunger);
    }

    public void SetHungerDrainMultiplier(float multiplier)
    {
        _hungerMultiplier = Mathf.Max(0f, multiplier);
    }

    public void SetHydrationDrainMultiplier(float multiplier)
    {
        _hydrationMultiplier = Mathf.Max(0f, multiplier);
    }

    public void ApplySpeciesData(BirdSpeciesData data, bool resetStats = true)
    {
        if (data == null) return;

        speciesData = data;
        maxHunger = data.maxHunger;
        hungerDrainPerSecond = data.hungerDrainPerSecond;

        if (resetStats)
        {
            currentHunger = maxHunger;
            currentHydration = maxHydration;
            currentHealth = maxHealth;
        }
        currentHunger = Mathf.Clamp(currentHunger, 0f, maxHunger);
        NotifyAll();
    }

    private void NotifyAll()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnHydrationChanged?.Invoke(currentHydration, maxHydration);
        OnHungerChanged?.Invoke(currentHunger, maxHunger);
    }
}
