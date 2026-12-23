using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MissionManager : MonoBehaviour
{
    [Header("任務目標設定")]
    [SerializeField] private int targetFoodCount = 3;
    [SerializeField] private bool useTimeLimit = false;
    [SerializeField] private float timeLimitSeconds = 180f;
    [SerializeField] private bool endGameOnFoodGoal = false; // 若要靠終點結算，建議保持 false

    [Header("結算場景設定")]
    [SerializeField] private bool loadResultSceneOnEnd = true;
    [SerializeField] private string resultSceneName = "Result";
    [SerializeField] private float loadSceneDelay = 0.2f;

    [Header("目前進度")]
    [SerializeField] private int currentFoodCount = 0;
    [SerializeField] private int visitedZoneCount = 0;
    [SerializeField] private float elapsedTime = 0f;
    [SerializeField] private bool isMissionCompleted = false;
    [SerializeField] private bool isGameEnded = false;

    [Header("關聯元件")]
    [SerializeField] private SurvivalManager survivalManager;
    [SerializeField] private BirdEat birdEat;

    public const string ResultReasonKey = "Skyward_ResultReason";
    public const string ResultFoodCountKey = "Skyward_ResultFoodCount";
    public const string ResultTargetFoodKey = "Skyward_ResultTargetFood";
    public const string ResultStarsKey = "Skyward_ResultStars";

    public int CurrentFoodCount => currentFoodCount;
    public int TargetFoodCount => targetFoodCount;
    public int VisitedZoneCount => visitedZoneCount;
    public float RemainingTime => Mathf.Max(0f, timeLimitSeconds - elapsedTime);
    public bool IsMissionCompleted => isMissionCompleted;
    public bool IsGameEnded => isGameEnded;

    // Each line on the mission panel has its own completion condition.
    public bool IsFoodTaskCompleted => currentFoodCount >= targetFoodCount;
    public bool HasReachedGoal { get; private set; }
    public bool HasBuildingCollisionDamage { get; private set; }
    public bool IsAvoidBuildingsTaskCompleted => HasReachedGoal && !HasBuildingCollisionDamage;
    public event Action OnTaskStatusChanged;

    public event Action<int, int> OnFoodMissionUpdated;
    public event Action<int> OnZoneVisited;
    public event Action OnMissionCompleted;
    public event Action<string> OnGameEnded; // "MissionComplete" / "ReachGoal" / "Starved" / "TimeUp"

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
        {
            survivalManager.OnStarved += HandleStarved;
            survivalManager.OnDamageTaken += HandleDamageTaken;
        }
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(LoadResultSceneNow));

        if (birdEat != null)
            birdEat.OnFoodEaten -= HandleFoodEaten;

        if (survivalManager != null)
        {
            survivalManager.OnStarved -= HandleStarved;
            survivalManager.OnDamageTaken -= HandleDamageTaken;
        }
    }

    private void Start()
    {
        OnFoodMissionUpdated?.Invoke(currentFoodCount, targetFoodCount);
        OnTaskStatusChanged?.Invoke();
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


        currentFoodCount += Mathf.Max(1, food.MissionCountValue) * (survivalManager != null ? survivalManager.MissionCountMultiplier : 1);
        Debug.Log($"[任務進度] 收集食物: {currentFoodCount}/{targetFoodCount}");
        OnFoodMissionUpdated?.Invoke(currentFoodCount, targetFoodCount);
        OnTaskStatusChanged?.Invoke();

        if (!isMissionCompleted && currentFoodCount >= targetFoodCount)
        {
            isMissionCompleted = true;
            Debug.Log("[任務測試] 任務完成 -> 達成收集條件！");
            OnMissionCompleted?.Invoke();

            if (endGameOnFoodGoal)
            {
                EndGame("MissionComplete");
            }
        }
    }

    // 給探索標點或任務觸發區呼叫
    public void RegisterZoneVisited(string zoneId)
    {
        if (isGameEnded) return;

        visitedZoneCount++;
        OnZoneVisited?.Invoke(visitedZoneCount);
    }

    // 給終點 MissionTrigger 呼叫
    public void CompleteAtGoal(string zoneId)
    {
        if (isGameEnded) return;

        HasReachedGoal = true;
        isMissionCompleted = true;
        OnTaskStatusChanged?.Invoke();
        Debug.Log($"[任務結算] 抵達終點區域：{zoneId}");
        OnMissionCompleted?.Invoke();
        EndGame("ReachGoal");
    }

    private void HandleDamageTaken(float amount, string reason)
    {
        if (isGameEnded || reason != "Collision" || amount <= 0f) return;
        HasBuildingCollisionDamage = true;
        OnTaskStatusChanged?.Invoke();
    }

    private void HandleStarved()
    {
        if (isGameEnded) return;
        EndGame(survivalManager != null ? survivalManager.DeathReason : "Starved");
    }

    public int GetPreviewStars(string reason) => CalculateStars(reason);

    public void EndGame(string reason)
    {
        if (isGameEnded) return;

        isGameEnded = true;
        Debug.Log($"遊戲結束，原因：{reason}，收集食物：{currentFoodCount}/{targetFoodCount}");

        // 先算星並寫入 PlayerPrefs，再通知 Overlay，避免讀到上一局舊值
        StopGameplay();
        SaveResultAndLoadScene(reason);
        OnGameEnded?.Invoke(reason);
    }

    public static void ClearResult()
    {
        foreach (string key in new[] { ResultReasonKey, ResultFoodCountKey, ResultTargetFoodKey, ResultStarsKey })
            PlayerPrefs.DeleteKey(key);
        PlayerPrefs.Save();
    }

    private void StopGameplay()
    {
        foreach (var component in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
        {
            if (component.gameObject.scene != gameObject.scene) continue;
            if (component is BirdController || component is BirdEat || component is SurvivalManager || component is FoodSpawner || component is EatPromptUI)
                component.enabled = false;
        }
        if (survivalManager != null && survivalManager.TryGetComponent<Rigidbody>(out var body))
        {
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true;
        }
    }

    private void SaveResultAndLoadScene(string reason)
    {
        int stars = CalculateStars(reason);
        Debug.Log($"[StarDebug] reason={reason}, food={currentFoodCount}/{targetFoodCount}, stars={stars}, instance={GetInstanceID()}");

        PlayerPrefs.SetString(ResultReasonKey, reason);
        PlayerPrefs.SetInt(ResultFoodCountKey, currentFoodCount);
        PlayerPrefs.SetInt(ResultTargetFoodKey, targetFoodCount);
        PlayerPrefs.SetInt(ResultStarsKey, stars);
        PlayerPrefs.Save();

        if (!loadResultSceneOnEnd || string.IsNullOrEmpty(resultSceneName)) return;

        Time.timeScale = 1f;
        Invoke(nameof(LoadResultSceneNow), Mathf.Max(0.01f, loadSceneDelay));
    }

    private int CalculateStars(string reason)
    {
        bool isPass = reason == "MissionComplete" || reason == "ReachGoal";
        if (!isPass) return 0;

        float health = survivalManager != null ? survivalManager.HealthNormalized : 1f;
        if (health >= 0.66f) return 3;
        if (health >= 0.33f) return 2;
        return 1;
    }

    private void LoadResultSceneNow()
    {
        SceneManager.LoadScene(resultSceneName);
    }
}
