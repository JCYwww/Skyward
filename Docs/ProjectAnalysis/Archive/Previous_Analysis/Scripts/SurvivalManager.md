# SurvivalManager

來源：[Assets/Scripts/數值系統/SurvivalManager.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:1>)。Class `SurvivalManager` 繼承 `MonoBehaviour`；未實作 Interface。

## 目的與系統位置

所屬：生存數值。保存玩家飽食度、存活時間與死亡旗標，透過事件通知其他系統。

相依：BirdSpeciesData；事件由 MissionManager 訂閱。

## 實際掛載／資料實例

- `BirdPlayer`，fileID `777348437`，[Assets/Scenes/SampleScene.unity:51508](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51508>)。

完整序列化值見 [場景證據](../Evidence_Inventory.md)。

## 資料如何使用

maxHunger/currentHunger/hungerDrainPerSecond、isAlive/survivalTime 都是 private SerializeField，可在 Inspector 設定也會於執行時改變。speciesData 來自 PigeonData.asset。CurrentHunger 等唯讀屬性給外部查詢；OnHungerChanged 傳目前值與最大值，OnStarved 不帶參數。

### Field 宣告表

Inspector 欄的「是」表示 public 或 [SerializeField] 的可序列化欄位；private 執行期快取不是 Inspector 設定。表格的來源行號可查看宣告；用途段與 Method 表說明讀寫者。

| 名稱 | 型別 | 存取／修飾 | Inspector | 儲存內容與資料來源 | 宣告 |
|---|---|---|---|---|---|
| `maxHunger` | `float` | private  | 是 | 最大飽食度；可被鳥種資料覆寫 | [Assets/Scripts/數值系統/SurvivalManager.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:9>) |
| `currentHunger` | `float` | private  | 是 | 目前飽食度，Drain/Restore 修改 | [Assets/Scripts/數值系統/SurvivalManager.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:10>) |
| `hungerDrainPerSecond` | `float` | private  | 是 | 每秒消耗率，鳥種及倍率可修改 | [Assets/Scripts/數值系統/SurvivalManager.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:11>) |
| `isAlive` | `bool` | private  | 是 | 存活旗標，歸零改成 false | [Assets/Scripts/數值系統/SurvivalManager.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:14>) |
| `survivalTime` | `float` | private  | 是 | 仍存活時累計秒數 | [Assets/Scripts/數值系統/SurvivalManager.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:15>) |
| `speciesData` | `BirdSpeciesData` | private  | 是 | 共用 BirdSpeciesData 資產參考 | [Assets/Scripts/數值系統/SurvivalManager.cs:75](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:75>) |

### Property 與事件

Property 的 `=>` 是唯讀計算或讀值的簡寫；`{ get; private set; }` 讓外部讀取、內部修改。C# event 要由程式 `+=` 訂閱，不能直接在 Inspector 拖曳綁定。

| 宣告 | 誰讀取／接收、作用 | 來源 |
|---|---|---|
| `public float CurrentHunger => currentHunger;` | 提供外部查詢；實際呼叫者見本頁方法與相依關係文件。 | [Assets/Scripts/數值系統/SurvivalManager.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:17>) |
| `public float MaxHunger => maxHunger;` | 提供外部查詢；實際呼叫者見本頁方法與相依關係文件。 | [Assets/Scripts/數值系統/SurvivalManager.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:18>) |
| `public float HungerNormalized => maxHunger > 0f ? currentHunger / maxHunger : 0f;` | 提供外部查詢；實際呼叫者見本頁方法與相依關係文件。 | [Assets/Scripts/數值系統/SurvivalManager.cs:19](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:19>) |
| `public float SurvivalTime => survivalTime;` | 提供外部查詢；實際呼叫者見本頁方法與相依關係文件。 | [Assets/Scripts/數值系統/SurvivalManager.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:20>) |
| `public bool IsAlive => isAlive;` | 提供外部查詢；實際呼叫者見本頁方法與相依關係文件。 | [Assets/Scripts/數值系統/SurvivalManager.cs:21](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:21>) |
| `public event Action<float, float> OnHungerChanged;` | 事件接收者與參數見相依關係文件；目前未訂閱的事件不會自動更新 UI。 | [Assets/Scripts/數值系統/SurvivalManager.cs:23](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:23>) |
| `public event Action OnStarved;` | 事件接收者與參數見相依關係文件；目前未訂閱的事件不會自動更新 UI。 | [Assets/Scripts/數值系統/SurvivalManager.cs:24](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:24>) |

