# 專案概述

Skyward 是以鳥類視角為核心的 3D VR 原型：玩家能地面移動、轉向、按鍵拍翅與滑翔，接觸食物會回復飽食度並累積任務。任務達 3 點、餓死或選填時間到時，只記錄結束狀態與發送事件，尚未接到結算畫面或重新開始功能。

這裡描述的是磁碟上目前版本；不把註解中的未來技能、已匯入的套件能力或舊建置檔當成已完成玩法。

| 項目 | 依據與判讀 |
|---|---|
| Editor | 2023.2.22f1，revision 6b19bf4f8115 |
| 專案名稱 | productName=Skyward、companyName=Skyward_VR |
| 類型 | 3D、XR Interaction Toolkit / OpenXR、鳥類移動與覓食生存原型 |
| 平台 | 明確配置 Android、ARM64、IL2CPP；Min SDK 29。Meta Quest Support 啟用，列出 Quest、Quest 2、Quest Pro。Standalone 也配置 OpenXR Loader；WorkSpace 有舊 Windows 輸出，因此不是只能在 Android 執行的原始碼 |
| 建置現況 | Build/Skyward.apk 存在；未執行、未檢查封裝內容。不能由此證明 APK 與目前程式相同；目前 Editor 正選哪個 Build Target 未以 Editor 查證 |
| Render Pipeline | Built-in；GraphicsSettings 的 m_CustomRenderPipeline={fileID:0}，QualitySettings 無 customRenderPipeline 覆寫，manifest/lock 沒有 URP/HDRP |
| 輸入 | activeInputHandler=2（Both）；自訂 VR 程式使用 Input System，鍵盤測試在 ENABLE_LEGACY_INPUT_MANAGER 條件內。鎖定 Input System 1.7.0 |
| 建置入口 | Build Settings 只有 Assets/Scenes/SampleScene.unity，enabled=1 |
| 其他自有路徑場景 | Assets/MyScene/Scene/CityMap.unity 現在沒有 GameObject，僅環境／烘焙設定，不是可玩的第二張地圖 |
| 組件編譯 | 自訂程式沒有 .asmdef，進入預設 Assembly-CSharp；3 個 .asmdef 都在 XR 範例中，Editor 組件只編進編輯器 |

設定證據：[ProjectSettings/ProjectVersion.txt:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/ProjectVersion.txt:1>)；[ProjectSettings/ProjectSettings.asset:15](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/ProjectSettings.asset:15>)；[ProjectSettings/ProjectSettings.asset:165](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/ProjectSettings.asset:165>)；[ProjectSettings/ProjectSettings.asset:262](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/ProjectSettings.asset:262>)；[ProjectSettings/ProjectSettings.asset:852](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/ProjectSettings.asset:852>)；[ProjectSettings/ProjectSettings.asset:961](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/ProjectSettings.asset:961>)；[ProjectSettings/GraphicsSettings.asset:41](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/GraphicsSettings.asset:41>)；[ProjectSettings/QualitySettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/QualitySettings.asset:1>)；[ProjectSettings/EditorBuildSettings.asset:7](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/EditorBuildSettings.asset:7>)；[Assets/XR/Settings/OpenXR Package Settings.asset:33](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:33>)；[Assets/XR/XRGeneralSettingsPerBuildTarget.asset:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/XRGeneralSettingsPerBuildTarget.asset:13>)

## 套件與外部資源

主要直接相依為 XR Interaction Toolkit 2.5.4、OpenXR 1.10.0、Timeline 1.8.6、Visual Scripting 1.8.0、UGUI 2.0.0、Version Control 2.12.4 與 Development feature 1.0.2。間接包含 XR Core Utils 2.3.0、XR Management 4.4.0、Input System 1.7.0、Mathematics 1.2.6、Test Framework 1.3.9 等。所有直接、間接及內建 Module 逐項列於 [Package_Inventory.md](Package_Inventory.md)，以 manifest 與 packages-lock 的記錄為準。

Assets 裡的 XR Starter Assets、XR Device Simulator 與 TextMesh Pro Examples & Extras 是套件／範例邊界，共 45 支 C#。它們有些會支援目前場景，但不等於專案自寫的遊戲規則。Flat_Style_Vehicles、Playground Low Poly 包含模型、材質與 Prefab，作為城市環境素材；檔案本身不足以證明作者或商店來源。Sounds 有 3 個獨立音檔，尚未發現核心程式呼叫播放。Assets 沒有原生 Plugin 二進位檔。

## 架構特徵

這是 Unity 元件組合式架構：同一 BirdPlayer 上的控制、感測、物理、進食、生存分成多個 MonoBehaviour。BirdController 是移動協調者；MissionManager 用 C# event 聚合進食與死亡訊號；BirdSpeciesData 用 ScriptableObject 分離共用設定。Food／FoodSpawner 用 Coroutine 等待重現或下一次生成。這些是從實作歸納的結構，不能視為作者明確宣告採用某一套架構框架。

沒有自訂 Singleton、靜態全域狀態、Interface、DI 容器、網路同步、NPC AI、資料存讀檔或跨場景保存。_isAirborne 是簡單狀態分支，不是完整的狀態機框架。FindFirstObjectByType 是場景搜尋，不是 Singleton 保證。證據及所有相依邊見 [05](05_Script_Dependencies.md)。

## 已實作、尚未接入與待驗證

- 已接入：地面行走、搖桿轉向、按鍵拍翅、滑翔／握柄緩降、食物接觸、自動進食、生成與重現、飽食度、食物任務計數。
- 有程式但尚未配置：MissionTrigger 區域探索，Assets 的場景／Prefab 沒有掛載。
- 資料預留：鳥種進食倍率、任務倍率、移動／飛行參數沒有讀取鏈。
- 未實作的核心層：飽食度 HUD、任務 HUD、結算、重開、場景切換、存檔、音效觸發、鳥模型動畫或 NPC。套件範例的同名能力不算遊戲已接入。
- 需驗證：VR 實機手感、輸入子資產實際載入、碰撞與追蹤時序、渲染效能；手勢拍翅則另有可確認的取樣順序問題，見 [09](09_Technical_Review.md)。

實作依據：[Assets/Scripts/飛行走動/BirdController.cs:80](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:80>)；[Assets/Scripts/數值系統/BirdEat.cs:33](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:33>)；[Assets/Scripts/數值系統/MissionManager.cs:80](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:80>)；[Assets/Scripts/數值系統/MissionManager.cs:119](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:119>)；[Assets/Scripts/數值系統/BirdSpeciesData.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdSpeciesData.cs:13>).
