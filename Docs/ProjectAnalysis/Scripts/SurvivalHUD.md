# SurvivalHUD

[Assets/Scripts/UI/SurvivalHUD.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:1>)

## 角色與配置

Class `SurvivalHUD` 繼承 `MonoBehaviour`；沒有 Interface。所屬：HUD數值。訂閱三種生存數值事件，更新三條Image.fillAmount。

Awake搜尋資料；OnEnable訂閱後SyncImmediate，OnDisable解除；Update可做Lerp。Gameplay有一個正常配置及另一個全空Fill的重複元件。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/Gameplay.unity | 2 | [Assets/Scenes/Gameplay.unity:59178](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:59178>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `survivalManager` | `[SerializeField] private SurvivalManager survivalManager;` | 是 | Awake、OnEnable、OnDisable、SyncImmediate | [Assets/Scripts/UI/SurvivalHUD.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:9>) |
| `healthFill` | `[SerializeField] private Image healthFill;     // 對應 Health Bar（生存值）` | 是 | Update、HandleHealthChanged、SyncImmediate | [Assets/Scripts/UI/SurvivalHUD.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:12>) |
| `hydrationFill` | `[SerializeField] private Image hydrationFill;  // 對應 Well-fed（缺水值）` | 是 | Update、HandleHydrationChanged、SyncImmediate | [Assets/Scripts/UI/SurvivalHUD.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:13>) |
| `hungerFill` | `[SerializeField] private Image hungerFill;     // 對應 Physical strength（飢餓值）` | 是 | Update、HandleHungerChanged、SyncImmediate | [Assets/Scripts/UI/SurvivalHUD.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:14>) |
| `smoothLerp` | `[SerializeField] private bool smoothLerp = true;` | 是 | Update、HandleHealthChanged、HandleHydrationChanged、HandleHungerChanged | [Assets/Scripts/UI/SurvivalHUD.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:17>) |
| `lerpSpeed` | `[SerializeField] private float lerpSpeed = 10f;` | 是 | UpdateFill | [Assets/Scripts/UI/SurvivalHUD.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:18>) |
| `_targetHealth` | `private float _targetHealth = 1f;` | 否 | Update、HandleHealthChanged、SyncImmediate | [Assets/Scripts/UI/SurvivalHUD.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:20>) |
| `_targetHydration` | `private float _targetHydration = 1f;` | 否 | Update、HandleHydrationChanged、SyncImmediate | [Assets/Scripts/UI/SurvivalHUD.cs:21](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:21>) |
| `_targetHunger` | `private float _targetHunger = 1f;` | 否 | Update、HandleHungerChanged、SyncImmediate | [Assets/Scripts/UI/SurvivalHUD.cs:22](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:22>) |

## Property、常數與事件

此類別未宣告Property或C# event；常數若存在已列於欄位表。

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `private void Awake()` | 缺資料參考時場景搜尋。 | [Assets/Scripts/UI/SurvivalHUD.cs:24](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:24>) |
| `private void OnEnable()` | 訂閱三數值事件，立即從Properties同步。 | [Assets/Scripts/UI/SurvivalHUD.cs:30](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:30>) |
| `private void OnDisable()` | 解除三組訂閱。 | [Assets/Scripts/UI/SurvivalHUD.cs:41](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:41>) |
| `private void Update()` | 開啟smoothLerp時更新三條Fill。 | [Assets/Scripts/UI/SurvivalHUD.cs:50](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:50>) |
| `private void HandleHealthChanged(float current, float max)` | 算生命比例Clamp01，非平滑模式直接寫Image。 | [Assets/Scripts/UI/SurvivalHUD.cs:59](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:59>) |
| `private void HandleHydrationChanged(float current, float max)` | 算水分比例Clamp01，非平滑模式直接寫Image。 | [Assets/Scripts/UI/SurvivalHUD.cs:65](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:65>) |
| `private void HandleHungerChanged(float current, float max)` | 算飽食比例Clamp01，非平滑模式直接寫Image。 | [Assets/Scripts/UI/SurvivalHUD.cs:71](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:71>) |
| `private void SyncImmediate()` | 讀三個Normalized，立即初始化目標與Image。 | [Assets/Scripts/UI/SurvivalHUD.cs:77](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:77>) |
| `private void UpdateFill(Image img, float target)` | Image存在才Lerp fillAmount；空參考會安全略過。 | [Assets/Scripts/UI/SurvivalHUD.cs:88](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:88>) |

## 代表性程式碼

目的與位置：Awake搜尋資料；OnEnable訂閱後SyncImmediate，OnDisable解除；Update可做Lerp。Gameplay有一個正常配置及另一個全空Fill的重複元件。

[Assets/Scripts/UI/SurvivalHUD.cs:30](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:30>)（第30～38行）。

```csharp
    private void OnEnable()
    {
        if (survivalManager == null) return;

        survivalManager.OnHealthChanged += HandleHealthChanged;
        survivalManager.OnHydrationChanged += HandleHydrationChanged;
        survivalManager.OnHungerChanged += HandleHungerChanged;

        SyncImmediate();
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

Awake搜尋資料；OnEnable訂閱後SyncImmediate，OnDisable解除；Update可做Lerp。Gameplay有一個正常配置及另一個全空Fill的重複元件。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
