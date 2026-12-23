# ResultOverlayController

[Assets/Scripts/UI/ResultOverlayController.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:1>)

## 角色與配置

Class `ResultOverlayController` 繼承 `MonoBehaviour`；沒有 Interface。所屬：場內結算。訂閱OnGameEnded，停用設定清單並顯示成功／失敗／星數。

Awake隱藏Overlay，OnEnable/Disable訂閱。HandleGameEnded優先讀當局GetPreviewStars。PlayAgain刪四項摘要並重載目前Scene；BackToMainMenu切選單。Gameplay停止清單目前錯指Image。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/Gameplay.unity | 1 | [Assets/Scenes/Gameplay.unity:37696](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:37696>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `missionManager` | `[SerializeField] private MissionManager missionManager;` | 是 | Awake、OnEnable、OnDisable、HandleGameEnded | [Assets/Scripts/UI/ResultOverlayController.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:9>) |
| `overlayRoot` | `[SerializeField] private GameObject overlayRoot;     // 預設關閉` | 是 | Awake、HandleGameEnded | [Assets/Scripts/UI/ResultOverlayController.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:12>) |
| `backgroundObject` | `[SerializeField] private GameObject backgroundObject;` | 是 | HandleGameEnded | [Assets/Scripts/UI/ResultOverlayController.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:13>) |
| `passObject` | `[SerializeField] private GameObject passObject;` | 是 | HandleGameEnded | [Assets/Scripts/UI/ResultOverlayController.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:14>) |
| `fallObject` | `[SerializeField] private GameObject fallObject;` | 是 | HandleGameEnded | [Assets/Scripts/UI/ResultOverlayController.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:15>) |
| `starObjects` | `[SerializeField] private GameObject[] starObjects;   // star_1, star_2, star_3` | 是 | HandleGameEnded | [Assets/Scripts/UI/ResultOverlayController.cs:16](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:16>) |
| `gameplayObjectsToDisable` | `[SerializeField] private GameObject[] gameplayObjectsToDisable;` | 是 | HandleGameEnded | [Assets/Scripts/UI/ResultOverlayController.cs:19](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:19>) |
| `behavioursToDisable` | `[SerializeField] private Behaviour[] behavioursToDisable; // 例如 BirdController、EatPromptUI` | 是 | HandleGameEnded | [Assets/Scripts/UI/ResultOverlayController.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:20>) |

## Property、常數與事件

此類別未宣告Property或C# event；常數若存在已列於欄位表。

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `private void Awake()` | 缺Manager搜尋，隱藏Overlay。 | [Assets/Scripts/UI/ResultOverlayController.cs:22](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:22>) |
| `private void OnEnable()` | 訂閱OnGameEnded。 | [Assets/Scripts/UI/ResultOverlayController.cs:31](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:31>) |
| `private void OnDisable()` | 解除OnGameEnded。 | [Assets/Scripts/UI/ResultOverlayController.cs:37](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:37>) |
| `private void HandleGameEnded(string reason)` | 先停用清單，優先取當局星、設pass/fall/star並開Overlay。 | [Assets/Scripts/UI/ResultOverlayController.cs:43](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:43>) |
| `public void PlayAgain()` | 還原timeScale、刪四項摘要並Save，重載目前buildIndex。 | [Assets/Scripts/UI/ResultOverlayController.cs:77](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:77>) |
| `public void BackToMainMenu(string mainMenuSceneName = "MainMenu")` | 還原timeScale，載入參數（預設MainMenu）；沒有重設hasStarted。 | [Assets/Scripts/UI/ResultOverlayController.cs:89](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:89>) |

## 代表性程式碼

目的與位置：Awake隱藏Overlay，OnEnable/Disable訂閱。HandleGameEnded優先讀當局GetPreviewStars。PlayAgain刪四項摘要並重載目前Scene；BackToMainMenu切選單。Gameplay停止清單目前錯指Image。

[Assets/Scripts/UI/ResultOverlayController.cs:43](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:43>)（第43～72行）。

```csharp
    private void HandleGameEnded(string reason)
    {
        // 1. 停用玩法物件與互動元件
        foreach (var go in gameplayObjectsToDisable)
            if (go != null) go.SetActive(false);

        foreach (var b in behavioursToDisable)
            if (b != null) b.enabled = false;

        // 2. 直接向 MissionManager 取當局星星數（找不到才 fallback 讀 PlayerPrefs）
        int stars = missionManager != null
            ? missionManager.GetPreviewStars(reason)
            : PlayerPrefs.GetInt(MissionManager.ResultStarsKey, 0);

        bool isPass = reason == "MissionComplete" || reason == "ReachGoal";

        if (backgroundObject != null) backgroundObject.SetActive(true);
        if (passObject != null) passObject.SetActive(isPass);
        if (fallObject != null) fallObject.SetActive(!isPass);

        int activeStars = isPass ? stars : 0;
        if (starObjects != null)
        {
            for (int i = 0; i < starObjects.Length; i++)
                if (starObjects[i] != null) starObjects[i].SetActive(i < activeStars);
        }

        // 3. 顯示 Overlay
        if (overlayRoot != null)
            overlayRoot.SetActive(true);
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

Awake隱藏Overlay，OnEnable/Disable訂閱。HandleGameEnded優先讀當局GetPreviewStars。PlayAgain刪四項摘要並重載目前Scene；BackToMainMenu切選單。Gameplay停止清單目前錯指Image。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
