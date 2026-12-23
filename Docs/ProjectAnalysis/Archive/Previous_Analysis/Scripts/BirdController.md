# BirdController

來源：[Assets/Scripts/飛行走動/BirdController.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:1>)。Class `BirdController` 繼承 `MonoBehaviour`；未實作 Interface。

## 目的與系統位置

所屬：玩家控制。移動協調入口：集中讀取輸入、決定地面或空中，再請其他元件執行物理運動。它不是生存系統的管理者。

相依：FlightMotionDetector、FlightController、GroundMovementController；Unity Rigidbody、Input System。

## 實際掛載／資料實例

- `BirdPlayer`，fileID `777348431`，[Assets/Scenes/SampleScene.unity:51342](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51342>)。

完整序列化值見 [場景證據](../Evidence_Inventory.md)。

## 資料如何使用

moveAction/turnAction 是 Vector2 操作來源；flapAction/gripAction 是按鍵來源。Inspector 使用 Reference 時，內嵌 m_Action 文字不是實際選用 Action 的證據。enableKeyboardTest 在 SampleScene 為 false。_flapRequested 將畫面更新的單次按下保存到物理步進；_isAirborne 是只有本元件知道的布林狀態，沒有 enum 或正式狀態機類別。_ground 可為 null，這是刻意支援備援移動；其他三個必要元件由 RequireComponent 宣告。

### Field 宣告表

Inspector 欄的「是」表示 public 或 [SerializeField] 的可序列化欄位；private 執行期快取不是 Inspector 設定。表格的來源行號可查看宣告；用途段與 Method 表說明讀寫者。

| 名稱 | 型別 | 存取／修飾 | Inspector | 儲存內容與資料來源 | 宣告 |
|---|---|---|---|---|---|
| `enableKeyboardTest` | `bool` | public  | 是 | 是否啟用 Legacy 鍵盤測試；場景為 false | [Assets/Scripts/飛行走動/BirdController.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:10>) |
| `moveAction` | `InputActionProperty` | public  | 是 | 地面移動輸入，讀 Vector2 | [Assets/Scripts/飛行走動/BirdController.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:13>) |
| `turnAction` | `InputActionProperty` | public  | 是 | 轉向輸入，讀 Vector2.x | [Assets/Scripts/飛行走動/BirdController.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:14>) |
| `thumbstickDeadZone` | `float` | public  | 是 | 搖桿小幅輸入過濾門檻 | [Assets/Scripts/飛行走動/BirdController.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:15>) |
| `flapAction` | `InputActionProperty` | public  | 是 | 拍翅按下訊號 | [Assets/Scripts/飛行走動/BirdController.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:18>) |
| `gripAction` | `InputActionProperty` | public  | 是 | 按住緩降訊號 | [Assets/Scripts/飛行走動/BirdController.cs:21](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:21>) |
| `slowDescentSpeed` | `float` | public  | 是 | Grip 時的垂直速度目標 | [Assets/Scripts/飛行走動/BirdController.cs:22](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:22>) |
| `takeoffAltitudeThreshold` | `float` | public  | 是 | 進入空中狀態的世界 Y 門檻 | [Assets/Scripts/飛行走動/BirdController.cs:25](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:25>) |
| `fallbackWalkSpeed` | `float` | public  | 是 | 備援水平速度 | [Assets/Scripts/飛行走動/BirdController.cs:28](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:28>) |
| `fallbackTurnSpeed` | `float` | public  | 是 | 備援偏航速度 | [Assets/Scripts/飛行走動/BirdController.cs:29](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:29>) |
| `fallbackGroundCheckDistance` | `float` | public  | 是 | 備援向下射線長度基準 | [Assets/Scripts/飛行走動/BirdController.cs:30](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:30>) |
| `_rb` | `Rigidbody` | private  | 否 | 同 GameObject 的 Rigidbody 快取 | [Assets/Scripts/飛行走動/BirdController.cs:32](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:32>) |
| `_detector` | `FlightMotionDetector` | private  | 否 | 同物件手勢感測器參考 | [Assets/Scripts/飛行走動/BirdController.cs:33](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:33>) |
| `_flight` | `FlightController` | private  | 否 | 同物件飛行元件參考 | [Assets/Scripts/飛行走動/BirdController.cs:34](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:34>) |
| `_ground` | `GroundMovementController` | private  | 否 | 同物件地面移動元件，可缺省 | [Assets/Scripts/飛行走動/BirdController.cs:35](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:35>) |
| `_flapRequested` | `bool` | private  | 否 | Update 到 FixedUpdate 的拍翅暫存 | [Assets/Scripts/飛行走動/BirdController.cs:37](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:37>) |
| `_isAirborne` | `bool` | private  | 否 | 此控制器的飛行狀態旗標 | [Assets/Scripts/飛行走動/BirdController.cs:38](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:38>) |
| `_isGroundedFallback` | `bool` | private  | 否 | 缺少地面元件時的射線結果 | [Assets/Scripts/飛行走動/BirdController.cs:39](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:39>) |

### Property 與事件

Property 的 `=>` 是唯讀計算或讀值的簡寫；`{ get; private set; }` 讓外部讀取、內部修改。C# event 要由程式 `+=` 訂閱，不能直接在 Inspector 拖曳綁定。

| 宣告 | 誰讀取／接收、作用 | 來源 |
|---|---|---|

此類別沒有 Property 或 C# event。

