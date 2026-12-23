# 更新後的初學者閱讀路線

所有練習是後續建議，本次沒有修改原始專案。實作前另開分支或複製測試Scene，一次只改一個規則。

| 階段 | 目標 | 閱讀檔案 | 可做練習 |
|---|---|---|---|
| 1 場景流程 | 看懂Button如何載入Scene | 01、06、GameStartMenu、CharacterSelectionManager、SceneLoader | 在紙上寫出MainMenu→CharacterSelect→Gameplay，區分Gameplay的Overlay與Result Scene |
| 2 資料入口 | 分清顯示資料、能力資料、PlayerPrefs | BirdSpeciesData、BirdSpeciesLoader、HUDAvatarController、08 | 比對5個選角與2份資料；列出每個索引實際會載哪隻鳥，不先改程式 |
| 3 生存與互動 | 看懂資料擁有者和副作用 | Food、WaterSource、SurvivalManager、BirdEat | 手算Seed/Earthworm的雙重回復；畫出水零與生命零的差別 |
| 4 事件與UI | 看懂+=/-=及Inspector參考 | SurvivalHUD、EatPromptUI、HUDToggleController、05 | 追一次OnHungerChanged到Image.fillAmount；辨識Tab與程式預設H不同 |
| 5 任務與結算 | 分清達目標、到終點、遊戲結束 | MissionManager、MissionTrigger、ResultOverlayController、ResultRestartButton、ResultUIController、07 | 從終點追到PlayerPrefs、Overlay及重載，找出為何正常通關固定3星 |
| 6 生成與碰撞 | 看懂Coroutine、Instantiate、Collision | FoodSpawner、Food、BuildingDamage | 對照元件CSV找到同物件重複Damage；預測兩個獨立冷卻會如何扣血 |
| 7 輸入與物理 | 理解Update/FixedUpdate、向量與剛體 | GroundMovementController→FlightController→FlightMotionDetector→BirdController | 手算左右手高度差與速度差；找出歷史值何時被覆寫 |

建議先學：public/private、Field/Property、null與?.、if/return、陣列與List、GetComponent、序列化與Prefab Override、Vector2/3、事件Action與委派、Coroutine與yield、Input舊／新系統差異、PlayerPrefs、static生命週期。

理解架構的關鍵Class是BirdController（移動協調）、SurvivalManager（數值擁有者）、BirdEat（互動入口）、MissionManager（任務／結算）及BirdSpeciesLoader（選角到能力）。新增UI時應訂閱後主動讀一次目前值，停用時對稱解除事件。

適合先嘗試的修改：在測試Scene調單一食物回復、生成間隔、任務目標或HUD文字，並先記錄目前重複回復的影響。之後才處理選角資料一致性與結算停止清單；檢查Inspector目標的Component型別，不只是GameObject名稱。

暫不建議初學者直接大改：XR Rig縮放、CharacterController與Rigidbody組合、整個Locomotion System啟用、手勢取樣、跨Scene狀態、PlayerPrefs鍵名、.meta GUID與第三方套件內部。應先有可重現測試與可還原版本。技術優先順序見09，不把「拆更多Class」當作修正邏輯問題的替代方案。
