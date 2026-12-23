# Script 相依與溝通方式

箭頭 `A → B` 表示 A 依賴／呼叫 B；標示「事件」時表示訊號從發送者流向接收者，而接收者會持有發送者參考。區分這兩個方向，才能理解事件通知與程式相依不是同一件事。

```mermaid
flowchart TD
    BirdController -->|GetComponent / SampleMotion / TryConsumeFlap| FlightMotionDetector
    BirdController -->|GetComponent / ApplyFlapImpulse / StepFlightPhysics| FlightController
    BirdController -->|GetComponent / CheckGround / StepGroundMovement| GroundMovementController
    BirdEat -->|GetComponent / IsAlive / RestoreHunger| SurvivalManager
    BirdEat -->|Trigger 同物件查詢 / HungerRestore / Consume| Food
    BirdEat -.->|OnFoodEaten 事件 / Food 參考| MissionManager
    SurvivalManager -.->|OnStarved 事件| MissionManager
    MissionManager -->|Inspector 參考 / 訂閱 OnFoodEaten| BirdEat
    MissionManager -->|Inspector 參考 / 訂閱與 RestoreHunger| SurvivalManager
    MissionManager -->|MissionCountValue 讀取| Food
    SurvivalManager -->|Inspector / ApplySpeciesData| BirdSpeciesData
    FoodSpawner -->|Inspector Prefab / Instantiate 間接產生| Food
    MissionTrigger -->|Awake 搜尋 / RegisterZoneVisited| MissionManager
    MissionTrigger -->|GetComponentInParent 作玩家辨識| SurvivalManager
```

## 逐項關聯與資料

| 觸發／依賴方 → 接收／被依賴方 | 建立方式 | 傳送內容、時機及結果 | 證據 |
|---|---|---|---|
| BirdController → FlightMotionDetector | Awake 的 GetComponent；RequireComponent | FixedUpdate 呼叫 SampleMotion、TryConsumeFlap，讀 bool/out power/RollInput | [Assets/Scripts/飛行走動/BirdController.cs:41](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:41>) |
| BirdController → FlightController | Awake 的 GetComponent；RequireComponent | float 拍翅強度與轉向輸入，改同一 Rigidbody | [Assets/Scripts/飛行走動/BirdController.cs:165](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:165>) |
| BirdController → GroundMovementController | Awake 的 GetComponent，可為 null | CheckGround 後讀 IsGrounded；地面傳 Vector2/float，缺失走備援 | [Assets/Scripts/飛行走動/BirdController.cs:83](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:83>) |
| BirdEat → SurvivalManager | RequireComponent、GetComponent | 檢查 IsAlive，RestoreHunger(float) | [Assets/Scripts/數值系統/BirdEat.cs:19](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:19>) |
| BirdEat → Food | OnTriggerEnter 的 TryGetComponent | 保存 Food，讀 HungerRestore，吃完 Consume | [Assets/Scripts/數值系統/BirdEat.cs:33](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:33>) |
| MissionManager → BirdEat | Inspector 指向 fileID 777348436；缺失時搜尋 | OnEnable 訂閱 OnFoodEaten，OnDisable 解除 | [Assets/Scripts/數值系統/MissionManager.cs:36](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:36>)、[Assets/Scenes/SampleScene.unity:55622](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:55622>) |
| BirdEat → MissionManager 訊號 | C# event `Action<Food>` | 同步傳 Food，HandleFoodEaten 更新任務 | [Assets/Scripts/數值系統/BirdEat.cs:41](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:41>)、[Assets/Scripts/數值系統/MissionManager.cs:80](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:80>) |
| MissionManager → SurvivalManager | Inspector 指向 fileID 777348437；缺失時搜尋 | 訂閱 OnStarved，並在進食事件中額外 RestoreHunger(20f) | [Assets/Scripts/數值系統/MissionManager.cs:45](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:45>)、[Assets/Scripts/數值系統/MissionManager.cs:86](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:86>) |
| SurvivalManager → MissionManager 訊號 | C# event Action | 飽食度歸零後 HandleStarved → EndGame | [Assets/Scripts/數值系統/SurvivalManager.cs:52](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:52>)、[Assets/Scripts/數值系統/MissionManager.cs:113](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:113>) |
| MissionManager → Food | HandleFoodEaten 的參數參考 | 讀 MissionCountValue，最少加 1 | [Assets/Scripts/數值系統/MissionManager.cs:91](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:91>) |
| SurvivalManager → BirdSpeciesData | SerializeField，參考 PigeonData.asset | Start 讀 maxHunger、hungerDrainPerSecond | [Assets/Scripts/數值系統/SurvivalManager.cs:74](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:74>) |
| FoodSpawner → 食物 Prefab | `List<GameObject>` Inspector 參考 | Instantiate Prefab，沒有直接呼叫 Food，也沒有 `GetComponent<Food>` 驗證 | [Assets/Scripts/數值系統/FoodSpawner.cs:46](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:46>)、[Assets/Scenes/SampleScene.unity:109096](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:109096>) |
| MissionTrigger → MissionManager | Awake FindFirstObjectByType | 進入 Trigger 傳 string zoneId，目前管理器未使用 ID | [Assets/Scripts/數值系統/MissionTrigger.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionTrigger.cs:15>) |
| MissionTrigger → SurvivalManager | other.GetComponentInParent | 只辨識玩家資格，不讀取生存數值或 IsAlive | [Assets/Scripts/數值系統/MissionTrigger.cs:27](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionTrigger.cs:27>) |

