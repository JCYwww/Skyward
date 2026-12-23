# 目前場景與 Prefab 證據

以目前磁碟版本為準。重複 BuildingDamage 的所有位置見 Component_Attachments.csv。`?` 表示該 GameObject 為 Prefab stripped 參考，不能直接由本地 m_Name 取得名稱；並非確認物件遺失。

## 每個遊戲場景的自訂元件數量

| Scene | Script | 數量 | 第一筆 |
|---|---|---|---|
| CharacterSelect | CharacterSelectionManager | 1 | [Assets/Scenes/CharacterSelect.unity:2695](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/CharacterSelect.unity:2695>) |
| FlightTutorial | BirdController | 1 | [Assets/Scenes/FlightTutorial.unity:783](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/FlightTutorial.unity:783>) |
| FlightTutorial | FlightController | 1 | [Assets/Scenes/FlightTutorial.unity:800](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/FlightTutorial.unity:800>) |
| FlightTutorial | FlightMotionDetector | 1 | [Assets/Scenes/FlightTutorial.unity:820](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/FlightTutorial.unity:820>) |
| FlightTutorial | GroundMovementController | 1 | [Assets/Scenes/FlightTutorial.unity:865](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/FlightTutorial.unity:865>) |
| Gameplay | BuildingDamage | 167 | [Assets/Scenes/Gameplay.unity:3299](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:3299>) |
| Gameplay | BirdEat | 1 | [Assets/Scenes/Gameplay.unity:9941](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:9941>) |
| Gameplay | GroundMovementController | 1 | [Assets/Scenes/Gameplay.unity:9962](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:9962>) |
| Gameplay | BirdController | 1 | [Assets/Scenes/Gameplay.unity:9982](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:9982>) |
| Gameplay | FlightController | 1 | [Assets/Scenes/Gameplay.unity:9999](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:9999>) |
| Gameplay | FlightMotionDetector | 1 | [Assets/Scenes/Gameplay.unity:10019](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:10019>) |
| Gameplay | SurvivalManager | 1 | [Assets/Scenes/Gameplay.unity:10139](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:10139>) |
| Gameplay | BirdSpeciesLoader | 1 | [Assets/Scenes/Gameplay.unity:10180](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:10180>) |
| Gameplay | ResultRestartButton | 1 | [Assets/Scenes/Gameplay.unity:14966](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:14966>) |
| Gameplay | ResultOverlayController | 1 | [Assets/Scenes/Gameplay.unity:37696](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:37696>) |
| Gameplay | EatPromptUI | 1 | [Assets/Scenes/Gameplay.unity:54862](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:54862>) |
| Gameplay | FoodSpawner | 1 | [Assets/Scenes/Gameplay.unity:57826](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:57826>) |
| Gameplay | SurvivalHUD | 2 | [Assets/Scenes/Gameplay.unity:59178](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:59178>) |
| Gameplay | HUDToggleController | 1 | [Assets/Scenes/Gameplay.unity:72978](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:72978>) |
| Gameplay | MissionTrigger | 1 | [Assets/Scenes/Gameplay.unity:84563](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:84563>) |
| Gameplay | HUDAvatarController | 1 | [Assets/Scenes/Gameplay.unity:90969](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:90969>) |
| Gameplay | MissionManager | 1 | [Assets/Scenes/Gameplay.unity:129670](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:129670>) |
| MainMenu | BuildingDamage | 167 | [Assets/Scenes/MainMenu.unity:1589](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:1589>) |
| MainMenu | FoodSpawner | 1 | [Assets/Scenes/MainMenu.unity:12656](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:12656>) |
| MainMenu | GameStartMenu | 1 | [Assets/Scenes/MainMenu.unity:38093](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:38093>) |
| MainMenu | SceneLoader | 1 | [Assets/Scenes/MainMenu.unity:67210](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:67210>) |
| MainMenu | BirdEat | 1 | [Assets/Scenes/MainMenu.unity:119024](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119024>) |
| MainMenu | SurvivalManager | 1 | [Assets/Scenes/MainMenu.unity:119045](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119045>) |
| MainMenu | GroundMovementController | 1 | [Assets/Scenes/MainMenu.unity:119070](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119070>) |
| MainMenu | BirdController | 1 | [Assets/Scenes/MainMenu.unity:119090](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119090>) |
| MainMenu | FlightController | 1 | [Assets/Scenes/MainMenu.unity:119107](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119107>) |
| MainMenu | FlightMotionDetector | 1 | [Assets/Scenes/MainMenu.unity:119127](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119127>) |
| MainMenu | MissionManager | 1 | [Assets/Scenes/MainMenu.unity:130433](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:130433>) |
| Result | ResultUIController | 1 | [Assets/Scenes/Result.unity:1747](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Result.unity:1747>) |
| SampleScene | BirdController | 1 | [Assets/Scenes/SampleScene.unity:51567](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51567>) |
| SampleScene | FlightController | 1 | [Assets/Scenes/SampleScene.unity:51584](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51584>) |
| SampleScene | FlightMotionDetector | 1 | [Assets/Scenes/SampleScene.unity:51604](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51604>) |
| SampleScene | GroundMovementController | 1 | [Assets/Scenes/SampleScene.unity:51649](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51649>) |
| SampleScene | BirdEat | 1 | [Assets/Scenes/SampleScene.unity:51669](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51669>) |
| SampleScene | SurvivalManager | 1 | [Assets/Scenes/SampleScene.unity:51683](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51683>) |
| SampleScene | MissionManager | 1 | [Assets/Scenes/SampleScene.unity:55872](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:55872>) |
| SampleScene | FoodSpawner | 1 | [Assets/Scenes/SampleScene.unity:109665](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:109665>) |

