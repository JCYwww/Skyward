# FlightMotionDetector

[Assets/Scripts/Movement/FlightMotionDetector.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:1>)

## 角色與配置

Class `FlightMotionDetector` 繼承 `MonoBehaviour`；沒有 Interface。所屬：手勢感測。從雙手 localPosition 計算 RollInput 與拍翅強度。

沒有自己 Update，由 BirdController 呼叫。SampleMotion 先更新歷史位置，緊接 TryConsumeFlap 再計速度，導致差值被清掉；RollInput 高低差判斷不依賴該速度差。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/FlightTutorial.unity | 1 | [Assets/Scenes/FlightTutorial.unity:820](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/FlightTutorial.unity:820>) |
| Assets/Scenes/Gameplay.unity | 1 | [Assets/Scenes/Gameplay.unity:10019](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:10019>) |
| Assets/Scenes/MainMenu.unity | 1 | [Assets/Scenes/MainMenu.unity:119127](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119127>) |
| Assets/Scenes/SampleScene.unity | 1 | [Assets/Scenes/SampleScene.unity:51604](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51604>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `leftHand` | `public Transform leftHand;` | 是 | SampleMotion、TryConsumeFlap | [Assets/Scripts/Movement/FlightMotionDetector.cs:8](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:8>) |
| `rightHand` | `public Transform rightHand;` | 是 | SampleMotion、TryConsumeFlap | [Assets/Scripts/Movement/FlightMotionDetector.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:9>) |
| `flapDownSpeedThreshold` | `public float flapDownSpeedThreshold = 1.2f; // 向下揮動速度門檻 (m/s)` | 是 | TryConsumeFlap | [Assets/Scripts/Movement/FlightMotionDetector.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:12>) |
| `flapCooldown` | `public float flapCooldown = 0.25f;          // 防重複觸發冷卻 (秒)` | 是 | TryConsumeFlap | [Assets/Scripts/Movement/FlightMotionDetector.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:13>) |
| `rollHeightRange` | `public float rollHeightRange = 0.35f;       // 雙手高度差滿轉向基準 (m)` | 是 | SampleMotion | [Assets/Scripts/Movement/FlightMotionDetector.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:14>) |
| `rollDeadZone` | `public float rollDeadZone = 0.05f;          // 輕微手抖死區` | 是 | SampleMotion | [Assets/Scripts/Movement/FlightMotionDetector.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:15>) |
| `_prevLeftPos` | `private Vector3 _prevLeftPos;` | 否 | SampleMotion、TryConsumeFlap | [Assets/Scripts/Movement/FlightMotionDetector.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:17>) |
| `_prevRightPos` | `private Vector3 _prevRightPos;` | 否 | SampleMotion、TryConsumeFlap | [Assets/Scripts/Movement/FlightMotionDetector.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:18>) |
| `_initialized` | `private bool _initialized;` | 否 | SampleMotion、TryConsumeFlap | [Assets/Scripts/Movement/FlightMotionDetector.cs:19](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:19>) |
| `_lastFlapTime` | `private float _lastFlapTime = -10f;` | 否 | TryConsumeFlap | [Assets/Scripts/Movement/FlightMotionDetector.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:20>) |

## Property、常數與事件

| 宣告 | 資料用途與關係 | 來源 |
|---|---|---|
| `public float RollInput { get; private set; }` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Movement/FlightMotionDetector.cs:22](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:22>) |

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `public void SampleMotion()` | 空參考歸零；首次存座標，之後以左右高度差算RollInput並覆寫歷史值。 | [Assets/Scripts/Movement/FlightMotionDetector.cs:24](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:24>) |
| `public bool TryConsumeFlap(out float power)` | bool回傳是否雙手向下過門檻且冷卻到；out power輸出平均速度/3的Clamp01。因呼叫順序造成歷史差為0。 | [Assets/Scripts/Movement/FlightMotionDetector.cs:53](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:53>) |

## 代表性程式碼

目的與位置：沒有自己 Update，由 BirdController 呼叫。SampleMotion 先更新歷史位置，緊接 TryConsumeFlap 再計速度，導致差值被清掉；RollInput 高低差判斷不依賴該速度差。

[Assets/Scripts/Movement/FlightMotionDetector.cs:44](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:44>)（第44～60行）。

```csharp
        // 左手高於右手 -> 往右轉 (+1)；反之往左轉 (-1)
        float diff = lPos.y - rPos.y;
        float rawRoll = Mathf.Clamp(diff / Mathf.Max(rollHeightRange, 0.01f), -1f, 1f);
        RollInput = Mathf.Abs(rawRoll) < rollDeadZone ? 0f : rawRoll;

        _prevLeftPos = lPos;
        _prevRightPos = rPos;
    }

    public bool TryConsumeFlap(out float power)
    {
        power = 0f;
        if (leftHand == null || rightHand == null || !_initialized) return false;

        float dt = Mathf.Max(Time.fixedDeltaTime, 0.0001f);
        float leftDownSpeed = (_prevLeftPos.y - leftHand.localPosition.y) / dt;
        float rightDownSpeed = (_prevRightPos.y - rightHand.localPosition.y) / dt;
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

沒有自己 Update，由 BirdController 呼叫。SampleMotion 先更新歷史位置，緊接 TryConsumeFlap 再計速度，導致差值被清掉；RollInput 高低差判斷不依賴該速度差。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
