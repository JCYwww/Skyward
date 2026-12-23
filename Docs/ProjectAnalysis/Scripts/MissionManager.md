# MissionManager

[Assets/Scripts/Gameplay/Mission/MissionManager.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:1>)

## 角色與配置

Class `MissionManager` 繼承 `MonoBehaviour`；沒有 Interface。所屬：任務／結算。聚合進食與死亡事件、終點、計時、星數與結算摘要。

Awake取得參考，OnEnable/Disable對稱訂閱並取消延遲Invoke。吃滿目標只設完成，是否立即結束看endGameOnFoodGoal；EndGame先寫PlayerPrefs再通知Overlay，可選延遲載入Result。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/Gameplay.unity | 1 | [Assets/Scenes/Gameplay.unity:129670](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:129670>) |
| Assets/Scenes/MainMenu.unity | 1 | [Assets/Scenes/MainMenu.unity:130433](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:130433>) |
| Assets/Scenes/SampleScene.unity | 1 | [Assets/Scenes/SampleScene.unity:55872](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:55872>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `targetFoodCount` | `[SerializeField] private int targetFoodCount = 3;` | 是 | Start、HandleFoodEaten、EndGame、SaveResultAndLoadScene、CalculateStars | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:10>) |
| `useTimeLimit` | `[SerializeField] private bool useTimeLimit = false;` | 是 | Update | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:11>) |
| `timeLimitSeconds` | `[SerializeField] private float timeLimitSeconds = 180f;` | 是 | Update | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:12>) |
| `endGameOnFoodGoal` | `[SerializeField] private bool endGameOnFoodGoal = false; // 若要靠終點結算，建議保持 false` | 是 | HandleFoodEaten | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:13>) |
| `loadResultSceneOnEnd` | `[SerializeField] private bool loadResultSceneOnEnd = true;` | 是 | SaveResultAndLoadScene | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:16](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:16>) |
| `resultSceneName` | `[SerializeField] private string resultSceneName = "Result";` | 是 | SaveResultAndLoadScene、LoadResultSceneNow | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:17>) |
| `loadSceneDelay` | `[SerializeField] private float loadSceneDelay = 0.2f;` | 是 | SaveResultAndLoadScene | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:18>) |
| `currentFoodCount` | `[SerializeField] private int currentFoodCount = 0;` | 是 | Start、HandleFoodEaten、EndGame、SaveResultAndLoadScene、CalculateStars | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:21](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:21>) |
| `visitedZoneCount` | `[SerializeField] private int visitedZoneCount = 0;` | 是 | RegisterZoneVisited | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:22](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:22>) |
| `elapsedTime` | `[SerializeField] private float elapsedTime = 0f;` | 是 | Update | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:23](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:23>) |
| `isMissionCompleted` | `[SerializeField] private bool isMissionCompleted = false;` | 是 | HandleFoodEaten、CompleteAtGoal | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:24](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:24>) |
| `isGameEnded` | `[SerializeField] private bool isGameEnded = false;` | 是 | Update、HandleFoodEaten、RegisterZoneVisited、CompleteAtGoal、HandleStarved、EndGame | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:25](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:25>) |
| `survivalManager` | `[SerializeField] private SurvivalManager survivalManager;` | 是 | Awake、OnEnable、OnDisable、HandleFoodEaten | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:28](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:28>) |
| `birdEat` | `[SerializeField] private BirdEat birdEat;` | 是 | Awake、OnEnable、OnDisable | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:29](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:29>) |
| `ResultReasonKey` | `public const string ResultReasonKey = "Skyward_ResultReason";` | 否 | SaveResultAndLoadScene | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:31](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:31>) |
| `ResultFoodCountKey` | `public const string ResultFoodCountKey = "Skyward_ResultFoodCount";` | 否 | SaveResultAndLoadScene | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:32](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:32>) |
| `ResultTargetFoodKey` | `public const string ResultTargetFoodKey = "Skyward_ResultTargetFood";` | 否 | SaveResultAndLoadScene | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:33](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:33>) |
| `ResultStarsKey` | `public const string ResultStarsKey = "Skyward_ResultStars";` | 否 | SaveResultAndLoadScene | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:34](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:34>) |

## Property、常數與事件