## 自訂元件序列化設定

相同場景的 BuildingDamage 使用相同參數，僅展示第一個；全部位置保留在 CSV。其他自訂元件逐一保留完整欄位。

### PigeonData.asset / BirdSpeciesData / ?

[Assets/PigeonData.asset:3](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/PigeonData.asset:3>)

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
  maxHunger: 110
  hungerDrainPerSecond: 1.3
  eatRestoreMultiplier: 1
  missionCountMultiplier: 1
  groundMoveSpeed: 3
  flightSpeed: 9
  flapImpulse: 5
  turnSpeed: 100
  hopImpulseMultiplier: 0.85
  glideDrainMultiplier: 0.8
  airDrag: 0.35

```

### PigeonData.asset / BirdSpeciesData / ?

[Assets/BirdData/PigeonData.asset:3](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/BirdData/PigeonData.asset:3>)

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
  groundMoveSpeed: 2.4
  flightSpeed: 5.8
  flapImpulse: 4.5
  turnSpeed: 90
  hopImpulseMultiplier: 1
  glideDrainMultiplier: 0.85
  airDrag: 0.4

```

### SparrowData.asset / BirdSpeciesData / ?

[Assets/BirdData/SparrowData.asset:3](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/BirdData/SparrowData.asset:3>)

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
  m_Name: SparrowData
  m_EditorClassIdentifier: 
  speciesId: sparrow
  displayName: "\u9EBB\u96C0"
  maxHunger: 90
  hungerDrainPerSecond: 1.6
  eatRestoreMultiplier: 1
  missionCountMultiplier: 1
  groundMoveSpeed: 2
  flightSpeed: 5
  flapImpulse: 5.4
  turnSpeed: 135
  hopImpulseMultiplier: 1.15
  glideDrainMultiplier: 1.15
  airDrag: 0.55

```

### EarthWarm_10.prefab / Food / ?

[Assets/Food/EarthWarm_10.prefab:87](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Food/EarthWarm_10.prefab:87>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 2016172054097850782}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: afc9ed4050ae55b44bd0c4f7f1ea2971, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  foodId: Earthworm
  hungerRestore: 30
  missionCountValue: 1
  respawnDelay: 8

```

### Water.prefab / WaterSource / Water

[Assets/Food/Water.prefab:111](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Food/Water.prefab:111>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1648159299721255292}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 8a62637f1ed0396488e101afed8ead38, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  hydrationRestore: 25
  drinkCooldown: 1

