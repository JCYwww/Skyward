# 架構品質與技術風險

這是靜態檢視，沒有啟動 Unity、編譯、進入 Play Mode 或連接頭顯。下列「已確認」是程式或序列化配置可以直接證明的行為；是否符合原設計、是否真的影響某次遊玩，另作說明。「潛在風險」則需要特定條件或執行測試，不當成已發生錯誤。

## 已確認的邏輯與整合缺口

| 優先 | 發現與證據 | 影響與建議 |
|---|---|---|
| 高 | BirdController 先 SampleMotion 再 TryConsumeFlap；SampleMotion 尾端先覆寫 _prevLeftPos/_prevRightPos，後者再拿它減目前位置。[Assets/Scripts/飛行走動/BirdController.cs:101](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:101>)、[Assets/Scripts/飛行走動/FlightMotionDetector.cs:49](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:49>)、[Assets/Scripts/飛行走動/FlightMotionDetector.cs:58](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:58>) | 在這條連續且位置未改變的呼叫鏈，速度為 0，達不到正門檻，雙手拍翅判定失效。建議同一次取樣先計算速度再提交歷史值，或明確交換更新責任；修改後需以可控制的位置樣本與真機驗證。按鍵拍翅支線仍存在，不要把整套飛行都判為不能用 |
| 高 | BirdEat.RestoreHunger(food.HungerRestore)，事件處理再 RestoreHunger(20f)。[Assets/Scripts/數值系統/BirdEat.cs:39](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:39>)、[Assets/Scripts/數值系統/MissionManager.cs:88](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:88>) | 預設 Seed 合計補 40（上限截斷）。進食與任務兩層都修改同一資料；建議讓進食／生存層單一負責回復，任務只計數。是否原本刻意要任務獎勵無法確認，但目前沒有明示獎勵規則 |
| 高 | EndGame 只設 isGameEnded、Log、事件；無自訂 OnGameEnded 訂閱者。移動／生成不讀結束狀態。[Assets/Scripts/數值系統/MissionManager.cs:119](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:119>)、[Assets/Scripts/飛行走動/BirdController.cs:80](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:80>)、[Assets/Scripts/數值系統/FoodSpawner.cs:31](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:31>) | 完成或失敗後仍可移動，任務成功後也仍會消耗飽食度。建議定義一個完整的結束協調流程，決定操作、數值、生成與 UI 的停止範圍 |
| 中 | 空中門檻比較 transform.position.y，並且先於接地落地分支。[Assets/Scripts/飛行走動/BirdController.cs:172](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:172>) | 不是離地高度。世界 Y>1.45 的平台上仍優先判空中；地圖若有高低差，應改用接地／離地距離及可驗證的狀態轉換條件 |
| 中 | Start 先發 OnHungerChanged 再 ApplySpeciesData；ApplySpeciesData 不通知，也在 resetHunger=false 時不限制現有值。[Assets/Scripts/數值系統/SurvivalManager.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:26>)、[Assets/Scripts/數值系統/SurvivalManager.cs:77](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:77>) | 未來 HUD 首次收到的可能不是最終值；若降低上限但不重設，currentHunger 可高於 maxHunger。建議套設定→一致限制→一次通知 |
| 中 | PigeonData 的 eatRestoreMultiplier、missionCountMultiplier 與移動／飛行欄位沒有核心讀取鏈。[Assets/Scripts/數值系統/BirdSpeciesData.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdSpeciesData.cs:15>)、[Assets/Scripts/數值系統/SurvivalManager.cs:81](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:81>) | 改資產會誤以為能調整全部鳥種能力。建議明確接到對應元件，或將預留欄位標示尚未支援；不要僅改資產就宣稱功能完成 |
| 中 | maxActiveFoods 使用 _spawnedFoods.Count，Cleanup 只移除 Destroy 的物件，Food 隱藏不 Destroy。[Assets/Scripts/數值系統/FoodSpawner.cs:35](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:35>)、[Assets/Scripts/數值系統/FoodSpawner.cs:63](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:63>)、[Assets/Scripts/數值系統/Food.cs:30](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:30>) | 上限含暫時不可見食物，且不含預放食物；這是確定語意，但是否錯誤取決於生成規則。建議先決定要限制可吃數、物件數或兩者，再調整名稱與計數方式 |
| 中 | 冷卻期間 OnTriggerEnter 只試一次，Update 只倒數，不重試。[Assets/Scripts/數值系統/BirdEat.cs:24](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:24>)、[Assets/Scripts/數值系統/BirdEat.cs:35](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:35>)、[Assets/Scripts/數值系統/BirdEat.cs:47](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:47>) | 若冷卻未結束就進入另一顆食物並停留，不會在倒數結束時自動吃。建議將「自動吃」規則明確定為進入瞬間或持續接觸，再實作重試／候選清單 |
| 低 | RegisterZoneVisited 不使用 zoneId，只加次數；目前 MissionTrigger 無掛載。[Assets/Scripts/數值系統/MissionManager.cs:105](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:105>)、[Assets/Scripts/數值系統/MissionTrigger.cs:22](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionTrigger.cs:22>) | 未來多個 Trigger 同 ID 會重複計數，探索也不會完成食物任務。建議視需求使用已訪問 ID 集合與獨立完成條件；目前不應視為已上線探索玩法 |
| 低 | BirdController.StepFallbackGroundMovement 與 GroundMovementController.StepGroundMovement 有重複的轉向／平滑速度邏輯，但朝向來源、減速率不同。[Assets/Scripts/飛行走動/BirdController.cs:206](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:206>)、[Assets/Scripts/飛行走動/GroundMovementController.cs:44](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:44>) | 維護時可能只修到其中一份。建議決定是否真的支援缺少 GroundMovementController，或抽出共用計算，保留刻意的行為差異 |
| 低 | SetDrainMultiplier 乘上目前消耗率；沒有自訂呼叫者。[Assets/Scripts/數值系統/SurvivalManager.cs:69](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:69>) | 連續 SetDrainMultiplier(2) 會變 4 倍，而非保持 2 倍。若設計為固定狀態倍率，應保存基礎值；若本來要累乘，應在名稱／說明中明示 |
| 低 | 自訂狀態事件除了進食與餓死外沒有接收者，準星只有 Image。[Assets/Scripts/數值系統/MissionManager.cs:31](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:31>)、[Assets/Scripts/數值系統/SurvivalManager.cs:23](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:23>)、[Assets/Scenes/SampleScene.unity:86573](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:86573>) | 對玩家缺少任務與飢餓回饋。建議先用小型 HUD 接 Properties 與事件，不把 Log 當正式 UI |

