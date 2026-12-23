# 場景序列化證據清單

這份附錄由場景 YAML 的 GameObject、Component、PrefabInstance 與自訂 Script GUID 對應整理。這是磁碟上的靜態內容，不代表 Play Mode 已測試。

## SampleScene 的本地 GameObject

| GameObject | fileID | Component | 來源 |
|---|---|---|---|
| Vehicles | 198420203 | Transform | [Assets/Scenes/SampleScene.unity:14230](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:14230>) |
| Park_1 | 264099487 | Transform | [Assets/Scenes/SampleScene.unity:18554](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:18554>) |
| FoodSpawn_02 | 329810586 | Transform | [Assets/Scenes/SampleScene.unity:22470](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:22470>) |
| FoodSpawn_01 | 367536178 | Transform | [Assets/Scenes/SampleScene.unity:24161](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:24161>) |
| Tree | 367711603 | Transform | [Assets/Scenes/SampleScene.unity:24254](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:24254>) |
| Enviroment | 407953123 | Transform | [Assets/Scenes/SampleScene.unity:27610](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:27610>) |
| Park_2 | 411198362 | Transform | [Assets/Scenes/SampleScene.unity:28306](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:28306>) |
| Building | 695453825 | Transform | [Assets/Scenes/SampleScene.unity:45403](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:45403>) |
| Directional Light | 705507993 | Transform, Light | [Assets/Scenes/SampleScene.unity:46287](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:46287>) |
| FlightReticleCanvas | 742853671 | RectTransform, Canvas, CanvasScaler, GraphicRaycaster | [Assets/Scenes/SampleScene.unity:48940](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:48940>) |
| Pole | 776770952 | Transform | [Assets/Scenes/SampleScene.unity:50666](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:50666>) |
| BirdPlayer | 777348426 | Transform, MeshFilter, MeshRenderer, CapsuleCollider, Rigidbody, FlightMotionDetector, FlightController, BirdController, GroundMovementController, SurvivalManager, BirdEat | [Assets/Scenes/SampleScene.unity:51225](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51225>) |
| MissionManager | 853966584 | Transform, MissionManager | [Assets/Scenes/SampleScene.unity:55605](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:55605>) |
| Road | 1106875084 | Transform | [Assets/Scenes/SampleScene.unity:73435](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:73435>) |
| CenterDot | 1327394564 | RectTransform, CanvasRenderer, Image | [Assets/Scenes/SampleScene.unity:86536](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:86536>) |
| FoodSpawn_03 | 1384635036 | Transform | [Assets/Scenes/SampleScene.unity:90089](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:90089>) |
| EventSystem | 1571302586 | Transform, EventSystem, StandaloneInputModule | [Assets/Scenes/SampleScene.unity:102544](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:102544>) |
| FoodSpawn | 1692783954 | Transform, FoodSpawner | [Assets/Scenes/SampleScene.unity:109079](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:109079>) |
| Directional Light | 1788155697 | Transform, Light, 41 | [Assets/Scenes/SampleScene.unity:115613](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:115613>) |
| GameObject | 1865100913 | Transform | [Assets/Scenes/SampleScene.unity:121389](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:121389>) |

## 場景內自訂 Script Inspector 值

數值以 YAML 為準；不是 C# 預設值。InputAction 的巢狀欄位保留原文，避免誤認 `m_Action.m_Name` 就是被參考的 Action。

### Food — "\u98DF\u7269"

[Assets/Food/食物.prefab:111](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Food/食物.prefab:111>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 2254801949491253634}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: afc9ed4050ae55b44bd0c4f7f1ea2971, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  foodId: Seed
  hungerRestore: 20
  missionCountValue: 1
  respawnDelay: 8

