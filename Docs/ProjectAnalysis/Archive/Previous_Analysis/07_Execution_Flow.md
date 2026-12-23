# 遊戲執行流程

## 從啟動到持續運作

1. 建置版依 EditorBuildSettings 第一個啟用 Scene 載入 SampleScene。Editor 按 Play 則通常從目前開啟場景開始，不能把兩者混為一談。
2. 場景反序列化出預放的 BirdPlayer、XR Rig、MissionManager、食物、生成器與環境；玩家不是由自訂程式 Instantiate 建立。
3. 各元件 Awake 建立參考。FlightController 關閉 Rigidbody 重力；BirdController/地面元件取得同物件 Rigidbody；BirdEat 取得 SurvivalManager；MissionManager 優先採用 Inspector 綁定。
4. 元件啟用時，BirdController 啟用操作、MissionManager 訂閱事件、FoodSpawner 開始生成 Coroutine。SpawnLoop 在第一次 WaitForSeconds 前可能已生成一顆。
5. Start 時 SurvivalManager 限制初始飽食度、通知一次，再套 PigeonData；MissionManager 發初始任務進度。兩者 Start 的相對順序沒有自訂保證。
6. Update 讀拍翅瞬間按下並保存旗標，同時生存、冷卻與任務各自計時。FixedUpdate 統一決定行走／飛行並寫 Rigidbody。
7. 物理接觸食物時 BirdEat 自動進食，觸發生存回復、任務計數與 Food 的重現流程。
8. 食物計數達標、餓死或選填限時到期時 MissionManager.EndGame 設結束旗標並發事件。SampleScene 限時關閉，實際主要分支是達標或餓死。
9. 目前沒有事件接收者把遊戲停止或切換場景，因此角色、生成器與其他 Update 可繼續執行。沒有自訂重新開始流程。

入口證據：[ProjectSettings/EditorBuildSettings.asset:7](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/EditorBuildSettings.asset:7>)；初始化 [Assets/Scripts/飛行走動/BirdController.cs:41](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:41>)、[Assets/Scripts/飛行走動/FlightController.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:20>)、[Assets/Scripts/數值系統/MissionManager.cs:36](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:36>)、[Assets/Scripts/數值系統/FoodSpawner.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:20>)、[Assets/Scripts/數值系統/SurvivalManager.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:26>)

```mermaid
flowchart TD
    Boot[啟動建置版] --> Scene[載入 SampleScene 與序列化物件]
    Scene --> Init[Awake 建立參考 / OnEnable 啟用與訂閱]
    Init --> Start[Start 初始通知與鳥種設定]
    Start --> Loop[遊戲持續更新]
    Loop --> Frame[Update 輸入 / 冷卻 / 飢餓 / 計時]
    Loop --> Physics[FixedUpdate 地面或飛行物理]
    Physics --> Touch{接觸 Food Trigger?}
    Touch -->|是且可吃| Eat[進食與任務計數]
    Eat --> Goal{食物點數達目標?}
    Goal -->|是| Win[EndGame MissionComplete]
    Frame --> Hunger{飽食度歸零?}
    Hunger -->|是| Dead[OnStarved / EndGame Starved]
    Frame --> Timer{啟用限時且到期?}
    Timer -->|是| TimeUp[EndGame TimeUp]
    Win --> Flag[只設旗標 / Log / 發事件]
    Dead --> Flag
    TimeUp --> Flag
    Flag --> Continue[沒有控制停止或場景切換接收者]
    Touch -->|否| Loop
    Goal -->|否| Loop
    Continue --> Loop
```

這張圖是邏輯關係；不表示每個 Update 必然對應一個 FixedUpdate。物理步長為 0.02 秒，渲染幀與物理步進可有不同頻率。來源：[ProjectSettings/TimeManager.asset:6](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/TimeManager.asset:6>)

## 操作到結果：拍翅、地面移動與轉向

