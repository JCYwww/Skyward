> **遊戲音效與音量**：[23_Gameplay_Audio.md](23_Gameplay_Audio.md)：隨機拍翅、進食、撞建築、落地、空中循環風聲與 Inspector 音量設定。

> **結算永遠可見與飛行轉向平滑**：[22_Visible_Result_and_Smooth_Flight_Turn.md](22_Visible_Result_and_Smooth_Flight_Turn.md)：Pass／Fail 不被場景遮擋並保留射線互動、轉向漸入／漸出參數與驗收步驟。第 21 份文件中結算仍會被建築遮蔽的限制已由本次設計取代。

> **結算互動、三分鐘耗損、雙板機俯衝**：[21_Result_Interaction_Survival_and_Dive.md](21_Result_Interaction_Survival_and_Dive.md)：Pass／Fail 移出頂層 HUD、兩鳥種約 180 秒耗盡飽食度與水量，以及 VR 驗收步驟。

> **動態小地圖與任務完成標示**：[20_Dynamic_Map_and_Missions.md](20_Dynamic_Map_and_Missions.md)：玩家／可用食物／終點標記、任務刪除線、完成規則與驗收步驟。第 18 份文件的靜態小地圖描述已被本次功能取代。

> **食物位置光圈**：[19_Food_Location_Halo.md](19_Food_Location_Halo.md)。

> **最新HUD調整與檢查**：[18_HUD_Indicator_and_Map_Review.md](18_HUD_Indicator_and_Map_Review.md)：Inspector距離、永遠頂層、飛行方向、食物數量及靜態小地圖。

> **最新Gameplay修改**：[17_Gameplay_HUD_and_Grip_Fix.md](17_Gameplay_HUD_and_Grip_Fix.md)：HUD頭顯顯示與雙Grip手勢門檻；先前左Grip緩降規格已移除。

> **最新選角VR修正**：[16_CharacterSelect_VR_Fix.md](16_CharacterSelect_VR_Fix.md)。已補處理原本就是World Space的Canvas與選角／結算控制器空綁定；先前「跟隨Camera」的描述已被本次固定場景面板取代。

> 真機選單問題：[15_VR_Menu_Display_Fix.md](15_VR_Menu_Display_Fix.md)；驗收操作：[13_PlayMode_and_VR_Test_Checklist.md](13_PlayMode_and_VR_Test_Checklist.md)；填寫結果：[14_Test_Results.csv](14_Test_Results.csv)。

> **修正後請先讀 [12_Fix_Report.md](12_Fix_Report.md)。** 下方分析／行號／驗證統計保留修正前記錄，不代表目前問題仍存在。

# Skyward：pull後重新分析

目前分析基準：HEAD **5fb2e19** 與當下工作目錄。這一版已擴充成24支自訂C#、多場景、選角、三項生存數值、HUD、碰撞傷害與結算。上次以11支Script／SampleScene為核心的分析已封存於 [Archive/Previous_Analysis](Archive/Previous_Analysis/README.md)，請勿用舊結論判讀新版。

## 建議先讀

1. [01_Project_Overview.md](01_Project_Overview.md)：版本、用途、平台、套件與更新範圍。
2. [03_System_Architecture.md](03_System_Architecture.md)：新版模組關係與架構圖。
3. [09_Technical_Review.md](09_Technical_Review.md)：已確認問題、潛在風險、與上版相比的狀態。
4. [06_Scenes_and_Prefabs.md](06_Scenes_and_Prefabs.md)：真正啟用的Scene、Inspector配置與綁定。
5. [07_Execution_Flow.md](07_Execution_Flow.md)：選角到玩法、進食、死亡、終點、結算與重玩的完整鏈。

## 完整文件

| 文件 | 內容 |
|---|---|
| [02_Folder_Structure.md](02_Folder_Structure.md) | 更新後Core/Bird/Movement/Gameplay/UI與資產資料夾 |
| [04_Script_Reference.md](04_Script_Reference.md) | 全24支Script索引與逐支說明 |
| [05_Script_Dependencies.md](05_Script_Dependencies.md) | GetComponent、Inspector、C#事件、UnityEvent與Class Diagram |
| [08_Data_Flow.md](08_Data_Flow.md) | PlayerPrefs、static旗標、鳥種資料、執行期狀態擁有者 |
| [10_Learning_Roadmap.md](10_Learning_Roadmap.md) | 適合初學者的新版閱讀／練習順序 |
| [Glossary.md](Glossary.md) | Unity、C#與本專案名詞 |
| [Evidence_Inventory.md](Evidence_Inventory.md) | 元件數量、Inspector原文、事件、重複傷害元件證據 |
| [Scene_Hierarchies.md](Scene_Hierarchies.md) | 6個專案Scene的本地GameObject階層 |
| [Package_Inventory.md](Package_Inventory.md) | 全套件、45支匯入範例與3個asmdef |
| [Input_and_Settings_Inventory.md](Input_and_Settings_Inventory.md) | 輸入資產與全部ProjectSettings |
| [Verification.md](Verification.md) | 本次覆蓋率、引用檢查與唯讀範圍確認 |

可追查CSV：[Component_Attachments.csv](Component_Attachments.csv)、[Scene_Prefab_Instances.csv](Scene_Prefab_Instances.csv)、[File_Inventory.csv](File_Inventory.csv)。

## 本次執行步驟

先掃描Git與完整Assets／Packages／ProjectSettings，讀取全部24支自訂程式，再以.meta GUID與fileID追Scene、Prefab、asset、UnityEvent、XR Rig與鳥種資料。依照實際啟用場景重建系統與執行流程，最後分開列出已確認問題及需執行驗證的風險，再更新逐支Script文件與覆蓋率。

只寫入Docs/ProjectAnalysis，沒有修改原始碼、場景、Prefab、.meta或ProjectSettings；開始時已有的PlayerSettings、Build Settings、TMP字型修改完整保留。沒有啟動Unity、編譯、建置或真機測試。二進位模型、圖像、音訊與烘焙資料只盤點路徑、引用及可讀metadata，不聲稱已解碼確認效果。

原始碼引用包含目前實際檔案路徑與行號。未執行的數值結果會標為推導；「已確認」表示程式或序列化配置可直接證明，不表示已在頭顯重現。Mermaid圖是靜態流程模型，未保證每個Update／FixedUpdate或不同物件Awake的相對時序。