```

### 食物.prefab / Food / "\u98DF\u7269"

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

### CharacterSelect.unity / CharacterSelectionManager / CharacterManager

[Assets/Scenes/CharacterSelect.unity:2695](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/CharacterSelect.unity:2695>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 540927750}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: a58d9e9183e9d2549ba1dcac1b651459, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  birds:
  - birdName: Pigeon
    birdImage: {fileID: 21300000, guid: de90d0fc06454ae458cb02f906054262, type: 3}
    groundMovement: '(4/5)

      Fluid walking; high stamina'
    flightSpeed: '(4/5)

      Fast speed, excellent endurance'
    flightControl: '(3/5)

      Agile maneuvering via tail feathers; high stability'
    fieldOfView: '(5/5)

      Ultra-wide field of view of nearly 340 degrees'
    survivalDifficulty: '(2/5)

      Food is easy to obtain'
  - birdName: Sparrow
    birdImage: {fileID: 21300000, guid: b7ee7a237e0849a449490434713c346a, type: 3}
    groundMovement: '(5/5)

      Quick hopping and agile movement'
    flightSpeed: '(3/5)

      Fast short-distance flight'
    flightControl: '(5/5)

      Highly agile and flexible'
    fieldOfView: '(4/5)

      Wide field of view'
    survivalDifficulty: '(2/5)

      Food is easy to obtain'
  - birdName: Malayan Night Heron
    birdImage: {fileID: 21300000, guid: ff910e62bdbf56447916b591f044eb73, type: 3}
    groundMovement: '(5/5)

      Stable walking and excellent ground movement'
    flightSpeed: '(2/5)

      Slow and steady flight'
    flightControl: '(3/5)

      Stable flight control'
    fieldOfView: '(3/5)

      Good environmental awareness'
    survivalDifficulty: '(3/5)

      Requires suitable feeding areas'
  - birdName: Taiwan Blue Magpie
    birdImage: {fileID: 21300000, guid: 92a1267764a8cbe448fc0487076dd282, type: 3}
    groundMovement: '(3/5)

      Moderate ground movement'
    flightSpeed: '(4/5)

      Fast and powerful flight'
    flightControl: '(4/5)

      Excellent balance and maneuverability'
    fieldOfView: '(4/5)

      Wide field of view'
    survivalDifficulty: '(3/5)

      Requires diverse food sources'
  - birdName: Hummingbird
    birdImage: {fileID: 21300000, guid: d32ad79d3b8e9ab40a8c017c92f14215, type: 3}
    groundMovement: '(1/5)

      Limited ground movement'
    flightSpeed: '(5/5)

      Extremely fast flight'
    flightControl: '(5/5)

      Excellent hovering and flight control'
    fieldOfView: '(3/5)

      Good visual tracking'
    survivalDifficulty: '(5/5)

      Requires frequent feeding'
  displayImage: {fileID: 1378676401}
  displayName: {fileID: 559061110}
  groundMovementText: {fileID: 1896410037}
  flightSpeedText: {fileID: 1363436769}
  flightControlText: {fileID: 368300568}
  fieldOfViewText: {fileID: 719322562}
  survivalDifficultyText: {fileID: 571473677}

```

### FlightTutorial.unity / BirdController / Capsule

[Assets/Scenes/FlightTutorial.unity:783](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/FlightTutorial.unity:783>)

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
  enableKeyboardTest: 1
  takeoffAltitudeThreshold: 1.45
  fallbackWalkSpeed: 3
  fallbackTurnSpeed: 45
  fallbackGroundCheckDistance: 1.15

```

### FlightTutorial.unity / FlightController / Capsule

[Assets/Scenes/FlightTutorial.unity:800](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/FlightTutorial.unity:800>)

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
  flapForwardImpulse: 6.5
  flapUpImpulse: 11
  glideCruiseSpeed: 7.5
  glideSinkSpeed: -1
  turnSpeedDegPerSec: 30
  maxFlightSpeed: 14
  horizontalResponsiveness: 2
  verticalResponsiveness: 2.5

```

### FlightTutorial.unity / FlightMotionDetector / Capsule

[Assets/Scenes/FlightTutorial.unity:820](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/FlightTutorial.unity:820>)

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
  flapDownSpeedThreshold: 1.2
  flapCooldown: 0.25
  rollHeightRange: 0.35
  rollDeadZone: 0.05

```

### FlightTutorial.unity / GroundMovementController / Capsule

[Assets/Scenes/FlightTutorial.unity:865](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/FlightTutorial.unity:865>)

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

### Gameplay.unity / BuildingDamage / ?

[Assets/Scenes/Gameplay.unity:3299](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:3299>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 31547738}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 0e4634597e176f149bd5151764dce6b5, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  damagePerHit: 15
  minImpactSpeed: 2
  hitCooldown: 1
  scaleBySpeed: 1
  requirePlayerTag: 0
  playerTag: Player

```

### Gameplay.unity / BirdEat / BirdPlayer

[Assets/Scenes/Gameplay.unity:9941](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:9941>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 141630497}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 9a80ce86aeeea194eacd925fee226e88, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  eatCooldown: 0.5
  autoEatOnTrigger: 0
  eatKey: 101
  drinkMaxDistance: 4
  promptRadius: 8
  scanInterval: 0.15
  interactLayerMask:
    serializedVersion: 2
    m_Bits: 4294967295

