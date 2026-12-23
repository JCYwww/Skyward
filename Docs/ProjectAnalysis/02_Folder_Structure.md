# 更新後資料夾架構

```text
Assets/
├─ Scripts/                        ← 自訂核心，24 支 C#
│  ├─ Core/                        ← GameStartMenu、SceneLoader
│  ├─ Bird/                        ← 選角、鳥種資產型別與載入
│  ├─ Movement/                    ← BirdController、FlightMotionDetector、FlightController、GroundMovementController
│  ├─ Gameplay/
│  │  ├─ Food/                     ← Food、FoodSpawner
│  │  ├─ Mission/                  ← MissionManager、MissionTrigger
│  │  └─ Survival/                 ← SurvivalManager、BirdEat、WaterSource、BuildingDamage
│  └─ UI/                          ← 7 支 HUD／提示／結算／重玩程式
├─ Scenes/
│  ├─ MainMenu.unity
│  ├─ CharacterSelect.unity
│  ├─ Gameplay.unity
│  ├─ Result.unity
│  ├─ FlightTutorial.unity          ← 不在 Build Settings
│  └─ SampleScene.unity             ← Build Settings disabled
├─ BirdData/
│  ├─ PigeonData.asset             ← Gameplay 選角實際使用
│  └─ SparrowData.asset
├─ PigeonData.asset                 ← 額外一份同名、不同值的鳥種資產
├─ Food/
│  ├─ 食物.prefab
│  ├─ EarthWarm_10.prefab
│  └─ Water.prefab
├─ UI/                             ← 圖片、頭像與介面美術
├─ Meterial/                       ← 保留專案實際拼字，材質資源
├─ Others/                         ← 既有 MyScene／車輛／城市／TMP 等匯入資源
├─ XR Interaction Toolkit/2.5.4/    ← Starter Assets、XR Device Simulator
├─ XR/                             ← Loader、OpenXR 與平台設定
├─ XRI/                            ← Input／互動設定與資源
└─ Sounds/                         ← 音效素材
Packages/                          ← manifest 與 lock
ProjectSettings/                   ← Player／Build／Input／Physics／Graphics 等
Docs/ProjectAnalysis/              ← 本次更新文件
└─ Archive/Previous_Analysis/       ← 上次分析封存，不代表目前架構
```

UI 資料夾是資源位置，實際行為程式放在 Scripts/UI；Scene 的序列化欄位與 UnityEvent 把兩者組合起來。Food 同理：Prefab 是模板，Scripts/Gameplay/Food 才是行為。

自訂腳本已由中文功能資料夾整理成 Core／Bird／Movement／Gameplay／UI。資料夾分類較清楚，但不等於依賴完全隔離：MissionManager 仍直接修改生存數值，場景間又複製了許多玩法物件。

XR 範例移到 Assets/XR Interaction Toolkit；TextMesh Pro 與環境素材集中在 Others。分類依目前路徑、型別與引用，未將套件範例冒充自訂功能。完整自訂清單見 [04](04_Script_Reference.md)，全部檔案見 [File_Inventory.csv](File_Inventory.csv)。

沒有分析 Library／Temp／Logs／obj 自動產物；Build 與 WorkSpace 的現有執行檔也不代表目前原始碼已驗證。`.meta` 的 GUID 用來保持資產關聯，不能只看檔名判斷哪一份 PigeonData 正在被使用。
