# BirdSpeciesData

來源：[Assets/Scripts/數值系統/BirdSpeciesData.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdSpeciesData.cs:1>)。Class `BirdSpeciesData` 繼承 `ScriptableObject`；未實作 Interface。

## 目的與系統位置

所屬：鳥種資料。把可共用的鳥種設定保存為 .asset，讓數值資料與場景元件分開。

相依：ScriptableObject；SurvivalManager 讀取。

## 實際掛載／資料實例

- `?`，fileID `11400000`，[Assets/Scripts/數值系統/PigeonData.asset:3](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/PigeonData.asset:3>)。

完整序列化值見 [場景證據](../Evidence_Inventory.md)。

## 資料如何使用

所有欄位皆 public、可由 Inspector 編輯，亦可被 C# 改寫；Min 是 Inspector 提示與限制，不是執行期完整驗證。speciesId/displayName 表示鳥種；maxHunger/hungerDrainPerSecond 現在被讀取。eatRestoreMultiplier、missionCountMultiplier、groundMoveSpeed、flightSpeed、flapImpulse 尚未接到核心功能，因此改資產不會自動改飛行速度或進食倍率。

### Field 宣告表

Inspector 欄的「是」表示 public 或 [SerializeField] 的可序列化欄位；private 執行期快取不是 Inspector 設定。表格的來源行號可查看宣告；用途段與 Method 表說明讀寫者。

| 名稱 | 型別 | 存取／修飾 | Inspector | 儲存內容與資料來源 | 宣告 |
|---|---|---|---|---|---|
| `speciesId` | `string` | public  | 是 | 鳥種 ID，目前沒有核心讀取者 | [Assets/Scripts/數值系統/BirdSpeciesData.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdSpeciesData.cs:9>) |
| `displayName` | `string` | public  | 是 | 鳥種顯示名稱，目前沒有自訂 UI 使用 | [Assets/Scripts/數值系統/BirdSpeciesData.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdSpeciesData.cs:10>) |
| `maxHunger` | `float` | public  | 是 | 最大飽食度；可被鳥種資料覆寫 | [Assets/Scripts/數值系統/BirdSpeciesData.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdSpeciesData.cs:13>) |
| `hungerDrainPerSecond` | `float` | public  | 是 | 每秒消耗率，鳥種及倍率可修改 | [Assets/Scripts/數值系統/BirdSpeciesData.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdSpeciesData.cs:14>) |
| `eatRestoreMultiplier` | `float` | public  | 是 | 預留進食倍率，尚未接線 | [Assets/Scripts/數值系統/BirdSpeciesData.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdSpeciesData.cs:15>) |
| `missionCountMultiplier` | `int` | public  | 是 | 預留任務倍率，尚未接線 | [Assets/Scripts/數值系統/BirdSpeciesData.cs:16](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdSpeciesData.cs:16>) |
| `groundMoveSpeed` | `float` | public  | 是 | 預留地面速度，未套用 GroundMovementController | [Assets/Scripts/數值系統/BirdSpeciesData.cs:19](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdSpeciesData.cs:19>) |
| `flightSpeed` | `float` | public  | 是 | 預留飛行速度，未套用 FlightController | [Assets/Scripts/數值系統/BirdSpeciesData.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdSpeciesData.cs:20>) |
| `flapImpulse` | `float` | public  | 是 | 預留拍翅係數，未套用 FlightController | [Assets/Scripts/數值系統/BirdSpeciesData.cs:21](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdSpeciesData.cs:21>) |

### Property 與事件

Property 的 `=>` 是唯讀計算或讀值的簡寫；`{ get; private set; }` 讓外部讀取、內部修改。C# event 要由程式 `+=` 訂閱，不能直接在 Inspector 拖曳綁定。

| 宣告 | 誰讀取／接收、作用 | 來源 |
|---|---|---|

此類別沒有 Property 或 C# event。

## Method、呼叫者與影響

| Method 宣告 | 參數、回傳、呼叫時機及副作用 | 來源 |
|---|---|---|

此類別沒有 Method；只宣告資料欄位。

## Unity 生命週期與設計理由

沒有生命週期函式或 Method；由 SurvivalManager.Start 讀取。CreateAssetMenu 提供 Editor 建立資產的選單。

其他元件間同一生命週期的執行先後，不能只靠檔案順序或 Inspector 顯示順序判定。

## 代表性程式碼

來源：[Assets/Scripts/數值系統/BirdSpeciesData.cs:5](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdSpeciesData.cs:5>)（第 5～21 行）。

```csharp

[CreateAssetMenu(fileName = "NewBirdSpecies", menuName = "Skyward VR/Bird Species Data")]
public class BirdSpeciesData : ScriptableObject
{
    [Header("基本資料")]
    public string speciesId = "pigeon";
    public string displayName = "鴿子";

    [Header("生存數值設定")]
    [Min(1f)] public float maxHunger = 100f;
    [Min(0f)] public float hungerDrainPerSecond = 1.5f;
    [Min(0.1f)] public float eatRestoreMultiplier = 1f;
    [Min(1)] public int missionCountMultiplier = 1;

    [Header("移動與飛行參考參數")]
    [Min(0.1f)] public float groundMoveSpeed = 4f;
    [Min(0.1f)] public float flightSpeed = 8f;
    [Min(0.1f)] public float flapImpulse = 5f;

```

ScriptableObject 不是要掛在 GameObject 的 MonoBehaviour。CreateAssetMenu 的 fileName 是建立檔案時的建議名稱，menuName 是選單位置；PigeonData.asset 是本類別的實際資料實例。

## 對外資料的實際讀寫者

沒有 Property 或 event；SurvivalManager.ApplySpeciesData 只讀 data.maxHunger 與 data.hungerDrainPerSecond，其他 public 欄位目前沒有核心外部讀取或寫入。

## 維護時先確認

先查看本頁的實際掛載與 Inspector 值，再追蹤呼叫者。修改原始碼預設值不一定會改變既有場景的序列化值。相關問題與建議集中在 [技術檢視](../09_Technical_Review.md)，此次分析未修改程式。

[返回 Script 索引](../04_Script_Reference.md)