```

### Gameplay.unity / GroundMovementController / BirdPlayer

[Assets/Scenes/Gameplay.unity:9962](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:9962>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 141630497}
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

### Gameplay.unity / BirdController / BirdPlayer

[Assets/Scenes/Gameplay.unity:9982](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:9982>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 141630497}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 3baa24a2e75f35d4da4277d5a2db741f, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  enableKeyboardTest: 1
  takeoffAltitudeThreshold: 1.45
  fallbackWalkSpeed: 3
  fallbackTurnSpeed: 45
  fallbackGroundCheckDistance: 1.15

```

### Gameplay.unity / FlightController / BirdPlayer

[Assets/Scenes/Gameplay.unity:9999](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:9999>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 141630497}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 8af366d3524bbe3479dd91ea9d05d8b2, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  flapForwardImpulse: 6.5
  flapUpImpulse: 11
  glideCruiseSpeed: 7.5
  glideSinkSpeed: -1
  turnSpeedDegPerSec: 30
  maxFlightSpeed: 14
  horizontalResponsiveness: 2
  verticalResponsiveness: 2.5

```

### Gameplay.unity / FlightMotionDetector / BirdPlayer

[Assets/Scenes/Gameplay.unity:10019](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:10019>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 141630497}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 579f170cdb221e744bb34782ef1edbcc, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  leftHand: {fileID: 1105334587}
  rightHand: {fileID: 1105334584}
  flapDownSpeedThreshold: 1.2
  flapCooldown: 0.25
  rollHeightRange: 0.35
  rollDeadZone: 0.05

```

### Gameplay.unity / SurvivalManager / BirdPlayer

[Assets/Scenes/Gameplay.unity:10139](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:10139>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 141630497}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: cbb92835b0e973a4e892b4ea136e5063, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  maxHealth: 100
  currentHealth: 100
  maxHydration: 100
  currentHydration: 100
  hydrationDrainPerSecond: 1
  maxHunger: 100
  currentHunger: 100
  hungerDrainPerSecond: 2.5
  starvationDamagePerSecond: 5
  dehydrationDamagePerSecond: 5
  speciesData: {fileID: 0}
  isAlive: 1
  survivalTime: 0

```

### Gameplay.unity / BirdSpeciesLoader / BirdPlayer

[Assets/Scenes/Gameplay.unity:10180](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:10180>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 141630497}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 5b493b8de53259f478826c3c0479c329, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  allSpeciesData:
  - {fileID: 11400000, guid: af407e491bd591e4e8e3769c6a0893ed, type: 2}
  - {fileID: 11400000, guid: bcc0c5b179c86134cb026743143ece82, type: 2}
  survivalManager: {fileID: 141630507}

```

### Gameplay.unity / ResultRestartButton / ResultRestart

[Assets/Scenes/Gameplay.unity:14966](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:14966>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 205609820}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 587e5a89e3639aa4cb82ba004982b648, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  missionManager: {fileID: 1888256055}
  survivalManager: {fileID: 141630507}
  resultOverlayRoot: {fileID: 670425001}
  behavioursToEnable: []
  reloadCurrentScene: 1

```

### Gameplay.unity / ResultOverlayController / ResultController

[Assets/Scenes/Gameplay.unity:37696](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:37696>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 514927644}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 293243be257f7aa48b27d34911f23d42, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  missionManager: {fileID: 1888256055}
  overlayRoot: {fileID: 670425001}
  backgroundObject: {fileID: 1903403135}
  passObject: {fileID: 2006480435}
  fallObject: {fileID: 844652714}
  starObjects:
  - {fileID: 631142857}
  - {fileID: 692446474}
  - {fileID: 955231559}
  gameplayObjectsToDisable: []
  behavioursToDisable:
  - {fileID: 772487809}

```

### Gameplay.unity / EatPromptUI / background

[Assets/Scenes/Gameplay.unity:54862](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:54862>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 772487807}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: b2ae17bdac08c84409ea05effd3e1b1a, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  birdEat: {fileID: 141630498}
  promptPanel: {fileID: 1302882443}
  promptText: {fileID: 818326391}
  foodFormat: 'Press [E] to eat '
  waterFormat: Press [E] to drink

```

### Gameplay.unity / FoodSpawner / FoodSpawn

[Assets/Scenes/Gameplay.unity:57826](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:57826>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 824370421}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 0ea556b13526a724095d50473bf6430a, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  foodPrefabs:
  - {fileID: 2254801949491253634, guid: 0838941678507414d96d6d5c2cff10dd, type: 3}
  - {fileID: 2016172054097850782, guid: a826affc6b524ef4cb1350c3760d4649, type: 3}
  spawnPoints:
  - {fileID: 1445970762}
  - {fileID: 820034537}
  - {fileID: 884578179}
  - {fileID: 1468087469}
  - {fileID: 1005278773}
  - {fileID: 1102420345}
  - {fileID: 540719524}
  - {fileID: 1671323374}
  maxActiveFoods: 5
  spawnInterval: 4
  useRandomOffset: 1
  randomRadius: 1.5

```

