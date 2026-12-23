# MissionManager

來源：[Assets/Scripts/數值系統/MissionManager.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:1>)。Class `MissionManager` 繼承 `MonoBehaviour`；未實作 Interface。

## 目的與系統位置

所屬：任務與結束狀態。聚合吃食物與餓死事件，管理任務計數、時間與結束原因。名稱為 Manager 但沒有 Singleton 實作。

相依：Inspector SurvivalManager、BirdEat；Food；被 MissionTrigger 呼叫。

## 實際掛載／資料實例

- `MissionManager`，fileID `853966585`，[Assets/Scenes/SampleScene.unity:55622](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:55622>)。

完整序列化值見 [場景證據](../Evidence_Inventory.md)。

## 資料如何使用

目標、限時、目前進度與狀態都是 private SerializeField。SampleScene 目標 3、限時停用；RemainingTime 即使不限時也會計算倒數值。OnFoodMissionUpdated、OnZoneVisited、OnMissionCompleted、OnGameEnded 都是 C# event，不是 Inspector UnityEvent。

### Field 宣告表

Inspector 欄的「是」表示 public 或 [SerializeField] 的可序列化欄位；private 執行期快取不是 Inspector 設定。表格的來源行號可查看宣告；用途段與 Method 表說明讀寫者。

| 名稱 | 型別 | 存取／修飾 | Inspector | 儲存內容與資料來源 | 宣告 |
|---|---|---|---|---|---|
| `targetFoodCount` | `int` | private  | 是 | 食物任務完成門檻 | [Assets/Scripts/數值系統/MissionManager.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:9>) |
| `useTimeLimit` | `bool` | private  | 是 | 是否檢查限時 | [Assets/Scripts/數值系統/MissionManager.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:10>) |
| `timeLimitSeconds` | `float` | private  | 是 | 時間上限秒數 | [Assets/Scripts/數值系統/MissionManager.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:11>) |
| `currentFoodCount` | `int` | private  | 是 | 目前累積任務點數 | [Assets/Scripts/數值系統/MissionManager.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:14>) |
| `visitedZoneCount` | `int` | private  | 是 | 區域登記次數，未去重 | [Assets/Scripts/數值系統/MissionManager.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:15>) |
| `elapsedTime` | `float` | private  | 是 | 任務尚未結束時累計秒數 | [Assets/Scripts/數值系統/MissionManager.cs:16](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:16>) |
| `isMissionCompleted` | `bool` | private  | 是 | 食物任務達標旗標 | [Assets/Scripts/數值系統/MissionManager.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:17>) |
| `isGameEnded` | `bool` | private  | 是 | 任務層結束旗標 | [Assets/Scripts/數值系統/MissionManager.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:18>) |
| `survivalManager` | `SurvivalManager` | private  | 是 | Inspector 指定；缺失時全場搜尋 | [Assets/Scripts/數值系統/MissionManager.cs:21](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:21>) |
| `birdEat` | `BirdEat` | private  | 是 | Inspector 指定；缺失時全場搜尋 | [Assets/Scripts/數值系統/MissionManager.cs:22](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:22>) |

### Property 與事件

Property 的 `=>` 是唯讀計算或讀值的簡寫；`{ get; private set; }` 讓外部讀取、內部修改。C# event 要由程式 `+=` 訂閱，不能直接在 Inspector 拖曳綁定。

| 宣告 | 誰讀取／接收、作用 | 來源 |
|---|---|---|
| `public int CurrentFoodCount => currentFoodCount;` | 提供外部查詢；實際呼叫者見本頁方法與相依關係文件。 | [Assets/Scripts/數值系統/MissionManager.cs:24](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:24>) |
| `public int TargetFoodCount => targetFoodCount;` | 提供外部查詢；實際呼叫者見本頁方法與相依關係文件。 | [Assets/Scripts/數值系統/MissionManager.cs:25](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:25>) |
| `public int VisitedZoneCount => visitedZoneCount;` | 提供外部查詢；實際呼叫者見本頁方法與相依關係文件。 | [Assets/Scripts/數值系統/MissionManager.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:26>) |
| `public float RemainingTime => Mathf.Max(0f, timeLimitSeconds - elapsedTime);` | 提供外部查詢；實際呼叫者見本頁方法與相依關係文件。 | [Assets/Scripts/數值系統/MissionManager.cs:27](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:27>) |
| `public bool IsMissionCompleted => isMissionCompleted;` | 提供外部查詢；實際呼叫者見本頁方法與相依關係文件。 | [Assets/Scripts/數值系統/MissionManager.cs:28](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:28>) |
| `public bool IsGameEnded => isGameEnded;` | 提供外部查詢；實際呼叫者見本頁方法與相依關係文件。 | [Assets/Scripts/數值系統/MissionManager.cs:29](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:29>) |
| `public event Action<int, int> OnFoodMissionUpdated;` | 事件接收者與參數見相依關係文件；目前未訂閱的事件不會自動更新 UI。 | [Assets/Scripts/數值系統/MissionManager.cs:31](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:31>) |
| `public event Action<int> OnZoneVisited;` | 事件接收者與參數見相依關係文件；目前未訂閱的事件不會自動更新 UI。 | [Assets/Scripts/數值系統/MissionManager.cs:32](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:32>) |
| `public event Action OnMissionCompleted;` | 事件接收者與參數見相依關係文件；目前未訂閱的事件不會自動更新 UI。 | [Assets/Scripts/數值系統/MissionManager.cs:33](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:33>) |
| `public event Action<string> OnGameEnded;` | 事件接收者與參數見相依關係文件；目前未訂閱的事件不會自動更新 UI。 | [Assets/Scripts/數值系統/MissionManager.cs:34](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:34>) |

