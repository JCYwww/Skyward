# Skyward 專案分析文件

本次針對目前工作目錄的 Unity 原始專案進行唯讀靜態分析，僅新增本資料夾的 Markdown 與兩份 CSV。沒有修改任何原始碼、Scene、Prefab、.meta、資產或專案設定，也沒有啟動 Unity 或執行現有建置。

## 建議閱讀順序

| 文件 | 你會理解什麼 |
|---|---|
| [01_Project_Overview.md](01_Project_Overview.md) | 版本、平台、套件、已完成與未接入功能 |
| [02_Folder_Structure.md](02_Folder_Structure.md) | 資源與自訂程式放在哪裡 |
| [03_System_Architecture.md](03_System_Architecture.md) | 各系統如何組合、誰接收哪些資料 |
| [06_Scenes_and_Prefabs.md](06_Scenes_and_Prefabs.md) | Editor 的配置如何形成真正玩法 |
| [07_Execution_Flow.md](07_Execution_Flow.md) | 啟動、輸入、物理、進食、任務與結束的呼叫鏈 |
| [04_Script_Reference.md](04_Script_Reference.md) | 全部 11 支自訂 Script 索引與逐支教學 |
| [05_Script_Dependencies.md](05_Script_Dependencies.md) | 方法、參考、事件與類別相依圖 |
| [08_Data_Flow.md](08_Data_Flow.md) | 數據擁有者、更新者與狀態邊界 |
| [09_Technical_Review.md](09_Technical_Review.md) | 已確認問題、條件風險與改善順序 |
| [10_Learning_Roadmap.md](10_Learning_Roadmap.md) | 初學者分階段閱讀與練習 |
| [Glossary.md](Glossary.md) | Unity 與 C# 名詞查詢 |

## 分析計畫與已完成範圍

1. **完整盤點**：列出 Assets、Packages、ProjectSettings；確認 56 支 C#、33 個 Scene、155 個 Prefab、34 個 .asset、3 個 asmdef 與套件邊界。
2. **程式閱讀**：完整讀取 Assets/Scripts 下全部 11 支自訂 C#，核對每個類別、欄位、Property、事件與方法；其他 45 支依範例來源分類，不冒充自訂核心。
3. **場景追蹤**：掃描全部 Scene／Prefab／asset 的自訂 m_Script GUID、Inspector 值、持久化方法綁定；追查主場景的本地 GameObject、PrefabInstance、stripped 對應與 XR Rig。
4. **功能重建**：追蹤輸入到物理、食物到生存／任務、餓死到結束等呼叫鏈，畫系統、相依、類別、流程、循序與資料流圖。
5. **風險與教學**：將程式可證明的缺陷、需條件的風險、尚未驗證項目分開；提供適合初學者的閱讀與修改順序。
6. **文件檢查**：確認自訂程式涵蓋率、方法與欄位表、檔案連結、引用行號、主要數值與敘述一致；結果見 [Verification.md](Verification.md)。

這是先盤點再分階段完成的分析；資料夾數量大主要來自模型、範例與資產，而非數百支自訂玩法程式。

## 逐支 Script 說明

- 移動與輸入：[BirdController](Scripts/BirdController.md)、[FlightMotionDetector](Scripts/FlightMotionDetector.md)、[FlightController](Scripts/FlightController.md)、[GroundMovementController](Scripts/GroundMovementController.md)。
- 生存與進食：[SurvivalManager](Scripts/SurvivalManager.md)、[BirdEat](Scripts/BirdEat.md)、[Food](Scripts/Food.md)。
- 生成與任務：[FoodSpawner](Scripts/FoodSpawner.md)、[MissionManager](Scripts/MissionManager.md)、[MissionTrigger](Scripts/MissionTrigger.md)。
- 鳥種資料：[BirdSpeciesData](Scripts/BirdSpeciesData.md)。

## 可追溯的附錄

- [Evidence_Inventory.md](Evidence_Inventory.md)：主場景每個本地 GameObject 的 Component、自訂元件的完整序列化資料、Prefab 來源彙整、全部 Scene 與 asmdef。
- [Package_Inventory.md](Package_Inventory.md)：manifest／lock 全套件與 45 支範例程式路徑。
- [Input_and_Settings_Inventory.md](Input_and_Settings_Inventory.md)：完整 Action maps／bindings、OpenXR Feature 啟用狀態、UnityEvent 掃描結果、全部 ProjectSettings 清單。
- [Scene_Prefab_Instances.csv](Scene_Prefab_Instances.csv)：SampleScene 1,920 筆 Prefab／模型實例、來源與行號。
- [File_Inventory.csv](File_Inventory.csv)：Assets／Packages／ProjectSettings 全部檔案路徑、大小與分類（含 .meta）。

## 證據與限制的讀法

**已確認**：當前原始碼與序列化值能直接證明，例如進食呼叫兩次 RestoreHunger。**推導結果**：由呼叫順序與數值算出，會註明未實測。**待執行驗證**：追蹤時序、真機輸入、碰撞、視覺、音訊、FPS 等沒有執行觀察，不做成功保證。

二進位模型、圖像、音訊與烘焙資料只盤點路徑、引用與可讀的 .meta，未解碼所有像素或模型幾何。Build／WorkSpace 的舊輸出只確認存在，不反組譯或當作目前原始碼功能。Library／Temp／Logs／obj 不作專案分析；辨識套件 Component 時只輔助讀取對應 PackageCache 的腳本 GUID。

來源引用採「專案相對路徑:行號」作文字，連結目標為本機絕對路徑。行號以本次分析時磁碟內容為準，日後修改後須重新核對。文件中的圖是靜態邏輯模型，不代表每幀所有方法都會執行或有固定跨物件生命週期順序。

開始時工作目錄原本就有 ProjectSettings/ProjectSettings.asset、Assets/XR/Settings/OpenXR Package Settings.asset、Code Coverage Settings.json 的修改，以及未追蹤的 .vsconfig；全部保留，文件分析的是這些目前內容，而不是 Git HEAD。