### Gameplay.unity / SurvivalHUD / SurvivalHUD

[Assets/Scenes/Gameplay.unity:59178](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:59178>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 837287147}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: e628e4779f2c32b4394509f557a63396, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  survivalManager: {fileID: 141630507}
  healthFill: {fileID: 827009852}
  hydrationFill: {fileID: 577393914}
  hungerFill: {fileID: 215269553}
  smoothLerp: 1
  lerpSpeed: 10

```

### Gameplay.unity / HUDToggleController / HUD Canvas

[Assets/Scenes/Gameplay.unity:72978](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:72978>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1039475243}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: e5c59cbc4875d5942af392035bb6d043, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  avatarButton: {fileID: 1296296378}
  enableKeyboardToggle: 1
  keyboardToggleKey: 9
  vrToggleAction:
    m_UseReference: 1
    m_Action:
      m_Name: Vr Toggle
      m_Type: 0
      m_ExpectedControlType: 
      m_Id: 9d89c815-281e-4812-a231-36d0acd42b99
      m_Processors: 
      m_Interactions: 
      m_SingletonActionBindings: []
      m_Flags: 0
    m_Reference: {fileID: 4116954447336496447, guid: 0be0028c24f2a4c14a96b6aa39055933, type: 3}
  uiRootsToToggle:
  - {fileID: 944097938}
  behavioursToDisableWhenHidden: []
  startVisible: 1

```

### Gameplay.unity / MissionTrigger / "\u7D42\u9EDE"

[Assets/Scenes/Gameplay.unity:84563](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:84563>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1218965203}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: befd614c4818cf34aa24413970524fe4, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  zoneId: Checkpoint_01
  triggerOnce: 1
  isGoalZone: 1
  requireFoodGoalBeforeFinish: 1

```

### Gameplay.unity / HUDAvatarController / "\u5DE6\u4E0A\u89D2\u982D\u50CF"

[Assets/Scenes/Gameplay.unity:90969](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:90969>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1296296374}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: c09fa1ff1068e5d44befc2f48abd0d56, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  avatarImage: {fileID: 1296296376}
  birdAvatars:
  - {fileID: 21300000, guid: de90d0fc06454ae458cb02f906054262, type: 3}
  - {fileID: 21300000, guid: b7ee7a237e0849a449490434713c346a, type: 3}

```

### Gameplay.unity / MissionManager / MissionManager

[Assets/Scenes/Gameplay.unity:129670](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:129670>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1888256053}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 557e642fba38cf74697c327757ec4393, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  targetFoodCount: 3
  useTimeLimit: 0
  timeLimitSeconds: 180
  endGameOnFoodGoal: 0
  loadResultSceneOnEnd: 0
  resultSceneName: Result
  loadSceneDelay: 0.2
  currentFoodCount: 0
  visitedZoneCount: 0
  elapsedTime: 0
  isMissionCompleted: 0
  isGameEnded: 0
  survivalManager: {fileID: 141630507}
  birdEat: {fileID: 141630498}

```

### Gameplay.unity / SurvivalHUD / Health Bar

[Assets/Scenes/Gameplay.unity:133042](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:133042>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1928632449}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: e628e4779f2c32b4394509f557a63396, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  survivalManager: {fileID: 0}
  healthFill: {fileID: 0}
  hydrationFill: {fileID: 0}
  hungerFill: {fileID: 0}
  smoothLerp: 1
  lerpSpeed: 10

```

### MainMenu.unity / BuildingDamage / ?

[Assets/Scenes/MainMenu.unity:1589](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:1589>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 21074699}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 0e4634597e176f149bd5151764dce6b5, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  damagePerHit: 15
  minImpactSpeed: 2
  hitCooldown: 1
  scaleBySpeed: 1
  requirePlayerTag: 0
  playerTag: Player

```

### MainMenu.unity / FoodSpawner / FoodSpawn

[Assets/Scenes/MainMenu.unity:12656](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:12656>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 184740332}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 0ea556b13526a724095d50473bf6430a, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  foodPrefabs:
  - {fileID: 2254801949491253634, guid: 0838941678507414d96d6d5c2cff10dd, type: 3}
  spawnPoints:
  - {fileID: 329367409}
  - {fileID: 476068763}
  - {fileID: 1061687474}
  - {fileID: 579295112}
  - {fileID: 910635312}
  - {fileID: 594550646}
  maxActiveFoods: 5
  spawnInterval: 4
  useRandomOffset: 1
  randomRadius: 1.5

```

