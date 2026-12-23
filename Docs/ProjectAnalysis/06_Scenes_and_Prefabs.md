# 場景與 Prefab：目前實際配置

## 六個專案場景

| Scene | Build Settings | 主要配置與用途 | 觀察 |
|---|---|---|---|
| MainMenu | 啟用，第0個建置場景 | GameStartMenu、SceneLoader、選單UI、城市、玩家、生存、生成與任務 | 展示場景與玩法混在一起；閒置死亡可跳Result |
| CharacterSelect | 啟用 | CharacterSelectionManager、5種鳥的描述／按鈕、圖片與文字 | 5個SelectBird事件參數0～4；Next存選擇後進Gameplay |
| Gameplay | 啟用 | BirdPlayer、完整HUD、食物生成、2種水源Prefab、167個BuildingDamage、終點、場內結算 | 主要玩法入口；不自動切Result |
| Result | 啟用 | ResultUIController、pass/fall、3個星、XR／Camera與事件系統 | 讀PlayerPrefs顯示結果，但沒有可綁定的重玩／返回Button流程 |
| FlightTutorial | 未列入 | Capsule、4個移動元件、XR Rig | 可以在Editor單獨開；目前SceneLoader.LoadFlightTutorial在建置版缺場景清單支援 |
| SampleScene | disabled | 上版城市原型的玩家、食物、生存與任務 | 不是目前建置入口，不用它代替Gameplay配置分析 |

來源：[ProjectSettings/EditorBuildSettings.asset:7](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/EditorBuildSettings.asset:7>)、[Assets/Scenes/MainMenu.unity:38093](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:38093>)、[Assets/Scenes/CharacterSelect.unity:2695](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/CharacterSelect.unity:2695>)、[Assets/Scenes/Gameplay.unity:129670](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:129670>)、[Assets/Scenes/Result.unity:1747](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Result.unity:1747>)

Assets總共38個Scene，其他為CityMap與XR/TMP範例。全部Scene／Prefab／asset的自訂Script GUID都重新掃描，沒有只沿用舊資料夾路徑。完整本地GameObject階層見 [Scene_Hierarchies.md](Scene_Hierarchies.md)，掛載與序列化欄位見 [Evidence_Inventory.md](Evidence_Inventory.md)。

## Gameplay重要物件

- **EventSystem → BirdPlayer**：Transform、MeshFilter／Renderer、CapsuleCollider、Rigidbody，加上BirdController、FlightController、FlightMotionDetector、GroundMovementController、SurvivalManager、BirdEat、BirdSpeciesLoader，共7個自訂元件。玩家由Scene預放，不是程式動態建立。
- **XR Origin (XR Rig)**：作為BirdPlayer子物件；Detector指向Left/Right Controller Stabilized，stripped fileID再對回Prefab子物件。Locomotion System仍inactive，不能用它解釋搖桿移動。根層CharacterController／Driver仍保留，與父剛體尺度／碰撞需測。
- **HUD Canvas / background**：SurvivalHUD、EatPromptUI、HUDAvatarController等由參考連到同一玩家；HUDToggleController掛在HUD Canvas，以頭像Button／Tab／VR Action切uiRootsToToggle。
- **食物生成 / FoodSpawn**：FoodSpawner綁2個Prefab、8個生成點、上限5、間隔4秒、隨機半徑1.5。數量只包含它自己生成的未銷毀物件。
- **MissionManager**：目標3，無限時，吃滿不立即結束，loadResultSceneOnEnd=0。參考同一玩家的SurvivalManager與BirdEat。
- **終點**：MissionTrigger，isGoalZone=1、requireFoodGoalBeforeFinish=1、triggerOnce=1；通過目標後進入才CompleteAtGoal。
- **ResultController / Result**：前者掛ResultOverlayController，Awake隱藏後者；結束事件打開。停止清單目前只指向Image，沒有控制元件。
- **ResultRestart**：ResultRestartButton，reloadCurrentScene=1；Button確實有RestartGame持久化綁定。
- **城市建築**：以Prefab stripped GameObject加掛BuildingDamage；167個元件對應153個不同GameObject，包含重複掛載。

來源：[Assets/Scenes/Gameplay.unity:9914](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:9914>)、[Assets/Scenes/Gameplay.unity:76660](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:76660>)、[Assets/Scenes/Gameplay.unity:59178](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:59178>)、[Assets/Scenes/Gameplay.unity:54862](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:54862>)、[Assets/Scenes/Gameplay.unity:72978](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:72978>)、[Assets/Scenes/Gameplay.unity:57826](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:57826>)、[Assets/Scenes/Gameplay.unity:129670](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:129670>)、[Assets/Scenes/Gameplay.unity:84563](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:84563>)、[Assets/Scenes/Gameplay.unity:37696](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:37696>)、[Assets/Scenes/Gameplay.unity:14966](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:14966>)

