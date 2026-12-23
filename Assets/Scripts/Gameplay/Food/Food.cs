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

    public bool IsAvailable { get; private set; } = true;

    public bool TryConsume()
    {
        if (!IsAvailable) return false;
        IsAvailable = false;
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
