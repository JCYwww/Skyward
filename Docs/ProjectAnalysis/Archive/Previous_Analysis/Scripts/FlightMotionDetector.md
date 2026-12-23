# FlightMotionDetector

來源：[Assets/Scripts/飛行走動/FlightMotionDetector.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:1>)。Class `FlightMotionDetector` 繼承 `MonoBehaviour`；未實作 Interface。

## 目的與系統位置

所屬：手勢輸入。把左右手 Transform 轉成 RollInput 與拍翅訊號；設計上是感測器，不直接移動玩家。

相依：Unity Transform；由 BirdController 呼叫。

## 實際掛載／資料實例

- `BirdPlayer`，fileID `777348433`，[Assets/Scenes/SampleScene.unity:51429](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51429>)。

完整序列化值見 [場景證據](../Evidence_Inventory.md)。

## 資料如何使用

leftHand/rightHand 由場景指向 XR Rig 的 Left/Right Controller Stabilized；使用 localPosition，比較的是相同 Camera Offset 空間內的高度。_prevLeftPos/_prevRightPos 記錄前次座標；_initialized 保護首筆資料；_lastFlapTime 與 flapCooldown 限制頻率。RollInput 外部可讀、只有本類別可寫。

### Field 宣告表

Inspector 欄的「是」表示 public 或 [SerializeField] 的可序列化欄位；private 執行期快取不是 Inspector 設定。表格的來源行號可查看宣告；用途段與 Method 表說明讀寫者。

| 名稱 | 型別 | 存取／修飾 | Inspector | 儲存內容與資料來源 | 宣告 |
|---|---|---|---|---|---|
| `leftHand` | `Transform` | public  | 是 | 左手 Stabilized Transform，Inspector 指定 | [Assets/Scripts/飛行走動/FlightMotionDetector.cs:8](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:8>) |
| `rightHand` | `Transform` | public  | 是 | 右手 Stabilized Transform，Inspector 指定 | [Assets/Scripts/飛行走動/FlightMotionDetector.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:9>) |
| `flapDownSpeedThreshold` | `float` | public  | 是 | 雙手向下速度門檻 | [Assets/Scripts/飛行走動/FlightMotionDetector.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:12>) |
| `flapCooldown` | `float` | public  | 是 | 兩次手勢拍翅最短間隔 | [Assets/Scripts/飛行走動/FlightMotionDetector.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:13>) |
| `rollHeightRange` | `float` | public  | 是 | 高度差達滿轉向的尺度 | [Assets/Scripts/飛行走動/FlightMotionDetector.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:14>) |
| `rollDeadZone` | `float` | public  | 是 | RollInput 死區 | [Assets/Scripts/飛行走動/FlightMotionDetector.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:15>) |
| `_prevLeftPos` | `Vector3` | private  | 否 | 上一次左手 localPosition | [Assets/Scripts/飛行走動/FlightMotionDetector.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:17>) |
| `_prevRightPos` | `Vector3` | private  | 否 | 上一次右手 localPosition | [Assets/Scripts/飛行走動/FlightMotionDetector.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:18>) |
| `_initialized` | `bool` | private  | 否 | 是否已保存第一筆位置 | [Assets/Scripts/飛行走動/FlightMotionDetector.cs:19](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:19>) |
| `_lastFlapTime` | `float` | private  | 否 | 最近手勢拍翅的 Time.time | [Assets/Scripts/飛行走動/FlightMotionDetector.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:20>) |

### Property 與事件

Property 的 `=>` 是唯讀計算或讀值的簡寫；`{ get; private set; }` 讓外部讀取、內部修改。C# event 要由程式 `+=` 訂閱，不能直接在 Inspector 拖曳綁定。

| 宣告 | 誰讀取／接收、作用 | 來源 |
|---|---|---|
| `public float RollInput { get; private set; }` | 提供外部查詢；實際呼叫者見本頁方法與相依關係文件。 | [Assets/Scripts/飛行走動/FlightMotionDetector.cs:22](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:22>) |

## Method、呼叫者與影響

| Method 宣告 | 參數、回傳、呼叫時機及副作用 | 來源 |
|---|---|---|
| `public void SampleMotion()` | BirdController 先呼叫；無參數、void。缺手部參考時歸零 RollInput；首次保存座標。之後用左右高度差除 rollHeightRange、Clamp 到 -1～1，再套用死區。結尾又保存目前位置，導致後續拍翅速度差被清掉。 | [Assets/Scripts/飛行走動/FlightMotionDetector.cs:24](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:24>) |
| `public bool TryConsumeFlap(out float power)` | BirdController 隨後呼叫；out float power 是額外輸出，bool 回傳是否拍翅。以舊位置減目前位置除 fixedDeltaTime 得向下速度，兩手均過門檻且冷卻到期才 true，power=Clamp01(平均速度/3)。目前標準呼叫鏈中，先 SampleMotion 已使差值為零；這是靜態可確認的缺陷。 | [Assets/Scripts/飛行走動/FlightMotionDetector.cs:53](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:53>) |

## Unity 生命週期與設計理由

沒有 Unity 生命週期函式。SampleMotion 與 TryConsumeFlap 由 BirdController.FixedUpdate 依序呼叫，因此呼叫順序直接影響判定正確性。

其他元件間同一生命週期的執行先後，不能只靠檔案順序或 Inspector 顯示順序判定。

## 代表性程式碼

來源：[Assets/Scripts/飛行走動/FlightMotionDetector.cs:44](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:44>)（第 44～60 行）。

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

目的包含兩種不同資料：高度差決定轉向，跨步進的位置差決定速度。第 49、50 行將歷史值改成現在值；接著第 59、60 行再用它減現在值。在這兩次呼叫之間沒有改變手部座標的程式，因此一般連續執行時結果為零。應在實測中另外確認追蹤更新時序，但不應把此版本描述成已能可靠手勢拍翅。

## 對外資料的實際讀寫者

RollInput：SampleMotion 寫入，BirdController.FixedUpdate 讀取；private set 阻止其他類別直接指定。

## 核心片段逐步閱讀

1. 第 45 行：left.y-right.y；左手較高得到正值，右手較高得到負值。
2. 第 46 行：Mathf.Max(rollHeightRange,0.01) 保護除數，再將差值除以尺度並 Clamp 到 -1～1。預設尺度 0.35，高度差 0.175 就是 0.5。
3. 第 47 行：`Abs(rawRoll)<rollDeadZone ? 0f : rawRoll` 是死區判斷，只過濾微小左右高低差。
4. 第 49～50 行：把歷史位置設成現在位置。這適合在速度已算完之後提交，現在卻發生在 TryConsumeFlap 之前。
5. 第 55～56 行：out power 先設 0；沒有雙手或尚未初始化時回傳 false，不應交出有效拍翅。
6. 第 58～60 行：固定步長被限制至少 0.0001；用「之前高度－現在高度」除以秒數，下降時應為正速度。但歷史值已在前一方法改成現在值，形成 0/dt。

## 維護時先確認

先查看本頁的實際掛載與 Inspector 值，再追蹤呼叫者。修改原始碼預設值不一定會改變既有場景的序列化值。相關問題與建議集中在 [技術檢視](../09_Technical_Review.md)，此次分析未修改程式。

[返回 Script 索引](../04_Script_Reference.md)
