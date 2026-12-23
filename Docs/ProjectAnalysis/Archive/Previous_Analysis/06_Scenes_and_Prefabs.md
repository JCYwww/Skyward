# Scene、GameObject 與 Prefab

## 場景範圍與讀法

Assets 共 33 個 Scene：SampleScene、CityMap、XR Starter Assets DemoScene，以及 TextMesh Pro 的 30 個範例場景。建置只啟用 SampleScene。所有場景、所有 155 個 Prefab 與 34 個 .asset 都掃描了自訂 Script GUID；自訂元件僅出現在 SampleScene、食物.prefab 與 PigeonData.asset。

YAML 的 `m_Script.guid` 先對到 `.cs.meta`，才知道它是哪支程式；`fileID` 再指出同個檔案中的特定 GameObject、Component 或 Prefab 子物件。`m_CorrespondingSourceObject` 則讓場景中精簡的 stripped 物件回到原始 Prefab。單靠物件名稱不能證明綁定。

完整清單見 [Evidence_Inventory.md](Evidence_Inventory.md)；全部場景實例另見 [Scene_Prefab_Instances.csv](Scene_Prefab_Instances.csv)。這些清單合併重複環境來源，沒有把模型數千個重複實例逐一展成教學段落。

## SampleScene 重要階層

以下將套件 Prefab 的重要子階層展開，環境重複實例以省略號表示。這是檔案推導出的結構，不是 Editor 螢幕截圖。

```text
SampleScene
├─ EventSystem                          ← 場景也拿它當遊戲物件容器
│  ├─ BirdPlayer                        ← Rigidbody + CapsuleCollider + 6 個自訂元件
│  │  └─ XR Origin (XR Rig) [Prefab]
│  │     ├─ Camera Offset
│  │     │  ├─ Main Camera
│  │     │  │  └─ FlightReticleCanvas
│  │     │  │     └─ CenterDot
│  │     │  ├─ Left Controller
│  │     │  ├─ Right Controller
│  │     │  ├─ Left Controller Stabilized
│  │     │  ├─ Right Controller Stabilized
│  │     │  ├─ Gaze Stabilized
│  │     │  └─ …套件互動子物件
│  │     └─ Locomotion System [場景覆寫 inactive]
│  │        ├─ Move / Turn / Teleportation
│  │        └─ Climb / Grab Move
│  ├─ 食物 [Prefab 實例，場景預放]
│  ├─ MissionManager
│  ├─ FoodSpawn_01
│  ├─ FoodSpawn_02
│  ├─ FoodSpawn_03
│  └─ FoodSpawn                         ← 掛 FoodSpawner，不是生成點
├─ Vehicles / Tree / Building / Road / Pole
├─ Park_1 / Park_2 / Enviroment / GameObject
├─ Directional Light
├─ Directional Light                     ← 同名但不同 fileID
└─ …環境 Prefab／模型實例
```

BirdPlayer 是 **6** 個自訂元件：BirdController、FlightController、FlightMotionDetector、GroundMovementController、BirdEat、SurvivalManager。其餘 Transform、MeshFilter、MeshRenderer、CapsuleCollider、Rigidbody 為 Unity 內建元件。這份階層將套件內不影響核心分析的互動子物件簡化；所有本地 GameObject 的 Component 已在證據附錄逐一列出。

階層與元件來源：[Assets/Scenes/SampleScene.unity:51225](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51225>)、[Assets/Scenes/SampleScene.unity:102597](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:102597>)、[Assets/Scenes/SampleScene.unity:21273](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:21273>)、[Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:673](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:673>)、[Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:1571](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:1571>)

## 主要物件與 Inspector 實際設定

