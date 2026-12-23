# 更新後系統架構

目前是「場景流程 + 玩家元件 + UI 事件接收者」的結構。沒有單一全域 GameManager：選角依 PlayerPrefs，玩法依 MissionManager，生存依 SurvivalManager，開始狀態另用 static hasStarted。要理解一個功能，必須同時看程式與所在 Scene 的配置。

```mermaid
flowchart TD
    Menu[MainMenu / GameStartMenu] -->|StartGame / LoadScene| Select[CharacterSelect / CharacterSelectionManager]
    Select -->|SelectedBird 寫入| Prefs[PlayerPrefs]
    Select -->|Next / LoadScene Gameplay| Load[BirdSpeciesLoader Awake]
    Prefs -->|SelectedBird 讀取| Load
    Data[BirdSpeciesData 資產] -->|資料| Load
    Load -->|ApplySpeciesTuning| Ground[GroundMovementController]
    Load -->|ApplySpeciesTuning| Flight[FlightController]
    Load -->|ApplySpeciesData| Survival[SurvivalManager]
    XR[XR 追蹤 Transform] -->|手部位置| Detect[FlightMotionDetector]
    Key[WASD / J L / Space] --> Bird[BirdController]
    Detect -->|RollInput / Flap| Bird
    Bird -->|互斥分派| Ground
    Bird -->|互斥分派| Flight
    Ground --> RB[玩家 Rigidbody]
    Flight --> RB
    Spawn[FoodSpawner] -->|Instantiate| Food[Food]
    KeyE[鍵盤 E] --> Eat[BirdEat]
    Food -->|目標 / 回復值| Eat
    Water[WaterSource] -->|補水值| Eat
    Eat -->|回復飽食 / 水分| Survival
    Eat -->|OnFoodEaten| Mission[MissionManager]
    Damage[BuildingDamage] -->|DamageHealth| Survival
    Survival -->|三種數值事件| HUD[SurvivalHUD]
    Eat -->|目標 / 冷卻事件| Prompt[EatPromptUI]
    Goal[MissionTrigger 終點] -->|CompleteAtGoal| Mission
    Survival -->|OnStarved| Mission
    Mission -->|結算摘要| Prefs
    Mission -->|OnGameEnded| Overlay[ResultOverlayController]
    Mission -.->|依配置選填換場景| Result[Result / ResultUIController]
    Prefs -->|摘要讀取| Result
    Overlay -->|按鈕轉交| Restart[ResultRestartButton]
    Restart -->|重載 Gameplay| Bird
```

圖中描述程式與資料方向，不表示 XR 手勢／遊玩流程已通過執行測試。VR InputAction 不再出現在 BirdController；虛線 Result 分支在 Gameplay 的 loadResultSceneOnEnd=0，而 MainMenu 是 1。

| 系統 | Script／核心 | 接收 → 輸出 | 執行時機與溝通 |
|---|---|---|---|
| 選單／Scene 流程 | GameStartMenu、SceneLoader、CharacterSelectionManager | Button UnityEvent → SceneManager、PlayerPrefs、static 旗標 | Start 初始化顯示；按鈕呼叫公開方法 |
| 鳥種資料／載入 | BirdSpeciesData、BirdSpeciesLoader | 選角索引＋.asset → 地面／飛行／生存參數 | 玩家 Awake 套設定；用同物件 GetComponent |
| 移動協調 | BirdController、FlightMotionDetector | 鍵盤、雙手高度差與位置 → 分支／強度 | Update 保存 Space；FixedUpdate 取樣與分派 |
| 地面／飛行物理 | GroundMovementController、FlightController | 操作與鳥種參數 → Rigidbody 速度、衝量、旋轉 | 由 BirdController 呼叫；目前地面朝向使用角色自身，不再跟隨 Camera.main |
| 生存／碰撞 | SurvivalManager、BuildingDamage | 時間、補充、撞擊 → Health/Hydration/Hunger、死亡事件 | Update 消耗、OnCollisionEnter 扣血；數值事件送 HUD |
| 食物／飲水／生成 | Food、FoodSpawner、WaterSource、BirdEat | Prefab、生成點、範圍掃描、E → 物件與回復、進食事件 | Coroutine；Trigger；LateUpdate 每 0.15 秒掃描 |
| 任務／終點／結算 | MissionManager、MissionTrigger | 食物點數、生命歸零、終點 → 完成旗標、星數、結算摘要、OnGameEnded | 事件／Trigger／Update；結束先寫摘要再通知 |
| HUD／提示 | SurvivalHUD、EatPromptUI、HUDAvatarController、HUDToggleController | 數值事件、目標、索引、按鈕／Tab／VR Action → Fill、文字、頭像、顯示 | 訂閱／解除；Update 平滑或監聽操作 |
| 結算顯示／重玩 | ResultOverlayController、ResultUIController、ResultRestartButton | OnGameEnded 或 PlayerPrefs → pass/fall、星、ReloadScene | Overlay 事件路徑或 Result.Start；目前兩套路徑並存 |

核心依據：[Assets/Scripts/Bird/BirdSpeciesLoader.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesLoader.cs:13>)、[Assets/Scripts/Movement/BirdController.cs:44](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:44>)、[Assets/Scripts/Gameplay/Survival/BirdEat.cs:48](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:48>)、[Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:65](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:65>)、[Assets/Scripts/Gameplay/Mission/MissionManager.cs:149](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:149>)、[Assets/Scripts/UI/ResultOverlayController.cs:43](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:43>)

## 架構評估

功能拆分比上版完整，也保留了 OnEnable／OnDisable 對稱事件訂閱，多數 UI 不必每畫面輪詢全部資料。鳥種參數已有入口，可重用核心運動程式。

主要弱點在**跨系統規則與 Scene 所有權**：選角顯示與玩法資料靠陣列順序；主選單複製了生存物件；任務層重複補飽食；結算停止行為依 Inspector 清單卻綁錯型別。新增類別本身沒有解決「由誰決定開始／停止、由誰唯一修改資料」的問題。應先把這些規則一致化，再考慮進一步拆 asmdef 或抽象 Interface。
