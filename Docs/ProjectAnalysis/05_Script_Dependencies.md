# Script 關聯與事件

箭頭「A → B」代表A呼叫／依賴B；事件箭頭表示訊號方向。Inspector參考與C#事件訂閱是不同關係：接收者持有發送者參考，再以 += 訂閱。

```mermaid
flowchart LR
    Select[CharacterSelectionManager] -->|static hasStarted| Menu[GameStartMenu]
    Select -->|寫索引| Prefs[PlayerPrefs]
    Loader[BirdSpeciesLoader] -->|讀索引| Prefs
    Avatar[HUDAvatarController] -->|讀索引| Prefs
    Loader -->|ApplySpeciesTuning| G[GroundMovementController]
    Loader -->|ApplySpeciesTuning| F[FlightController]
    Loader -->|ApplySpeciesData| S[SurvivalManager]
    Loader -->|Inspector陣列| Data[BirdSpeciesData]
    B[BirdController] -->|GetComponent / Sample / TryConsume| D[FlightMotionDetector]
    B -->|物理方法| G
    B -->|物理方法| F
    E[BirdEat] -->|GetComponent / Restore| S
    E -->|目標 / Consume| Food[Food]
    E -->|讀資料| Water[WaterSource]
    Spawner[FoodSpawner] -.->|Instantiate Prefab| Food
    Damage[BuildingDamage] -->|GetComponentInParent / DamageHealth| S
    E -.->|OnFoodEaten| M[MissionManager]
    M -->|訂閱 / 額外RestoreHunger| S
    S -.->|OnStarved| M
    T[MissionTrigger] -->|搜尋 / Register / CompleteAtGoal| M
    H[SurvivalHUD] -->|訂閱三數值 / 初始讀取| S
    P[EatPromptUI] -->|訂閱目標與冷卻 / 讀Property| E
    O[ResultOverlayController] -->|訂閱 / GetPreviewStars| M
    M -->|結果寫入| Prefs
    RU[ResultUIController] -->|常數鍵 / 讀摘要| Prefs
    RR[ResultRestartButton] -.->|欄位保留但Reset未執行| M
    RR -.->|欄位保留但Reset未執行| S
    Toggle[HUDToggleController] -->|Inspector物件 / Behaviour| UI[HUD GameObject]
```

SceneLoader 只依賴 Unity SceneManager，不直接呼叫自訂類別；因此不強行畫成所有玩法的中央管理器。FoodSpawner 依賴 GameObject Prefab 清單，並沒有用GetComponent<Food>驗證每個模板型別，圖中為間接產生關係。

## 事件訂閱完整清單

| 發送者與事件 | 資料 | 接收者 | 作用 |
|---|---|---|---|
| BirdEat.OnFoodEaten | Food參考 | MissionManager.HandleFoodEaten | 計點與第二次補飽食 |
| BirdEat.OnTargetFoodChanged | Food或null | EatPromptUI.HandleTargetFoodChanged | 刷新提示 |
| BirdEat.OnTargetWaterChanged | WaterSource或null | EatPromptUI.HandleTargetWaterChanged | 刷新提示 |
| BirdEat.OnCooldownEnded | 無 | EatPromptUI.RefreshPrompt | 冷卻到0後可重新顯示 |
| SurvivalManager.OnHealthChanged | current/max | SurvivalHUD.HandleHealthChanged | 生命條 |
| SurvivalManager.OnHydrationChanged | current/max | SurvivalHUD.HandleHydrationChanged | 水分條 |
| SurvivalManager.OnHungerChanged | current/max | SurvivalHUD.HandleHungerChanged | 飽食條 |
| SurvivalManager.OnStarved | 無 | MissionManager.HandleStarved | 所有生命歸零轉Starved結算 |
| MissionManager.OnGameEnded | string reason | ResultOverlayController.HandleGameEnded | 停用設定清單、顯示結算 |
| MissionManager.OnFoodMissionUpdated | current/target | 無自訂訂閱者 | 尚未接任務進度UI |
| MissionManager.OnZoneVisited | count | 無自訂訂閱者 | 區域次數介面保留 |
| MissionManager.OnMissionCompleted | 無 | 無自訂訂閱者 | 終點與食物完成事件可供擴充 |