| 物件／元件 | 已確認的配置 | 功能上的意思 |
|---|---|---|
| BirdPlayer Transform | position=(-6.366,0.1058,-14.726)、scale=(0.1,0.1,0.1)，父層 EventSystem 為單位尺度 | XR Rig 會繼承 0.1 尺度；不能直接假設 VR 1 公尺就是世界 1 單位 |
| BirdPlayer Rigidbody | mass=1、useGravity=0、isKinematic=0、Interpolate=1、Constraints=80（凍結 X/Z 旋轉）、CollisionDetection=1 | 自訂速度主導移動；內建重力不負責讓地面角色自然掉落 |
| BirdPlayer CapsuleCollider | radius=0.5、height=2、isTrigger=0 | 受 Transform 縮放；不等於射線的 1.15 單位長度 |
| BirdController | 鍵盤測試關閉；四個 Action 都 m_UseReference=1；門檻 1.45、緩降 -0.35 | 由 VR Action 操作；高度門檻是世界 Y |
| FlightController | ForwardImpulse=9、UpImpulse=4、CruiseSpeed=5、SinkSpeed=-1、TurnSpeed=50、MaxSpeed=14 | 這些覆寫 C# 預設值，分析手感需以此為準 |
| FlightMotionDetector | leftHand=309579246、rightHand=309579245、門檻=0.6、Cooldown=0.25 | 兩個 stripped Transform 回到 XR Rig 的 Stabilized 物件，並非直接原始控制器 Transform |
| GroundMovementController | walkSpeed=3、轉速=45、偵測距離=1.15、groundLayer=全部 | 射線也可能碰到非地面碰撞物；需實測接地可靠性 |
| BirdEat | eatCooldown=0.5、autoEatOnTrigger=1 | 接觸食物自動吃；沒有手動按鍵綁定 |
| SurvivalManager | 場景 max/current=100、drain=2.5、speciesData=PigeonData | Start 套鳥種後 drain 成為 1.5，所以 2.5 不是實際穩態消耗率 |
| MissionManager | target=3、useTimeLimit=0、timeLimit=180，直接參考玩家兩個元件 | 不必依賴場景搜尋；此場景不會因時間耗盡結束 |
| FoodSpawn/FoodSpawner | foodPrefabs 只有食物.prefab；spawnPoints=3 個 Transform；max=5、interval=4、radius=1.5 | 單次生成一顆，隨機從三點選擇並加 XZ 偏移 |
| FlightReticleCanvas | World Space、位於 Camera 下 localZ=1.8、localScale=0.003 | 隨視角的視覺準星，不是遊戲數值 HUD |
| CenterDot | Image、16×16，沒有自訂程式 | 只顯示中心圖形，沒有鎖定／瞄準／射擊邏輯 |
| EventSystem | EventSystem + StandaloneInputModule | 是 UGUI 導航支援，也被用來收納遊戲物件；不代表它管理遊戲狀態 |

上述序列化來源：[Assets/Scenes/SampleScene.unity:51251](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51251>)、[Assets/Scenes/SampleScene.unity:51267](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51267>)、[Assets/Scenes/SampleScene.unity:51447](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51447>)、[Assets/Scenes/SampleScene.unity:51342](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51342>)、[Assets/Scenes/SampleScene.unity:51409](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51409>)、[Assets/Scenes/SampleScene.unity:51429](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51429>)、[Assets/Scenes/SampleScene.unity:51474](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51474>)、[Assets/Scenes/SampleScene.unity:51494](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51494>)、[Assets/Scenes/SampleScene.unity:51508](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51508>)、[Assets/Scenes/SampleScene.unity:55622](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:55622>)、[Assets/Scenes/SampleScene.unity:109096](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:109096>)、[Assets/Scenes/SampleScene.unity:48959](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:48959>)、[Assets/Scenes/SampleScene.unity:86554](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:86554>)、[Assets/Scenes/SampleScene.unity:102562](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:102562>)

三個生成點都在 EventSystem 下，世界位置與目前局部位置相同：FoodSpawn_01=(11.7,-28.7,161)、FoodSpawn_02=(-21.1,0.05,5.5)、FoodSpawn_03=(-6.2,0.05,-13.1)。FoodSpawner 使用的是點的位置，不是 FoodSpawn 自己的 (-123.7,-27.1,42.647396)。位置差距很大，但是否落在可達地形上不能只靠數字判定。

生成點證據：[Assets/Scenes/SampleScene.unity:24177](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:24177>)、[Assets/Scenes/SampleScene.unity:22486](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:22486>)、[Assets/Scenes/SampleScene.unity:90105](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:90105>)；生成公式 [Assets/Scripts/數值系統/FoodSpawner.cs:48](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:48>)

## XR 輸入參考的證據強度

四個操作使用同一個 `XRI Default Input Actions.inputactions`（GUID c348712bda248c246b8c49b3db54643f）。同 GUID+fileID 在套件 Prefab 的已命名欄位亦可交叉比對：moveAction 對應左手 Move 用的參考；flapAction 與左手 Activate 共用參考；gripAction 與左手 Select 共用參考；turnAction 與右手 Snap Turn 共用參考。輸入資產內的 bindings 將 Activate 指向左 TriggerButton、Select 指向左 GripButton，右手 Snap Turn 指向右 Primary2DAxis。

