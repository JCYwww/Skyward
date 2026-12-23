# BirdController

[Assets/Scripts/Movement/BirdController.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:1>)

## 角色與配置

Class `BirdController` 繼承 `MonoBehaviour`；沒有 Interface。所屬：移動協調。統一取樣手勢、讀鍵盤、判斷空中／地面並分派物理。

Awake 快取必要元件；Update 保存 Space；FixedUpdate 用手勢或鍵盤取得輸入，依世界Y與接地決定分支。新版沒有 VR InputAction，亦沒有 Grip 緩降。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/FlightTutorial.unity | 1 | [Assets/Scenes/FlightTutorial.unity:783](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/FlightTutorial.unity:783>) |
| Assets/Scenes/Gameplay.unity | 1 | [Assets/Scenes/Gameplay.unity:9982](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:9982>) |
| Assets/Scenes/MainMenu.unity | 1 | [Assets/Scenes/MainMenu.unity:119090](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119090>) |
| Assets/Scenes/SampleScene.unity | 1 | [Assets/Scenes/SampleScene.unity:51567](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51567>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `enableKeyboardTest` | `public bool enableKeyboardTest = true;` | 是 | Update、FixedUpdate | [Assets/Scripts/Movement/BirdController.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:9>) |
| `takeoffAltitudeThreshold` | `public float takeoffAltitudeThreshold = 1.45f;` | 是 | FixedUpdate | [Assets/Scripts/Movement/BirdController.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:12>) |
| `fallbackWalkSpeed` | `public float fallbackWalkSpeed = 3.0f;` | 是 | StepFallbackGroundMovement | [Assets/Scripts/Movement/BirdController.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:15>) |
| `fallbackTurnSpeed` | `public float fallbackTurnSpeed = 45f;` | 是 | StepFallbackGroundMovement | [Assets/Scripts/Movement/BirdController.cs:16](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:16>) |
| `fallbackGroundCheckDistance` | `public float fallbackGroundCheckDistance = 1.15f;` | 是 | FixedUpdate | [Assets/Scripts/Movement/BirdController.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:17>) |
| `_rb` | `private Rigidbody _rb;` | 否 | Awake、FixedUpdate、StepFallbackGroundMovement | [Assets/Scripts/Movement/BirdController.cs:19](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:19>) |
| `_detector` | `private FlightMotionDetector _detector;` | 否 | Awake、FixedUpdate | [Assets/Scripts/Movement/BirdController.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:20>) |
| `_flight` | `private FlightController _flight;` | 否 | Awake、FixedUpdate | [Assets/Scripts/Movement/BirdController.cs:21](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:21>) |
| `_ground` | `private GroundMovementController _ground;` | 否 | Awake、FixedUpdate | [Assets/Scripts/Movement/BirdController.cs:22](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:22>) |
| `_testFlapRequested` | `private bool _testFlapRequested;` | 否 | Update、FixedUpdate | [Assets/Scripts/Movement/BirdController.cs:24](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:24>) |
| `_isAirborne` | `private bool _isAirborne;` | 否 | FixedUpdate | [Assets/Scripts/Movement/BirdController.cs:25](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:25>) |
| `_isGroundedFallback` | `private bool _isGroundedFallback;` | 否 | FixedUpdate | [Assets/Scripts/Movement/BirdController.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:26>) |

## Property、常數與事件

此類別未宣告Property或C# event；常數若存在已列於欄位表。

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `private void Awake()` | 同物件取得Rigidbody、感測器、飛行與選填地面元件。 | [Assets/Scripts/Movement/BirdController.cs:28](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:28>) |
| `private void Update()` | 鍵盤測試啟用時將Space瞬間按下存成旗標。 | [Assets/Scripts/Movement/BirdController.cs:36](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:36>) |
| `private void FixedUpdate()` | 接地→SampleMotion→TryConsumeFlap→鍵盤／Roll輸入→加衝量→世界Y判斷→互斥分派物理。 | [Assets/Scripts/Movement/BirdController.cs:44](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:44>) |
| `private void StepFallbackGroundMovement(Vector2 moveInput, float turnInput)` | 缺地面元件時使用自身方向、備援速度與固定Lerp率；保留Y。 | [Assets/Scripts/Movement/BirdController.cs:138](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:138>) |

## 代表性程式碼

目的與位置：Awake 快取必要元件；Update 保存 Space；FixedUpdate 用手勢或鍵盤取得輸入，依世界Y與接地決定分支。新版沒有 VR InputAction，亦沒有 Grip 緩降。

[Assets/Scripts/Movement/BirdController.cs:65](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:65>)（第65～81行）。

```csharp
        _detector.SampleMotion();

        // 2. 檢查拍翅觸發（手勢或 Space 測試鍵）
        bool hasFlap = false;
        float flapPower = 1f;

        if (_detector.TryConsumeFlap(out float motionPower))
        {
            hasFlap = true;
            flapPower = motionPower;
        }
        else if (enableKeyboardTest && _testFlapRequested)
        {
            hasFlap = true;
            flapPower = 1f;
        }
        _testFlapRequested = false;
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

Awake 快取必要元件；Update 保存 Space；FixedUpdate 用手勢或鍵盤取得輸入，依世界Y與接地決定分支。新版沒有 VR InputAction，亦沒有 Grip 緩降。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
