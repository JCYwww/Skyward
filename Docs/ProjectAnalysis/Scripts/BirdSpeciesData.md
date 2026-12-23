# BirdSpeciesData

[Assets/Scripts/Bird/BirdSpeciesData.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesData.cs:1>)

## 角色與配置

Class `BirdSpeciesData` 繼承 `ScriptableObject`；沒有 Interface。所屬：鳥種資料。可建立 .asset 的 ScriptableObject，把鳥種設定與行為分開。

共用設定不是玩家存檔。現有地面／飛行／生存已讀取部分欄位；eatRestoreMultiplier、missionCountMultiplier、airDrag 未被核心使用；glideDrainMultiplier 目前影響下沉而非數值消耗。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/PigeonData.asset | 1 | [Assets/PigeonData.asset:3](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/PigeonData.asset:3>) |
| Assets/BirdData/PigeonData.asset | 1 | [Assets/BirdData/PigeonData.asset:3](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/BirdData/PigeonData.asset:3>) |
| Assets/BirdData/SparrowData.asset | 1 | [Assets/BirdData/SparrowData.asset:3](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/BirdData/SparrowData.asset:3>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `speciesId` | `public string speciesId = "pigeon";` | 是 | 宣告／Property／外部資料入口；詳前文 | [Assets/Scripts/Bird/BirdSpeciesData.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesData.cs:9>) |
| `displayName` | `public string displayName = "鴿子";` | 是 | 宣告／Property／外部資料入口；詳前文 | [Assets/Scripts/Bird/BirdSpeciesData.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesData.cs:10>) |
| `maxHunger` | `[Min(1f)] public float maxHunger = 100f;` | 是 | 宣告／Property／外部資料入口；詳前文 | [Assets/Scripts/Bird/BirdSpeciesData.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesData.cs:13>) |
| `hungerDrainPerSecond` | `[Min(0f)] public float hungerDrainPerSecond = 1.5f;` | 是 | 宣告／Property／外部資料入口；詳前文 | [Assets/Scripts/Bird/BirdSpeciesData.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesData.cs:14>) |
| `eatRestoreMultiplier` | `[Min(0.1f)] public float eatRestoreMultiplier = 1f;` | 是 | 宣告／Property／外部資料入口；詳前文 | [Assets/Scripts/Bird/BirdSpeciesData.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesData.cs:15>) |
| `missionCountMultiplier` | `[Min(1)] public int missionCountMultiplier = 1;` | 是 | 宣告／Property／外部資料入口；詳前文 | [Assets/Scripts/Bird/BirdSpeciesData.cs:16](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesData.cs:16>) |
| `groundMoveSpeed` | `[Min(0.1f)] public float groundMoveSpeed = 4f;` | 是 | 宣告／Property／外部資料入口；詳前文 | [Assets/Scripts/Bird/BirdSpeciesData.cs:19](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesData.cs:19>) |
| `flightSpeed` | `[Min(0.1f)] public float flightSpeed = 8f;` | 是 | 宣告／Property／外部資料入口；詳前文 | [Assets/Scripts/Bird/BirdSpeciesData.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesData.cs:20>) |
| `flapImpulse` | `[Min(0.1f)] public float flapImpulse = 5f;` | 是 | 宣告／Property／外部資料入口；詳前文 | [Assets/Scripts/Bird/BirdSpeciesData.cs:21](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesData.cs:21>) |
| `turnSpeed` | `[Min(0.1f)] public float turnSpeed = 120f;           // 轉向速度（度/秒）：Sparrow 可設較高` | 是 | 宣告／Property／外部資料入口；詳前文 | [Assets/Scripts/Bird/BirdSpeciesData.cs:24](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesData.cs:24>) |
| `hopImpulseMultiplier` | `[Range(0.1f, 2f)] public float hopImpulseMultiplier = 1f; // 地面跳躍/彈跳感：Sparrow 可較高` | 是 | 宣告／Property／外部資料入口；詳前文 | [Assets/Scripts/Bird/BirdSpeciesData.cs:25](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesData.cs:25>) |
| `glideDrainMultiplier` | `[Range(0.2f, 2f)] public float glideDrainMultiplier = 1f; // 滑翔耗能倍率：Pigeon 可較省力` | 是 | 宣告／Property／外部資料入口；詳前文 | [Assets/Scripts/Bird/BirdSpeciesData.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesData.cs:26>) |
| `airDrag` | `[Range(0.1f, 1f)] public float airDrag = 0.4f;            // 空中減速/煞車感` | 是 | 宣告／Property／外部資料入口；詳前文 | [Assets/Scripts/Bird/BirdSpeciesData.cs:27](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesData.cs:27>) |

## Property、常數與事件

此類別未宣告Property或C# event；常數若存在已列於欄位表。

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|

此型別只有資料宣告，沒有Unity生命週期或Method。

## 代表性程式碼

目的與位置：共用設定不是玩家存檔。現有地面／飛行／生存已讀取部分欄位；eatRestoreMultiplier、missionCountMultiplier、airDrag 未被核心使用；glideDrainMultiplier 目前影響下沉而非數值消耗。

[Assets/Scripts/Bird/BirdSpeciesData.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesData.cs:12>)（第12～27行）。

```csharp
    [Header("生存數值設定")]
    [Min(1f)] public float maxHunger = 100f;
    [Min(0f)] public float hungerDrainPerSecond = 1.5f;
    [Min(0.1f)] public float eatRestoreMultiplier = 1f;
    [Min(1)] public int missionCountMultiplier = 1;

    [Header("移動與飛行參考參數")]
    [Min(0.1f)] public float groundMoveSpeed = 4f;
    [Min(0.1f)] public float flightSpeed = 8f;
    [Min(0.1f)] public float flapImpulse = 5f;

    [Header("操控與手感差異")]
    [Min(0.1f)] public float turnSpeed = 120f;           // 轉向速度（度/秒）：Sparrow 可設較高
    [Range(0.1f, 2f)] public float hopImpulseMultiplier = 1f; // 地面跳躍/彈跳感：Sparrow 可較高
    [Range(0.2f, 2f)] public float glideDrainMultiplier = 1f; // 滑翔耗能倍率：Pigeon 可較省力
    [Range(0.1f, 1f)] public float airDrag = 0.4f;            // 空中減速/煞車感
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

共用設定不是玩家存檔。現有地面／飛行／生存已讀取部分欄位；eatRestoreMultiplier、missionCountMultiplier、airDrag 未被核心使用；glideDrainMultiplier 目前影響下沉而非數值消耗。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
