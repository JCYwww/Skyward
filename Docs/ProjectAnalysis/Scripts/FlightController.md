# FlightController

[Assets/Scripts/Movement/FlightController.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:1>)

## 角色與配置

Class `FlightController` 繼承 `MonoBehaviour`；沒有 Interface。所屬：飛行物理。管理拍翅衝量、滑翔、偏航與速度限制。

Awake 取得 Rigidbody 並關重力；不自行 FixedUpdate，由 BirdController 驅動。ApplySpeciesTuning 會覆寫場景參數；AddForce 是 Impulse，StepFlightPhysics 另將速度拉向巡航／下沉目標。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/FlightTutorial.unity | 1 | [Assets/Scenes/FlightTutorial.unity:800](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/FlightTutorial.unity:800>) |
| Assets/Scenes/Gameplay.unity | 1 | [Assets/Scenes/Gameplay.unity:9999](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:9999>) |
| Assets/Scenes/MainMenu.unity | 1 | [Assets/Scenes/MainMenu.unity:119107](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119107>) |
| Assets/Scenes/SampleScene.unity | 1 | [Assets/Scenes/SampleScene.unity:51584](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51584>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `flapForwardImpulse` | `public float flapForwardImpulse = 6.5f; // 拍翅向前推力` | 是 | ApplySpeciesTuning、ApplyFlapImpulse | [Assets/Scripts/Movement/FlightController.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:9>) |
| `flapUpImpulse` | `public float flapUpImpulse = 3.0f;      // 拍翅向上升力` | 是 | ApplySpeciesTuning、ApplyFlapImpulse | [Assets/Scripts/Movement/FlightController.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:10>) |
| `glideCruiseSpeed` | `public float glideCruiseSpeed = 7.5f;   // 滑翔前進速度` | 是 | ApplySpeciesTuning、StepFlightPhysics | [Assets/Scripts/Movement/FlightController.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:11>) |
| `glideSinkSpeed` | `public float glideSinkSpeed = -1.0f;    // 滑翔自然下沉速度` | 是 | ApplySpeciesTuning、StepFlightPhysics | [Assets/Scripts/Movement/FlightController.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:12>) |
| `turnSpeedDegPerSec` | `public float turnSpeedDegPerSec = 70f;  // 轉向速度（度/秒，先設溫和防暈眩）` | 是 | ApplySpeciesTuning、StepFlightPhysics | [Assets/Scripts/Movement/FlightController.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:13>) |
| `maxFlightSpeed` | `public float maxFlightSpeed = 14f;      // 最高速度上限` | 是 | ApplySpeciesTuning、ClampSpeed | [Assets/Scripts/Movement/FlightController.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:14>) |
| `horizontalResponsiveness` | `public float horizontalResponsiveness = 2.0f;` | 是 | StepFlightPhysics | [Assets/Scripts/Movement/FlightController.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:15>) |
| `verticalResponsiveness` | `public float verticalResponsiveness = 2.5f;` | 是 | StepFlightPhysics | [Assets/Scripts/Movement/FlightController.cs:16](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:16>) |
| `_rb` | `private Rigidbody _rb;` | 否 | Awake、ApplyFlapImpulse、StepFlightPhysics、ClampSpeed | [Assets/Scripts/Movement/FlightController.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:18>) |

## Property、常數與事件

此類別未宣告Property或C# event；常數若存在已列於欄位表。

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `private void Awake()` | GetComponent並關閉剛體重力。 | [Assets/Scripts/Movement/FlightController.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:20>) |
| `public void ApplySpeciesTuning(BirdSpeciesData data)` | 依data覆寫巡航、拍翅、轉速、下沉與最大速度；不需要已初始化_rb。 | [Assets/Scripts/Movement/FlightController.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:26>) |
| `public void ApplyFlapImpulse(float strength)` | 限制strength為0.2～1.2，水平與向上向量組成Impulse，AddForce後ClampSpeed。 | [Assets/Scripts/Movement/FlightController.cs:38](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:38>) |
| `public void StepFlightPhysics(float rollInput)` | 偏航MoveRotation，Lerp水平巡航及垂直下沉，限制速度與X/Z角速度。 | [Assets/Scripts/Movement/FlightController.cs:47](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:47>) |
| `private Vector3 GetFlatForward()` | 回傳水平單位forward，近0時退回Vector3.forward。 | [Assets/Scripts/Movement/FlightController.cs:69](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:69>) |
| `private void ClampSpeed()` | 若三維速度超上限則保留方向縮小長度。 | [Assets/Scripts/Movement/FlightController.cs:76](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:76>) |

## 代表性程式碼

目的與位置：Awake 取得 Rigidbody 並關重力；不自行 FixedUpdate，由 BirdController 驅動。ApplySpeciesTuning 會覆寫場景參數；AddForce 是 Impulse，StepFlightPhysics 另將速度拉向巡航／下沉目標。

[Assets/Scripts/Movement/FlightController.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:26>)（第26～35行）。

```csharp
    public void ApplySpeciesTuning(BirdSpeciesData data)
    {
        if (data == null) return;

        glideCruiseSpeed = data.flightSpeed;
        flapForwardImpulse = data.flapImpulse * 1.1f;
        flapUpImpulse = data.flapImpulse * 0.5f;
        turnSpeedDegPerSec = Mathf.Clamp(data.turnSpeed * 0.55f, 45f, 110f);
        glideSinkSpeed = -Mathf.Lerp(0.8f, 1.5f, Mathf.Clamp01(data.glideDrainMultiplier - 0.6f));
        maxFlightSpeed = Mathf.Max(glideCruiseSpeed * 1.5f, 10f);
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

Awake 取得 Rigidbody 並關重力；不自行 FixedUpdate，由 BirdController 驅動。ApplySpeciesTuning 會覆寫場景參數；AddForce 是 Impulse，StepFlightPhysics 另將速度拉向巡航／下沉目標。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