```mermaid
sequenceDiagram
    actor P as 玩家
    participant A as Input Action
    participant B as BirdController
    participant D as FlightMotionDetector
    participant G as GroundMovementController
    participant F as FlightController
    participant R as Rigidbody
    P->>A: 左 Trigger 拍翅 / 左搖桿移動 / 右搖桿轉向
    B->>A: Update: WasPressedThisFrame()
    A-->>B: 拍翅按下
    B->>B: _flapRequested = true
    Note over B,R: 下一次 FixedUpdate
    B->>G: CheckGround()
    G-->>B: IsGrounded
    B->>D: SampleMotion()
    B->>D: TryConsumeFlap(out motionPower)
    D-->>B: bool、強度、RollInput
    Note over B,D: 目前取樣先覆寫舊位置，手勢速度通常為零
    B->>A: ReadValue Vector2 / Grip IsPressed
    alt 有手勢拍翅或 _flapRequested
        B->>F: ApplyFlapImpulse(flapPower)
        F->>R: AddForce Impulse / ClampSpeed
        B->>B: _isAirborne = true
    end
    B->>B: 世界 Y 與接地狀態決定空中旗標
    alt 空中
        B->>F: StepFlightPhysics(airTurnInput)
        F->>R: MoveRotation / velocity / angularVelocity
        opt 按住 Grip
            B->>R: 再調整 Y 速度到緩降目標
        end
    else 地面
        B->>G: StepGroundMovement(moveInput, turnInput)
        G->>R: MoveRotation / 水平 velocity
    end
```

完整鏈：`Action → BirdController.Update → _flapRequested → BirdController.FixedUpdate → FlightController.ApplyFlapImpulse → Rigidbody.AddForce`。手勢則由 `leftHand/rightHand.localPosition → SampleMotion/TryConsumeFlap → flapPower` 進入同一個物理入口；目前手勢支線有缺陷，按鍵支線獨立存在。

移動方向有兩種參考：地面元件使用 Camera.main 的水平朝向；飛行使用 BirdPlayer 自身的水平 forward。因此玩家只轉頭不會自動讓飛行前進方向跟著轉，但地面行走會跟隨頭部方向。備援地面方法也使用自身方向，與正常地面元件不同。

依據：[Assets/Scripts/飛行走動/BirdController.cs:65](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:65>)、[Assets/Scripts/飛行走動/BirdController.cs:80](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:80>)、[Assets/Scripts/飛行走動/BirdController.cs:206](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:206>)、[Assets/Scripts/飛行走動/GroundMovementController.cs:53](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:53>)、[Assets/Scripts/飛行走動/FlightController.cs:57](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:57>)

### 空中狀態分支

```mermaid
flowchart TD
    Flap{有拍翅?} -->|是| Impulse[加衝量並設 airborne=true]
    Flap -->|否| Height
    Impulse --> Height{世界 Y 大於 1.45?}
    Height -->|是| Air[airborne=true]
    Height -->|否| Land{接地且 Y速度不大於0.1且本步無拍翅?}
    Land -->|是| Ground[airborne=false]
    Land -->|否| Keep[保留上一個 airborne 值]
    Air --> Flight[飛行更新]
    Ground --> Walk[地面更新]
    Keep --> Old[依保留旗標選分支]
```

注意地圖高處即使已站上平台，只要世界 Y>1.45，仍會優先視為空中；這不是高度差測量。判定順序見 [Assets/Scripts/飛行走動/BirdController.cs:172](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:172>)

## 操作到結果：進食、任務達標與重現