## Method、呼叫者與影響

| Method 宣告 | 參數、回傳、呼叫時機及副作用 | 來源 |
|---|---|---|
| `private void Awake()` | Unity 初始化時 GetComponent，讓後續物理更新重複使用同一份參考。回傳 void。 | [Assets/Scripts/飛行走動/BirdController.cs:41](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:41>) |
| `private void OnEnable()` | Unity 啟用元件時 Enable 四個非 null Action。回傳 void。 | [Assets/Scripts/飛行走動/BirdController.cs:49](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:49>) |
| `private void OnDisable()` | Unity 停用時僅 Disable 非共用 Reference 的 Action。回傳 void；共用資源生命週期也受 InputActionManager 管理。 | [Assets/Scripts/飛行走動/BirdController.cs:57](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:57>) |
| `private void Update()` | Unity 每畫面讀 WasPressedThisFrame，或條件編譯內的 Space；只設 _flapRequested，不直接改物理。回傳 void。 | [Assets/Scripts/飛行走動/BirdController.cs:65](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:65>) |
| `private void FixedUpdate()` | Unity 每次物理步進先 CheckGround、SampleMotion、TryConsumeFlap，再讀搖桿與 Grip。手勢優先於按鍵拍翅，雙手高低差優先於空中搖桿轉向。ApplyFlapImpulse 後設定空中狀態；依狀態呼叫 StepFlightPhysics 或 StepGroundMovement。回傳 void。 | [Assets/Scripts/飛行走動/BirdController.cs:80](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:80>) |
| `private void StepFallbackGroundMovement(Vector2 moveInput, float turnInput)` | 由 FixedUpdate 在沒有 GroundMovementController 時呼叫。參數 Vector2 moveInput、float turnInput；回傳 void。以自身水平朝向而非 Camera.main 決定方向，MoveRotation 後內插水平速度並保留 Y。 | [Assets/Scripts/飛行走動/BirdController.cs:206](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:206>) |

## Unity 生命週期與設計理由

Awake 快取同物件元件；OnEnable 啟用 Action；Update 保存瞬間按鍵；FixedUpdate 取樣與物理更新；OnDisable 只停用內嵌 Action，避免停用共用 Reference。沒有 Start、LateUpdate、OnDestroy。

其他元件間同一生命週期的執行先後，不能只靠檔案順序或 Inspector 顯示順序判定。

## 代表性程式碼

來源：[Assets/Scripts/飛行走動/BirdController.cs:165](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:165>)（第 165～199 行）。

```csharp

        // 5. 拍翅即施予衝量並進入空中狀態
        if (hasFlap)
        {
            _flight.ApplyFlapImpulse(flapPower);
            _isAirborne = true;
        }

        // 6. 切換「空中滑翔」與「地面走動」
        if (transform.position.y > takeoffAltitudeThreshold)
        {
            _isAirborne = true;
        }
        else if (isGrounded && _rb.velocity.y <= 0.1f && !hasFlap)
        {
            _isAirborne = false;
        }

        // 7. 執行對應狀態的物理更新
        if (_isAirborne)
        {
            _flight.StepFlightPhysics(airTurnInput);

            if (isSlowDescending)
            {
                Vector3 vel = _rb.velocity;
                float targetY = vel.y > slowDescentSpeed
                    ? Mathf.Lerp(vel.y, slowDescentSpeed, 4f * Time.fixedDeltaTime)
                    : Mathf.Max(vel.y, slowDescentSpeed);
                _rb.velocity = new Vector3(vel.x, targetY, vel.z);
            }
        }
        else if (_ground != null)
        {
            _ground.StepGroundMovement(groundMoveInput, groundTurnInput);
        }

```

hasFlap 成立時立即要求拍翅並記為空中。接著比較 transform.position.y 與門檻；這是世界座標 Y，不是離地高度。最後分派飛行或行走。握柄只在空中分支內將 Y 速度拉向 slowDescentSpeed。

## 對外資料的實際讀寫者

沒有公開 Property 或 event；其他自訂元件不直接讀它的私有狀態。

## 核心片段逐步閱讀

1. 第 166～169 行：if 只在本步得到拍翅訊號時執行；先呼叫飛行元件加衝量，再把本元件狀態設成空中。第 168 行的 flapPower 可能來自手勢 out 輸出，也可能是按鍵固定 1。
2. 第 173～179 行：先看世界 Y；只有它不大於門檻才有機會進入 else if。&& 表示接地、向下或幾乎不動、且這一步沒有拍翅三者都要成立。!hasFlap 是避免起飛同一步又判落地。
3. 第 183～185 行：依保存的空中旗標呼叫 StepFlightPhysics，傳的是 airTurnInput；地面分支則傳 groundMoveInput 與 groundTurnInput，兩套物理不在同一步同時執行。
4. 第 189～193 行：先複製現在速度。三元運算 `條件 ? A : B` 在下降太慢時用 Lerp 靠近 -0.35，下降過快時用 Max 拉回不比 -0.35 更負的值；最後保留 X/Z，只改 Y。

## 維護時先確認

先查看本頁的實際掛載與 Inspector 值，再追蹤呼叫者。修改原始碼預設值不一定會改變既有場景的序列化值。相關問題與建議集中在 [技術檢視](../09_Technical_Review.md)，此次分析未修改程式。

[返回 Script 索引](../04_Script_Reference.md)