```

### BirdController — BirdPlayer

[Assets/Scenes/SampleScene.unity:51342](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51342>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 777348426}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 3baa24a2e75f35d4da4277d5a2db741f, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  enableKeyboardTest: 0
  moveAction:
    m_UseReference: 1
    m_Action:
      m_Name: Move
      m_Type: 0
      m_ExpectedControlType: 
      m_Id: 73c338be-1dbb-4f18-9813-a75ac2a5dbad
      m_Processors: 
      m_Interactions: 
      m_SingletonActionBindings: []
      m_Flags: 0
    m_Reference: {fileID: 6972639530819350904, guid: c348712bda248c246b8c49b3db54643f, type: 3}
  turnAction:
    m_UseReference: 1
    m_Action:
      m_Name: Turn
      m_Type: 0
      m_ExpectedControlType: 
      m_Id: 40ad7dea-5325-4a51-9984-18b7c43d9059
      m_Processors: 
      m_Interactions: 
      m_SingletonActionBindings: []
      m_Flags: 0
    m_Reference: {fileID: -8525429354371678379, guid: c348712bda248c246b8c49b3db54643f, type: 3}
  thumbstickDeadZone: 0.15
  flapAction:
    m_UseReference: 1
    m_Action:
      m_Name: Flap
      m_Type: 0
      m_ExpectedControlType: 
      m_Id: d5285778-448a-46f7-b157-e3e7ac6d1f3c
      m_Processors: 
      m_Interactions: 
      m_SingletonActionBindings: []
      m_Flags: 0
    m_Reference: {fileID: -5982496924579745919, guid: c348712bda248c246b8c49b3db54643f, type: 3}
  gripAction:
    m_UseReference: 1
    m_Action:
      m_Name: Grip
      m_Type: 0
      m_ExpectedControlType: 
      m_Id: 9dfbcbd9-28c3-41e3-95bd-9a8dc55961fa
      m_Processors: 
      m_Interactions: 
      m_SingletonActionBindings: []
      m_Flags: 0
    m_Reference: {fileID: -6131295136447488360, guid: c348712bda248c246b8c49b3db54643f, type: 3}
  slowDescentSpeed: -0.35
  takeoffAltitudeThreshold: 1.45
  fallbackWalkSpeed: 3
  fallbackTurnSpeed: 45
  fallbackGroundCheckDistance: 1.15

```

### FlightController — BirdPlayer

[Assets/Scenes/SampleScene.unity:51409](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51409>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 777348426}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 8af366d3524bbe3479dd91ea9d05d8b2, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  flapForwardImpulse: 9
  flapUpImpulse: 4
  glideCruiseSpeed: 5
  glideSinkSpeed: -1
  turnSpeedDegPerSec: 50
  maxFlightSpeed: 14
  horizontalResponsiveness: 2
  verticalResponsiveness: 2.5

```

### FlightMotionDetector — BirdPlayer

[Assets/Scenes/SampleScene.unity:51429](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51429>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 777348426}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 579f170cdb221e744bb34782ef1edbcc, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  leftHand: {fileID: 309579246}
  rightHand: {fileID: 309579245}
  flapDownSpeedThreshold: 0.6
  flapCooldown: 0.25
  rollHeightRange: 0.35
  rollDeadZone: 0.05

```

### GroundMovementController — BirdPlayer

[Assets/Scenes/SampleScene.unity:51474](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51474>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 777348426}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 52517323f7925de40afc25a8a0829e4a, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  walkSpeed: 3
  groundTurnSpeed: 45
  moveAcceleration: 10
  stopDeceleration: 12
  groundCheckDistance: 1.15
  groundLayer:
    serializedVersion: 2
    m_Bits: 4294967295

```

### BirdEat — BirdPlayer

[Assets/Scenes/SampleScene.unity:51494](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51494>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 777348426}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 9a80ce86aeeea194eacd925fee226e88, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  eatCooldown: 0.5
  autoEatOnTrigger: 1

```

### SurvivalManager — BirdPlayer

[Assets/Scenes/SampleScene.unity:51508](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51508>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 777348426}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: cbb92835b0e973a4e892b4ea136e5063, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  maxHunger: 100
  currentHunger: 100
  hungerDrainPerSecond: 2.5
  isAlive: 1
  survivalTime: 0
  speciesData: {fileID: 11400000, guid: af407e491bd591e4e8e3769c6a0893ed, type: 2}

```

### MissionManager — MissionManager

[Assets/Scenes/SampleScene.unity:55622](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:55622>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 853966584}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 557e642fba38cf74697c327757ec4393, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  targetFoodCount: 3
  useTimeLimit: 0
  timeLimitSeconds: 180
  currentFoodCount: 0
  visitedZoneCount: 0
  elapsedTime: 0
  isMissionCompleted: 0
  isGameEnded: 0
  survivalManager: {fileID: 777348437}
  birdEat: {fileID: 777348436}

```

