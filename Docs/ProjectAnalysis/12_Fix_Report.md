# 技術問題修正回報

本次依使用者授權修改程式、Scene、Prefab與建置清單。先前分析描述的是修正前狀態；以下為目前修正結果，不代表已完成VR真機驗收。

## 完成的修改

| 問題 | 修正 |
|---|---|
| 非開放選角 | CharacterSelect的索引2/3/4 Button.interactable=false，整個按鈕加CanvasGroup alpha=0.45、interactable=false、blocksRaycasts=false。Pigeon/Sparrow維持可選；SelectBird/Next另阻擋直接呼叫非法索引 |
| 舊PlayerPrefs索引 | Loader與頭像遇到不支援索引改回Pigeon，不再默默變麻雀 |
| 主選單閒置死亡 | MainMenu停用玩家控制、進食、生存、食物生成、任務與建築傷害元件；保留XR追蹤與選單。GameStartMenu重新顯示選單並重設hasStarted |
| 手勢拍翅 | SampleMotion先計算並快取左右手速度，再提交歷史座標；TryConsumeFlap每筆只消耗一次 |
| VR輸入缺失 | 使用Unity XR標準CommonUsages：左搖桿走、右搖桿轉、左Trigger拍翅、左Grip緩降、右Primary/A互動；保留鍵盤 |
| 世界Y當離地高度 | 移除世界Y門檻，按Collider.bounds底部射線接地；失去接地即進飛行分支，地面向下貼合速度避免原地懸停 |
| 結算仍跑玩法 | MissionManager.EndGame集中停止移動、互動、生存、生成、提示，歸零速度並設玩家剛體kinematic；XR追蹤與UI不停止。Overlay停止清單也改成正確元件 |
| 建築重複傷害 | MainMenu及Gameplay各移除14個重複BuildingDamage，加入DisallowMultipleComponent避免再次重複掛載 |
| 雙重回復 | 刪除MissionManager的RestoreHunger，只有BirdEat回復；食物／任務鳥種倍率分別接入對應責任層 |
| 進食／飲水距離 | 公開Try方法與Can屬性共用距離驗證；食物預設0.6、水源沿用4世界單位，使用ClosestPoint；不再遠距吃取或出現不能使用的喝水提示 |
| 食物遮蔽水源 | 同時比較可互動Food與Water的距離，選最近可用者；不是固定食物勝出 |
| 掃描只取16個 | NonAlloc緩衝飽和時擴容重查，避免只在截斷的候選中選最近 |
| 冷卻／死亡提示殘留 | 提示每畫面依同一可互動狀態刷新；停用時立即隱藏 |
| Food重入 | TryConsume先原子式標為不可吃，同步隱藏碰撞；重現後再開放，避免同食物被重複結算 |
| 失效Button | 清除Gameplay無目標StartGame持久化呼叫 |
| 結算出口 | ResultUIController在Canvas建立Play Again/Main Menu按鈕並綁定方法；不是只保留未使用的公開方法 |
| 重玩分支未Reset | ResultRestartButton統一整場重載；移除未完成原地Reset分支。ClearResult統一清除四項結算摘要 |
| 兩套結算 | 保留Gameplay的Overlay為正式流程；MainMenu不跑任務，不會誤切Result。可選換Result採延遲Invoke，避免立即卸載Scene後才通知事件 |
| 成功固定3星 | 保留終點需先吃滿的規則；改以成功時生命比例評星：>=66%為3星，>=33%為2星，其餘1星，失敗0星。這是此次採用的評分設計調整 |
| 死因混用 | SurvivalManager保存Collision/Starved/Dehydrated，MissionManager結算使用真正原因；保留OnStarved事件相容既有訂閱 |
| 資產／欄位語意 | airDrag接到空中Rigidbody.drag；glideDrainMultiplier接到空中飢餓消耗；倍率改成基礎值乘目前倍率，避免連續呼叫累乘。hop欄位改標為地面加減速反應，選角自然視野文字明示不改頭顯FOV |
| 同名舊資料 | 根目錄額外PigeonData改名LegacyPigeonData並保留原GUID；目前遊戲仍明確用BirdData/PigeonData與SparrowData |
| 空HUD | 刪除Gameplay Health Bar上的空SurvivalHUD，保留已配置那個 |
| 水源零厚度 | Water Prefab的BoxCollider高度0改0.1 |
| 教學Scene不可建置載入 | FlightTutorial加入建置清單末端，維持既有正式Scene建置索引 |
| 生成數量命名 | 保留原本「最多5個可重現的生成物件」行為，在Inspector Tooltip明確說明隱藏中的食物仍占槽位；這是容量規則，不改成無限補生。生成間隔加正值保護 |

## 重要入口

- [FlightMotionDetector.cs:53](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:53>)
- [BirdController.cs:41](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:41>)
- [BirdEat.cs:24](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:24>)
- [MissionManager.cs:164](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:164>)
- [MissionManager.cs:197](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:197>)
- [ResultUIController.cs:38](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultUIController.cs:38>)

## 已執行的驗證

- 24支自訂C#以Roslyn及專案WorkSpace內119份managed assembly來源中的相依組件進行編譯，最終exit=0。這驗證語法、型別與現有Unity API相容性，不是Unity Editor完整匯入／建置。
- 檢查MainMenu與Gameplay每個GameObject只有一個BuildingDamage；所有本地Component參考與Prefab addedObject參考均指到存在的fileID，所有專案Scene fileID無重複。
- 檢查Pigeon/Sparrow按鈕仍可互動；其餘3個按鈕均不可互動、具有45% CanvasGroup。
- 檢查主選單玩法元件均停用，修正檔案的git diff --check通過。
- 一般dotnet build因本機.NET首次設定路徑權限未能執行，改用Roslyn直接引用專案既有Unity assemblies完成編譯；沒有修改全域.NET設定。

## 仍需執行驗收

沒有可用的對應Unity Editor安裝路徑與已連線Unity工具，未完成Play Mode、Android Build與VR頭顯實測。需在Unity驗證：選角實際顏色／點擊、主選單閒置、拍翅及VR A/Grip映射、碰撞扣血、結算UI操作、重玩與水源Collider。Rigidbody／XR父子尺度仍保留既有0.1設定，沒有盲目把整個城市或Rig重縮放；實際眼高與舒適度需真機校準。

既有TMP字型、PlayerSettings及文件修改未還原；建置清單是在目前工作目錄的版本上追加教學Scene。未推送或提交Git。
