# 完成檢查與分析限制

## 涵蓋率

| 項目 | 檢查結果 |
|---|---|
| 必要主文件 | 00～10 與 Glossary，共 12 份，全部存在 |
| 自訂 C# | 11/11 有獨立說明，完整讀取共 913 行 |
| Method | 46/46 有宣告、參數／回傳、時機、呼叫者及影響說明 |
| Field | 90/90 有型別、存取、Inspector 與用途表；Property／事件另表說明 |
| 自訂 Script 清單 | 與 Assets/Scripts 實際 .cs 集合一致，無漏列或多列 |
| 自訂掛載掃描 | 全 Assets 的 33 個 Scene、155 個 Prefab、34 個 .asset 皆比對 m_Script GUID |
| 匯入範例 | 45 支 C# 獨立列在 Package_Inventory，不當作自訂遊戲規則 |
| asmdef | 3/3 列入證據附錄，全部屬 XR 範例 |
| 資產／設定盤點 | File_Inventory.csv 共 1388 筆檔案，包含 .meta |
| 主場景實例 | CSV 共 1920 筆 Prefab／模型實例，含來源、fileID、行號 |
| 圖 | 共 11 個 Mermaid 區塊，包含系統圖、相依圖、Class Diagram、流程圖、Sequence Diagram、狀態與資料流圖 |
| 來源引用 | 檢查 662 個絕對路徑及行號，均存在且行號未超出檔案 |
| 文件內連結 | 原有 103 個連結目標已檢查；新增本報告後再次檢查 |
| Markdown | 程式碼 fence 成對、UTF-8 無替代字元，表格列保持連續 |
| UnityEvent | 全 Scene／Prefab／asset 掃描自訂目標型別／方法名稱，未找到自訂持久化綁定 |

## 內容一致性人工核對

- 各章統一為 11 支自訂程式、45 支套件範例；BirdPlayer 上是 6 個自訂元件。
- 建置清單僅 SampleScene；CityMap 無 GameObject，不是第二個可玩關卡。
- 場景飛行推力 9/4、巡航速度 5、轉速 50 與 C# 預設分開記錄。
- 生存消耗率先有場景 2.5，再由 PigeonData 於 Start 覆寫為 1.5。
- 預設進食回復 20 + 任務額外 20，並受 100 上限限制；事件先於 Consume。
- FoodSpawner 追蹤上限 5，不含場景預放食物；隱藏食物仍計數。
- MissionTrigger 未掛載；探索不是目前完成條件；其他鳥種倍率／速度欄位未接入。
- XR Rig 的 Locomotion System 在 Scene inactive；未誤報雙移動器正在同時執行。
- EndGame 只是任務旗標與事件；未誤報已停止控制、結算或場景切換。
- 手勢速度差被先覆寫是程式可確認問題；輸入真機、碰撞、視覺與 FPS 則標為待驗證。

## 原始專案保留

所有寫入操作均在 Docs/ProjectAnalysis。開始時既有的 3 個已修改檔與 .vsconfig 保留。完成時 git status 除新增 Docs 外維持同樣的原始檔狀態；最後檢查期間比對 1388 個 Assets／Packages／ProjectSettings 檔案內容指紋，沒有變化。這份文件不是 Git commit，也沒有進行還原或清理原有修改。

## 尚未做的執行驗證

沒有啟動 Unity Editor、編譯測試、Play Mode、建置、APK／EXE 執行或真機測試。沒有用 Editor 解碼全部二進位模型、紋理、音訊及光照資料。沒有渲染 Mermaid 預覽，只檢查區塊結構及人工檢閱語法；實際顯示取決於 Markdown 閱讀器是否支援 Mermaid。

文件的來源行號與組態依目前磁碟內容；若之後修改原始碼或場景，請重新核對。本次未實作技術建議，也未新增會改變遊戲行為的測試或工具。
