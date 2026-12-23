# 系統架構

先把整個遊戲想成兩條平行流程：一條負責「我如何移動」，另一條負責「我是否吃到東西、任務是否達成」。兩條流程共用 BirdPlayer，但目前沒有透過結束狀態互相停止。

```mermaid
flowchart LR
    XR[XR 套件追蹤與 Input Actions] -->|Transform / 操作值| Motion[手勢與玩家協調]
    Key[選填鍵盤測試] -->|按鍵| Motion
    Motion -->|地面輸入| Ground[地面物理]
    Motion -->|拍翅 / 轉向| Flight[飛行物理]
    Ground -->|速度 / 旋轉| RB[BirdPlayer Rigidbody]
    Flight -->|速度 / 衝量 / 旋轉| RB
    Spawn[食物生成] -->|Instantiate| Food[Food 與 Trigger]
    RB -->|接觸| Eat[BirdEat]
    Food -->|回復值與點數| Eat
    Data[PigeonData 鳥種資產] -->|最大值與消耗率| Survival[生存數值]
    Eat -->|RestoreHunger| Survival
    Eat -->|OnFoodEaten| Mission[任務與結束狀態]
    Survival -->|OnStarved| Mission
    Mission -->|額外 RestoreHunger 20| Survival
    Trigger[MissionTrigger 尚未掛載] -.->|RegisterZoneVisited| Mission
    Mission -.->|事件目前沒有自訂接收者| UI[未接入的任務 / 結算 UI]
```

| 系統 | Script / 核心 | 輸入資料 | 輸出或修改 | 溝通與使用階段 |
|---|---|---|---|---|
| XR 輸入與攝影機支援 | 套件 XROrigin、ActionBasedController、TrackedPoseDriver、InputActionManager、XRTransformStabilizer | 頭顯與控制器追蹤、InputActionAsset | Camera／手部 Transform、Action 狀態 | 初始化與每畫面由套件處理；自訂程式只讀取結果 |
| 玩家輸入與狀態協調 | **BirdController**、FlightMotionDetector | Action、手部 localPosition、射線結果 | _isAirborne、拍翅要求、RollInput | Update 保存按下；FixedUpdate 分派物理 |
| 地面運動 | **GroundMovementController**；BirdController 備援 | Vector2 移動、float 轉向、Camera.main、LayerMask | IsGrounded、Rigidbody.velocity／rotation | 協調者直接呼叫；地面分支 |
| 飛行運動 | **FlightController** | 拍翅強度、轉向值、Rigidbody 現有速度 | 衝量、速度、偏航、角速度；關閉重力 | 協調者直接呼叫；空中分支 |
| 生存數值 | **SurvivalManager**、BirdSpeciesData | deltaTime、食物回復量、PigeonData | currentHunger、isAlive、survivalTime、消耗率 | Start 套設定；Update 扣除；事件通知任務 |
| 進食與食物 | **BirdEat**、Food | Collider 接觸、Food 值、冷卻、IsAlive | 飽食度、目標清除、食物可見／碰撞狀態 | Trigger → 方法呼叫 → C# event → Coroutine |
| 生成 | **FoodSpawner** | Prefab 清單、Transform 清單、數量與間隔 | 新 GameObject、_spawnedFoods | OnEnable 到 OnDisable 的 Coroutine |
| 任務與結束 | **MissionManager**、未掛載 MissionTrigger | Food 事件、餓死事件、區域 ID、時間 | 計數、完成／結束旗標、結束原因事件 | OnEnable 訂閱；Update 計時；OnDisable 解除 |
| UI | 沒有自訂 UI Script；FlightReticleCanvas/CenterDot 為 Canvas + Image | Editor 序列化設定 | 固定準星影像 | 跟著 Main Camera；沒有讀取飽食度或任務數據 |
| 城市與照明 | 場景階層、FBX／Prefab、Light、Collider | Editor 配置 | 視覺環境、碰撞表面 | 場景載入；沒有自訂環境控制程式 |

核心方法依據：[Assets/Scripts/飛行走動/BirdController.cs:80](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:80>)、[Assets/Scripts/飛行走動/GroundMovementController.cs:27](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:27>)、[Assets/Scripts/飛行走動/FlightController.cs:35](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:35>)、[Assets/Scripts/數值系統/SurvivalManager.cs:37](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:37>)、[Assets/Scripts/數值系統/BirdEat.cs:47](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:47>)、[Assets/Scripts/數值系統/FoodSpawner.cs:31](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:31>)、[Assets/Scripts/數值系統/MissionManager.cs:45](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:45>)

## 邊界與設計意義

將輸入、感測與物理分開的好處，是未來可以替換輸入來源，而保留 StepGroundMovement／StepFlightPhysics。代價是必須了解呼叫順序；目前手勢速度問題就是感測器跨方法共用歷史資料造成的錯誤。

C# event 使 MissionManager 不需要每畫面詢問「吃了嗎」。BirdEat 發送 Food 參考，MissionManager 同步增加點數。但是 MissionManager 又直接補飽食度，使任務層也改了生存數值，這個責任交疊造成已確認的重複回復。

沒有找到獨立 GameManager、音效管理、NPC／AI、存檔系統、SceneManager 流程或自訂動畫控制器。套件安裝或素材存在，不代表這些模組在遊戲中已建立。

## XR 移動與自訂移動的分界

借用的 XR Rig Prefab 內原有 DynamicMoveProvider、Snap/Continuous Turn、Teleportation、Climb、Grab Move 等元件；但 SampleScene 將整個 `Locomotion System` GameObject 設為 inactive，因此不能把它們描寫成目前同時驅動角色。XR Rig 根物件的 CharacterController 與 CharacterControllerDriver 仍為啟用狀態，需於真機測試確認它們與父層 Rigidbody 的碰撞與尺度互動。

依據：[Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:1571](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:1571>)、[Assets/Scenes/SampleScene.unity:21273](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:21273>)、[Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:1137](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:1137>)、[Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:1163](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:1163>).
