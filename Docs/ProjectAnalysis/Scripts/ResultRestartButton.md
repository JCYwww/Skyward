# ResultRestartButton

[Assets/Scripts/UI/ResultRestartButton.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultRestartButton.cs:1>)

## 角色與配置

Class `ResultRestartButton` 繼承 `MonoBehaviour`；沒有 Interface。所屬：重玩。提供場內重玩Button入口，有整場重載與原地開關兩個分支。

Gameplay已綁RestartGame且reloadCurrentScene=1，會重載Gameplay。原地分支只隱藏結算、啟用指定Behaviour，ResetMission/ResetSurvival是註解，取消勾選不會真的重設資料。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/Gameplay.unity | 1 | [Assets/Scenes/Gameplay.unity:14966](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:14966>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `missionManager` | `[SerializeField] private MissionManager missionManager;` | 是 | RestartGame | [Assets/Scripts/UI/ResultRestartButton.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultRestartButton.cs:9>) |
| `survivalManager` | `[SerializeField] private SurvivalManager survivalManager;` | 是 | RestartGame | [Assets/Scripts/UI/ResultRestartButton.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultRestartButton.cs:10>) |
| `resultOverlayRoot` | `[SerializeField] private GameObject resultOverlayRoot;` | 是 | RestartGame | [Assets/Scripts/UI/ResultRestartButton.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultRestartButton.cs:13>) |
| `behavioursToEnable` | `[SerializeField] private Behaviour[] behavioursToEnable;` | 是 | RestartGame | [Assets/Scripts/UI/ResultRestartButton.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultRestartButton.cs:14>) |
| `reloadCurrentScene` | `[SerializeField] private bool reloadCurrentScene = false;` | 是 | RestartGame | [Assets/Scripts/UI/ResultRestartButton.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultRestartButton.cs:17>) |

## Property、常數與事件

此類別未宣告Property或C# event；常數若存在已列於欄位表。

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `public void RestartGame()` | Gameplay配置走整場重載；另一路只開關UI／Behaviour，Reset方法皆為註解。 | [Assets/Scripts/UI/ResultRestartButton.cs:19](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultRestartButton.cs:19>) |

## 代表性程式碼

目的與位置：Gameplay已綁RestartGame且reloadCurrentScene=1，會重載Gameplay。原地分支只隱藏結算、啟用指定Behaviour，ResetMission/ResetSurvival是註解，取消勾選不會真的重設資料。

[Assets/Scripts/UI/ResultRestartButton.cs:24](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultRestartButton.cs:24>)（第24～29行）。

```csharp
        // 2. 選項 A：整包重載目前場景（最乾淨，不會殘留食物/狀態）
        if (reloadCurrentScene)
        {
            Scene current = SceneManager.GetActiveScene();
            SceneManager.LoadScene(current.name);
            return;
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

Gameplay已綁RestartGame且reloadCurrentScene=1，會重載Gameplay。原地分支只隱藏結算、啟用指定Behaviour，ResetMission/ResetSurvival是註解，取消勾選不會真的重設資料。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