## 潛在風險：有條件才會發生

| 類型 | 檔案依據與風險條件 | 建議驗證／改善 |
|---|---|---|
| Inspector 空參考 | BirdController 雖有 RequireComponent，但元件／Action 被改掉仍可能缺輸入；FlightMotionDetector 缺手參考會靜默歸零。[Assets/Scripts/飛行走動/BirdController.cs:6](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:6>)、[Assets/Scripts/飛行走動/BirdController.cs:51](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/BirdController.cs:51>)、[Assets/Scripts/飛行走動/FlightMotionDetector.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:26>) | 現有場景必要參考均有配置，不能說目前已遺失。日後建立 Prefab 檢查或 OnValidate 訊息，指出缺少何種設定 |
| 場景搜尋 | MissionManager 缺 Inspector 才 FindFirstObjectByType，MissionTrigger 一律搜尋；若多玩家／多管理器，可能選錯，若停用或之後才建立則可能找不到。[Assets/Scripts/數值系統/MissionManager.cs:36](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:36>)、[Assets/Scripts/數值系統/MissionTrigger.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionTrigger.cs:15>) | 目前單玩家場景直接綁定可避免大部分問題。擴充多人時採明確的玩家／任務參考；null 防護避免例外不代表玩法已正常接線 |
| 尺度與物理單位 | BirdPlayer scale=0.1，但 groundCheckDistance=1.15、門檻=1.45 是世界值；XR 子階層也繼承尺度。[Assets/Scenes/SampleScene.unity:51251](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51251>)、[Assets/Scenes/SampleScene.unity:51474](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51474>) | 接地射線相對角色尺寸很長；VR 追蹤、攝影機、膠囊與移動距離可能不一致。需量測世界尺寸、眼高及碰撞，而非只看 Inspector 的單一數字 |
| 地面缺少重力 | FlightController.Awake 關閉重力，地面方法保留 Y，沒有主動向下施力。[Assets/Scripts/飛行走動/FlightController.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightController.cs:20>)、[Assets/Scripts/飛行走動/GroundMovementController.cs:74](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:74>) | 從低處走出邊緣且未進入空中分支時，可能維持高度。需測平台邊緣與初始接地；是否缺陷取決於預期移動規則 |
| Rigidbody 與 CharacterController | 玩家父層有 Rigidbody；XR Rig 根層 CharacterController/Driver 啟用，但 Locomotion System 已 inactive。[Assets/Scenes/SampleScene.unity:51447](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51447>)、[Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:1137](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:1137>)、[Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:1163](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:1163>)、[Assets/Scenes/SampleScene.unity:21273](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:21273>) | 不能宣稱兩個移動器正在同時跑；仍需驗證子碰撞器與父剛體、縮放及 Driver 更新的互動。避免未來直接啟用套件移動又不做整合 |
| Action 參考語意 | turnAction 與套件 RightHand Snap Turn 共用 fileID。[Assets/Scenes/SampleScene.unity:51342](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51342>)、[Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:1032](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:1032>) | 程式當成平滑 Vector2.x 讀取，Action 的 deadzone／processor 可能不同。應在 Editor 檢查實際 Action 與真機左右轉輸出，不能只看欄位名稱 |
| 攝影機選擇 | GroundMovementController 使用 Camera.main。[Assets/Scripts/飛行走動/GroundMovementController.cs:54](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/GroundMovementController.cs:54>) | 多個 MainCamera Tag 或切攝影機時可能不如預期；若對準某一 XR 相機有嚴格需求，可用明確 Inspector 參考 |
| 食物重入／多碰撞器 | Food.Consume 沒 consumed 旗標；BirdEat 每次只追蹤一顆且只查 other 同物件 Food。[Assets/Scripts/數值系統/Food.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:17>)、[Assets/Scripts/數值系統/BirdEat.cs:47](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:47>) | 多個玩家／Collider 可能多次 Consume；把 Collider 移到子物件則可能吃不到。建議在食物層防重入，並明確訂定 Prefab 結構約束 |
| 清單輸入與生成點 | 生成器允許 null 項目，抽到就 return；點沒有地面校正。[Assets/Scripts/數值系統/FoodSpawner.cs:48](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:48>) | 不會立即 null 例外，但會少生或生進空中／牆內；可在 Editor 檢查點位、在需要時 Raycast 找地面。現有 FoodSpawn_01 的負 Y 本身不能證明生成錯誤 |
| 參數有效性 | 一般 float/int 欄位未全面驗證，負速度、間隔、上限或鳥種程式寫入都可能不合理；Min 不等於 runtime 防護。[Assets/Scripts/數值系統/FoodSpawner.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:12>)、[Assets/Scripts/數值系統/BirdSpeciesData.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdSpeciesData.cs:13>) | 在設定邊界做驗證；不要對每個 Update 重複做昂貴檢查。現有預設／場景數值未確認有此錯誤 |
| 生成生命週期 | FoodSpawner 停用只停迴圈；既有食物與重現流程仍存活。[Assets/Scripts/數值系統/FoodSpawner.cs:25](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/FoodSpawner.cs:25>)、[Assets/Scripts/數值系統/Food.cs:30](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:30>) | 如果切關或重新開始僅停用管理器，可能留下舊物件；需先設計所有權與清除範圍 |
| 事件例外／訂閱時序 | C# event 同步呼叫；訂閱者若丟例外可中斷 BirdEat 在 Consume 前的流程；未來 HUD 的 OnEnable/Start 順序也可能漏初始事件。[Assets/Scripts/數值系統/BirdEat.cs:41](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/BirdEat.cs:41>)、[Assets/Scripts/數值系統/MissionManager.cs:45](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/MissionManager.cs:45>) | 目前沒有觀察到例外。新增訂閱者時保持處理簡潔，訂閱後主動讀取目前 Properties 以建立初始畫面 |

