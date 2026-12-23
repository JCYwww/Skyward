# Food

[Assets/Scripts/Gameplay/Food/Food.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/Food.cs:1>)

## 角色與配置

Class `Food` 繼承 `MonoBehaviour`；沒有 Interface。所屬：食物。封裝食物識別、回復量、任務點數與重現。

Consume 在 delay>0 時啟動 Coroutine，隱藏 Renderer/Collider 後等待再開啟；否則 Destroy。物件仍active，所以仍占生成器追蹤數；沒有防重複Consume旗標。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Food/EarthWarm_10.prefab | 1 | [Assets/Food/EarthWarm_10.prefab:87](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Food/EarthWarm_10.prefab:87>) |
| Assets/Food/食物.prefab | 1 | [Assets/Food/食物.prefab:111](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Food/食物.prefab:111>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `foodId` | `[SerializeField] private string foodId = "Seed";` | 是 | Consume | [Assets/Scripts/Gameplay/Food/Food.cs:8](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/Food.cs:8>) |
| `hungerRestore` | `[SerializeField] private float hungerRestore = 20f;` | 是 | Consume | [Assets/Scripts/Gameplay/Food/Food.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/Food.cs:9>) |
| `missionCountValue` | `[SerializeField] private int missionCountValue = 1;` | 是 | Consume | [Assets/Scripts/Gameplay/Food/Food.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/Food.cs:10>) |
| `respawnDelay` | `[SerializeField] private float respawnDelay = 8f;` | 是 | Consume、RespawnRoutine | [Assets/Scripts/Gameplay/Food/Food.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/Food.cs:11>) |

## Property、常數與事件

| 宣告 | 資料用途與關係 | 來源 |
|---|---|---|
| `public string FoodId => foodId;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Food/Food.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/Food.cs:13>) |
| `public float HungerRestore => hungerRestore;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Food/Food.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/Food.cs:14>) |
| `public int MissionCountValue => missionCountValue;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Food/Food.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/Food.cs:15>) |

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `public void Consume()` | 由BirdEat呼叫；正delay啟動重現Coroutine，否則Destroy，並記Log。 | [Assets/Scripts/Gameplay/Food/Food.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/Food.cs:17>) |
| `private System.Collections.IEnumerator RespawnRoutine()` | IEnumerator供StartCoroutine；隱藏、WaitForSeconds、再開啟。 | [Assets/Scripts/Gameplay/Food/Food.cs:30](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/Food.cs:30>) |
| `private void SetFoodActive(bool active)` | 傳bool，切所有active子層Renderer與Collider.enabled，未保存各自原狀態。 | [Assets/Scripts/Gameplay/Food/Food.cs:37](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/Food.cs:37>) |

## 代表性程式碼

目的與位置：Consume 在 delay>0 時啟動 Coroutine，隱藏 Renderer/Collider 後等待再開啟；否則 Destroy。物件仍active，所以仍占生成器追蹤數；沒有防重複Consume旗標。

[Assets/Scripts/Gameplay/Food/Food.cs:30](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/Food.cs:30>)（第30～35行）。

```csharp
    private System.Collections.IEnumerator RespawnRoutine()
    {
        SetFoodActive(false);
        yield return new WaitForSeconds(respawnDelay);
        SetFoodActive(true);
    }
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

Consume 在 delay>0 時啟動 Coroutine，隱藏 Renderer/Collider 後等待再開啟；否則 Destroy。物件仍active，所以仍占生成器追蹤數；沒有防重複Consume旗標。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
