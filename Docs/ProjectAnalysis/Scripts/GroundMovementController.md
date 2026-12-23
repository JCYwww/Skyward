# GroundMovementController

[Assets/Scripts/Movement/GroundMovementController.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:1>)

## 角色與配置

Class `GroundMovementController` 繼承 `MonoBehaviour`；沒有 Interface。所屬：地面物理。射線接地，依角色自身水平朝向進行平滑走動與偏航。

Awake 快取 Rigidbody，CheckGround 寫 IsGrounded；StepGroundMovement 保留Y速度。此版不用 Camera.main；ApplySpeciesTuning 用鳥種速度與係數調整反應率。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/FlightTutorial.unity | 1 | [Assets/Scenes/FlightTutorial.unity:865](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/FlightTutorial.unity:865>) |
| Assets/Scenes/Gameplay.unity | 1 | [Assets/Scenes/Gameplay.unity:9962](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:9962>) |
| Assets/Scenes/MainMenu.unity | 1 | [Assets/Scenes/MainMenu.unity:119070](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119070>) |
| Assets/Scenes/SampleScene.unity | 1 | [Assets/Scenes/SampleScene.unity:51649](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51649>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `walkSpeed` | `public float walkSpeed = 3.0f;            // 地面行走速度（先設慢一點比較穩、不易暈）` | 是 | ApplySpeciesTuning、StepGroundMovement | [Assets/Scripts/Movement/GroundMovementController.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:9>) |
| `groundTurnSpeed` | `public float groundTurnSpeed = 45f;       // 地面轉向速度（度/秒）` | 是 | ApplySpeciesTuning、StepGroundMovement | [Assets/Scripts/Movement/GroundMovementController.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:10>) |
| `moveAcceleration` | `public float moveAcceleration = 10f;      // 加速反應` | 是 | ApplySpeciesTuning、StepGroundMovement | [Assets/Scripts/Movement/GroundMovementController.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:11>) |
| `stopDeceleration` | `public float stopDeceleration = 12f;      // 放開按鍵時停下來的速度` | 是 | ApplySpeciesTuning、StepGroundMovement | [Assets/Scripts/Movement/GroundMovementController.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:12>) |
| `groundCheckDistance` | `public float groundCheckDistance = 1.15f; // Capsule 中心往下偵測地面的距離` | 是 | CheckGround | [Assets/Scripts/Movement/GroundMovementController.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:15>) |
| `groundLayer` | `public LayerMask groundLayer = ~0;        // 地面圖層（預設全部，之後可指定地板 Layer）` | 是 | CheckGround | [Assets/Scripts/Movement/GroundMovementController.cs:16](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:16>) |
| `_rb` | `private Rigidbody _rb;` | 否 | Awake、StepGroundMovement | [Assets/Scripts/Movement/GroundMovementController.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:18>) |

## Property、常數與事件

| 宣告 | 資料用途與關係 | 來源 |
|---|---|---|
| `public bool IsGrounded { get; private set; }` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Movement/GroundMovementController.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:20>) |

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `private void Awake()` | 取得同物件Rigidbody。 | [Assets/Scripts/Movement/GroundMovementController.cs:22](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:22>) |
| `public void ApplySpeciesTuning(BirdSpeciesData data)` | 以data設定走速、轉速與加減速反應率。 | [Assets/Scripts/Movement/GroundMovementController.cs:27](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:27>) |
| `public void CheckGround()` | 向下Raycast，忽略Trigger，寫入IsGrounded。 | [Assets/Scripts/Movement/GroundMovementController.cs:37](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:37>) |
| `public void StepGroundMovement(Vector2 moveInput, float turnInput)` | 角色自身forward/right合成水平向量，限制斜走，內插速度並保留Y。 | [Assets/Scripts/Movement/GroundMovementController.cs:54](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:54>) |

## 代表性程式碼

目的與位置：Awake 快取 Rigidbody，CheckGround 寫 IsGrounded；StepGroundMovement 保留Y速度。此版不用 Camera.main；ApplySpeciesTuning 用鳥種速度與係數調整反應率。

[Assets/Scripts/Movement/GroundMovementController.cs:27](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:27>)（第27～35行）。

```csharp
    public void ApplySpeciesTuning(BirdSpeciesData data)
    {
        if (data == null) return;

        walkSpeed = data.groundMoveSpeed;
        groundTurnSpeed = Mathf.Clamp(data.turnSpeed * 0.45f, 35f, 95f); // 地面轉向別太快，防 VR 暈
        moveAcceleration = Mathf.Lerp(8f, 14f, Mathf.Clamp01(data.hopImpulseMultiplier - 0.5f));
        stopDeceleration = Mathf.Lerp(10f, 18f, Mathf.Clamp01(data.hopImpulseMultiplier - 0.5f));
    }
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

Awake 快取 Rigidbody，CheckGround 寫 IsGrounded；StepGroundMovement 保留Y速度。此版不用 Camera.main；ApplySpeciesTuning 用鳥種速度與係數調整反應率。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
