# EatPromptUI

[Assets/Scripts/UI/EatPromptUI.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:1>)

## 角色與配置

Class `EatPromptUI` 繼承 `MonoBehaviour`；沒有 Interface。所屬：互動提示。顯示食物或飲水提示，與BirdEat目標／冷卻事件連動。

Awake先隱藏；OnEnable訂閱三種通知並刷新；OnDisable解除。SafeFormat捕捉格式錯誤，模板無效時回原文字。Update只在提示隱藏且可互動時補刷新，沒有全面同步可用狀態。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/Gameplay.unity | 1 | [Assets/Scenes/Gameplay.unity:54862](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:54862>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `birdEat` | `[SerializeField] private BirdEat birdEat;` | 是 | Awake、OnEnable、OnDisable、Update、RefreshPrompt | [Assets/Scripts/UI/EatPromptUI.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:10>) |
| `promptPanel` | `[SerializeField] private GameObject promptPanel; // 提示框根物件（預設隱藏）` | 是 | Update、SetVisible | [Assets/Scripts/UI/EatPromptUI.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:11>) |
| `promptText` | `[SerializeField] private TMP_Text promptText;` | 是 | RefreshPrompt | [Assets/Scripts/UI/EatPromptUI.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:12>) |
| `foodFormat` | `[SerializeField] private string foodFormat = "Press [E] to eat";` | 是 | RefreshPrompt | [Assets/Scripts/UI/EatPromptUI.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:15>) |
| `waterFormat` | `[SerializeField] private string waterFormat = "Press [E] to drink";` | 是 | RefreshPrompt | [Assets/Scripts/UI/EatPromptUI.cs:16](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:16>) |

## Property、常數與事件

此類別未宣告Property或C# event；常數若存在已列於欄位表。

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `private void Awake()` | 缺參考搜尋BirdEat，隱藏提示。 | [Assets/Scripts/UI/EatPromptUI.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:18>) |
| `private void OnEnable()` | 訂閱兩個目標事件及冷卻結束，立即刷新。 | [Assets/Scripts/UI/EatPromptUI.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:26>) |
| `private void OnDisable()` | 解除上述三組事件。 | [Assets/Scripts/UI/EatPromptUI.cs:36](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:36>) |
| `private void Update()` | 只在面板隱藏且可互動時補刷新，不會每幀校正已顯示的內容。 | [Assets/Scripts/UI/EatPromptUI.cs:45](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:45>) |
| `private void HandleTargetFoodChanged(Food targetFood) => RefreshPrompt();` | 目標參數未直接使用，轉交RefreshPrompt。 | [Assets/Scripts/UI/EatPromptUI.cs:55](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:55>) |
| `private void HandleTargetWaterChanged(WaterSource targetWater) => RefreshPrompt();` | 目標參數未直接使用，轉交RefreshPrompt。 | [Assets/Scripts/UI/EatPromptUI.cs:56](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:56>) |
| `private void RefreshPrompt()` | Food優先；判斷CanEat／CanDrink後組提示並顯示，否則隱藏。 | [Assets/Scripts/UI/EatPromptUI.cs:58](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:58>) |
| `private static string SafeFormat(string template, params object[] args)` | static格式化輔助，空模板回空字串；FormatException時回模板；不是全域遊戲狀態。 | [Assets/Scripts/UI/EatPromptUI.cs:98](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:98>) |
| `private void SetVisible(bool visible)` | 安全切換promptPanel.SetActive。 | [Assets/Scripts/UI/EatPromptUI.cs:111](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:111>) |

## 代表性程式碼

目的與位置：Awake先隱藏；OnEnable訂閱三種通知並刷新；OnDisable解除。SafeFormat捕捉格式錯誤，模板無效時回原文字。Update只在提示隱藏且可互動時補刷新，沒有全面同步可用狀態。

[Assets/Scripts/UI/EatPromptUI.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:26>)（第26～33行）。

```csharp
    private void OnEnable()
    {
        if (birdEat == null) return;

        birdEat.OnTargetFoodChanged += HandleTargetFoodChanged;
        birdEat.OnTargetWaterChanged += HandleTargetWaterChanged;
        birdEat.OnCooldownEnded += RefreshPrompt;
        RefreshPrompt();
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

Awake先隱藏；OnEnable訂閱三種通知並刷新；OnDisable解除。SafeFormat捕捉格式錯誤，模板無效時回原文字。Update只在提示隱藏且可互動時補刷新，沒有全面同步可用狀態。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