### FoodSpawner — FoodSpawn

[Assets/Scenes/SampleScene.unity:109096](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:109096>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1692783954}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 0ea556b13526a724095d50473bf6430a, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  foodPrefabs:
  - {fileID: 2254801949491253634, guid: 0838941678507414d96d6d5c2cff10dd, type: 3}
  spawnPoints:
  - {fileID: 367536179}
  - {fileID: 329810587}
  - {fileID: 1384635037}
  maxActiveFoods: 5
  spawnInterval: 4
  useRandomOffset: 1
  randomRadius: 1.5

```

### BirdSpeciesData — ?

[Assets/Scripts/數值系統/PigeonData.asset:3](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/PigeonData.asset:3>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 0}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 720f6f63563ff4345bb7b114de8b46cb, type: 3}
  m_Name: PigeonData
  m_EditorClassIdentifier: 
  speciesId: pigeon
  displayName: "\u9D3F\u5B50"
  maxHunger: 100
  hungerDrainPerSecond: 1.5
  eatRestoreMultiplier: 1
  missionCountMultiplier: 1
  groundMoveSpeed: 4
  flightSpeed: 8
  flapImpulse: 5

```

## SampleScene 的 Prefab 來源彙整

完整 1,920 筆實例可查 [Scene_Prefab_Instances.csv](Scene_Prefab_Instances.csv)。重複的環境物件依來源合併；模型內部 GameObject 仍須在 Editor 展開。

