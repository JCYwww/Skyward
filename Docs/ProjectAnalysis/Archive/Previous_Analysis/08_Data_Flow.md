# 資料流與狀態管理

## 設定與執行期資料是兩回事

Inspector 的序列化值會存在 Scene、Prefab 或 .asset；執行中的欄位則留在記憶體。改一個 C# 欄位的初始值，既有 Scene 不一定會跟著變。PigeonData 是共用資產資料，也不等於玩家的執行中存檔。

```mermaid
flowchart LR
    Scene[SampleScene 序列化欄位] -->|載入| Player[BirdPlayer 上的執行期元件]
    Pigeon[PigeonData.asset] -->|Start 讀取 maxHunger / drain| Survival[SurvivalManager]
    Action[InputActionAsset / XR Transform] -->|讀操作與位置| Bird[BirdController / 感測器]
    Bird -->|速度 / 衝量| R[Rigidbody]
    Prefab[食物.prefab 設定] -->|Instantiate 複製| Food[Food 執行期實例]
    Food -->|HungerRestore| Eat[BirdEat]
    Eat -->|RestoreHunger| Survival
    Eat -->|Food 參考事件| Mission[MissionManager]
    Food -->|MissionCountValue 經事件參數| Mission
    Mission -->|額外固定20| Survival
    Survival -->|OnStarved| Mission
    Mission -->|OnGameEnded reason| NoReceiver[目前沒有自訂接收者]
    Survival -->|OnHungerChanged| NoHUD[目前沒有自訂 HUD]
```

## 資料的擁有者與更新者

| 資料 | 儲存位置 | 初始來源 | 主要讀取者 | 修改者／更新規則 | 跨場景／存檔 |
|---|---|---|---|---|---|
| 飽食度與上限 | SurvivalManager.currentHunger/maxHunger | 場景 100；Start 由鳥種重設 | BirdEat 讀 IsAlive；外部可用 Properties | DrainHunger 每畫面扣、RestoreHunger 補、ApplySpeciesData 可重設 | 無 |
| 消耗率 | SurvivalManager.hungerDrainPerSecond | 場景 2.5，Start 由 PigeonData 改 1.5 | SurvivalManager.Update | ApplySpeciesData、SetDrainMultiplier 累乘 | 無 |
| 存活與時間 | SurvivalManager.isAlive/survivalTime | 場景 true/0 | BirdEat、事件接收者 | 歸零設 false；活著時計秒 | 無 |
| 拍翅與空中狀態 | BirdController._flapRequested/_isAirborne | private 欄位預設 false | BirdController 自身 | Update 設要求、FixedUpdate 消耗並切狀態 | 無 |
| 手勢歷史與轉向 | FlightMotionDetector 私有位置與 RollInput | 首次 SampleMotion | BirdController | SampleMotion 寫位置／RollInput，TryConsumeFlap 寫最近拍翅時間 | 無 |
| 接地 | GroundMovementController.IsGrounded | 預設 false | BirdController | 每步 CheckGround 的射線結果 | 無 |
| 進食目標與冷卻 | BirdEat 的 Food 參考與 float | Trigger 與 eatCooldown | BirdEat | 進入、離開、成功吃、每畫面倒數 | 無 |
| 食物規則 | Food 的 private SerializeField | Prefab 複製／場景覆寫 | BirdEat、MissionManager | 核心不改規則，Consume 改可見與碰撞狀態 | 無 |
| 生成物追蹤 | FoodSpawner._spawnedFoods | 執行期空 List | FoodSpawner | Instantiate 後 Add；已銷毀項目倒序 RemoveAt | 無；也不含預放物 |
| 任務點數／區域次數 | MissionManager.currentFoodCount/visitedZoneCount | 場景 0 | 唯讀 Properties（目前無 UI 讀取） | 事件處理加點、RegisterZoneVisited 加次數 | 無 |
| 任務時間／完成／結束 | MissionManager.elapsedTime/兩旗標 | 場景 0/false/false | MissionManager 自身、外部 Properties | Update 計秒、達標與 EndGame 設旗標 | 無 |
| 結束原因 | EndGame(string reason) 的參數 | MissionComplete / Starved / TimeUp | Log、OnGameEnded 訂閱者 | 沒有 LastReason 欄位長期保存 | 無 |
| 鳥種資料 | PigeonData.asset | Editor 設定 | SurvivalManager | 遊戲內只讀其兩項生存欄位 | 資產可跨 Scene 被引用，但沒有自動保持玩家狀態 |

欄位與更新證據：[Assets/Scripts/數值系統/SurvivalManager.cs:8](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:8>)、[Assets/Scripts/飛行走動/BirdController.cs:32](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:32>)、[Assets/Scripts/飛行走動/FlightMotionDetector.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:17>)、[Assets/Scripts/數值系統/BirdEat.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:13>)、[Assets/Scripts/數值系統/FoodSpawner.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:17>)、[Assets/Scripts/數值系統/MissionManager.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:13>)、[Assets/Scripts/數值系統/MissionManager.cs:119](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:119>)

## 狀態不是一個統一的「遊戲結束」

```mermaid
stateDiagram-v2
    state 生存元件 {
        [*] --> Alive
        Alive --> Dead: DrainHunger 到零
    }
    state 任務元件 {
        [*] --> Running
        Running --> Completed: 食物點數達標
        Running --> Failed: Starved 或 TimeUp
    }
    state 移動元件 {
        [*] --> GroundBranch
        GroundBranch --> AirBranch: 拍翅或世界Y超門檻
        AirBranch --> GroundBranch: 低於門檻且接地並下降
    }
```

這張圖顯示獨立元件的局部狀態，**不是互相自動同步的三條規則**。Alive/Dead 是 isAlive；Running/Completed/Failed 是教學上對旗標組合的命名，原始碼沒有這些 enum。移動也沒有讀 IsGameEnded 或 IsAlive。TimeUp 不會讓 isAlive=false；MissionComplete 不會讓生存消耗停止；Starved 不會讓 BirdController 停用。

目前成功與失敗原因只透過字串事件傳出，沒有保存結算資料物件。若未來做 UI，應先決定「完成任務」是否要暫停飢餓、停用操作、停止生成，再由單一流程協調；否則每個元件各自運作會使玩家覺得遊戲還沒結束。

## 跨場景、全域與保存

搜尋所有自訂 C#，沒有 static 狀態、Singleton.Instance、DontDestroyOnLoad、SceneManager.LoadScene、PlayerPrefs、檔案／JSON 儲存呼叫。沒有自訂事件匯流排或全域 GameState。所有執行期狀態隨 Scene 物件存活，若真的重新載入 Scene，會重新依序列化內容初始化；目前並無按鈕或方法觸發這件事。

外部套件可能包含自己的 static 或 Editor preferences；它們不是玩家進度保存機制。ScriptableObject 資產參考可以跨 Scene 重用，但此程式沒有將 currentHunger 或任務進度回寫進 PigeonData，也沒有用它做存檔。

## 具體數值追蹤練習

假設玩家活著、飽食度 50、任務未結束，接觸預設 Seed：BirdEat 先 +20→70；OnFoodEaten 的 MissionManager 再 +20→90；currentFoodCount +1；Food 隱藏 8 秒。若該點使食物任務達 3，任務才標結束，生存與移動仍繼續。

這是依程式順序推導的教學例子，不是已在 Play Mode 測到的畫面結果。來源：[Assets/Scripts/數值系統/BirdEat.cs:35](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:35>)、[Assets/Scripts/數值系統/MissionManager.cs:86](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:86>)、[Assets/Scripts/數值系統/SurvivalManager.cs:60](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:60>).
