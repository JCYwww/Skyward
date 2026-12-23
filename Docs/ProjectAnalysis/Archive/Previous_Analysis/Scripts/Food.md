# Food

來源：[Assets/Scripts/數值系統/Food.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:1>)。Class `Food` 繼承 `MonoBehaviour`；未實作 Interface。

## 目的與系統位置

所屬：食物。封裝每顆食物的回復量、任務點數與再出現行為。

相依：Unity Renderer、Collider；BirdEat 呼叫 Consume。

## 實際掛載／資料實例

- `"\u98DF\u7269"`，fileID `7456568294339573874`，[Assets/Food/食物.prefab:111](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Food/食物.prefab:111>)。

完整序列化值見 [場景證據](../Evidence_Inventory.md)。

## 資料如何使用

foodId/hungerRestore/missionCountValue/respawnDelay 是 private SerializeField；前 3 個有唯讀 Property。Prefab 值為 Seed、20、1、8 秒。隱藏的是 Renderer 與 Collider，GameObject 仍 active，Food 元件本身也未停用。

### Field 宣告表

Inspector 欄的「是」表示 public 或 [SerializeField] 的可序列化欄位；private 執行期快取不是 Inspector 設定。表格的來源行號可查看宣告；用途段與 Method 表說明讀寫者。

| 名稱 | 型別 | 存取／修飾 | Inspector | 儲存內容與資料來源 | 宣告 |
|---|---|---|---|---|---|
| `foodId` | `string` | private  | 是 | 食物識別字串，供 Log 或外部查詢 | [Assets/Scripts/數值系統/Food.cs:8](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:8>) |
| `hungerRestore` | `float` | private  | 是 | 單顆回復量，由 BirdEat 讀取 | [Assets/Scripts/數值系統/Food.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:9>) |
| `missionCountValue` | `int` | private  | 是 | 食物任務點數，由 MissionManager 讀取 | [Assets/Scripts/數值系統/Food.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:10>) |
| `respawnDelay` | `float` | private  | 是 | 大於零就隱藏後重現，否則銷毀 | [Assets/Scripts/數值系統/Food.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:11>) |

### Property 與事件

Property 的 `=>` 是唯讀計算或讀值的簡寫；`{ get; private set; }` 讓外部讀取、內部修改。C# event 要由程式 `+=` 訂閱，不能直接在 Inspector 拖曳綁定。

| 宣告 | 誰讀取／接收、作用 | 來源 |
|---|---|---|
| `public string FoodId => foodId;` | 提供外部查詢；實際呼叫者見本頁方法與相依關係文件。 | [Assets/Scripts/數值系統/Food.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:13>) |
| `public float HungerRestore => hungerRestore;` | 提供外部查詢；實際呼叫者見本頁方法與相依關係文件。 | [Assets/Scripts/數值系統/Food.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:14>) |
| `public int MissionCountValue => missionCountValue;` | 提供外部查詢；實際呼叫者見本頁方法與相依關係文件。 | [Assets/Scripts/數值系統/Food.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:15>) |

## Method、呼叫者與影響

| Method 宣告 | 參數、回傳、呼叫時機及副作用 | 來源 |
|---|---|---|
| `public void Consume()` | BirdEat 呼叫；無參數、void。respawnDelay>0 啟動 RespawnRoutine，否則 Destroy(gameObject)；寫 Log。方法本身沒有「已消耗」旗標或重入防護。 | [Assets/Scripts/數值系統/Food.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:17>) |
| `private System.Collections.IEnumerator RespawnRoutine()` | Consume 啟動；無參數，回傳 IEnumerator 供 Unity 執行。SetFoodActive(false)→WaitForSeconds(respawnDelay)→SetFoodActive(true)，使用受 Time.timeScale 影響的遊戲時間。 | [Assets/Scripts/數值系統/Food.cs:30](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:30>) |
| `private void SetFoodActive(bool active)` | 內部傳 bool active，void；GetComponentsInChildren 分別列舉 Renderer 與 Collider，切換 enabled。預設不含 inactive 子物件，且恢復時一律設 true，不保留原先各元件狀態。 | [Assets/Scripts/數值系統/Food.cs:37](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:37>) |

## Unity 生命週期與設計理由

沒有 Awake/Start/Update。被吃掉才啟動 Coroutine；這個協同程序藉 yield 暫停等待，不是背景執行緒。

其他元件間同一生命週期的執行先後，不能只靠檔案順序或 Inspector 顯示順序判定。

## 代表性程式碼

來源：[Assets/Scripts/數值系統/Food.cs:30](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:30>)（第 30～46 行）。

```csharp

    private System.Collections.IEnumerator RespawnRoutine()
    {
        SetFoodActive(false);
        yield return new WaitForSeconds(respawnDelay);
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

```

yield return 讓 Unity 過若干遊戲秒後繼續同一方法，期間仍能跑其他遊戲邏輯。不能以 gameObject.SetActive(false) 任意替換，否則此物件上的協同程序生命週期會改變。此實作保留物件，所以 FoodSpawner 仍將它算在數量裡。

## 對外資料的實際讀寫者

HungerRestore 由 BirdEat 讀取，MissionCountValue 由 MissionManager 讀取；FoodId 在自訂核心沒有外部讀取者，Food 自己的 Log 直接使用 foodId。這三個唯讀 Property 不會讓 Inspector 多出另一份資料。

## 維護時先確認

先查看本頁的實際掛載與 Inspector 值，再追蹤呼叫者。修改原始碼預設值不一定會改變既有場景的序列化值。相關問題與建議集中在 [技術檢視](../09_Technical_Review.md)，此次分析未修改程式。

[返回 Script 索引](../04_Script_Reference.md)
