# 各Scene本地GameObject階層

根據Transform／RectTransform.m_Father重建，未假造stripped Prefab子階層。Prefab父層尚未在本地展開者另成一組，應搭配Evidence與Prefab來源CSV；重複城市模型不逐棵展開。

## CharacterSelect

[Assets/Scenes/CharacterSelect.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/CharacterSelect.unity:1>)

```text

- CharacterCanvas
  - Background
  - Hummingbird_btn
    - Text (TMP)
  - Lock (1)
    - Image
  - Malayan Night Heron_btn
    - Text (TMP)
  - Pigeon_btn
    - Text (TMP)
  - Sparrow_btn
    - Text (TMP)
  - Lock (3)
    - Image
  - Next_btn
    - Text (TMP)
  - Title
  - 'Show '
    - AbilityStat_3
      - AbilityStats (1)
      - Ground Movement
    - Name
    - AbilityStat_2
      - AbilityStats (1)
      - Ground Movement
    - AbilityStat_5
      - Ground Movement
      - AbilityStats (1)
    - AbilityStat_1
      - Ground Movement
      - AbilityStats (1)
    - AbilityStat_4
      - AbilityStats (1)
      - Ground Movement
    - Image
  - Lock [inactive]
    - Image
  - Lock (2)
    - Image
  - Taiwan Blue Magpie_btn
    - Text (TMP)
- XR Origin (XR Rig)
  - Camera Offset
    - Right Controller
    - Left Controller
    - Main Camera
- EventSystem
- CharacterManager — CharacterSelectionManager
- Directional Light
- XR Interaction Manager
- Cube

```

## FlightTutorial

[Assets/Scenes/FlightTutorial.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/FlightTutorial.unity:1>)

```text

- floor
- wall_右
- Directional Light
- Capsule — BirdController, FlightController, FlightMotionDetector, GroundMovementController
- Cube
- 大牆 (3)
- 大牆 (1)
- 大牆
- wall_左
- 大牆 (2)
- Cube (1)

```

## Gameplay

[Assets/Scenes/Gameplay.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:1>)

```text

- ResultRestart — ResultRestartButton
- Scene
  - Park_2
  - Vehicles
  - Enviroment
  - Road
  - ALL_airwall
    - airwall
    - airwall (4)
    - airwall (3)
    - airwall (5)
    - airwall (2)
    - airwall (1)
  - GameObject
  - Pole
  - Directional Light (2)
  - Directional Light (1)
  - Tree
  - Building
  - Park_1
- ResultController — ResultOverlayController
- HUD Canvas — HUDToggleController
  - Result
    - star_1
    - star_2
    - fall
    - star_3
    - RESTART
      - Text (TMP)
    - background
    - pass
  - background — EatPromptUI
    - 頭像BG
    - SurvivalHUD — SurvivalHUD
      - Physical strength
        - Hunger_fill
        - Hunger_BG
      - Well-fed
        - Thirst_BG
        - Thirst_fill
      - Health Bar — SurvivalHUD
        - Health_BG
        - Health_fill
    - UI
      - map
        - 終點 (1)
          - Text (TMP)
        - 食物標記點
          - 食物
            - Text (TMP)
          - 食物標記點
          - 食物標記點 (5)
          - 食物標記點 (3)
          - 食物標記點 (1)
          - 食物標記點 (4)
          - 食物標記點 (6)
          - 食物標記點 (2)
        - 終點
        - Crosshair
      - Task List
        - Mission_1
        - Mission_3
        - Task List_bg
        - Mission_2
    - 左上角頭像 — HUDAvatarController
    - EatPromptPanel
      - Text (TMP)
- 終點 — MissionTrigger
- Directional Light
- EventSystem
  - BirdPlayer — BirdEat, GroundMovementController, BirdController, FlightController, FlightMotionDetector, SurvivalManager, BirdSpeciesLoader
  - 食物生成
    - FoodSpawn_07
    - FoodSpawn_02
    - FoodSpawn — FoodSpawner
    - FoodSpawn_03
    - FoodSpawn_05
    - FoodSpawn_06
    - FoodSpawn_01
    - FoodSpawn_04
    - FoodSpawn_08
  - MissionManager — MissionManager
- [Prefab父層 Transform fileID 1229872824]
  - StartPanel
    - StartButton
      - Text (TMP)
    - Introduction
    - Title
- [Prefab父層 Transform fileID 2118197459]
  - GameCanvas [inactive]

```

## MainMenu

[Assets/Scenes/MainMenu.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:1>)

```text

- XR Interaction Manager
- MenuManager (1) — GameStartMenu
- Scene
  - Vehicles
  - Tree
  - Pole
  - Directional Light (2)
  - Road
  - Building
  - ALL_airwall
    - airwall (3)
    - airwall (4)
    - airwall (2)
    - airwall (1)
    - airwall
  - Directional Light (1)
  - GameObject
  - Park_1
  - Park_2
  - Enviroment
- Directional Light
- SceneManager — SceneLoader
- Others
  - EventSystem (1)
    - FoodSpawn — FoodSpawner
    - FoodSpawn_01
    - FoodSpawn_02
    - FoodSpawn_04
    - FoodSpawn_06
    - FoodSpawn_05
    - FoodSpawn_03
    - BirdPlayer — BirdEat, SurvivalManager, GroundMovementController, BirdController, FlightController, FlightMotionDetector
    - MissionManager — MissionManager
- GameCanvas
  - StartPanel
    - Introduction
    - StartButton
      - Text (TMP)
    - Title

```

## Result

[Assets/Scenes/Result.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Result.unity:1>)

```text

- EventSystem
- Directional Light
- Result
  - star_3
  - star_1
  - star_2
  - fall
  - pass
  - background — ResultUIController
- XR Interaction Manager
- XR Origin (XR Rig)
  - Camera Offset
    - Main Camera
    - Left Controller
    - Right Controller

```

## SampleScene

[Assets/Scenes/SampleScene.unity:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:1>)

```text

- Vehicles
- Park_1
- Tree
- Enviroment
- Park_2
- Building
- Directional Light
- Pole
- Road
- Game view
  - background
  - map
  - Health Bar
  - Task List
    - Task List_bg
    - Mission_2
    - Mission_3
    - Mission_1
  - Crosshair
  - Physical strength
  - Well-fed
- EventSystem
  - FoodSpawn_02
  - FoodSpawn_01
  - BirdPlayer — BirdController, FlightController, FlightMotionDetector, GroundMovementController, BirdEat, SurvivalManager
  - MissionManager — MissionManager
  - FoodSpawn_03
  - FoodSpawn — FoodSpawner
- Directional Light
- GameObject

```
