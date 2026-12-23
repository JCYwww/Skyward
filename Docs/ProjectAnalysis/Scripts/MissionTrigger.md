# MissionTrigger

來源：[Assets/Scripts/數值系統/MissionTrigger.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionTrigger.cs:1>)。Class `MissionTrigger` 繼承 `MonoBehaviour`；未實作 Interface。

## 目的與系統位置

所屬：探索觸發。讓進入區域的玩家增加探索計數；目前僅有程式，沒有查到場景或 Prefab 掛載。

相依：`FindFirstObjectByType<MissionManager>`；`GetComponentInParent<SurvivalManager>`。

## 實際掛載／資料實例

已掃描 Assets 全部 .unity、.prefab、.asset 的 m_Script GUID，未找到掛載。本專案也沒有自訂程式動態 AddComponent 此類別；因此不能當成已啟用的玩法。

完整序列化值見 [場景證據](../Evidence_Inventory.md)。

## 資料如何使用

zoneId/triggerOnce 可由 Inspector 設；_hasTriggered 是每一個 Trigger 的局部記憶，沒有全域區域集合；_missionManager 執行時搜尋而來。RequireComponent(Collider) 是抽象碰撞器需求，仍應在 Editor 配置實際 BoxCollider 等種類。

### Field 宣告表

Inspector 欄的「是」表示 public 或 [SerializeField] 的可序列化欄位；private 執行期快取不是 Inspector 設定。表格的來源行號可查看宣告；用途段與 Method 表說明讀寫者。

| 名稱 | 型別 | 存取／修飾 | Inspector | 儲存內容與資料來源 | 宣告 |
|---|---|---|---|---|---|
| `zoneId` | `string` | private  | 是 | 區域名稱，傳入管理器但目前未被保存 | [Assets/Scripts/數值系統/MissionTrigger.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionTrigger.cs:9>) |
| `triggerOnce` | `bool` | private  | 是 | 此 Trigger 是否只計一次 | [Assets/Scripts/數值系統/MissionTrigger.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionTrigger.cs:10>) |
| `_hasTriggered` | `bool` | private  | 否 | 本 Trigger 是否曾接受玩家進入 | [Assets/Scripts/數值系統/MissionTrigger.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionTrigger.cs:12>) |
| `_missionManager` | `MissionManager` | private  | 否 | Awake 在場景中找到的管理器 | [Assets/Scripts/數值系統/MissionTrigger.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionTrigger.cs:13>) |

### Property 與事件

Property 的 `=>` 是唯讀計算或讀值的簡寫；`{ get; private set; }` 讓外部讀取、內部修改。C# event 要由程式 `+=` 訂閱，不能直接在 Inspector 拖曳綁定。

| 宣告 | 誰讀取／接收、作用 | 來源 |
|---|---|---|

此類別沒有 Property 或 C# event。

## Method、呼叫者與影響

| Method 宣告 | 參數、回傳、呼叫時機及副作用 | 來源 |
|---|---|---|
| `private void Awake()` | Unity 呼叫；FindFirstObjectByType 找管理器；`GetComponent<Collider>` 並設成 Trigger，void。 | [Assets/Scripts/數值系統/MissionTrigger.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionTrigger.cs:15>) |
| `private void OnTriggerEnter(Collider other)` | Unity 傳 Collider other，void。triggerOnce 且已觸發就 return；父階層需含 SurvivalManager，但沒有檢查 IsAlive。先記已觸發、Log，再透過 ?. 呼叫 RegisterZoneVisited(zoneId)，所以管理器缺失或已結束時仍可能消耗一次觸發機會。 | [Assets/Scripts/數值系統/MissionTrigger.cs:22](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionTrigger.cs:22>) |

## Unity 生命週期與設計理由

Awake 找管理器並把自身 Collider 設 isTrigger=true；OnTriggerEnter 做玩家資格檢查與一次性限制。

其他元件間同一生命週期的執行先後，不能只靠檔案順序或 Inspector 顯示順序判定。

## 代表性程式碼

來源：[Assets/Scripts/數值系統/MissionTrigger.cs:22](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionTrigger.cs:22>)（第 22～31 行）。

```csharp

    private void OnTriggerEnter(Collider other)
    {
        if (triggerOnce && _hasTriggered) return;

        // 確認是玩家鳥角色進來
        if (other.GetComponentInParent<SurvivalManager>() == null) return;

        _hasTriggered = true;
        Debug.Log($"抵達任務區域：{zoneId}");
        _missionManager?.RegisterZoneVisited(zoneId);

```

GetComponentInParent 允許玩家子物件的 Collider 代表玩家。這與 BirdEat 僅搜尋 Collider 同物件 Food 的方式不同。?. 只避免 null 例外，不保證任務有成功登記。

## 對外資料的實際讀寫者

沒有 Property 或 event；_hasTriggered 由 OnTriggerEnter 讀寫，_missionManager 由 Awake 指派後於 OnTriggerEnter 使用。

## 維護時先確認

先查看本頁的實際掛載與 Inspector 值，再追蹤呼叫者。修改原始碼預設值不一定會改變既有場景的序列化值。相關問題與建議集中在 [技術檢視](../09_Technical_Review.md)，此次分析未修改程式。

[返回 Script 索引](../04_Script_Reference.md)