| 宣告 | 資料用途與關係 | 來源 |
|---|---|---|
| `public int CurrentFoodCount => currentFoodCount;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:36](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:36>) |
| `public int TargetFoodCount => targetFoodCount;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:37](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:37>) |
| `public int VisitedZoneCount => visitedZoneCount;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:38](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:38>) |
| `public bool IsMissionCompleted => isMissionCompleted;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:40](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:40>) |
| `public bool IsGameEnded => isGameEnded;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:41](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:41>) |
| `public event Action<int, int> OnFoodMissionUpdated;` | C#同步事件；接收者見相依章節 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:43](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:43>) |
| `public event Action<int> OnZoneVisited;` | C#同步事件；接收者見相依章節 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:44](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:44>) |
| `public event Action OnMissionCompleted;` | C#同步事件；接收者見相依章節 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:45](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:45>) |
| `public event Action<string> OnGameEnded;` | C#同步事件；接收者見相依章節 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:46](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:46>) |

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `private void Awake()` | Inspector為空才搜尋生存／進食元件。 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:48](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:48>) |
| `private void OnEnable()` | 訂閱OnFoodEaten與OnStarved。 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:57](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:57>) |
| `private void OnDisable()` | 取消延遲LoadResultSceneNow並解除兩組訂閱。 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:66](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:66>) |
| `private void Start()` | 發初始食物任務進度。 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:77](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:77>) |
| `private void Update()` | 未結束時計時，可選到期EndGame TimeUp。 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:82](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:82>) |
| `private void HandleFoodEaten(Food food)` | 同步接Food，第二次補飽食、增加點數與通知；達目標設完成，選填立即EndGame。 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:94](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:94>) |
| `public void RegisterZoneVisited(string zoneId)` | 未結束時次數+1，未儲存或去重zoneId。 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:122](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:122>) |
| `public void CompleteAtGoal(string zoneId)` | 標完成、發事件，以ReachGoal結束；食物門檻由Trigger呼叫端決定。 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:131](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:131>) |
| `private void HandleStarved()` | 轉成EndGame Starved。 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:141](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:141>) |
| `public int GetPreviewStars(string reason) => CalculateStars(reason);` | Overlay呼叫，轉交CalculateStars，回傳當局int星數。 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:147](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:147>) |
| `public void EndGame(string reason)` | 防重入、設結束；先保存摘要及排程，再同步發OnGameEnded。 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:149](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:149>) |
| `private void SaveResultAndLoadScene(string reason)` | 算星、寫四項PlayerPrefs並Save；依布林及名稱決定立即／Invoke延遲換Result。 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:161](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:161>) |
| `private int CalculateStars(string reason)` | 成功原因才算星；達標3、比率>=0.66為2，否則1；失敗0。 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:181](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:181>) |
| `private void LoadResultSceneNow()` | Invoke到期呼叫SceneManager.LoadScene(resultSceneName)。 | [Assets/Scripts/Gameplay/Mission/MissionManager.cs:193](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:193>) |

## 代表性程式碼

目的與位置：Awake取得參考，OnEnable/Disable對稱訂閱並取消延遲Invoke。吃滿目標只設完成，是否立即結束看endGameOnFoodGoal；EndGame先寫PlayerPrefs再通知Overlay，可選延遲載入Result。

[Assets/Scripts/Gameplay/Mission/MissionManager.cs:149](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:149>)（第149～178行）。

```csharp
    public void EndGame(string reason)
    {
        if (isGameEnded) return;

        isGameEnded = true;
        Debug.Log($"遊戲結束，原因：{reason}，收集食物：{currentFoodCount}/{targetFoodCount}");

        // 先算星並寫入 PlayerPrefs，再通知 Overlay，避免讀到上一局舊值
        SaveResultAndLoadScene(reason);
        OnGameEnded?.Invoke(reason);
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
        if (loadSceneDelay <= 0f)
            SceneManager.LoadScene(resultSceneName);
        else
            Invoke(nameof(LoadResultSceneNow), loadSceneDelay);
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

Awake取得參考，OnEnable/Disable對稱訂閱並取消延遲Invoke。吃滿目標只設完成，是否立即結束看endGameOnFoodGoal；EndGame先寫PlayerPrefs再通知Overlay，可選延遲載入Result。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