## 效能與可維護性評估

目前自訂程式最大為 BirdController（234 行），其餘都小於 130 行。它負責多種輸入與狀態分派，但沒有足夠依據稱為巨大 God Object。MissionManager 兼做生存回復，是更明確的責任交疊。沒有過度 Singleton，因為根本沒有自訂 Singleton。

場景有 1,920 筆 Prefab／模型實例，這只是檔案統計，不代表 Draw Call 數，也不能單靠它判為 FPS 不足。VR 效能應在目標頭顯用 Profiler／Frame Debugger 測 CPU、GPU、GC、物理與填色負擔。沒有進行此量測，沒有宣稱特定 FPS。

Food.SetFoodActive 每次收集子 Renderer／Collider 會建立陣列；對目前小型 Prefab 與少量食物未必重要。若將來大量食物或頻繁切換，可先快取這些元件。生存每畫面發飢餓事件目前沒有接收者；未來 UI 應避免為每個微小值變動做昂貴重建。Debug.Log 在進食、任務與手勢條件成立時可能增加負擔，但沒有量測不能稱為目前瓶頸。

效能相關來源：[Assets/Scripts/數值系統/Food.cs:37](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/Food.cs:37>)、[Assets/Scripts/數值系統/SurvivalManager.cs:49](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/數值系統/SurvivalManager.cs:49>)、[Assets/Scripts/飛行走動/FlightMotionDetector.cs:62](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/飛行走動/FlightMotionDetector.cs:62>)

