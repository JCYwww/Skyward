# 資料流與狀態管理

## 跨場景資料

| 資料 | 寫入者 | 讀取者 | 生命週期／限制 |
|---|---|---|---|
| SelectedBird | CharacterSelectionManager.Next | BirdSpeciesLoader、HUDAvatarController | PlayerPrefs 持久保存，索引各自 Clamp；目前 5 對 2 不一致 |
| SelectedBirdName | CharacterSelectionManager.Next | 核心沒有讀取者 | 只有保存名稱，不能讓玩法自動識別鳥種 |
| Skyward_ResultReason | MissionManager.SaveResultAndLoadScene | ResultUIController；Overlay 有後備讀取摘要 | 死因以字串記錄；撞擊／缺水也被記為 Starved |
| Skyward_ResultFoodCount / TargetFood | MissionManager | 現有 ResultUIController 未顯示這兩值 | 存在摘要，但不是完整關卡進度 |
| Skyward_ResultStars | MissionManager | ResultUIController；Overlay 後備 | Overlay 正常優先向 MissionManager 取當局預覽，不靠舊值 |
| GameStartMenu.hasStarted | GameStartMenu.StartGame、CharacterSelectionManager.Next | GameStartMenu.Start | static 保留於同一次程序／Domain；沒有重設成 false 的程式 |

依據：[Assets/Scripts/Bird/CharacterSelectionManager.cs:72](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:72>)、[Assets/Scripts/Bird/BirdSpeciesLoader.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesLoader.cs:17>)、[Assets/Scripts/UI/HUDAvatarController.cs:32](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDAvatarController.cs:32>)、[Assets/Scripts/Gameplay/Mission/MissionManager.cs:31](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:31>)、[Assets/Scripts/Gameplay/Mission/MissionManager.cs:161](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:161>)、[Assets/Scripts/UI/ResultUIController.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultUIController.cs:20>)、[Assets/Scripts/Core/GameStartMenu.cs:6](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Core/GameStartMenu.cs:6>)

```mermaid
flowchart LR
    Select[選角 UI 索引 0到4] -->|SetInt SelectedBird| Prefs[PlayerPrefs]
    Prefs -->|Clamp 0到1| Loader[BirdSpeciesLoader]
    Prefs -->|Clamp 0到1| Avatar[HUDAvatarController]
    Species[BirdData 兩份資產] --> Loader
    Loader --> Ground[地面參數]
    Loader --> Flight[飛行參數]
    Loader --> Survival[生存上限 / 消耗率]
    Food[Food] -->|BirdEat 回復| Survival
    Food -->|事件傳 Food 參考| Mission[任務計數]
    Mission -->|第二次回復| Survival
    Survival -->|數值事件| HUD[HUD Fill]
    Mission -->|結算摘要 Save| Prefs
    Mission -->|當局原因 / 預覽星數| Overlay[場內結算]
    Prefs -->|讀取原因與星數| Result[獨立 Result Scene]
```

## 執行期資料擁有者

| 擁有者 | 保存資料 | 誰讀寫 |
|---|---|---|
| BirdController | _testFlapRequested、_isAirborne、必要元件快取 | Update／FixedUpdate 自己讀寫，不讀 IsGameEnded |
| FlightMotionDetector | 前次手部座標、RollInput、最後拍翅時間 | 由 BirdController 呼叫的兩個方法讀寫；有順序缺陷 |
| Rigidbody | velocity、rotation、angularVelocity | 地面／飛行方法依分支更新；停用控制也不會自動將速度歸零 |
| SurvivalManager | Health、Hydration、Hunger、isAlive、survivalTime、鳥種參考 | 自己消耗；BirdEat 回復；BuildingDamage 扣血；MissionManager 額外回復；SurvivalHUD 讀值／接事件 |
| BirdEat | 單一 Food/Water 目標、來源旗標、共用冷卻、掃描時間與緩衝 | Trigger／LateUpdate 掃描寫目標；Update／公開 Try 方法使用；EatPromptUI 讀取 |
| Food | 回復量、點數、重現時間 | Prefab／Scene 設定；外部只讀，Consume 改 Renderer／Collider 狀態 |
| FoodSpawner | 自己生成物的 List、Coroutine handle | OnEnable 啟動、循環加入與清除已 Destroy；不追蹤預放物 |
| MissionManager | 食物點數、區域次數、經過秒數、完成／結束旗標 | 食物／死亡事件及終點修改；Overlay 讀取當局星數 |
| MissionTrigger | 此 Trigger 的 _hasTriggered | 有效進入後設 true；不是全局 zoneId 去重 |
| HUD 元件 | Fill 目標、顯示狀態與 UI 參考 | 接事件與操作後更新；不擁有玩家實際數值 |

## 鳥種資料與實際值

Gameplay 的 Loader 指向 `Assets/BirdData/PigeonData.asset` 與 `SparrowData.asset`，不指向根目錄同名 PigeonData。Pigeon：maxHunger=100、drain=1.5、groundSpeed=2.4、flightSpeed=5.8、flapImpulse=4.5、turnSpeed=90；Sparrow：90、1.6、2、5、5.4、135。套用後 ForwardImpulse 為 flapImpulse×1.1、UpImpulse 為 ×0.5；地面／飛行轉速會另外乘係數與 Clamp，不等於 data.turnSpeed 原值。

SurvivalManager 在 Loader.Awake 先收到選中的 data，Start 會再以目前 speciesData 套用並 NotifyAll。這個版本的 Start 先套資料後通知，修正了上版初始事件值可能不一致的問題。ApplySpeciesData 作為公開方法本身仍不發事件，也不設 isAlive=true，因此不是通用的復活方法。

來源：[Assets/Scenes/Gameplay.unity:10180](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:10180>)、[Assets/BirdData/PigeonData.asset:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/BirdData/PigeonData.asset:15>)、[Assets/BirdData/SparrowData.asset:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/BirdData/SparrowData.asset:15>)、[Assets/Scripts/Movement/FlightController.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:26>)、[Assets/Scripts/Movement/GroundMovementController.cs:27](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:27>)、[Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:51](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:51>)、[Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:149](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:149>)

## 狀態仍分散

isAlive 控制生存與能否進食；isMissionCompleted 表示達到食物目標，或終點 CompleteAtGoal 直接標記完成；isGameEnded 阻止任務再計時／更新。_isAirborne 獨立控制移動。這些不是同一個狀態機，沒有自動同步。

Gameplay 的 Overlay 雖接上 OnGameEnded，但目前停止清單沒有停到玩法，因此任務結束並不保證生存／物理停止。PlayerPrefs 只帶摘要，場景重載會重新建立玩家與生成物；沒有 DontDestroyOnLoad、完整 SaveGame 或 NPC／世界狀態還原機制。
