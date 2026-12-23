# FoodSpawner

[Assets/Scripts/Gameplay/Food/FoodSpawner.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:1>)

## 角色與配置

Class `FoodSpawner` 繼承 `MonoBehaviour`；沒有 Interface。所屬：生成。按間隔從Prefab與生成點清單隨機生成。

OnEnable 啟動無限 Coroutine，OnDisable 停止。每輪清已銷毀物件，再判斷Count；生成點加XZ圓形偏移，Instantiate 無parent。停用不會清除已生成物件。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/Gameplay.unity | 1 | [Assets/Scenes/Gameplay.unity:57826](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:57826>) |
| Assets/Scenes/MainMenu.unity | 1 | [Assets/Scenes/MainMenu.unity:12656](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:12656>) |
| Assets/Scenes/SampleScene.unity | 1 | [Assets/Scenes/SampleScene.unity:109665](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:109665>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `foodPrefabs` | `[SerializeField] private List<GameObject> foodPrefabs = new List<GameObject>();` | 是 | SpawnLoop、SpawnOneFood | [Assets/Scripts/Gameplay/Food/FoodSpawner.cs:8](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:8>) |
| `spawnPoints` | `[SerializeField] private List<Transform> spawnPoints = new List<Transform>();` | 是 | SpawnLoop、SpawnOneFood | [Assets/Scripts/Gameplay/Food/FoodSpawner.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:9>) |
| `maxActiveFoods` | `[SerializeField] private int maxActiveFoods = 5;` | 是 | SpawnLoop | [Assets/Scripts/Gameplay/Food/FoodSpawner.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:12>) |
| `spawnInterval` | `[SerializeField] private float spawnInterval = 4f;` | 是 | SpawnLoop | [Assets/Scripts/Gameplay/Food/FoodSpawner.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:13>) |
| `useRandomOffset` | `[SerializeField] private bool useRandomOffset = true;` | 是 | SpawnOneFood | [Assets/Scripts/Gameplay/Food/FoodSpawner.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:14>) |
| `randomRadius` | `[SerializeField] private float randomRadius = 1.5f;` | 是 | SpawnOneFood | [Assets/Scripts/Gameplay/Food/FoodSpawner.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:15>) |
| `_spawnedFoods` | `private readonly List<GameObject> _spawnedFoods = new List<GameObject>();` | 否 | SpawnLoop、SpawnOneFood、CleanupDestroyedFoods | [Assets/Scripts/Gameplay/Food/FoodSpawner.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:17>) |
| `_spawnRoutine` | `private Coroutine _spawnRoutine;` | 否 | OnEnable、OnDisable | [Assets/Scripts/Gameplay/Food/FoodSpawner.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:18>) |

## Property、常數與事件

此類別未宣告Property或C# event；常數若存在已列於欄位表。

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `private void OnEnable()` | StartCoroutine SpawnLoop並保存handle。 | [Assets/Scripts/Gameplay/Food/FoodSpawner.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:20>) |
| `private void OnDisable()` | 停止已記錄的Coroutine；不銷毀既有食物。 | [Assets/Scripts/Gameplay/Food/FoodSpawner.cs:25](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:25>) |
| `private IEnumerator SpawnLoop()` | 無限循環先清單清理，條件允許就產生1顆，再等待間隔。 | [Assets/Scripts/Gameplay/Food/FoodSpawner.cs:31](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:31>) |
| `private void SpawnOneFood()` | 隨機Prefab與點位，null則略過；XZ隨機偏移後Instantiate並追蹤。 | [Assets/Scripts/Gameplay/Food/FoodSpawner.cs:46](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:46>) |
| `private void CleanupDestroyedFoods()` | 倒序移除Unity null物件；隱藏食物不會被移除。 | [Assets/Scripts/Gameplay/Food/FoodSpawner.cs:63](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:63>) |

## 代表性程式碼

目的與位置：OnEnable 啟動無限 Coroutine，OnDisable 停止。每輪清已銷毀物件，再判斷Count；生成點加XZ圓形偏移，Instantiate 無parent。停用不會清除已生成物件。

[Assets/Scripts/Gameplay/Food/FoodSpawner.cs:31](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:31>)（第31～43行）。

```csharp
    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            CleanupDestroyedFoods();

            if (_spawnedFoods.Count < maxActiveFoods && foodPrefabs.Count > 0 && spawnPoints.Count > 0)
            {
                SpawnOneFood();
            }

            yield return new WaitForSeconds(spawnInterval);
        }
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

OnEnable 啟動無限 Coroutine，OnDisable 停止。每輪清已銷毀物件，再判斷Count；生成點加XZ圓形偏移，Instantiate 無parent。停用不會清除已生成物件。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