### MainMenu.unity / GameStartMenu / MenuManager (1)

[Assets/Scenes/MainMenu.unity:38093](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:38093>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 553030740}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 14482bc538656b0439697e7bfbab1ba0, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  gameCanvas: {fileID: 1880996327}

```

### MainMenu.unity / SceneLoader / SceneManager

[Assets/Scenes/MainMenu.unity:67210](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:67210>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 969006531}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: c668dda7a9a39a84c8817f53041ef81c, type: 3}
  m_Name: 
  m_EditorClassIdentifier:

```

### MainMenu.unity / BirdEat / BirdPlayer

[Assets/Scenes/MainMenu.unity:119024](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119024>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1771172946}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 9a80ce86aeeea194eacd925fee226e88, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  eatCooldown: 0.5
  autoEatOnTrigger: 0
  eatKey: 101
  drinkMaxDistance: 4
  promptRadius: 8
  scanInterval: 0.15
  interactLayerMask:
    serializedVersion: 2
    m_Bits: 4294967295

```

### MainMenu.unity / SurvivalManager / BirdPlayer

[Assets/Scenes/MainMenu.unity:119045](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119045>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1771172946}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: cbb92835b0e973a4e892b4ea136e5063, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  maxHealth: 100
  currentHealth: 100
  maxHydration: 100
  currentHydration: 100
  hydrationDrainPerSecond: 1
  maxHunger: 100
  currentHunger: 100
  hungerDrainPerSecond: 2.5
  starvationDamagePerSecond: 5
  dehydrationDamagePerSecond: 5
  speciesData: {fileID: 0}
  isAlive: 1
  survivalTime: 0

```

### MainMenu.unity / GroundMovementController / BirdPlayer

[Assets/Scenes/MainMenu.unity:119070](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119070>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1771172946}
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

### MainMenu.unity / BirdController / BirdPlayer

[Assets/Scenes/MainMenu.unity:119090](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119090>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1771172946}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 3baa24a2e75f35d4da4277d5a2db741f, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  enableKeyboardTest: 1
  takeoffAltitudeThreshold: 1.45
  fallbackWalkSpeed: 3
  fallbackTurnSpeed: 45
  fallbackGroundCheckDistance: 1.15

```

### MainMenu.unity / FlightController / BirdPlayer

[Assets/Scenes/MainMenu.unity:119107](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119107>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1771172946}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 8af366d3524bbe3479dd91ea9d05d8b2, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  flapForwardImpulse: 6.5
  flapUpImpulse: 11
  glideCruiseSpeed: 7.5
  glideSinkSpeed: -1
  turnSpeedDegPerSec: 30
  maxFlightSpeed: 14
  horizontalResponsiveness: 2
  verticalResponsiveness: 2.5

```

### MainMenu.unity / FlightMotionDetector / BirdPlayer

[Assets/Scenes/MainMenu.unity:119127](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119127>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1771172946}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 579f170cdb221e744bb34782ef1edbcc, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  leftHand: {fileID: 174319681}
  rightHand: {fileID: 174319680}
  flapDownSpeedThreshold: 1.2
  flapCooldown: 0.25
  rollHeightRange: 0.35
  rollDeadZone: 0.05

```

### MainMenu.unity / MissionManager / MissionManager

[Assets/Scenes/MainMenu.unity:130433](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:130433>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1949347237}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 557e642fba38cf74697c327757ec4393, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  targetFoodCount: 3
  useTimeLimit: 0
  timeLimitSeconds: 180
  endGameOnFoodGoal: 0
  loadResultSceneOnEnd: 1
  resultSceneName: Result
  loadSceneDelay: 0.2
  currentFoodCount: 0
  visitedZoneCount: 0
  elapsedTime: 0
  isMissionCompleted: 0
  isGameEnded: 0
  survivalManager: {fileID: 1771172949}
  birdEat: {fileID: 1771172948}

```

### Result.unity / ResultUIController / background

[Assets/Scenes/Result.unity:1747](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Result.unity:1747>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1868156420}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: ee05c2508228f5847a2d4f506da42ac9, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  backgroundObject: {fileID: 1868156420}
  passObject: {fileID: 1787448944}
  fallObject: {fileID: 1654901594}
  starObjects:
  - {fileID: 1362087189}
  - {fileID: 1594249324}
  - {fileID: 1273030969}
  gameplaySceneName: Gameplay
  mainMenuSceneName: MainMenu

