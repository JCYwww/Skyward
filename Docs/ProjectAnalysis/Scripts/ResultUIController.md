# ResultUIController

[Assets/Scripts/UI/ResultUIController.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultUIController.cs:1>)

## 角色與配置

Class `ResultUIController` 繼承 `MonoBehaviour`；沒有 Interface。所屬：獨立結算場景。Result.Start 讀PlayerPrefs摘要，顯示pass/fall及星數。

PlayAgain可刪原因／星數後載入Gameplay，BackToMainMenu載入MainMenu。但目前Result沒有綁到這兩個方法的按鈕；不可把方法存在等同UI已可操作。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/Result.unity | 1 | [Assets/Scenes/Result.unity:1747](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Result.unity:1747>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `backgroundObject` | `[SerializeField] private GameObject backgroundObject;` | 是 | Start | [Assets/Scripts/UI/ResultUIController.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultUIController.cs:9>) |
| `passObject` | `[SerializeField] private GameObject passObject;` | 是 | Start | [Assets/Scripts/UI/ResultUIController.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultUIController.cs:10>) |
| `fallObject` | `[SerializeField] private GameObject fallObject;` | 是 | Start | [Assets/Scripts/UI/ResultUIController.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultUIController.cs:11>) |
| `starObjects` | `[SerializeField] private GameObject[] starObjects;` | 是 | ApplyStars | [Assets/Scripts/UI/ResultUIController.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultUIController.cs:14>) |
| `gameplaySceneName` | `[SerializeField] private string gameplaySceneName = "Gameplay";` | 是 | PlayAgain | [Assets/Scripts/UI/ResultUIController.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultUIController.cs:17>) |
| `mainMenuSceneName` | `[SerializeField] private string mainMenuSceneName = "MainMenu";` | 是 | BackToMainMenu | [Assets/Scripts/UI/ResultUIController.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultUIController.cs:18>) |

## Property、常數與事件

此類別未宣告Property或C# event；常數若存在已列於欄位表。

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `private void Start()` | 讀持久化原因／星數並顯示，timeScale設1。 | [Assets/Scripts/UI/ResultUIController.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultUIController.cs:20>) |
| `private void ApplyStars(int starCount)` | 依starCount切各星物件。 | [Assets/Scripts/UI/ResultUIController.cs:36](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultUIController.cs:36>) |
| `public void PlayAgain()` | 刪原因及星數，保留其餘摘要鍵；載入gameplaySceneName。 | [Assets/Scripts/UI/ResultUIController.cs:47](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultUIController.cs:47>) |
| `public void BackToMainMenu()` | 載入mainMenuSceneName；目前Result沒有綁定這入口。 | [Assets/Scripts/UI/ResultUIController.cs:58](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultUIController.cs:58>) |

## 代表性程式碼

目的與位置：PlayAgain可刪原因／星數後載入Gameplay，BackToMainMenu載入MainMenu。但目前Result沒有綁到這兩個方法的按鈕；不可把方法存在等同UI已可操作。

[Assets/Scripts/UI/ResultUIController.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultUIController.cs:20>)（第20～33行）。

```csharp
    private void Start()
    {
        Time.timeScale = 1f;

        string reason = PlayerPrefs.GetString(MissionManager.ResultReasonKey, "Starved");
        int stars = PlayerPrefs.GetInt(MissionManager.ResultStarsKey, 0);

        bool isPass = reason == "MissionComplete" || reason == "ReachGoal";

        if (backgroundObject != null) backgroundObject.SetActive(true);
        if (passObject != null) passObject.SetActive(isPass);
        if (fallObject != null) fallObject.SetActive(!isPass);

        ApplyStars(isPass ? stars : 0);
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

PlayAgain可刪原因／星數後載入Gameplay，BackToMainMenu載入MainMenu。但目前Result沒有綁到這兩個方法的按鈕；不可把方法存在等同UI已可操作。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