這是「序列化參考交叉比對 + JSON bindings」的靜態證據；沒有透過 Editor 載入 InputActionReference 子資產直接讀到 action.id，因此真機時仍應確認 Inspector 所選 Action。尤其 turnAction 不是單憑內嵌名稱 Turn 就能判為右手 Continuous Turn：它目前與 **Snap Turn** 參考相同，內含處理器也可能改變讀值。

依據：[Assets/Scenes/SampleScene.unity:51342](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51342>)、[Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:151](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:151>)、[Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:175](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:175>)、[Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:932](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:932>)、[Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:1032](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:1032>)、[Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/XRI Default Input Actions.inputactions:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/XRI Default Input Actions.inputactions:1>)

## 食物 Prefab、場景實例與鳥種資產

`食物.prefab` 根物件有 Transform、MeshFilter、MeshRenderer、SphereCollider、Food。SphereCollider.isTrigger=1，沒有 Rigidbody；玩家的非 Kinematic Rigidbody 提供接觸所需的物理角色。Food 與 Collider 在同一物件，符合 BirdEat.TryGetComponent 的前提。預設 scale=0.1，Seed 回復 20、任務 1 點、8 秒後重現。

SampleScene 另外預放 **1 顆**這個 Prefab，位置 (0.1,0.5,5.4)、scale 覆寫成 1。FoodSpawner 動態生成沿用 Prefab scale=0.1，沒有加入預放那顆到 _spawnedFoods，因此上限 5 是「生成器自己追蹤的 5 顆」，不包含場景預放的 1 顆，也不保證同時可吃的數量。動態物件沒有指定 parent，生成到 Scene 根階層；位置以執行時為準。

來源：[Assets/Food/食物.prefab:3](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Food/食物.prefab:3>)、[Assets/Food/食物.prefab:90](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Food/食物.prefab:90>)、[Assets/Food/食物.prefab:111](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Food/食物.prefab:111>)、[Assets/Scenes/SampleScene.unity:139314](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:139314>)、[Assets/Scripts/數值系統/FoodSpawner.cs:59](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:59>)

PigeonData.asset 的 m_Script GUID 對應 BirdSpeciesData.cs.meta，maxHunger=100、drain=1.5，其餘倍率為 1、地面速度 4、飛行速度 8、拍翅 5。只有前兩個生存設定會被讀入，不應將它的 flightSpeed=8 當目前 FlightController 的巡航速度。來源：[Assets/Scripts/數值系統/PigeonData.asset:3](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/PigeonData.asset:3>)、[Assets/Scripts/數值系統/SurvivalManager.cs:77](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:77>)

MissionTrigger 的 GUID 沒有在任何 .unity/.prefab/.asset 掛載出現。因此 visitedZoneCount 不是目前可玩的探索任務。它的類別仍完整納入說明，方便未來擴充。

## UnityEvent、音效與未確認項目

所有自訂事件都是 C# event；SampleScene 本地可見的 Image.m_OnCullStateChanged.m_Calls 為空，沒有接到自訂方法。另掃描所有 Scene／Prefab／asset 的持久化方法名稱，未找到自訂類別的方法綁定；套件互動事件不能因此視為完全不存在。

XR Rig 的 Main Camera 含 AudioListener，但自訂腳本沒有音效播放。城市音效或套件範例音效的實際聽感未測試。FBX、圖像、音訊、LightingData 的二進位內容沒有用 Editor 或播放器解碼；未確認美術呈現、缺材質、烘焙是否相符或場景的實際 FPS。

## CityMap 與範例 Scene

CityMap.unity 的 SceneRoots.m_Roots=[]，沒有 GameObject 或 PrefabInstance，只有 OcclusionCullingSettings、RenderSettings、LightmapSettings、NavMeshSettings 等設定。其資料夾仍有 Lightmap 與 LightingData 是資產殘留／既存資料的事實，但為什麼場景空了無法由當前檔案推定。不要把它列成遊戲可切換的城市場景。來源：[Assets/MyScene/Scene/CityMap.unity:3](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/MyScene/Scene/CityMap.unity:3>)、[Assets/MyScene/Scene/CityMap.unity:123](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/MyScene/Scene/CityMap.unity:123>)

DemoScene 與 TMP 範例場景未列入 Build Settings，也沒有自訂核心 Script 掛載；可作套件學習，不是本遊戲執行流程的一部分。完整名稱清單見證據附錄。