```

### SampleScene.unity / BirdController / BirdPlayer

[Assets/Scenes/SampleScene.unity:51567](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51567>)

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
  enableKeyboardTest: 1
  takeoffAltitudeThreshold: 1.45
  fallbackWalkSpeed: 3
  fallbackTurnSpeed: 45
  fallbackGroundCheckDistance: 1.15

```

### SampleScene.unity / FlightController / BirdPlayer

[Assets/Scenes/SampleScene.unity:51584](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51584>)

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
  flapForwardImpulse: 6.5
  flapUpImpulse: 11
  glideCruiseSpeed: 7.5
  glideSinkSpeed: -1
  turnSpeedDegPerSec: 30
  maxFlightSpeed: 14
  horizontalResponsiveness: 2
  verticalResponsiveness: 2.5

```

### SampleScene.unity / FlightMotionDetector / BirdPlayer

[Assets/Scenes/SampleScene.unity:51604](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51604>)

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
  flapDownSpeedThreshold: 1.2
  flapCooldown: 0.25
  rollHeightRange: 0.35
  rollDeadZone: 0.05

```

### SampleScene.unity / GroundMovementController / BirdPlayer

[Assets/Scenes/SampleScene.unity:51649](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51649>)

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

### SampleScene.unity / BirdEat / BirdPlayer

[Assets/Scenes/SampleScene.unity:51669](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51669>)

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

### SampleScene.unity / SurvivalManager / BirdPlayer

[Assets/Scenes/SampleScene.unity:51683](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51683>)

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

### SampleScene.unity / MissionManager / MissionManager

[Assets/Scenes/SampleScene.unity:55872](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:55872>)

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

### SampleScene.unity / FoodSpawner / FoodSpawn

[Assets/Scenes/SampleScene.unity:109665](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:109665>)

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

### Water.prefab / WaterSource / Water

[Assets/Others/MyScene/Flat_Style_Vehicles/Prefabs/Enviroment/Water.prefab:111](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Others/MyScene/Flat_Style_Vehicles/Prefabs/Enviroment/Water.prefab:111>)

```yaml

MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1763495746422290}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: 8a62637f1ed0396488e101afed8ead38, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
  hydrationRestore: 25
  drinkCooldown: 1

```

## 自訂 UnityEvent 持久化綁定

`m_Target` 為 0 的呼叫沒有目標元件，即使還留有 Class/Method 名稱也不會恢復。

| 檔案 | Component fileID | 目標型別 | Method | 證據 |
|---|---|---|---|---|
| Assets/Scenes/CharacterSelect.unity | 252138596 | CharacterSelectionManager, Assembly-CSharp | SelectBird | [Assets/Scenes/CharacterSelect.unity:1296](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/CharacterSelect.unity:1296>) |
| Assets/Scenes/CharacterSelect.unity | 663502632 | CharacterSelectionManager, Assembly-CSharp | SelectBird | [Assets/Scenes/CharacterSelect.unity:3296](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/CharacterSelect.unity:3296>) |
| Assets/Scenes/CharacterSelect.unity | 748666810 | CharacterSelectionManager, Assembly-CSharp | SelectBird | [Assets/Scenes/CharacterSelect.unity:3692](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/CharacterSelect.unity:3692>) |
| Assets/Scenes/CharacterSelect.unity | 804660794 | CharacterSelectionManager, Assembly-CSharp | SelectBird | [Assets/Scenes/CharacterSelect.unity:3825](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/CharacterSelect.unity:3825>) |
| Assets/Scenes/CharacterSelect.unity | 1201773467 | CharacterSelectionManager, Assembly-CSharp | Next | [Assets/Scenes/CharacterSelect.unity:4569](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/CharacterSelect.unity:4569>) |
| Assets/Scenes/CharacterSelect.unity | 1774129441 | CharacterSelectionManager, Assembly-CSharp | SelectBird | [Assets/Scenes/CharacterSelect.unity:6044](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/CharacterSelect.unity:6044>) |
| Assets/Scenes/Gameplay.unity | 871020572 | GameStartMenu, Assembly-CSharp | StartGame | [Assets/Scenes/Gameplay.unity:61657](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:61657>) |
| Assets/Scenes/Gameplay.unity | 1240318112 | ResultRestartButton, Assembly-CSharp | RestartGame | [Assets/Scenes/Gameplay.unity:86280](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:86280>) |
| Assets/Scenes/MainMenu.unity | 1795446450 | GameStartMenu, Assembly-CSharp | StartGame | [Assets/Scenes/MainMenu.unity:120647](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:120647>) |

