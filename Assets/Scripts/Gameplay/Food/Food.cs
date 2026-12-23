using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Food : MonoBehaviour
{
    [Header("食物數值")]
    [SerializeField] private string foodId = "Seed";
    [SerializeField] private float hungerRestore = 20f;
    [SerializeField] private int missionCountValue = 1;
    [SerializeField] private float respawnDelay = 8f;

    [Header("食物位置光圈（世界單位）")]
    [SerializeField] private bool showLocationHalo = true;
    [SerializeField, Min(0.05f)] private float haloRadius = 0.65f;
    [SerializeField, Min(0.005f)] private float haloWidth = 0.05f;
    [SerializeField, Min(0.01f)] private float haloHeight = 0.08f;
    [SerializeField] private Color haloColor = new Color(1f, 0.75f, 0.15f, 0.85f);
    [SerializeField, Min(0f)] private float haloPulseSpeed = 0.8f;
    private FoodHalo _halo;

    private void Awake()
    {
        if (!showLocationHalo) return;
        _halo = GetComponent<FoodHalo>();
        if (_halo == null) _halo = gameObject.AddComponent<FoodHalo>();
        _halo.Configure(this, haloRadius, haloWidth, haloHeight, haloColor, haloPulseSpeed);
    }

    private void OnEnable() { if (_halo != null) _halo.SetVisible(IsAvailable); }
    private void OnDisable() { if (_halo != null) _halo.SetVisible(false); }

    public bool IsAvailable { get; private set; } = true;

    public bool TryConsume()
    {
        if (!IsAvailable) return false;
        IsAvailable = false;
        if (_halo != null) _halo.SetVisible(false);
        ConsumeInternal();
        return true;
    }

    public string FoodId => foodId;
    public float HungerRestore => hungerRestore;
    public int MissionCountValue => missionCountValue;

    public void Consume() => TryConsume();

    private void ConsumeInternal()
    {
        if (respawnDelay > 0f)
        {
            StartCoroutine(RespawnRoutine());
        }
        else
        {
            Destroy(gameObject);
        }
        Debug.Log($"[食物] 消耗 {foodId} (+{hungerRestore} 飽食度, +{missionCountValue} 任務進度)");
    }

    private System.Collections.IEnumerator RespawnRoutine()
    {
        SetFoodActive(false);
        yield return new WaitForSeconds(respawnDelay);
        IsAvailable = true;
        SetFoodActive(true);
        if (_halo != null) _halo.SetVisible(true);
    }

    private void SetFoodActive(bool active)
    {
        foreach (var rend in GetComponentsInChildren<Renderer>())
        {
            rend.enabled = active;
        }
        foreach (var col in GetComponentsInChildren<Collider>())
        {
            col.enabled = active;
        }
    }
}