## 重要 Inspector 值，與原始碼預設分開看

| 元件／資產 | 磁碟配置 | 執行期解釋 |
|---|---|---|
| Gameplay BirdController | enableKeyboardTest=1、世界Y門檻1.45 | 使用鍵盤測試與手勢；沒有舊Action欄位 |
| Gameplay BirdPlayer | scale=0.1 | 子XR也繼承尺度；射線等世界參數不自動隨它縮放 |
| Gameplay SurvivalManager | 生命/水/飽食各100，drain=2.5，speciesData=null | Loader.Awake指派選中的資產，再Start套用；不是一直用2.5 |
| Gameplay BirdSpeciesLoader | allSpeciesData=[BirdData/PigeonData, BirdData/SparrowData] | 只支援索引0、1，其他Clamp到1 |
| Gameplay FlightController | 初始Forward6.5、Up11、Cruise7.5、Turn30 | Loader會覆寫為鳥種計算值；不能拿這些場景初值當穩態值 |
| Gameplay BirdEat | 手動模式、E、promptRadius8、drinkMaxDistance4、mask全部 | 提示與真正互動距離不同；食物路徑未額外限距 |
| Gameplay HUDToggle | keyboardToggleKey=9（Tab），VRReference有綁定 | 不是C#預設H；VR Action只切UI |
| Gameplay MissionManager | endGameOnFoodGoal=0、loadResultSceneOnEnd=0 | 成功靠終點、結算用Overlay |
| MainMenu MissionManager | loadResultSceneOnEnd=1；玩家／生存均啟用 | 可能在主選單等待時自動進Result |
| ResultOverlay停止清單 | GameObject陣列空；Behaviour=[772487809] | 772487809是Image，不會停止飛行／生存／生成 |
| 第二個SurvivalHUD | Health Bar上3個Fill全空 | 搜尋到玩家但沒有顯示目標，形成重複訂閱 |

來源與完整欄位原文集中在Evidence_Inventory；此表解釋作用，不隱藏任何關鍵覆寫。

## 食物／水 Prefab

`食物.prefab` 的Food為Seed，回復20、任務點數1、重現8秒；`EarthWarm_10.prefab` 的Food為Earthworm，回復30、點數1、重現8秒。依目前雙重回復鏈，一般Seed最多可補40，Earthworm最多可補60，仍受上限截斷。各Prefab的Collider與Food型別由.meta GUID對應確認，並非靠顯示名稱猜測。

`Assets/Food/Water.prefab` 與環境素材的 `.../Enviroment/Water.prefab` 都掛WaterSource；Gameplay各有一個PrefabInstance。前者回水25、冷卻1秒，BoxCollider為Trigger，m_Size.y=0；需執行驗證這種零厚度碰撞形狀的Trigger與距離行為，不直接宣稱失效。

FoodSpawner只生成兩個食物Prefab，沒有生成水源；水源由Scene預放。Food隱藏後仍active，Coroutine才能等待再恢復；Renderer／Collider切換不等於Destroy。

來源：[Assets/Food/食物.prefab:111](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Food/食物.prefab:111>)、[Assets/Food/EarthWarm_10.prefab:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Food/EarthWarm_10.prefab:1>)、[Assets/Food/Water.prefab:90](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Food/Water.prefab:90>)、[Assets/Scenes/Gameplay.unity:12837](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:12837>)、[Assets/Scenes/Gameplay.unity:149443](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:149443>)、[Assets/Scripts/Gameplay/Food/Food.cs:30](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/Food.cs:30>)

## UnityEvent與動態參考的界線

已確認MainMenu的StartGame目標有效，CharacterSelect的5個索引與Next有效，Gameplay的RestartGame有效。Gameplay另一個StartGame的m_Target=0，是失效綁定。Result沒有綁PlayAgain/BackToMainMenu，程式也沒替它們AddListener。

Awake的FindFirstObjectByType、執行時Instantiate結果、XR裝置追蹤與InputActionReference子資產的實際載入仍需Editor／PlayMode確認；文件只記錄可讀取的GUID、fileID、欄位與呼叫鏈。FBX幾何、圖像、音訊、烘焙效果沒有用Unity解碼檢視，不保證畫面或碰撞的實際呈現。
