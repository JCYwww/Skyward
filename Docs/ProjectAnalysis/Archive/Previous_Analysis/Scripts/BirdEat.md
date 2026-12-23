# BirdEat

來源：[Assets/Scripts/數值系統/BirdEat.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:1>)。Class `BirdEat` 繼承 `MonoBehaviour`；未實作 Interface。

## 目的與系統位置

所屬：進食。將物理 Trigger 接觸變成進食行為，提供事件讓任務系統跟進。

相依：SurvivalManager、Food；MissionManager 訂閱事件。

## 實際掛載／資料實例

- `BirdPlayer`，fileID `777348436`，[Assets/Scenes/SampleScene.unity:51494](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51494>)。

完整序列化值見 [場景證據](../Evidence_Inventory.md)。

## 資料如何使用

eatCooldown/autoEatOnTrigger 可在 Inspector 設定。_currentTargetFood 只有一格，不是範圍內所有食物清單；_cooldownTimer 為執行期資料。OnFoodEaten 直接把 Food 物件傳給訂閱者，訂閱者在 Consume 前仍可讀取其資料。

### Field 宣告表

Inspector 欄的「是」表示 public 或 [SerializeField] 的可序列化欄位；private 執行期快取不是 Inspector 設定。表格的來源行號可查看宣告；用途段與 Method 表說明讀寫者。

| 名稱 | 型別 | 存取／修飾 | Inspector | 儲存內容與資料來源 | 宣告 |
|---|---|---|---|---|---|
| `eatCooldown` | `float` | private  | 是 | 進食後等待秒數 | [Assets/Scripts/數值系統/BirdEat.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:10>) |
| `autoEatOnTrigger` | `bool` | private  | 是 | 進入 Trigger 時是否自動吃 | [Assets/Scripts/數值系統/BirdEat.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:11>) |
| `_survival` | `SurvivalManager` | private  | 否 | 同物件 SurvivalManager 快取 | [Assets/Scripts/數值系統/BirdEat.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:13>) |
| `_currentTargetFood` | `Food` | private  | 否 | 當前唯一 Food 目標 | [Assets/Scripts/數值系統/BirdEat.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:14>) |
| `_cooldownTimer` | `float` | private  | 否 | 每畫面遞減的進食冷卻 | [Assets/Scripts/數值系統/BirdEat.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:15>) |

### Property 與事件

Property 的 `=>` 是唯讀計算或讀值的簡寫；`{ get; private set; }` 讓外部讀取、內部修改。C# event 要由程式 `+=` 訂閱，不能直接在 Inspector 拖曳綁定。

| 宣告 | 誰讀取／接收、作用 | 來源 |
|---|---|---|
| `public event Action<Food> OnFoodEaten;` | 事件接收者與參數見相依關係文件；目前未訂閱的事件不會自動更新 UI。 | [Assets/Scripts/數值系統/BirdEat.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:17>) |

## Method、呼叫者與影響

| Method 宣告 | 參數、回傳、呼叫時機及副作用 | 來源 |
|---|---|---|
| `private void Awake()` | Unity 呼叫；取得同物件 SurvivalManager。RequireComponent 宣告其存在需求；void。 | [Assets/Scripts/數值系統/BirdEat.cs:19](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:19>) |
| `private void Update()` | Unity 呼叫；_cooldownTimer>0 時減 deltaTime；void。 | [Assets/Scripts/數值系統/BirdEat.cs:24](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:24>) |
| `public void TryEatTargetFood()` | public 無參數、void。OnTriggerEnter 自動呼叫，亦可供未來按鍵使用；有冷卻、無目標、已死亡均直接 return。先 RestoreHunger(food.HungerRestore×1)，同步 Invoke OnFoodEaten，再 Consume、清目標並設冷卻。 | [Assets/Scripts/數值系統/BirdEat.cs:33](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:33>) |
| `private void OnTriggerEnter(Collider other)` | Unity 傳 Collider other，void。只在 other 同一 GameObject 上 `TryGetComponent<Food>` 成功才接受，不會搜尋父物件。設目標後依 autoEatOnTrigger 立即嘗試。 | [Assets/Scripts/數值系統/BirdEat.cs:47](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:47>) |
| `private void OnTriggerExit(Collider other)` | Unity 傳 Collider other，void。離開的是目前目標時清除參考。 | [Assets/Scripts/數值系統/BirdEat.cs:58](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:58>) |

## Unity 生命週期與設計理由

Awake 用 GetComponent 找同物件 SurvivalManager；Update 倒數冷卻；OnTriggerEnter/Exit 由物理系統呼叫。沒有直接讀手把按鍵的程式。

其他元件間同一生命週期的執行先後，不能只靠檔案順序或 Inspector 顯示順序判定。

## 代表性程式碼

來源：[Assets/Scripts/數值系統/BirdEat.cs:35](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:35>)（第 35～44 行）。

```csharp

        if (_cooldownTimer > 0f || _currentTargetFood == null || !_survival.IsAlive) return;

        float bonusMultiplier = 1f;
        // 範例：若之後加入鴿子「廣場拾荒者」等加成，可從角色屬性或技能系統取得倍率
        _survival.RestoreHunger(_currentTargetFood.HungerRestore * bonusMultiplier);

        OnFoodEaten?.Invoke(_currentTargetFood);
        _currentTargetFood.Consume();
        _currentTargetFood = null;
        _cooldownTimer = eatCooldown;

```

return 是防護條件。?.Invoke 表示沒有訂閱者也不會因 null 呼叫失敗；事件為同步執行，因此 MissionManager.HandleFoodEaten 會在 Consume 之前完成。bonusMultiplier 目前固定 1，註解的技能加成尚未實作。

## 對外資料的實際讀寫者

OnFoodEaten：只有本類別 TryEatTargetFood 發送，MissionManager.HandleFoodEaten 接收。Field _currentTargetFood 由 OnTriggerEnter 設定、OnTriggerExit／成功進食清除，TryEatTargetFood 讀取；_cooldownTimer 在成功進食設定、Update 倒數、TryEatTargetFood 檢查。

## 維護時先確認

先查看本頁的實際掛載與 Inspector 值，再追蹤呼叫者。修改原始碼預設值不一定會改變既有場景的序列化值。相關問題與建議集中在 [技術檢視](../09_Technical_Review.md)，此次分析未修改程式。

[返回 Script 索引](../04_Script_Reference.md)