## Method、呼叫者與影響

| Method 宣告 | 參數、回傳、呼叫時機及副作用 | 來源 |
|---|---|---|
| `private void Awake()` | Unity 呼叫；只有缺參考才 FindFirstObjectByType，可能找不到，也不能保證多人時找到正確玩家；void。 | [Assets/Scripts/數值系統/MissionManager.cs:36](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:36>) |
| `private void OnEnable()` | Unity 呼叫；向 birdEat.OnFoodEaten 與 survivalManager.OnStarved 訂閱；void。 | [Assets/Scripts/數值系統/MissionManager.cs:45](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:45>) |
| `private void OnDisable()` | Unity 呼叫；以 -= 對應解除訂閱，void。 | [Assets/Scripts/數值系統/MissionManager.cs:54](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:54>) |
| `private void Start()` | Unity 呼叫；OnFoodMissionUpdated(currentFoodCount,targetFoodCount)，void。沒有重設序列化狀態。 | [Assets/Scripts/數值系統/MissionManager.cs:63](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:63>) |
| `private void Update()` | Unity 每畫面執行；結束後 return，否則 elapsedTime+=deltaTime；有限時且達標時 EndGame("TimeUp")；void。 | [Assets/Scripts/數值系統/MissionManager.cs:68](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:68>) |
| `private void HandleFoodEaten(Food food)` | BirdEat 事件同步傳 Food food，private void。結束或 null 時忽略；額外 RestoreHunger(20f)，再加 Mathf.Max(1,food.MissionCountValue)，通知進度；達標則先設完成、發完成事件，最後 EndGame("MissionComplete")。 | [Assets/Scripts/數值系統/MissionManager.cs:80](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:80>) |
| `public void RegisterZoneVisited(string zoneId)` | MissionTrigger 傳 string zoneId，public void。結束後忽略，否則 visitedZoneCount++ 並發 OnZoneVisited。參數 zoneId 沒有被使用或記錄，所以管理器不會去除重複區域。 | [Assets/Scripts/數值系統/MissionManager.cs:105](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:105>) |
| `private void HandleStarved()` | SurvivalManager.OnStarved 呼叫；無參數，private void，轉成 EndGame("Starved")。 | [Assets/Scripts/數值系統/MissionManager.cs:113](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:113>) |
| `public void EndGame(string reason)` | Update、HandleFoodEaten、HandleStarved 或外部傳 string reason，public void。只防止重複結束，設 isGameEnded、Log、發 OnGameEnded。沒有暫停時間、停用輸入、停止生成或切場景。 | [Assets/Scripts/數值系統/MissionManager.cs:119](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:119>) |

## Unity 生命週期與設計理由

Awake 優先使用 Inspector，缺少才 FindFirstObjectByType；OnEnable 訂閱、OnDisable 解除，避免重複事件；Start 發一次初始任務進度；Update 累計時間並選擇性檢查限時。

其他元件間同一生命週期的執行先後，不能只靠檔案順序或 Inspector 顯示順序判定。

## 代表性程式碼

來源：[Assets/Scripts/數值系統/MissionManager.cs:86](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:86>)（第 86～100 行）。

```csharp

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

```

已在 BirdEat 回復過飽食度，這裡再補固定 20。任務點數至少 1，不讀 BirdSpeciesData.missionCountMultiplier。完成旗標、完成事件與 EndGame 依序執行；若未來完成事件的訂閱者會修改狀態，要注意這個同步順序。

## 對外資料的實際讀寫者

CurrentFoodCount、TargetFoodCount、VisitedZoneCount、RemainingTime、IsMissionCompleted、IsGameEnded 沒有其他自訂程式讀取。所有四個公開事件都由本類別發送，目前無自訂接收者；事件參數與發送方法見 05。

## 核心片段逐步閱讀

1. 第 86～88 行：先確認生存元件不是 null，再固定補 20。這與外層 BirdEat 的回復不是同一筆；這正是兩次回復的第二次。
2. 第 91 行：`+=` 代表累加；Mathf.Max(1,food.MissionCountValue) 讓零或負點數也至少增加 1，並非直接照抄資產。
3. 第 93 行：進度改完立刻通知事件接收者，傳 currentFoodCount 與 targetFoodCount；沒有接收者就略過。
4. 第 95 行：只有尚未完成且點數達標才進入；`>=` 允許一次吃高點數食物跨過門檻。
5. 第 97～100 行：先設完成旗標，再發完成事件，最後以 MissionComplete 結束。EndGame 內只設結束旗標，不是暫停 Unity。

## 維護時先確認

先查看本頁的實際掛載與 Inspector 值，再追蹤呼叫者。修改原始碼預設值不一定會改變既有場景的序列化值。相關問題與建議集中在 [技術檢視](../09_Technical_Review.md)，此次分析未修改程式。

[返回 Script 索引](../04_Script_Reference.md)