來源：[Assets/Scripts/Gameplay/Mission/MissionManager.cs:57](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:57>)、[Assets/Scripts/UI/SurvivalHUD.cs:30](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/SurvivalHUD.cs:30>)、[Assets/Scripts/UI/EatPromptUI.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:26>)、[Assets/Scripts/UI/ResultOverlayController.cs:31](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:31>)

UGUI另有兩種連接：HUDToggleController.Awake以AddListener將頭像Button接ToggleUI；Scene內UnityEvent將選角按鈕接SelectBird(int)、Next，主選單接StartGame，遊戲內重玩接RestartGame。Gameplay另有StartGame的空目標。詳見 [證據](Evidence_Inventory.md)。

## 核心 Class Diagram

```mermaid
classDiagram
    MonoBehaviour <|-- BirdController
    MonoBehaviour <|-- SurvivalManager
    MonoBehaviour <|-- BirdEat
    MonoBehaviour <|-- MissionManager
    MonoBehaviour <|-- BirdSpeciesLoader
    ScriptableObject <|-- BirdSpeciesData
    CharacterSelectionManager *-- BirdData : serialized array
    BirdSpeciesLoader --> BirdSpeciesData : serialized array
    BirdSpeciesLoader --> GroundMovementController : ApplySpeciesTuning
    BirdSpeciesLoader --> FlightController : ApplySpeciesTuning
    BirdSpeciesLoader --> SurvivalManager : ApplySpeciesData
    BirdController --> FlightMotionDetector : GetComponent
    BirdController --> GroundMovementController : Check and Step
    BirdController --> FlightController : Flap and Step
    BirdEat --> SurvivalManager : Restore
    BirdEat --> Food : target and Consume
    BirdEat --> WaterSource : target data
    MissionManager --> BirdEat : subscribe
    MissionManager --> SurvivalManager : subscribe and Restore
    MissionTrigger --> MissionManager : CompleteAtGoal
    SurvivalHUD --> SurvivalManager : subscribe
    EatPromptUI --> BirdEat : subscribe
    ResultOverlayController --> MissionManager : subscribe and preview
    class BirdSpeciesData {
        +string speciesId
        +float maxHunger
        +float groundMoveSpeed
        +float flightSpeed
    }
    class BirdEat {
        +Food CurrentTargetFood
        +WaterSource CurrentTargetWater
        +TryEatTargetFood() void
        +TryDrinkTargetWater() void
    }
    class SurvivalManager {
        +float HealthNormalized
        +float HydrationNormalized
        +float HungerNormalized
        +bool IsAlive
        +DamageHealth(amount) void
    }
    class MissionManager {
        +bool IsMissionCompleted
        +bool IsGameEnded
        +CompleteAtGoal(zoneId) void
        +EndGame(reason) void
        +GetPreviewStars(reason) int
    }
```

其餘所有自訂類別皆繼承MonoBehaviour，沒有自訂Interface或自訂繼承鏈；BirdData是一般巢狀類別，不掛GameObject。圖保留與玩法有直接關係的型別，而非加入所有Unity基底的細節。

## 耦合與生命週期

BirdController、FlightController、GroundMovementController持有同一Rigidbody，依互斥方法分支安排寫入；任意新增自行FixedUpdate改velocity的元件，可能破壞這個默契。Awake裡套鳥種只寫參數，不用尚未快取的_rb，因此不是目前已確認的Awake順序空參考。

BirdEat → MissionManager → SurvivalManager 的同步事件鏈與BirdEat自己回復重疊，是實際責任交疊；SurvivalManager → MissionManager的死亡事件又使兩者雙向行為連動。型別沒有互相持有閉環，仍不等於沒有耦合。

HUD／任務／Overlay的事件多數在OnEnable訂閱、OnDisable解除；Button listener在Awake/OnDestroy對稱處理。Coroutine用於Food與FoodSpawner，Invoke用於MissionManager；沒有自訂Singleton或DontDestroyOnLoad。static遊戲資料目前是GameStartMenu.hasStarted；EatPromptUI.SafeFormat的static方法只是無狀態工具，兩者應分開理解。