## 重複 BuildingDamage

| Scene | 同一 GameObject fileID | 元件數 | 來源 |
|---|---|---|---|
| Gameplay | 301165039 | 2 | [Assets/Scenes/Gameplay.unity:23910](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:23910>)、[Assets/Scenes/Gameplay.unity:23928](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:23928>) |
| Gameplay | 1127722218 | 3 | [Assets/Scenes/Gameplay.unity:78457](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:78457>)、[Assets/Scenes/Gameplay.unity:78475](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:78475>)、[Assets/Scenes/Gameplay.unity:78493](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:78493>) |
| Gameplay | 513001587 | 2 | [Assets/Scenes/Gameplay.unity:85377](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:85377>)、[Assets/Scenes/Gameplay.unity:85395](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:85395>) |
| Gameplay | 1322898369 | 2 | [Assets/Scenes/Gameplay.unity:92585](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:92585>)、[Assets/Scenes/Gameplay.unity:92603](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:92603>) |
| Gameplay | 1426549813 | 3 | [Assets/Scenes/Gameplay.unity:103118](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:103118>)、[Assets/Scenes/Gameplay.unity:103136](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:103136>)、[Assets/Scenes/Gameplay.unity:103154](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:103154>) |
| Gameplay | 1542198488 | 2 | [Assets/Scenes/Gameplay.unity:107668](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:107668>)、[Assets/Scenes/Gameplay.unity:107686](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:107686>) |
| Gameplay | 1430317703 | 3 | [Assets/Scenes/Gameplay.unity:111651](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:111651>)、[Assets/Scenes/Gameplay.unity:111669](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:111669>)、[Assets/Scenes/Gameplay.unity:111687](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:111687>) |
| Gameplay | 1601588375 | 2 | [Assets/Scenes/Gameplay.unity:112088](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:112088>)、[Assets/Scenes/Gameplay.unity:112106](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:112106>) |
| Gameplay | 1660489197 | 3 | [Assets/Scenes/Gameplay.unity:115917](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:115917>)、[Assets/Scenes/Gameplay.unity:115935](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:115935>)、[Assets/Scenes/Gameplay.unity:115953](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:115953>) |
| Gameplay | 728175845 | 2 | [Assets/Scenes/Gameplay.unity:141489](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:141489>)、[Assets/Scenes/Gameplay.unity:141507](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:141507>) |
| MainMenu | 38874475 | 2 | [Assets/Scenes/MainMenu.unity:2762](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:2762>)、[Assets/Scenes/MainMenu.unity:2780](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:2780>) |
| MainMenu | 333881867 | 2 | [Assets/Scenes/MainMenu.unity:22420](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:22420>)、[Assets/Scenes/MainMenu.unity:22438](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:22438>) |
| MainMenu | 460819501 | 2 | [Assets/Scenes/MainMenu.unity:32381](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:32381>)、[Assets/Scenes/MainMenu.unity:32399](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:32399>) |
| MainMenu | 519001232 | 3 | [Assets/Scenes/MainMenu.unity:36317](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:36317>)、[Assets/Scenes/MainMenu.unity:36335](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:36335>)、[Assets/Scenes/MainMenu.unity:36353](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:36353>) |
| MainMenu | 970883404 | 3 | [Assets/Scenes/MainMenu.unity:67387](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:67387>)、[Assets/Scenes/MainMenu.unity:67405](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:67405>)、[Assets/Scenes/MainMenu.unity:67423](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:67423>) |
| MainMenu | 1069890819 | 3 | [Assets/Scenes/MainMenu.unity:75215](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:75215>)、[Assets/Scenes/MainMenu.unity:75233](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:75233>)、[Assets/Scenes/MainMenu.unity:75251](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:75251>) |
| MainMenu | 1411592774 | 2 | [Assets/Scenes/MainMenu.unity:96454](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:96454>)、[Assets/Scenes/MainMenu.unity:96472](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:96472>) |
| MainMenu | 1532560374 | 3 | [Assets/Scenes/MainMenu.unity:104322](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:104322>)、[Assets/Scenes/MainMenu.unity:104340](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:104340>)、[Assets/Scenes/MainMenu.unity:104358](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:104358>) |
| MainMenu | 1751517966 | 2 | [Assets/Scenes/MainMenu.unity:117559](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:117559>)、[Assets/Scenes/MainMenu.unity:117577](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:117577>) |
| MainMenu | 2081080094 | 2 | [Assets/Scenes/MainMenu.unity:139461](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:139461>)、[Assets/Scenes/MainMenu.unity:139479](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:139479>) |