## Method、呼叫者與影響

| Method 宣告 | 參數、回傳、呼叫時機及副作用 | 來源 |
|---|---|---|
| `private void Start()` | Unity 呼叫；Clamp currentHunger、發 OnHungerChanged，若有 speciesData 則 ApplySpeciesData(...,true)；void。 | [Assets/Scripts/數值系統/SurvivalManager.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:26>) |
| `private void Update()` | Unity 每畫面以 deltaTime 計時，呼叫 DrainHunger(每秒消耗×時間)；void。 | [Assets/Scripts/數值系統/SurvivalManager.cs:37](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:37>) |
| `public void DrainHunger(float amount)` | Update 呼叫；float amount 必須正數且仍活著。扣到至少 0、發 OnHungerChanged；歸零後設 isAlive=false 並發 OnStarved。void。 | [Assets/Scripts/數值系統/SurvivalManager.cs:45](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:45>) |
| `public void RestoreHunger(float amount)` | BirdEat 和 MissionManager 都呼叫；float amount，void。只在活著且正數時補充，最高 maxHunger，記錄 Log 並發 OnHungerChanged。這裡不讀 eatRestoreMultiplier。 | [Assets/Scripts/數值系統/SurvivalManager.cs:60](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:60>) |
| `public void SetDrainMultiplier(float multiplier)` | public float multiplier，void；在自訂程式中未找到呼叫者。把「目前」消耗率再乘倍率，重複呼叫會累乘，不是設定相對原始值。 | [Assets/Scripts/數值系統/SurvivalManager.cs:69](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:69>) |
| `public void ApplySpeciesData(BirdSpeciesData data, bool resetHunger = true)` | Start 呼叫或外部可呼叫；BirdSpeciesData data、可省略的 bool resetHunger=true，void。更新 speciesData、maxHunger、hungerDrainPerSecond，可重設 currentHunger；不發事件、不復活、不更新移動元件。 | [Assets/Scripts/數值系統/SurvivalManager.cs:77](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:77>) |

## Unity 生命週期與設計理由

Start 先限制並通知現有飽食度，然後套用選填鳥種；Update 只在 isAlive 時累計存活時間與扣飽食度。這個順序讓 Start 首次通知可能不是套用鳥種後的最終資料。

其他元件間同一生命週期的執行先後，不能只靠檔案順序或 Inspector 顯示順序判定。

## 代表性程式碼

來源：[Assets/Scripts/數值系統/SurvivalManager.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:26>)（第 26～34 行）。

```csharp

    private void Start()
    {
        currentHunger = Mathf.Clamp(currentHunger, 0f, maxHunger);
        OnHungerChanged?.Invoke(currentHunger, maxHunger);

        if (speciesData != null)
        {
            ApplySpeciesData(speciesData, true);
        }

```

此段先通知後覆寫。SampleScene 寫的消耗率 2.5，之後被 PigeonData 的 1.5 取代。無進食且正常時速約 100/1.5=66.7 秒歸零；這是公式推導，不是已量測結果。

## 對外資料的實際讀寫者

IsAlive 由 BirdEat.TryEatTargetFood 讀取；CurrentHunger、MaxHunger、HungerNormalized、SurvivalTime 目前無其他自訂程式讀取。OnHungerChanged 由 Start／DrainHunger／RestoreHunger 發送但沒有自訂接收者；OnStarved 由 DrainHunger 發送、MissionManager.HandleStarved 接收。

## 維護時先確認

先查看本頁的實際掛載與 Inspector 值，再追蹤呼叫者。修改原始碼預設值不一定會改變既有場景的序列化值。相關問題與建議集中在 [技術檢視](../09_Technical_Review.md)，此次分析未修改程式。

[返回 Script 索引](../04_Script_Reference.md)