## 已存在但目前沒有核心使用者的介面

- BirdSpeciesData 中除 maxHunger、hungerDrainPerSecond 之外的欄位沒有核心讀取者。
- SurvivalManager.SetDrainMultiplier 沒有自訂呼叫者；ApplySpeciesData 目前只由自己的 Start 呼叫。
- 多個只讀 Properties 預留外部／UI 查詢，但目前沒有自訂 UI 使用；不要因此直接刪除公開介面。
- MissionTrigger 未掛載；未使用的 using System.Collections 等只影響可讀性，不是重大執行效能問題。

「未使用」的範圍是本次自訂 C# 與場景持久化綁定掃描；反射、外部修改或未提供的執行環境無法由當前檔案完全排除。沒有證據的外部呼叫不當作存在。

## 建議修改順序（本次沒有實作）

1. 先修手勢取樣順序與重複補飽食度，建立可重現的輸入／數值檢查。
2. 定義成功、失敗、暫停與重新開始的生命週期，集中控制輸入、生成、生存及 UI。
3. 統一角色尺度、接地條件與世界／局部座標；在目標場景與頭顯實測。
4. 讓鳥種資料確實接到支援的功能，再增加不同鳥種。
5. 接最基本飽食度／任務 HUD；處理初始讀取與事件解除。
6. 最後再依量測結果考慮物件池、元件快取、環境效能優化或更細的 asmdef。不要只因為有 Instantiate 就立即引入物件池。
