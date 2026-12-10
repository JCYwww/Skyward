using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class MissionManager : MonoBehaviour
{
    [Header("任務目標設定")]
    [SerializeField] private int targetFoodCount = 3;
    [SerializeField] private bool useTimeLimit = false;
    [SerializeField] private float timeLimitSeconds = 180f;

    [Header("目前進度")]
    [SerializeField] private int currentFoodCount = 0;
    [SerializeField] private int visitedZoneCount = 0;
    [SerializeField] private float elapsedTime = 0f;
    [SerializeField] private bool isMissionCompleted = false;
    [SerializeField] private bool isGameEnded = false;

    [Header("關聯元件")]
    [SerializeField] private SurvivalManager survivalManager;
    [SerializeField] private BirdEat birdEat;

    public int CurrentFoodCount => currentFoodCount;
    public int TargetFoodCount => targetFoodCount;
    public int VisitedZoneCount => visitedZoneCount;
    public float RemainingTime => Mathf.Max(0f, timeLimitSeconds - elapsedTime);
    public bool IsMissionCompleted => isMissionCompleted;
    public bool IsGameEnded => isGameEnded;

    public event Action<int, int> OnFoodMissionUpdated;
    public event Action<int> OnZoneVisited;
    public event Action OnMissionCompleted;
    public event Action<string> OnGameEnded; // 參數為結束原因，例如 "MissionComplete" 或 "Starved" / "TimeUp"

    private void Awake()
    {
        if (survivalManager == null)
            survivalManager = FindFirstObjectByType<SurvivalManager>();

        if (birdEat == null)
            birdEat = FindFirstObjectByType<BirdEat>();
    }

    private void OnEnable()
    {
        if (birdEat != null)
            birdEat.OnFoodEaten += HandleFoodEaten;

        if (survivalManager != null)
            survivalManager.OnStarved += HandleStarved;
    }

    private void OnDisable()
    {
        if (birdEat != null)
            birdEat.OnFoodEaten -= HandleFoodEaten;

        if (survivalManager != null)
            survivalManager.OnStarved -= HandleStarved;
    }

    private void Start()
    {
        OnFoodMissionUpdated?.Invoke(currentFoodCount, targetFoodCount);
    }

    private void Update()
    {
        if (isGameEnded) return;

        elapsedTime += Time.deltaTime;

        if (useTimeLimit && elapsedTime >= timeLimitSeconds)
        {
            EndGame("TimeUp");
        }
    }

    private void HandleFoodEaten(Food food)
    {
        if (isGameEnded || food == null) return;
    
        // 若食物有飽食度回復值，且 survivalManager 存在，順便幫玩家加飽食度
        // （假設 Food 腳本上有 HungerRestore 屬性或欄位；若暫時沒有，可先寫固定值例如 20f）
        if (survivalManager != null)
        {
            survivalManager.RestoreHunger(20f);
        }
    
        currentFoodCount += Mathf.Max(1, food.MissionCountValue);
        Debug.Log($"[任務進度] 收集食物: {currentFoodCount}/{targetFoodCount}");
        OnFoodMissionUpdated?.Invoke(currentFoodCount, targetFoodCount);
    
        if (!isMissionCompleted && currentFoodCount >= targetFoodCount)
        {
            isMissionCompleted = true;
            Debug.Log("[任務測試] 任務完成 -> 達成條件觸發！");
            OnMissionCompleted?.Invoke();
            EndGame("MissionComplete");
        }
    }

    // 給探索標點或任務觸發區呼叫
    public void RegisterZoneVisited(string zoneId)
    {
        if (isGameEnded) return;

        visitedZoneCount++;
        OnZoneVisited?.Invoke(visitedZoneCount);
    }

    private void HandleStarved()
    {
        if (isGameEnded) return;
        EndGame("Starved");
    }

    public void EndGame(string reason)
    {
        if (isGameEnded) return;

        isGameEnded = true;
        Debug.Log($"遊戲結束，原因：{reason}，收集食物：{currentFoodCount}/{targetFoodCount}");
        OnGameEnded?.Invoke(reason);
    }
}
