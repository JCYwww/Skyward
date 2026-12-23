# 專案概述：更新後版本

本次重新分析 HEAD `5fb2e19`（project description）與目前未提交的磁碟內容；不是只讀 Git HEAD。EditorBuildSettings、PlayerSettings 與 6 個 TMP 字型資產在開始時已有修改，均保留。版本與套件沒有因這次分析更新。

| 項目 | 目前內容 |
|---|---|
| Unity Editor | 2023.2.22f1（6b19bf4f8115） |
| 用途 | 鳥類視角的城市覓食／飲水／飛行生存 VR 原型，加入選角、HUD、撞擊、終點與星級結算 |
| 自訂程式 | Assets/Scripts 共 24 支 C#（上次為 11 支），另有 CharacterSelectionManager.BirdData 巢狀資料類別 |
| 匯入程式 | 45 支 XR／TextMesh Pro 範例，與自訂核心分開 |
| Scene | Assets 共 38 個；其中 6 個在 Assets/Scenes。建置啟用 4 個：MainMenu → CharacterSelect → Gameplay；Result 亦啟用，但 Gameplay 預設採場內 Overlay |
| 未啟用入口 | SampleScene 在 Build Settings disabled；FlightTutorial 沒列入建置清單 |
| 渲染 | Built-in；GraphicsSettings 未指定 SRP，沒有安裝 URP/HDRP |
| 輸入 | PlayerSettings activeInputHandler=2（Both）。目前角色控制與進食主要讀舊 Input 鍵盤；XR 追蹤仍在，HUD 切換另用 Input System |
| 平台 | Android ARM64、IL2CPP、Min SDK 29，OpenXR/Meta Quest 支援；也保留 Standalone OpenXR 設定及舊 Windows 輸出。未在 Editor 查詢當前 activeBuildTarget |
| 編譯邊界 | 自訂程式無 asmdef，使用 Assembly-CSharp；3 個 asmdef 全在 XR 範例 |
| 資料保存 | PlayerPrefs 傳選角與結算摘要；沒有完整進度、位置或世界物件存讀檔 |

依據：[ProjectSettings/ProjectVersion.txt:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/ProjectVersion.txt:1>)、[ProjectSettings/EditorBuildSettings.asset:7](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/EditorBuildSettings.asset:7>)、[ProjectSettings/ProjectSettings.asset:961](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/ProjectSettings.asset:961>)、[ProjectSettings/GraphicsSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/GraphicsSettings.asset:1>)、[Packages/manifest.json:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Packages/manifest.json:1>)、[Packages/packages-lock.json:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Packages/packages-lock.json:1>)

## 已形成的玩法

主選單 StartGame 進入選角；選角 Next 寫入 PlayerPrefs 並載入 Gameplay。BirdSpeciesLoader 在玩家 Awake 時讀取 SelectedBird，套用鳥種設定到地面、飛行與生存元件。玩家消耗飽食度與水分；任一歸零後才開始扣生命值，生命值為零才死亡。碰撞建築也會扣生命值。

玩家可選附近食物或水源按 E 互動。進食事件更新任務，達 3 點只記為已達食物目標；Gameplay 的終點要求先達目標，進入後發 ReachGoal 並顯示 Overlay。星數及原因先寫 PlayerPrefs，再發 OnGameEnded。場內 RestartGame 已綁定為重載 Gameplay。

**需要注意**：5 種選角只對應 2 份能力資料；VR 無鍵盤控制尚不完整；主選單誤啟用玩法；Overlay 停止清單錯綁。這些限制使「流程的程式與場景已存在」不等同「整段已在真機正常完成」。詳見 [09](09_Technical_Review.md)。

## 使用的結構與模式

- 元件組合：BirdPlayer 同物件組合感測、控制、飛行、地面、生存、進食與鳥種載入。
- 協調者：BirdController 統一分派物理；MissionManager 聚合任務並協調結算。
- 事件通知：C# event 連接數值／進食與 HUD／任務／Overlay；UGUI UnityEvent 連接場景按鈕。
- 設定資產：BirdSpeciesData 為 ScriptableObject；資料與行為部分分離。
- 等待流程：Food 與 FoodSpawner 用 Coroutine；MissionManager 用 Invoke 做延遲換場景。
- 跨場景摘要：PlayerPrefs 與 GameStartMenu.hasStarted static 旗標；沒有 DontDestroyOnLoad 或自訂 Singleton。

主要套件為 XR Interaction Toolkit 2.5.4、OpenXR 1.10.0、Input System 1.7.0、XR Core Utils 2.3.0、XR Management 4.4.0、UGUI 2.0.0、Timeline 1.8.6、Visual Scripting 1.8.0。全部直接／間接／內建相依見 [Package_Inventory](Package_Inventory.md)。沒有證據表明已用 Visual Scripting 圖表實作核心玩法。
