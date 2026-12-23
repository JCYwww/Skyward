# FoodSpawner

來源：[Assets/Scripts/數值系統/FoodSpawner.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:1>)。Class `FoodSpawner` 繼承 `MonoBehaviour`；未實作 Interface。

## 目的與系統位置

所屬：食物生成。按間隔從指定 Prefab 與場景生成點隨機產生食物，控制已建立且尚未銷毀的物件數。

相依：Inspector `List<GameObject>`、`List<Transform>`；間接產生 Food。

## 實際掛載／資料實例

- `FoodSpawn`，fileID `1692783955`，[Assets/Scenes/SampleScene.unity:109096](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:109096>)。

完整序列化值見 [場景證據](../Evidence_Inventory.md)。

## 資料如何使用

foodPrefabs/spawnPoints 由 Inspector 綁定。maxActiveFoods 實際是追蹤未 Destroy 的 GameObject 上限；不是目前可見數。_spawnedFoods readonly 代表清單參考不可重指派，仍能 Add/Remove；_spawnRoutine 保存停止所需的 handle。

### Field 宣告表

Inspector 欄的「是」表示 public 或 [SerializeField] 的可序列化欄位；private 執行期快取不是 Inspector 設定。表格的來源行號可查看宣告；用途段與 Method 表說明讀寫者。

| 名稱 | 型別 | 存取／修飾 | Inspector | 儲存內容與資料來源 | 宣告 |
|---|---|---|---|---|---|
| `foodPrefabs` | `List<GameObject>` | private  | 是 | 可生成的 Prefab 清單，Inspector 綁定 | [Assets/Scripts/數值系統/FoodSpawner.cs:8](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:8>) |
| `spawnPoints` | `List<Transform>` | private  | 是 | 場景 Transform 生成點清單 | [Assets/Scripts/數值系統/FoodSpawner.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:9>) |
| `maxActiveFoods` | `int` | private  | 是 | 已建立且未銷毀的追蹤物件上限 | [Assets/Scripts/數值系統/FoodSpawner.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:12>) |
| `spawnInterval` | `float` | private  | 是 | 生成迴圈等待秒數 | [Assets/Scripts/數值系統/FoodSpawner.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:13>) |
| `useRandomOffset` | `bool` | private  | 是 | 是否加 XZ 隨機偏移 | [Assets/Scripts/數值系統/FoodSpawner.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:14>) |
| `randomRadius` | `float` | private  | 是 | XZ 平面隨機圓半徑 | [Assets/Scripts/數值系統/FoodSpawner.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:15>) |
| `_spawnedFoods` | `List<GameObject>` | private readonly | 否 | 執行期已生成物件清單 | [Assets/Scripts/數值系統/FoodSpawner.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:17>) |
| `_spawnRoutine` | `Coroutine` | private  | 否 | 可用來停止生成迴圈的 Coroutine 參考 | [Assets/Scripts/數值系統/FoodSpawner.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:18>) |

### Property 與事件

Property 的 `=>` 是唯讀計算或讀值的簡寫；`{ get; private set; }` 讓外部讀取、內部修改。C# event 要由程式 `+=` 訂閱，不能直接在 Inspector 拖曳綁定。

| 宣告 | 誰讀取／接收、作用 | 來源 |
|---|---|---|

此類別沒有 Property 或 C# event。

## Method、呼叫者與影響

| Method 宣告 | 參數、回傳、呼叫時機及副作用 | 來源 |
|---|---|---|
| `private void OnEnable()` | Unity 呼叫 StartCoroutine(SpawnLoop())，保存 Coroutine，void。 | [Assets/Scripts/數值系統/FoodSpawner.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:20>) |
| `private void OnDisable()` | Unity 呼叫；若 _spawnRoutine 非 null 則 StopCoroutine，void。 | [Assets/Scripts/數值系統/FoodSpawner.cs:25](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:25>) |
| `private IEnumerator SpawnLoop()` | OnEnable 啟動；無參數，回傳 IEnumerator。每輪 CleanupDestroyedFoods，數量低於上限且清單非空時 SpawnOneFood，然後等待 spawnInterval，無限循環。 | [Assets/Scripts/數值系統/FoodSpawner.cs:31](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:31>) |
| `private void SpawnOneFood()` | 內部呼叫；無參數、void。隨機選 prefab/point，null 時返回。用 point.position，加上 XZ 平面的 Random.insideUnitCircle×randomRadius，Instantiate(prefab,position,point.rotation)，加入清單；不指定 parent。 | [Assets/Scripts/數值系統/FoodSpawner.cs:46](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:46>) |
| `private void CleanupDestroyedFoods()` | 每輪呼叫；無參數、void。倒序移除已 Destroy 變成 Unity null 的 GameObject，避免 RemoveAt 後漏查下一項。沒有把隱藏的食物移除。 | [Assets/Scripts/數值系統/FoodSpawner.cs:63](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:63>) |

## Unity 生命週期與設計理由

OnEnable 啟動 SpawnLoop；協同程序在第一次 yield 前就可能產生一顆。OnDisable 停止已記錄的協同程序，但不清空或銷毀生成物。

其他元件間同一生命週期的執行先後，不能只靠檔案順序或 Inspector 顯示順序判定。

## 代表性程式碼

來源：[Assets/Scripts/數值系統/FoodSpawner.cs:35](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:35>)（第 35～42 行）。

```csharp

            CleanupDestroyedFoods();

            if (_spawnedFoods.Count < maxActiveFoods && foodPrefabs.Count > 0 && spawnPoints.Count > 0)
            {
                SpawnOneFood();
            }

            yield return new WaitForSeconds(spawnInterval);

```

三個 && 條件全部成立才生成。Count>0 只能避免空清單，不能保證內容每格不是 null；實際生成仍有 null 防護。一次只生一顆，再等待四秒，因此不是開場立即鋪滿五顆。

## 對外資料的實際讀寫者

沒有 Property 或 event；foodPrefabs／spawnPoints 由 Inspector 建立，SpawnOneFood 讀取；_spawnedFoods 只有 SpawnOneFood 加入與 CleanupDestroyedFoods 移除。

## 維護時先確認

先查看本頁的實際掛載與 Inspector 值，再追蹤呼叫者。修改原始碼預設值不一定會改變既有場景的序列化值。相關問題與建議集中在 [技術檢視](../09_Technical_Review.md)，此次分析未修改程式。

[返回 Script 索引](../04_Script_Reference.md)
