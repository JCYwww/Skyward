# 資料夾架構

以下保留實際名稱，省略重複美術檔與 .meta。完整檔案清單與數量另見 [File_Inventory.csv](File_Inventory.csv)。

```text
Skyward/
├─ Assets/
│  ├─ Scripts/                         ← 自訂核心 11 支
│  │  ├─ 飛行走動/
│  │  │  ├─ BirdController.cs
│  │  │  ├─ FlightMotionDetector.cs
│  │  │  ├─ FlightController.cs
│  │  │  └─ GroundMovementController.cs
│  │  └─ 數值系統/
│  │     ├─ SurvivalManager.cs
│  │     ├─ BirdEat.cs
│  │     ├─ Food.cs
│  │     ├─ FoodSpawner.cs
│  │     ├─ MissionManager.cs
│  │     ├─ MissionTrigger.cs
│  │     ├─ BirdSpeciesData.cs
│  │     └─ PigeonData.asset
│  ├─ Scenes/SampleScene.unity          ← 唯一建置場景
│  ├─ Food/食物.prefab                  ← 食物功能資源
│  ├─ MyScene/Scene/
│  │  ├─ CityMap.unity                  ← 目前沒有 GameObject
│  │  └─ CityMap/                       ← Lightmap、LightingData、ReflectionProbe
│  ├─ Flat_Style_Vehicles/              ← 101 個 Prefab、車輛／環境模型材質
│  ├─ Playground Low Poly/              ← 12 個 Prefab、環境美術
│  ├─ Samples/XR Interaction Toolkit/2.5.4/
│  │  ├─ Starter Assets/                ← XR Rig、輸入、移動／互動範例、DemoScene
│  │  └─ XR Device Simulator/           ← 模擬器 Prefab、輸入與 UI
│  ├─ TextMesh Pro/                     ← 字型、Shader、34 支範例程式、30 個範例場景
│  ├─ Sounds/                          ← door_close.ogg、door_open.ogg、lever_move.wav
│  ├─ XR/                              ← OpenXR Loader 與平台設定
│  └─ XRI/                             ← 互動圖層、模擬器設定、材質
├─ Packages/
│  ├─ manifest.json
│  └─ packages-lock.json
├─ ProjectSettings/                    ← Player、Build、Graphics、Input、Physics 等
├─ Build/Skyward.apk                   ← 現有 Android 輸出，不代表最新
├─ WorkSpace/                          ← 現有 Windows Player 輸出
└─ Docs/ProjectAnalysis/               ← 本次新增說明
```

| 資料夾 | 角色與內容 | 和其他資料夾的關聯 |
|---|---|---|
| Scripts/飛行走動 | 核心控制、輸入轉換與 Rigidbody 移動 | 掛在 Scenes 的 BirdPlayer，讀 Samples 的 Action 與 XR Rig Transform |
| Scripts/數值系統 | 核心飽食度、進食、生成、任務與鳥種設定 | Food Prefab 掛 Food；場景掛其餘管理元件，讀 PigeonData.asset |
| Scenes | 正式入口環境與遊戲物件 | 同時組合 Scripts、Food、美術與 XR Samples；場景設定是功能的一半 |
| Food | 唯一專用遊戲 Prefab | 同時有 Food、Trigger SphereCollider 與 Renderer，供 FoodSpawner Instantiate |
| MyScene | 場景與既存烘焙輸出 | 不能把 Lightmap 存在理解成目前還有城市 GameObject |
| Flat_Style_Vehicles / Playground Low Poly | 美術支援，無 C# | SampleScene 大量 PrefabInstance 指向這些資源；資源路徑以 GUID 對應確認 |
| Samples | 官方套件範例／支援，11 支 C#、38 個 Prefab、1 個 Scene | 遊戲借用 XR Rig 與 Action；沒有把其內部規則列為自訂 Script |
| TextMesh Pro | 文字套件資源與示範 | 自訂程式未參考 TMPro；不能因資料夾存在推論已接飽食度文字 |
| Sounds | 音效素材 | 沒有自訂 AudioSource.Play 呼叫鏈，場景的實際音效播放需另外確認 |
| XR / XRI | XR Loader、OpenXR feature、互動圖層與模擬器專案設定 | 由 Build Settings configObjects 與套件讀取；不是自訂玩法程式 |

Assets 共 56 支 C#、33 個 Scene、155 個 Prefab、3 個 asmdef。PrefabInstance 的來源也可能是 FBX 模型，不能把「155 個 Prefab」與「場景 1,920 個實例」當成同一個統計。所有數量來自本次完整路徑掃描，包含匯入範例。

.meta 保存資產 GUID，例如移動一個檔案並保留對應 .meta，Unity 才能保持既有場景參考。不要手動改 GUID 或只複製 .cs 而漏掉 .meta。這次只讀取這些檔案，沒有重新匯入。

ProjectSettings 包含 AudioManager、DynamicsManager、Physics2DSettings、GraphicsSettings、QualitySettings、EditorBuildSettings、InputManager、TagManager、TimeManager、Player 設定與 XR 等。遊戲為 3D，食物流程使用 Collider 而非 Collider2D；即使內建 2D Module 存在，也不能推論有 2D 玩法。

沒有分析 Library、Temp、Logs、obj 的快取內容；僅為了辨識場景引用的套件 Component 類型，讀取了 Library/PackageCache 中對應套件的 .cs.meta，未把快取當作專案自訂程式。