```mermaid
sequenceDiagram
    actor P as 玩家移動
    participant Physics as Unity Physics
    participant E as BirdEat
    participant S as SurvivalManager
    participant M as MissionManager
    participant F as Food
    P->>Physics: 玩家 Rigidbody 進入食物 Trigger
    Physics->>E: OnTriggerEnter(other)
    E->>E: TryGetComponent Food / 設目標 / TryEatTargetFood
    E->>S: IsAlive 檢查
    E->>S: RestoreHunger(Food.HungerRestore * 1)
    S->>S: Clamp 上限並發 OnHungerChanged
    E-->>M: OnFoodEaten(Food) 同步事件
    M->>S: RestoreHunger(20f) 額外再回復
    M->>M: currentFoodCount += Max(1, MissionCountValue)
    M->>M: OnFoodMissionUpdated
    opt 達到 3 點
        M->>M: isMissionCompleted=true
        M->>M: OnMissionCompleted / EndGame MissionComplete
        M->>M: isGameEnded=true / OnGameEnded
    end
    M-->>E: 事件處理返回
    E->>F: Consume()
    F->>F: Renderer / Collider enabled=false
    E->>E: 清目標 / 冷卻0.5秒
    Note over F: WaitForSeconds(8)
    F->>F: Renderer / Collider enabled=true
```

實際範例：吃 Seed 時 Food.HungerRestore=20，任務再補 20，所以理論回復總量 40，仍受 maxHunger=100 限制。不是兩顆食物，也不是進度加兩次。若吃之前為 90，第一筆補到 100，第二筆也維持 100，從畫面結果可能看不出重複回復。

任務是點數制，不是不同 Food 的去重收集。同一顆 8 秒重現後可再吃並增加任務點數。限時關閉時，達 3 點會標記完成。若任務已結束但玩家仍活著，BirdEat 仍可先正常回復並消耗食物；MissionManager 的事件處理因 isGameEnded 提早返回，不再額外補 20 或增加任務。

依據：[Assets/Scripts/數值系統/BirdEat.cs:33](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:33>)、[Assets/Scripts/數值系統/MissionManager.cs:80](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:80>)、[Assets/Scripts/數值系統/Food.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:17>)、[Assets/Food/食物.prefab:111](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Food/食物.prefab:111>)

## 生成與數量控制

```mermaid
flowchart LR
    Enable[FoodSpawner.OnEnable] --> Loop[SpawnLoop]
    Loop --> Clean[移除已 Destroy 的清單項]
    Clean --> Check{追蹤數少於5且兩清單非空?}
    Check -->|是| Pick[隨機 Prefab / 生成點]
    Pick --> Offset[XZ 圓形隨機偏移]
    Offset --> New[Instantiate 並追蹤]
    Check -->|否| Wait[等待4秒]
    New --> Wait
    Wait --> Loop
    Disable[OnDisable] --> Stop[停止生成 Coroutine]
```

隱藏重現的 Food 仍在 _spawnedFoods，故不會補成另一顆；上限描述的是存活物件，不是當前可見物件。場景原本那顆不是生成器建立，也不在這張清單。生成後旋轉跟隨點的 rotation，縮放沿用 Prefab。

依據：[Assets/Scripts/數值系統/FoodSpawner.cs:31](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:31>)、[Assets/Scripts/數值系統/FoodSpawner.cs:46](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:46>)

## 餓死與選填探索

```mermaid
sequenceDiagram
    participant U as Unity Update
    participant S as SurvivalManager
    participant M as MissionManager
    U->>S: Update()
    S->>S: survivalTime += deltaTime
    S->>S: DrainHunger(1.5 * deltaTime)
    S->>S: currentHunger = Max(0, currentHunger-amount)
    S->>S: OnHungerChanged
    alt 飽食度歸零
        S->>S: isAlive=false
        S-->>M: OnStarved
        M->>M: HandleStarved / EndGame Starved
        Note over M: 沒有接收者停止 BirdController
    end
```

未掛載的探索支線若未來接入，鏈為 `Unity OnTriggerEnter → MissionTrigger → other.GetComponentInParent<SurvivalManager> → MissionManager.RegisterZoneVisited(zoneId) → visitedZoneCount++ → OnZoneVisited`。它不會觸發任務完成；目前完成條件只看食物計數。

依據：[Assets/Scripts/數值系統/SurvivalManager.cs:37](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:37>)、[Assets/Scripts/數值系統/MissionTrigger.cs:22](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionTrigger.cs:22>)、[Assets/Scripts/數值系統/MissionManager.cs:105](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:105>).
