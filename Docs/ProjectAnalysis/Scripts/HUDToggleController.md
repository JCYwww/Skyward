# HUDToggleController

[Assets/Scripts/UI/HUDToggleController.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:1>)

## 角色與配置

Class `HUDToggleController` 繼承 `MonoBehaviour`；沒有 Interface。所屬：HUD收合。按頭像、鍵盤或VR操作切換部分HUD物件與Behaviour。

Awake加入Button listener並套初值；OnDestroy移除listener。OnEnable/Disable處理Action，Update讀鍵盤及WasPressedThisFrame。場景鍵盤是Tab（不是C#預設H），只切一個uiRoot，沒有要停用的Behaviour。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/Gameplay.unity | 1 | [Assets/Scenes/Gameplay.unity:72978](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:72978>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `avatarButton` | `[SerializeField] private Button avatarButton;` | 是 | Awake、OnDestroy | [Assets/Scripts/UI/HUDToggleController.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:10>) |
| `enableKeyboardToggle` | `[SerializeField] private bool enableKeyboardToggle = true;` | 是 | Update | [Assets/Scripts/UI/HUDToggleController.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:13>) |
| `keyboardToggleKey` | `[SerializeField] private KeyCode keyboardToggleKey = KeyCode.H; // 可改 Tab / M` | 是 | Update | [Assets/Scripts/UI/HUDToggleController.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:14>) |
| `vrToggleAction` | `[SerializeField] private InputActionProperty vrToggleAction;` | 是 | OnEnable、OnDisable、Update | [Assets/Scripts/UI/HUDToggleController.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:17>) |
| `uiRootsToToggle` | `[SerializeField] private GameObject[] uiRootsToToggle;` | 是 | SetUIVisible | [Assets/Scripts/UI/HUDToggleController.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:20>) |
| `behavioursToDisableWhenHidden` | `[SerializeField] private Behaviour[] behavioursToDisableWhenHidden;` | 是 | SetUIVisible | [Assets/Scripts/UI/HUDToggleController.cs:23](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:23>) |
| `startVisible` | `[SerializeField] private bool startVisible = true;` | 是 | Awake | [Assets/Scripts/UI/HUDToggleController.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:26>) |
| `_isVisible` | `private bool _isVisible;` | 否 | ToggleUI、SetUIVisible | [Assets/Scripts/UI/HUDToggleController.cs:28](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:28>) |

## Property、常數與事件

此類別未宣告Property或C# event；常數若存在已列於欄位表。

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `private void Awake()` | Button.AddListener ToggleUI，套startVisible。 | [Assets/Scripts/UI/HUDToggleController.cs:30](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:30>) |
| `private void OnEnable()` | 啟用VR Action。 | [Assets/Scripts/UI/HUDToggleController.cs:38](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:38>) |
| `private void OnDisable()` | 只停用非共用Reference的Action。 | [Assets/Scripts/UI/HUDToggleController.cs:44](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:44>) |
| `private void OnDestroy()` | 移除Button listener。 | [Assets/Scripts/UI/HUDToggleController.cs:50](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:50>) |
| `private void Update()` | Legacy編譯條件內讀鍵盤，另讀VR按下；任一成立ToggleUI。 | [Assets/Scripts/UI/HUDToggleController.cs:56](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:56>) |
| `public void ToggleUI()` | 反轉_isVisible並轉交SetUIVisible。 | [Assets/Scripts/UI/HUDToggleController.cs:72](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:72>) |
| `public void SetUIVisible(bool visible)` | 寫旗標，切指定GameObject與Behaviour，空項目略過。 | [Assets/Scripts/UI/HUDToggleController.cs:77](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:77>) |

## 代表性程式碼

目的與位置：Awake加入Button listener並套初值；OnDestroy移除listener。OnEnable/Disable處理Action，Update讀鍵盤及WasPressedThisFrame。場景鍵盤是Tab（不是C#預設H），只切一個uiRoot，沒有要停用的Behaviour。

[Assets/Scripts/UI/HUDToggleController.cs:77](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:77>)（第77～96行）。

```csharp
    public void SetUIVisible(bool visible)
    {
        _isVisible = visible;

        if (uiRootsToToggle != null)
        {
            foreach (var go in uiRootsToToggle)
            {
                if (go != null)
                    go.SetActive(visible);
            }
        }

        if (behavioursToDisableWhenHidden != null)
        {
            foreach (var b in behavioursToDisableWhenHidden)
            {
                if (b != null)
                    b.enabled = visible;
            }
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

Awake加入Button listener並套初值；OnDestroy移除listener。OnEnable/Disable處理Action，Update讀鍵盤及WasPressedThisFrame。場景鍵盤是Tab（不是C#預設H），只切一個uiRoot，沒有要停用的Behaviour。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
