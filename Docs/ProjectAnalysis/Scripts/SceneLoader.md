# SceneLoader

[Assets/Scripts/Core/SceneLoader.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Core/SceneLoader.cs:1>)

## 角色與配置

Class `SceneLoader` 繼承 `MonoBehaviour`；沒有 Interface。所屬：選單／場景。提供 MainMenu、CharacterSelect、FlightTutorial、Gameplay、Result 與 QuitGame 的公開 UI 入口。

公開方法只做硬編碼名稱的同步 LoadScene 或 Application.Quit；FlightTutorial 不在目前 Build Settings，呼叫會缺可載入的建置場景。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/MainMenu.unity | 1 | [Assets/Scenes/MainMenu.unity:67210](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:67210>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|

## Property、常數與事件

此類別未宣告Property或C# event；常數若存在已列於欄位表。

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `public void LoadMainMenu()` | 公開UI入口：SceneManager.LoadScene載入方法名稱所示Scene；需在Build Settings啟用。 | [Assets/Scripts/Core/SceneLoader.cs:8](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Core/SceneLoader.cs:8>) |
| `public void LoadCharacterSelect()` | 公開UI入口：SceneManager.LoadScene載入方法名稱所示Scene；需在Build Settings啟用。 | [Assets/Scripts/Core/SceneLoader.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Core/SceneLoader.cs:14>) |
| `public void LoadFlightTutorial()` | 公開UI入口：SceneManager.LoadScene載入方法名稱所示Scene；需在Build Settings啟用。 | [Assets/Scripts/Core/SceneLoader.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Core/SceneLoader.cs:20>) |
| `public void LoadGameplay()` | 公開UI入口：SceneManager.LoadScene載入方法名稱所示Scene；需在Build Settings啟用。 | [Assets/Scripts/Core/SceneLoader.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Core/SceneLoader.cs:26>) |
| `public void LoadResult()` | 公開UI入口：SceneManager.LoadScene載入方法名稱所示Scene；需在Build Settings啟用。 | [Assets/Scripts/Core/SceneLoader.cs:32](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Core/SceneLoader.cs:32>) |
| `public void QuitGame()` | 公開UI入口：Application.Quit，Editor中不代表應用已退出。 | [Assets/Scripts/Core/SceneLoader.cs:38](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Core/SceneLoader.cs:38>) |

## 代表性程式碼

目的與位置：公開方法只做硬編碼名稱的同步 LoadScene 或 Application.Quit；FlightTutorial 不在目前 Build Settings，呼叫會缺可載入的建置場景。

[Assets/Scripts/Core/SceneLoader.cs:8](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Core/SceneLoader.cs:8>)（第8～11行）。

```csharp
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

公開方法只做硬編碼名稱的同步 LoadScene 或 Application.Quit；FlightTutorial 不在目前 Build Settings，呼叫會缺可載入的建置場景。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