## 事件的完整接收狀況

| 事件來源 | 參數 | 自訂接收者 | 作用／缺口 |
|---|---|---|---|
| BirdEat.OnFoodEaten | Food | MissionManager.HandleFoodEaten | 進食回復後、Consume 前同步通知 |
| SurvivalManager.OnStarved | 無 | MissionManager.HandleStarved | 結束原因 Starved |
| SurvivalManager.OnHungerChanged | float current、float max | 無 | 沒有 HUD 自動收到通知 |
| MissionManager.OnFoodMissionUpdated | int current、int target | 無 | Start 與每次有效進食時通知，但沒有畫面接收 |
| MissionManager.OnZoneVisited | int 次數 | 無 | 僅擴充介面；MissionTrigger 未掛載 |
| MissionManager.OnMissionCompleted | 無 | 無 | 發事件後 EndGame；沒有完成特效或 UI |
| MissionManager.OnGameEnded | string reason | 無 | 未接停止控制、結算或換場景 |

事件宣告依據：[Assets/Scripts/數值系統/BirdEat.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:17>)、[Assets/Scripts/數值系統/SurvivalManager.cs:23](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:23>)、[Assets/Scripts/數值系統/MissionManager.cs:31](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:31>)。搜尋所有自訂程式的 +=/-=，只有 MissionManager 的上述兩組訂閱。事件沒有訂閱者時 `?.Invoke` 安全略過，不表示 UI 已完成。

## 核心 Class Diagram

```mermaid
classDiagram
    MonoBehaviour <|-- BirdController
    MonoBehaviour <|-- FlightMotionDetector
    MonoBehaviour <|-- FlightController
    MonoBehaviour <|-- GroundMovementController
    MonoBehaviour <|-- SurvivalManager
    MonoBehaviour <|-- BirdEat
    MonoBehaviour <|-- Food
    MonoBehaviour <|-- FoodSpawner
    MonoBehaviour <|-- MissionManager
    MonoBehaviour <|-- MissionTrigger
    ScriptableObject <|-- BirdSpeciesData
    BirdController --> FlightMotionDetector : GetComponent
    BirdController --> FlightController : GetComponent
    BirdController --> GroundMovementController : optional GetComponent
    BirdEat --> SurvivalManager : GetComponent
    BirdEat --> Food : target and Consume
    MissionManager --> BirdEat : subscribe OnFoodEaten
    MissionManager --> SurvivalManager : subscribe OnStarved and RestoreHunger
    MissionManager --> Food : MissionCountValue
    SurvivalManager --> BirdSpeciesData : serialized settings
    FoodSpawner ..> Food : Instantiate prefab indirectly
    MissionTrigger --> MissionManager : scene lookup
    MissionTrigger ..> SurvivalManager : identify player
    class BirdController {
      -bool _isAirborne
      -bool _flapRequested
      -Update() void
      -FixedUpdate() void
    }
    class FlightMotionDetector {
      +float RollInput
      +SampleMotion() void
      +TryConsumeFlap(out power) bool
    }
    class FlightController {
      +ApplyFlapImpulse(strength) void
      +StepFlightPhysics(rollInput) void
    }
    class GroundMovementController {
      +bool IsGrounded
      +CheckGround() void
      +StepGroundMovement(moveInput, turnInput) void
    }
    class BirdEat {
      -Food _currentTargetFood
      +TryEatTargetFood() void
    }
    class SurvivalManager {
      +float CurrentHunger
      +bool IsAlive
      +DrainHunger(amount) void
      +RestoreHunger(amount) void
      +ApplySpeciesData(data, resetHunger) void
    }
    class MissionManager {
      +bool IsGameEnded
      +RegisterZoneVisited(zoneId) void
      +EndGame(reason) void
    }
    class Food {
      +float HungerRestore
      +int MissionCountValue
      +Consume() void
    }
    class FoodSpawner {
      -SpawnLoop() IEnumerator
    }
    class MissionTrigger {
      -bool _hasTriggered
      -OnTriggerEnter(other) void
    }
    class BirdSpeciesData {
      +float maxHunger
      +float hungerDrainPerSecond
    }
```

## 循環、共用狀態與耦合

程式型別的直接參考沒有自訂類別互相持有的閉環；但事件流程形成 `BirdEat → MissionManager → SurvivalManager`，又與 BirdEat 自己的回復重疊。`SurvivalManager.OnStarved → MissionManager` 與 MissionManager 反向修改 SurvivalManager 也形成雙向行為連結，維護時要一起看。不要把「沒有型別循環」理解成完全低耦合。

共用 Rigidbody 由 BirdController、FlightController、GroundMovementController 同時持有，但實際寫入由 BirdController 的互斥分支安排；Grip 會在飛行更新之後再次覆寫 Y。擴充物理時應明確指定誰最後寫入 velocity，避免新元件也自行在 FixedUpdate 改同一數值。

沒有自訂 Singleton、static 欄位、全域服務、Interface 實作、自訂 UnityEvent 或動態 AddComponent。ScriptableObject 僅用來讀鳥種設定；FoodSpawner 的 Instantiate 與 Food 的 Destroy 是唯一核心生成／銷毀鏈。Coroutine 在 Food 與 FoodSpawner，各自管理等待行為。詳細循序圖見 [07](07_Execution_Flow.md)。