| Prefab / Model 來源 | 實例數 | 第一筆來源 |
|---|---|---|
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Pole.prefab | 466 | [Assets/Scenes/SampleScene.unity:122](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:122>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Tree2.prefab | 227 | [Assets/Scenes/SampleScene.unity:436](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:436>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Fence2.prefab | 222 | [Assets/Scenes/SampleScene.unity:708](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:708>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Tree3.prefab | 189 | [Assets/Scenes/SampleScene.unity:568](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:568>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Tree1.prefab | 187 | [Assets/Scenes/SampleScene.unity:266](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:266>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Road.prefab | 57 | [Assets/Scenes/SampleScene.unity:196](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:196>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Building_10.prefab | 54 | [Assets/Scenes/SampleScene.unity:3590](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:3590>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Building_16.prefab | 43 | [Assets/Scenes/SampleScene.unity:3896](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:3896>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Sewer.prefab | 37 | [Assets/Scenes/SampleScene.unity:336](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:336>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Asphalt.prefab | 27 | [Assets/Scenes/SampleScene.unity:2836](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:2836>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Trash_can.prefab | 26 | [Assets/Scenes/SampleScene.unity:14406](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:14406>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Building_8.prefab | 26 | [Assets/Scenes/SampleScene.unity:15446](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:15446>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Building_7.prefab | 25 | [Assets/Scenes/SampleScene.unity:12090](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:12090>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Building_5.prefab | 20 | [Assets/Scenes/SampleScene.unity:1530](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:1530>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Dumpster1.prefab | 16 | [Assets/Scenes/SampleScene.unity:11068](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:11068>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Building_1.prefab | 14 | [Assets/Scenes/SampleScene.unity:29340](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:29340>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Rock1.prefab | 13 | [Assets/Scenes/SampleScene.unity:3244](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:3244>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Cross_section.prefab | 13 | [Assets/Scenes/SampleScene.unity:6484](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:6484>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Corner.prefab | 12 | [Assets/Scenes/SampleScene.unity:1254](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:1254>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/T-section.prefab | 11 | [Assets/Scenes/SampleScene.unity:48050](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:48050>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Building_4.prefab | 10 | [Assets/Scenes/SampleScene.unity:26578](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:26578>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Grass.prefab | 10 | [Assets/Scenes/SampleScene.unity:33442](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:33442>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Channel_wall01.prefab | 8 | [Assets/Scenes/SampleScene.unity:506](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:506>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Building_11.prefab | 8 | [Assets/Scenes/SampleScene.unity:2280](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:2280>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Manhole.prefab | 8 | [Assets/Scenes/SampleScene.unity:8822](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:8822>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Building_9.prefab | 8 | [Assets/Scenes/SampleScene.unity:25308](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:25308>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Building_12.prefab | 8 | [Assets/Scenes/SampleScene.unity:49602](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:49602>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Rock3.prefab | 7 | [Assets/Scenes/SampleScene.unity:14592](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:14592>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Building_14.prefab | 6 | [Assets/Scenes/SampleScene.unity:1320](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:1320>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Rock2.prefab | 6 | [Assets/Scenes/SampleScene.unity:14090](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:14090>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Building_13.prefab | 6 | [Assets/Scenes/SampleScene.unity:15174](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:15174>) |
| Assets/Playground Low Poly/Prefabs/SM_Grass_03.prefab | 6 | [Assets/Scenes/SampleScene.unity:23601](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:23601>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle24_interior_1.prefab | 5 | [Assets/Scenes/SampleScene.unity:1058](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:1058>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle39_interior_1.prefab | 5 | [Assets/Scenes/SampleScene.unity:16716](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:16716>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Dumpster_02.prefab | 5 | [Assets/Scenes/SampleScene.unity:41159](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:41159>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Bridge.prefab | 4 | [Assets/Scenes/SampleScene.unity:778](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:778>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Building_3.prefab | 4 | [Assets/Scenes/SampleScene.unity:4662](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:4662>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Cloud3.prefab | 4 | [Assets/Scenes/SampleScene.unity:5404](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:5404>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle37_interior_1.prefab | 4 | [Assets/Scenes/SampleScene.unity:8452](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:8452>) |
| Assets/Playground Low Poly/Prefabs/SM_Grass_02.prefab | 4 | [Assets/Scenes/SampleScene.unity:31648](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:31648>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Bridge_piece.prefab | 3 | [Assets/Scenes/SampleScene.unity:3314](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:3314>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Cloud2.prefab | 3 | [Assets/Scenes/SampleScene.unity:17392](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:17392>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle10_interior_2.prefab | 3 | [Assets/Scenes/SampleScene.unity:33714](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:33714>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Cloud1.prefab | 3 | [Assets/Scenes/SampleScene.unity:35500](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:35500>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle37_interior_5.prefab | 3 | [Assets/Scenes/SampleScene.unity:44005](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:44005>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle21_interior_1.prefab | 3 | [Assets/Scenes/SampleScene.unity:94878](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:94878>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle11_interior_2.prefab | 2 | [Assets/Scenes/SampleScene.unity:10876](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:10876>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Building_15.prefab | 2 | [Assets/Scenes/SampleScene.unity:11682](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:11682>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle27_interior_2.prefab | 2 | [Assets/Scenes/SampleScene.unity:12366](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:12366>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle16_interior_1.prefab | 2 | [Assets/Scenes/SampleScene.unity:13626](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:13626>) |
| Assets/Playground Low Poly/Prefabs/SM_Swings_02.prefab | 2 | [Assets/Scenes/SampleScene.unity:25226](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:25226>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Mountain2.prefab | 2 | [Assets/Scenes/SampleScene.unity:37836](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:37836>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle20_interior_3.prefab | 2 | [Assets/Scenes/SampleScene.unity:38972](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:38972>) |
| Assets/Playground Low Poly/Prefabs/SM_Archway_01.prefab | 2 | [Assets/Scenes/SampleScene.unity:44161](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:44161>) |
| Assets/Playground Low Poly/Prefabs/SM_Swings_01.prefab | 2 | [Assets/Scenes/SampleScene.unity:47618](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:47618>) |
| Assets/Playground Low Poly/Prefabs/SM_Playground_01.prefab | 2 | [Assets/Scenes/SampleScene.unity:54490](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:54490>) |
| Assets/Playground Low Poly/Prefabs/SM_Lamp_01.prefab | 2 | [Assets/Scenes/SampleScene.unity:57435](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:57435>) |
| Assets/Playground Low Poly/Prefabs/SM_Swings_03.prefab | 2 | [Assets/Scenes/SampleScene.unity:59487](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:59487>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle6_interior_2.prefab | 2 | [Assets/Scenes/SampleScene.unity:63925](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:63925>) |
| Assets/Playground Low Poly/Prefabs/SM_Bench_02.prefab | 2 | [Assets/Scenes/SampleScene.unity:67605](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:67605>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle5_interior_5.prefab | 2 | [Assets/Scenes/SampleScene.unity:69763](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:69763>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_no_interior/vehicle38_5.prefab | 2 | [Assets/Scenes/SampleScene.unity:74468](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:74468>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle14_interior_5.prefab | 2 | [Assets/Scenes/SampleScene.unity:77612](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:77612>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle19_interior_5.prefab | 2 | [Assets/Scenes/SampleScene.unity:84030](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:84030>) |
| Assets/Playground Low Poly/Prefabs/SM_Rings_Crossbar_01.prefab | 2 | [Assets/Scenes/SampleScene.unity:84206](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:84206>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Building_6.prefab | 2 | [Assets/Scenes/SampleScene.unity:102619](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:102619>) |
| Assets/Playground Low Poly/Prefabs/SM_Playground_03.prefab | 2 | [Assets/Scenes/SampleScene.unity:109627](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:109627>) |
| Assets/Playground Low Poly/Prefabs/SM_Sandbox_01.prefab | 2 | [Assets/Scenes/SampleScene.unity:122042](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:122042>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle27_interior_4.prefab | 1 | [Assets/Scenes/SampleScene.unity:7322](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:7322>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle8_interior_4.prefab | 1 | [Assets/Scenes/SampleScene.unity:11284](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:11284>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Cloud5.prefab | 1 | [Assets/Scenes/SampleScene.unity:13336](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:13336>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_no_interior/vehicle38_1.prefab | 1 | [Assets/Scenes/SampleScene.unity:20845](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:20845>) |
| Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab | 1 | [Assets/Scenes/SampleScene.unity:21273](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:21273>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle13_interior_1.prefab | 1 | [Assets/Scenes/SampleScene.unity:21734](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:21734>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle12_interior_2.prefab | 1 | [Assets/Scenes/SampleScene.unity:32002](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:32002>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle23_interior_1.prefab | 1 | [Assets/Scenes/SampleScene.unity:33156](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:33156>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle15_interior_1.prefab | 1 | [Assets/Scenes/SampleScene.unity:39375](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:39375>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle40_interior_5.prefab | 1 | [Assets/Scenes/SampleScene.unity:41007](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:41007>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle13_interior_2.prefab | 1 | [Assets/Scenes/SampleScene.unity:43297](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:43297>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Cloud4.prefab | 1 | [Assets/Scenes/SampleScene.unity:44651](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:44651>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Fast_food_sign.prefab | 1 | [Assets/Scenes/SampleScene.unity:45051](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:45051>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Baloon.prefab | 1 | [Assets/Scenes/SampleScene.unity:47560](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:47560>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle13_interior_5.prefab | 1 | [Assets/Scenes/SampleScene.unity:51526](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51526>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle4_interior_2.prefab | 1 | [Assets/Scenes/SampleScene.unity:51656](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51656>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle2_interior_2.prefab | 1 | [Assets/Scenes/SampleScene.unity:53724](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:53724>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle1_interior_2.prefab | 1 | [Assets/Scenes/SampleScene.unity:53986](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:53986>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle26_interior_1.prefab | 1 | [Assets/Scenes/SampleScene.unity:57517](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:57517>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Gas_station_sign.prefab | 1 | [Assets/Scenes/SampleScene.unity:64335](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:64335>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle22_interior_5.prefab | 1 | [Assets/Scenes/SampleScene.unity:66533](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:66533>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle37_interior_4.prefab | 1 | [Assets/Scenes/SampleScene.unity:66779](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:66779>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle1_interior_3.prefab | 1 | [Assets/Scenes/SampleScene.unity:69159](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:69159>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle20_interior_4.prefab | 1 | [Assets/Scenes/SampleScene.unity:69575](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:69575>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle10_interior_1.prefab | 1 | [Assets/Scenes/SampleScene.unity:73822](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:73822>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle9_interior_1.prefab | 1 | [Assets/Scenes/SampleScene.unity:80442](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:80442>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle4_interior_1.prefab | 1 | [Assets/Scenes/SampleScene.unity:84498](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:84498>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Mountain3.prefab | 1 | [Assets/Scenes/SampleScene.unity:87663](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:87663>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Water.prefab | 1 | [Assets/Scenes/SampleScene.unity:92924](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:92924>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Mountain1.prefab | 1 | [Assets/Scenes/SampleScene.unity:93340](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:93340>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle37_interior_3.prefab | 1 | [Assets/Scenes/SampleScene.unity:95264](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:95264>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Rock4.prefab | 1 | [Assets/Scenes/SampleScene.unity:96412](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:96412>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle25_interior_1.prefab | 1 | [Assets/Scenes/SampleScene.unity:99050](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:99050>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle8_interior_5.prefab | 1 | [Assets/Scenes/SampleScene.unity:99326](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:99326>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle20_interior_5.prefab | 1 | [Assets/Scenes/SampleScene.unity:101490](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:101490>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle20_interior_2.prefab | 1 | [Assets/Scenes/SampleScene.unity:103081](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:103081>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle3_interior_4.prefab | 1 | [Assets/Scenes/SampleScene.unity:105765](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:105765>) |
| Assets/Flat_Style_Vehicles/Prefabs/Buildings/Building_2.prefab | 1 | [Assets/Scenes/SampleScene.unity:109857](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:109857>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle7_interior_3.prefab | 1 | [Assets/Scenes/SampleScene.unity:111555](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:111555>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle32_interior_5.prefab | 1 | [Assets/Scenes/SampleScene.unity:116005](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:116005>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle9_interior_5.prefab | 1 | [Assets/Scenes/SampleScene.unity:124332](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:124332>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle27_interior_1.prefab | 1 | [Assets/Scenes/SampleScene.unity:125208](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:125208>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle7_interior_2.prefab | 1 | [Assets/Scenes/SampleScene.unity:125412](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:125412>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle22_interior_4.prefab | 1 | [Assets/Scenes/SampleScene.unity:131016](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:131016>) |
| Assets/Flat_Style_Vehicles/Prefabs/Enviroment/Rock5.prefab | 1 | [Assets/Scenes/SampleScene.unity:134044](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:134044>) |
| Assets/Flat_Style_Vehicles/Prefabs/Vehicles_interior/vehicle22_interior_2.prefab | 1 | [Assets/Scenes/SampleScene.unity:134902](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:134902>) |
| Assets/Food/食物.prefab | 1 | [Assets/Scenes/SampleScene.unity:139314](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:139314>) |

## 全部 Scene 與 asmdef 清單

套件範例場景不等於正式遊戲入口。

| Scene | 是否在建置清單啟用 |
|---|---|
| [Assets/MyScene/Scene/CityMap.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/MyScene/Scene/CityMap.unity:1>) | 否 |
| [Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/DemoScene.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/DemoScene.unity:1>) | 否 |
| [Assets/Scenes/SampleScene.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:1>) | 是 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/01-  Single Line TextMesh Pro.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/01-  Single Line TextMesh Pro.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/02 - Multi-line TextMesh Pro.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/02 - Multi-line TextMesh Pro.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/03 - Line Justification.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/03 - Line Justification.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/04 - Word Wrapping.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/04 - Word Wrapping.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/05 - Style Tags.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/05 - Style Tags.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/06 - Extra Rich Text Examples.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/06 - Extra Rich Text Examples.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/07 - Superscript & Subscript Example.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/07 - Superscript & Subscript Example.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/08 - Improved Text Alignment.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/08 - Improved Text Alignment.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/09 - Margin Tag Example.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/09 - Margin Tag Example.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/10 - Bullets & Numbered List Example.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/10 - Bullets & Numbered List Example.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/11 - The Style Tag.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/11 - The Style Tag.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/12 - Link Example.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/12 - Link Example.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/12a - Text Interactions.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/12a - Text Interactions.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/13 - Soft Hyphenation.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/13 - Soft Hyphenation.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/14 - Multi Font & Sprites.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/14 - Multi Font & Sprites.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/15 - Inline Graphics & Sprites.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/15 - Inline Graphics & Sprites.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/16 - Linked text overflow mode example.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/16 - Linked text overflow mode example.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/17 - Old Computer Terminal.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/17 - Old Computer Terminal.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/18 - ScrollRect & Masking & Layout.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/18 - ScrollRect & Masking & Layout.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/19 - Masking Texture & Soft Mask.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/19 - Masking Texture & Soft Mask.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/20 - Input Field with Scrollbar.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/20 - Input Field with Scrollbar.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/21 - Script Example.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/21 - Script Example.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/22 - Basic Scripting Example.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/22 - Basic Scripting Example.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/23 - Animating Vertex Attributes.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/23 - Animating Vertex Attributes.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/24 - Surface Shader Example.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/24 - Surface Shader Example.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/25 - Sunny Days Example.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/25 - Sunny Days Example.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/26 - Dropdown Placeholder Example.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/26 - Dropdown Placeholder Example.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/27 - Double Pass Shader Example.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/27 - Double Pass Shader Example.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/28 - HDRP Shader Example.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/28 - HDRP Shader Example.unity:1>) | 否 |
| [Assets/TextMesh Pro/Examples & Extras/Scenes/Benchmark (Floating Text).unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/TextMesh Pro/Examples & Extras/Scenes/Benchmark (Floating Text).unity:1>) | 否 |

### Unity.XR.Interaction.Toolkit.Samples.StarterAssets.Editor

[Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Editor/Unity.XR.Interaction.Toolkit.Samples.StarterAssets.Editor.asmdef:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Editor/Unity.XR.Interaction.Toolkit.Samples.StarterAssets.Editor.asmdef:1>)

```json

{
    "name": "Unity.XR.Interaction.Toolkit.Samples.StarterAssets.Editor",
    "rootNamespace": "",
    "references": [
        "Unity.XR.Interaction.Toolkit",
        "Unity.XR.Interaction.Toolkit.Editor",
        "Unity.XR.CoreUtils",
        "Unity.XR.CoreUtils.Editor"
    ],
    "includePlatforms": [
        "Editor"
    ],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": false,
    "precompiledReferences": [],
    "autoReferenced": true,
    "defineConstraints": [],
    "versionDefines": [],
    "noEngineReferences": false
}

```

### Unity.XR.Interaction.Toolkit.Samples.StarterAssets

[Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Unity.XR.Interaction.Toolkit.Samples.StarterAssets.asmdef:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Unity.XR.Interaction.Toolkit.Samples.StarterAssets.asmdef:1>)

```json

{
    "name": "Unity.XR.Interaction.Toolkit.Samples.StarterAssets",
    "rootNamespace": "",
    "references": [
        "Unity.InputSystem",
        "Unity.Mathematics",
        "Unity.XR.CoreUtils",
        "Unity.XR.Interaction.Toolkit"
    ],
    "includePlatforms": [],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": false,
    "precompiledReferences": [],
    "autoReferenced": true,
    "defineConstraints": [],
    "versionDefines": [],
    "noEngineReferences": false
}

```

### Unity.XR.Interaction.Toolkit.Samples.DeviceSimulator

[Assets/Samples/XR Interaction Toolkit/2.5.4/XR Device Simulator/Unity.XR.Interaction.Toolkit.Samples.DeviceSimulator.asmdef:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/XR Device Simulator/Unity.XR.Interaction.Toolkit.Samples.DeviceSimulator.asmdef:1>)

```json

{
    "name": "Unity.XR.Interaction.Toolkit.Samples.DeviceSimulator",
    "rootNamespace": "",
    "references": [
        "GUID:75469ad4d38634e559750d17036d5f7c",
        "GUID:dc960734dc080426fa6612f1c5fe95f3",
        "GUID:fe685ec1767f73d42b749ea8045bfe43",
        "GUID:ce522b6ed64c8be4c989a1d26d0e3275"
    ],
    "includePlatforms": [],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": false,
    "precompiledReferences": [],
    "autoReferenced": true,
    "defineConstraints": [],
    "versionDefines": [
        {
            "name": "com.unity.xr.hands",
            "expression": "1.1.0",
            "define": "XR_HANDS_1_1_OR_NEWER"
        }
    ],
    "noEngineReferences": false
}

```
