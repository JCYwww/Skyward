# GroundMovementController

來源：[Assets/Scripts/飛行走動/GroundMovementController.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:1>)。Class `GroundMovementController` 繼承 `MonoBehaviour`；未實作 Interface。

## 目的與系統位置

所屬：地面物理。以頭顯水平視線方向走動，並以射線檢查地面。

相依：Unity Rigidbody、Camera；由 BirdController 呼叫。

## 實際掛載／資料實例

- `BirdPlayer`，fileID `777348435`，[Assets/Scenes/SampleScene.unity:51474](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51474>)。

完整序列化值見 [場景證據](../Evidence_Inventory.md)。

## 資料如何使用

walkSpeed 是目標水平速度，groundTurnSpeed 是角速度；moveAcceleration/stopDeceleration 是 Lerp 反應率。groundCheckDistance 直接作世界距離，不隨角色 scale 乘上 0.1；groundLayer 場景為全部圖層。IsGrounded 只能由 CheckGround 更新。

### Field 宣告表

Inspector 欄的「是」表示 public 或 [SerializeField] 的可序列化欄位；private 執行期快取不是 Inspector 設定。表格的來源行號可查看宣告；用途段與 Method 表說明讀寫者。

| 名稱 | 型別 | 存取／修飾 | Inspector | 儲存內容與資料來源 | 宣告 |
|---|---|---|---|---|---|
| `walkSpeed` | `float` | public  | 是 | 地面水平速度目標 | [Assets/Scripts/飛行走動/GroundMovementController.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:9>) |
| `groundTurnSpeed` | `float` | public  | 是 | 地面偏航角速度 | [Assets/Scripts/飛行走動/GroundMovementController.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:10>) |
| `moveAcceleration` | `float` | public  | 是 | 有輸入時內插反應率 | [Assets/Scripts/飛行走動/GroundMovementController.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:11>) |
| `stopDeceleration` | `float` | public  | 是 | 無輸入時減速反應率 | [Assets/Scripts/飛行走動/GroundMovementController.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:12>) |
| `groundCheckDistance` | `float` | public  | 是 | 向下射線長度基準 | [Assets/Scripts/飛行走動/GroundMovementController.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:15>) |
| `groundLayer` | `LayerMask` | public  | 是 | 射線要偵測的 LayerMask | [Assets/Scripts/飛行走動/GroundMovementController.cs:16](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:16>) |
| `_rb` | `Rigidbody` | private  | 否 | 同 GameObject 的 Rigidbody 快取 | [Assets/Scripts/飛行走動/GroundMovementController.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:18>) |

### Property 與事件

Property 的 `=>` 是唯讀計算或讀值的簡寫；`{ get; private set; }` 讓外部讀取、內部修改。C# event 要由程式 `+=` 訂閱，不能直接在 Inspector 拖曳綁定。

| 宣告 | 誰讀取／接收、作用 | 來源 |
|---|---|---|
| `public bool IsGrounded { get; private set; }` | 提供外部查詢；實際呼叫者見本頁方法與相依關係文件。 | [Assets/Scripts/飛行走動/GroundMovementController.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:20>) |

## Method、呼叫者與影響

| Method 宣告 | 參數、回傳、呼叫時機及副作用 | 來源 |
|---|---|---|
| `private void Awake()` | Unity 呼叫；`GetComponent<Rigidbody>`()；無參數、void。 | [Assets/Scripts/飛行走動/GroundMovementController.cs:22](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:22>) |
| `public void CheckGround()` | BirdController.FixedUpdate 呼叫；從 transform.position 上方 0.1 向下 Raycast，忽略 Trigger，更新 IsGrounded；無參數、void。 | [Assets/Scripts/飛行走動/GroundMovementController.cs:27](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:27>) |
| `public void StepGroundMovement(Vector2 moveInput, float turnInput)` | BirdController 地面分支呼叫，參數 Vector2 moveInput、float turnInput，void。先 MoveRotation，再以 Camera.main 或自身的水平 forward/right 算方向；斜向長度超過 1 才 Normalize。依有無輸入選加速或停止率，Lerp 水平速度，保留 Y。 | [Assets/Scripts/飛行走動/GroundMovementController.cs:44](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:44>) |

## Unity 生命週期與設計理由

Awake 快取 Rigidbody；沒有自己的 FixedUpdate，由 BirdController 統一驅動。

其他元件間同一生命週期的執行先後，不能只靠檔案順序或 Inspector 顯示順序判定。

## 代表性程式碼

來源：[Assets/Scripts/飛行走動/GroundMovementController.cs:53](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:53>)（第 53～75 行）。

```csharp

        // 2. 依 VR 頭顯（Main Camera）水平朝向計算地面移動方向
        Transform refTransform = Camera.main != null ? Camera.main.transform : transform;

        Vector3 forward = refTransform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude > 0.0001f) forward.Normalize();

        Vector3 right = refTransform.right;
        right.y = 0f;
        if (right.sqrMagnitude > 0.0001f) right.Normalize();

        Vector3 desiredMove = forward * moveInput.y + right * moveInput.x;
        if (desiredMove.sqrMagnitude > 1f) desiredMove.Normalize();

        Vector3 targetHorizVel = desiredMove * walkSpeed;
        Vector3 currentVel = _rb.velocity;
        Vector3 currentHorizVel = new Vector3(currentVel.x, 0f, currentVel.z);

        float rate = desiredMove.sqrMagnitude > 0.001f ? moveAcceleration : stopDeceleration;
        Vector3 nextHorizVel = Vector3.Lerp(currentHorizVel, targetHorizVel, rate * Time.fixedDeltaTime);

        // 保留原本 Y 軸速度，避免把落地貼合蓋掉
        _rb.velocity = new Vector3(nextHorizVel.x, currentVel.y, nextHorizVel.z);

```

Vector2.y 表示前後、x 表示左右，不是世界高度。forward/right 的 y 歸零代表投影到地面平面。最後保留 Rigidbody.velocity.y，避免水平移動自行覆寫垂直運動；但此元件本身不施加重力。

## 對外資料的實際讀寫者

IsGrounded：CheckGround 寫入，BirdController.FixedUpdate 讀取。

## 核心片段逐步閱讀

1. 第 54 行：Camera.main 有值就以其 Transform 作參考，沒有才用角色自身；`?:` 是從兩者選一，不會建立新相機。
2. 第 56～62 行：forward/right 的 y 設成 0，將方向投影到水平面；先確認長度不接近 0 再 Normalize，避免沒有有效方向時硬作正規化。
3. 第 64 行：左搖桿 y 乘前方、x 乘右方，合成世界方向。第 65 行只在長度超過 1 時限制斜向移動，不會把小幅搖桿也放大成全速。
4. 第 67～72 行：方向乘 walkSpeed 得目標速度；取現在水平速度，再依是否有移動選加速或停止反應率。Lerp 的第三參數是本步追近比例。
5. 第 75 行：重新組合 nextHorizVel.x、原本 currentVel.y、nextHorizVel.z，明確只接管水平速度。

## 維護時先確認

先查看本頁的實際掛載與 Inspector 值，再追蹤呼叫者。修改原始碼預設值不一定會改變既有場景的序列化值。相關問題與建議集中在 [技術檢視](../09_Technical_Review.md)，此次分析未修改程式。

[返回 Script 索引](../04_Script_Reference.md)
