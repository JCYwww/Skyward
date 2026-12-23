# FlightController

來源：[Assets/Scripts/飛行走動/FlightController.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:1>)。Class `FlightController` 繼承 `MonoBehaviour`；未實作 Interface。

## 目的與系統位置

所屬：飛行物理。實作拍翅推力、滑翔、轉向與速度上限，避免輸入判定散落在物理公式中。

相依：Unity Rigidbody；由 BirdController 呼叫。

## 實際掛載／資料實例

- `BirdPlayer`，fileID `777348432`，[Assets/Scenes/SampleScene.unity:51409](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51409>)。

完整序列化值見 [場景證據](../Evidence_Inventory.md)。

## 資料如何使用

flapForwardImpulse/flapUpImpulse 控制向前與向上的衝量；glideCruiseSpeed/glideSinkSpeed 是速度目標；horizontalResponsiveness/verticalResponsiveness 控制追近目標的速度；maxFlightSpeed 限制三維速度總長度。場景覆寫推力為 9、4，巡航為 5，轉速為 50，不能直接把 C# 初始值當遊戲值。

### Field 宣告表

Inspector 欄的「是」表示 public 或 [SerializeField] 的可序列化欄位；private 執行期快取不是 Inspector 設定。表格的來源行號可查看宣告；用途段與 Method 表說明讀寫者。

| 名稱 | 型別 | 存取／修飾 | Inspector | 儲存內容與資料來源 | 宣告 |
|---|---|---|---|---|---|
| `flapForwardImpulse` | `float` | public  | 是 | 向前拍翅衝量係數 | [Assets/Scripts/飛行走動/FlightController.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:9>) |
| `flapUpImpulse` | `float` | public  | 是 | 向上拍翅衝量係數 | [Assets/Scripts/飛行走動/FlightController.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:10>) |
| `glideCruiseSpeed` | `float` | public  | 是 | 滑翔水平速度目標 | [Assets/Scripts/飛行走動/FlightController.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:11>) |
| `glideSinkSpeed` | `float` | public  | 是 | 滑翔垂直速度目標 | [Assets/Scripts/飛行走動/FlightController.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:12>) |
| `turnSpeedDegPerSec` | `float` | public  | 是 | 空中每秒偏航角度 | [Assets/Scripts/飛行走動/FlightController.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:13>) |
| `maxFlightSpeed` | `float` | public  | 是 | 三維速度大小上限 | [Assets/Scripts/飛行走動/FlightController.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:14>) |
| `horizontalResponsiveness` | `float` | public  | 是 | 水平速度內插反應率 | [Assets/Scripts/飛行走動/FlightController.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:15>) |
| `verticalResponsiveness` | `float` | public  | 是 | 垂直速度內插反應率 | [Assets/Scripts/飛行走動/FlightController.cs:16](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:16>) |
| `_rb` | `Rigidbody` | private  | 否 | 同 GameObject 的 Rigidbody 快取 | [Assets/Scripts/飛行走動/FlightController.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:18>) |

### Property 與事件

Property 的 `=>` 是唯讀計算或讀值的簡寫；`{ get; private set; }` 讓外部讀取、內部修改。C# event 要由程式 `+=` 訂閱，不能直接在 Inspector 拖曳綁定。

| 宣告 | 誰讀取／接收、作用 | 來源 |
|---|---|---|

此類別沒有 Property 或 C# event。

## Method、呼叫者與影響

| Method 宣告 | 參數、回傳、呼叫時機及副作用 | 來源 |
|---|---|---|
| `private void Awake()` | Unity 呼叫；GetComponent 並關閉內建重力；回傳 void。 | [Assets/Scripts/飛行走動/FlightController.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:20>) |
| `public void ApplyFlapImpulse(float strength)` | BirdController 呼叫，傳入 float strength。先 Clamp 至 0.2～1.2，以 GetFlatForward 加上 Vector3.up 組成衝量，AddForce(ForceMode.Impulse)，再 ClampSpeed；回傳 void。 | [Assets/Scripts/飛行走動/FlightController.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:26>) |
| `public void StepFlightPhysics(float rollInput)` | BirdController 每物理步呼叫，float rollInput 表示 -1～1 的轉向。MoveRotation 改偏航，以 Lerp 將水平速度拉向巡航、Y 拉向下沉，再限制速度並清除 X/Z 角速度；回傳 void。 | [Assets/Scripts/飛行走動/FlightController.cs:35](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:35>) |
| `private Vector3 GetFlatForward()` | 內部呼叫；無參數，回傳 Vector3。移除 forward.y 並正規化，近零時回傳世界 Vector3.forward，避免無有效方向。 | [Assets/Scripts/飛行走動/FlightController.cs:57](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:57>) |
| `private void ClampSpeed()` | 由上述兩個公開方法呼叫；無參數、void。若 velocity.magnitude 超過上限，保留方向、縮短速度。 | [Assets/Scripts/飛行走動/FlightController.cs:64](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:64>) |

## Unity 生命週期與設計理由

Awake 取得 Rigidbody 並永久將 useGravity 設成 false。沒有 Update 或 FixedUpdate；所有物理方法由 BirdController.FixedUpdate 驅動。

其他元件間同一生命週期的執行先後，不能只靠檔案順序或 Inspector 顯示順序判定。

## 代表性程式碼

來源：[Assets/Scripts/飛行走動/FlightController.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:26>)（第 26～32 行）。

```csharp

    public void ApplyFlapImpulse(float strength)
    {
        float p = Mathf.Clamp(strength, 0.2f, 1.2f);
        Vector3 flatForward = GetFlatForward();
        Vector3 impulse = flatForward * (flapForwardImpulse * p) + Vector3.up * (flapUpImpulse * p);
        _rb.AddForce(impulse, ForceMode.Impulse);
        ClampSpeed();

```

strength 是輸入強度，不是速度。乘上推力後組成三維向量，再交給 Rigidbody，衝量會受到質量影響。這段只處理力，不決定何時拍翅。

## 對外資料的實際讀寫者

沒有公開 Property 或 event；其他程式透過 ApplyFlapImpulse／StepFlightPhysics 呼叫，不直接更動 _rb。

## 核心片段逐步閱讀

1. 第 28 行：Mathf.Clamp 將 strength 限制在 0.2～1.2；因此零強度若直接呼叫也仍有最小推力，呼叫者應先決定是否真的拍翅。
2. 第 29 行：GetFlatForward 回傳水平單位方向，移除頭／物件仰角對向前推力的影響。
3. 第 30 行：`flatForward * (flapForwardImpulse * p)` 是水平向量；`Vector3.up * (flapUpImpulse * p)` 是垂直向量；相加得到一次拍翅的總衝量向量。
4. 第 31 行：AddForce(..., ForceMode.Impulse) 交給物理系統施加衝量，不是直接把位置加上向量；速度結果與 Rigidbody 質量有關。
5. 第 32 行：ClampSpeed 另外確保最高速度，不需要讓輸入層知道這個限制公式。

## 維護時先確認

先查看本頁的實際掛載與 Inspector 值，再追蹤呼叫者。修改原始碼預設值不一定會改變既有場景的序列化值。相關問題與建議集中在 [技術檢視](../09_Technical_Review.md)，此次分析未修改程式。

[返回 Script 索引](../04_Script_Reference.md)
