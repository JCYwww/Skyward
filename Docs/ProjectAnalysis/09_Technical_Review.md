> **修正後請先讀 [12_Fix_Report.md](12_Fix_Report.md)。** 下方分析／行號／驗證統計保留修正前記錄，不代表目前問題仍存在。

# 目前版本觀察到的問題

分析基準為 HEAD `5fb2e19` 加上目前未提交的工作目錄內容。未修改程式或場景、未啟動 Unity；下列「已確認」指程式及序列化設定可以直接證明，玩家實際感受與重現仍需 Play Mode／頭顯測試。

## 優先處理的已確認問題

### P1：主選單正在跑生存與任務，閒置會進入死亡結算路徑

MainMenu 的 `BirdPlayer`、父層 `Others / EventSystem (1)`、SurvivalManager、MissionManager 都是啟用狀態。飽食度 100、消耗 2.5/秒；無進食且無其他傷害時，約 40 秒歸零，再以 5 HP/秒扣血，約再 20 秒死亡。水分初始 100、消耗 1/秒，不會先於這條飢餓路徑耗盡。這是計算推導，非實測碼錶結果。

死亡經 OnStarved → MissionManager.EndGame → SaveResultAndLoadScene；主選單的 loadResultSceneOnEnd=1，因此即使尚未按開始，也有約 60 秒後跳到 Result 的流程。GameStartMenu.hasStarted 沒有被生存或任務更新檢查。

證據：[Assets/Scenes/MainMenu.unity:119045](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119045>)、[Assets/Scenes/MainMenu.unity:130433](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:130433>)、[Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:65](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:65>)、[Assets/Scripts/Gameplay/Mission/MissionManager.cs:141](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:141>)、[Assets/Scripts/Gameplay/Mission/MissionManager.cs:161](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:161>)

**建議**：主選單保留展示環境與專用攝影機，移除／停用玩法根物件；或明確以遊戲階段控制生存、生成、碰撞與任務的啟用。先測主選單閒置超過 90 秒。

### P1：VR 操作路徑缺失，手勢拍翅的舊缺陷也仍存在

新版 BirdController 沒有 moveAction、turnAction、flapAction、gripAction，也不再讀 Input System。走路靠 WASD／方向鍵，拍翅測試靠 Space，轉向為手部高度差或 J/L；Gameplay 的 enableKeyboardTest=1。BirdEat 手動互動只讀鍵盤 E。XR Rig 的 Locomotion System 在 Gameplay 仍被覆寫 inactive，因此不能假設套件會補上搖桿走路／轉向。HUDToggleController 有 VR Action，但它只切換 HUD。

同時 BirdController.FixedUpdate 先呼叫 SampleMotion，後呼叫 TryConsumeFlap；SampleMotion 第 49～50 行先把上一筆座標覆寫成目前座標，TryConsumeFlap 再用它減目前座標，連續呼叫之間位置未改變時速度為 0，無法達正的拍翅門檻。這兩個問題疊加後，不能把目前版本描述為完整支援無鍵盤的 VR 遊玩。

證據：[Assets/Scripts/Movement/BirdController.cs:36](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:36>)、[Assets/Scripts/Movement/BirdController.cs:65](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:65>)、[Assets/Scripts/Movement/FlightMotionDetector.cs:49](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:49>)、[Assets/Scripts/Gameplay/Survival/BirdEat.cs:63](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:63>)、[Assets/Scenes/Gameplay.unity:9982](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:9982>)、[Assets/Scenes/Gameplay.unity:76660](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:76660>)

**建議**：先修感測歷史值的更新時機，再建立統一的輸入層，將鍵盤與 VR 都轉成移動、轉向、拍翅、互動命令。不要直接啟用整個套件 Locomotion System，否則可能與自訂 Rigidbody 運動爭用控制權。

### P1：選角 5 種，遊戲資料與頭像只有 2 種

CharacterSelect.birds 有 Pigeon、Sparrow、Malayan Night Heron、Taiwan Blue Magpie、Hummingbird，5 個 SelectBird 按鈕會傳索引 0～4。Gameplay 的 allSpeciesData 只填 PigeonData／SparrowData，birdAvatars 也只有 2 張。兩個接收者都將 SelectedBird Clamp 在 0～1，故索引 2、3、4 全部變為 1，實際載入麻雀資料及麻雀頭像，與選角畫面不一致。

證據：[Assets/Scenes/CharacterSelect.unity:2695](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/CharacterSelect.unity:2695>)、[Assets/Scripts/Bird/CharacterSelectionManager.cs:76](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:76>)、[Assets/Scripts/Bird/BirdSpeciesLoader.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesLoader.cs:17>)、[Assets/Scenes/Gameplay.unity:10180](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:10180>)、[Assets/Scripts/UI/HUDAvatarController.cs:32](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDAvatarController.cs:32>)、[Assets/Scenes/Gameplay.unity:90969](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:90969>)

**建議**：先將未支援的三種選項明確停用，或補齊五種資料。長期應用穩定的 speciesId 關聯顯示、頭像與能力，避免各陣列靠順序默契連接。

### P1：遊戲內結算已顯示，但停止清單沒有停到玩法

Gameplay 的 MissionManager.loadResultSceneOnEnd=0，所以正常成功／失敗採用場內 Overlay，不切 Result。ResultOverlayController.gameplayObjectsToDisable 是空陣列，behavioursToDisable 只有 fileID 772487809；此元件是 `background` 的 UGUI Image，不是 BirdController、SurvivalManager 或 FoodSpawner。因此面板出現後，移動、數值消耗與生成的程式仍啟用。

證據：[Assets/Scenes/Gameplay.unity:129670](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:129670>)、[Assets/Scenes/Gameplay.unity:37696](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:37696>)、[Assets/Scenes/Gameplay.unity:54824](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:54824>)、[Assets/Scripts/UI/ResultOverlayController.cs:43](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultOverlayController.cs:43>)

**建議**：明確配置要停止的控制／互動／生存／生成元件，保留 XR 追蹤與面板操作。若停用的 GameObject 同時放了 MissionManager，要注意它的 OnDisable 會 CancelInvoke；不要只用整包 SetActive(false) 而不檢查相依。

### P1：同一建築重複掛 BuildingDamage，會有獨立傷害與冷卻

Gameplay 與 MainMenu 各有 167 個 BuildingDamage 元件，其中各多出 14 個重複元件（相對同場景的 GameObject 數）。例如 Gameplay fileID 301165039 上有 2 個，1127722218 上有 3 個。每個元件都有自己的 _lastHitTime，所以不是共用冷卻；在元件啟用、碰撞回呼成立的情況，同一次合格碰撞可能執行 2～3 次 DamageHealth。

證據：[Assets/Scenes/Gameplay.unity:23910](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:23910>)、[Assets/Scenes/Gameplay.unity:23928](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:23928>)、[Assets/Scenes/Gameplay.unity:78457](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:78457>)、[Assets/Scenes/Gameplay.unity:78475](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:78475>)、[Assets/Scenes/Gameplay.unity:78493](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:78493>)、[Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:18>)、[Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:41](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:41>)

**建議**：先去除重複掛載並確認 Prefab 與 Instance Override 的來源；可考慮 DisallowMultipleComponent 防止同物件再次添加。跨不同建築的全域撞擊冷卻是另一個設計決策，不應和重複元件混在一起。

### P2：進食仍回復兩次，且第二次現在跟隨食物數值

BirdEat.TryEatTargetFood 先 RestoreHunger(target.HungerRestore)，同步發 OnFoodEaten；MissionManager.HandleFoodEaten 再以 Food.HungerRestore（若非正數改用 20）回復。因此一般正數回復量 R 的食物會補 2R，最後受上限截斷。這不是已修復；只是舊版「固定額外 20」改成「通常額外同一份食物值」。

證據：[Assets/Scripts/Gameplay/Survival/BirdEat.cs:153](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:153>)、[Assets/Scripts/Gameplay/Mission/MissionManager.cs:94](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:94>)

**建議**：讓進食／生存層單一負責回復，任務層只更新點數。若確實有任務獎勵，應獨立命名與定義規則。

### P2：食物提示範圍直接變成可吃範圍，喝水又採另一套距離

BirdEat 會在半徑 8 的掃描中選 Food，CanEatNow 只檢查冷卻、目標與存活，TryEatTargetFood 沒有額外接觸／距離／視線限制。故可對掃描選到的遠處食物按 E 進食，不必碰到 Trigger。水的鍵盤路徑則額外檢查 drinkMaxDistance=4，但 CanDrinkNow 不含這項檢查，所以 4～8 單位範圍可能顯示喝水提示卻按 E 無效果；直接從外部呼叫 TryDrinkTargetWater 也會繞過這個距離檢查。

證據：[Assets/Scripts/Gameplay/Survival/BirdEat.cs:35](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:35>)、[Assets/Scripts/Gameplay/Survival/BirdEat.cs:63](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:63>)、[Assets/Scripts/Gameplay/Survival/BirdEat.cs:80](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:80>)、[Assets/Scripts/Gameplay/Survival/BirdEat.cs:143](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:143>)、[Assets/Scripts/Gameplay/Survival/BirdEat.cs:153](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:153>)、[Assets/Scripts/UI/EatPromptUI.cs:82](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:82>)、[Assets/Scenes/Gameplay.unity:9941](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:9941>)

**建議**：分開定義「可提示」與「可互動」，將最終的距離／狀態驗證放在 TryEat／TryDrink 本身；UI 依同一份可互動判定顯示。

### P2：食物永遠優先，可能遮蔽近處水源

RefreshNearbyPromptTarget 只要 bestFood 非 null，就選食物分支，不會比較 bestFoodDist 與 bestWaterDist。Update 又先看是否有 Food。因此附近有一顆半徑內食物時，即使水就在身邊，也可能先吃遠處食物，甚至無法選到飲水目標。

證據：[Assets/Scripts/Gameplay/Survival/BirdEat.cs:126](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:126>)、[Assets/Scripts/Gameplay/Survival/BirdEat.cs:63](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:63>)

**建議**：依真正可互動距離與玩家視線排序候選，或設計切換互動目標的操作；不要只用「有食物就勝出」。

### P2：按鈕有空綁定；獨立 Result 場景沒有重玩／返回綁定

Gameplay 留有一個 Button 的持久化 StartGame 呼叫，但 m_Target={fileID:0}，該呼叫沒有有效目標。ResultUIController 雖提供 PlayAgain／BackToMainMenu，但 Result.unity 沒有非空 m_MethodName 綁定，也沒有程式 AddListener 指到它們；本地 GameObject 也未建立重玩／返回 Button。Gameplay 的 RestartGame 則確實有綁定，reloadCurrentScene=1，不能把它誤報為完全沒有重玩功能。

證據：[Assets/Scenes/Gameplay.unity:61657](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:61657>)、[Assets/Scenes/Gameplay.unity:86280](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:86280>)、[Assets/Scenes/Gameplay.unity:14966](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:14966>)、[Assets/Scenes/Result.unity:1747](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Result.unity:1747>)、[Assets/Scripts/UI/ResultUIController.cs:47](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultUIController.cs:47>)

**建議**：清除或重接 Gameplay 的失效呼叫；若保留獨立 Result 場景，補上可操作的返回／重玩 UI，並完成事件綁定。

### P2：同時保留兩套結算流程，場景組態不同

程式同時支援跨 Scene 的 ResultUIController 與場內 ResultOverlayController。Gameplay 停用自動切場景，MainMenu 反而啟用自動切 Result；未統一場景角色與責任。這是已確認的配置差異，不代表所有情境一定衝突。若未來在 Gameplay 將 loadResultSceneOnEnd 改為 true，Overlay 可能只閃現 0.2 秒便換場景；如果立即 LoadScene，OnGameEnded 還在同一個 EndGame 呼叫鏈後半段，訂閱者生命週期更需留意。

證據：[Assets/Scripts/Gameplay/Mission/MissionManager.cs:149](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:149>)、[Assets/Scripts/Gameplay/Mission/MissionManager.cs:172](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:172>)、[Assets/Scenes/Gameplay.unity:129670](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:129670>)、[Assets/Scenes/MainMenu.unity:130433](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:130433>)

**建議**：選定正式玩法的結算策略，讓另一種成為明確模式，而不是每場景各自猜測布林值。

## 已確認的其他設計限制

- **空中狀態以世界 Y=1.45 判定**，不是離地高度；高平台上可能一直走飛行分支。[Assets/Scripts/Movement/BirdController.cs:111](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:111>)
- **正常終點成功會固定 3 星**：Gameplay 的 requireFoodGoalBeforeFinish=1，先吃滿目標才可結算；CalculateStars 達標回 3，所以 1／2 星對目前標準成功路徑不可達。失敗仍是 0。這是配置與評分規則的結果，是否需修改取決於設計。[Assets/Scenes/Gameplay.unity:84563](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:84563>)、[Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:34](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:34>)、[Assets/Scripts/Gameplay/Mission/MissionManager.cs:181](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:181>)
- **鳥種欄位名稱與行為部分不一致**：airDrag、eatRestoreMultiplier、missionCountMultiplier 沒有核心讀取者；glideDrainMultiplier 實際影響下沉速度，不是飢餓消耗；hopImpulseMultiplier 只改地面加減速率，不會產生跳躍；fieldOfView 仍只是選角文字，不改 Camera。[Assets/Scripts/Bird/BirdSpeciesData.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesData.cs:15>)、[Assets/Scripts/Movement/FlightController.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:26>)、[Assets/Scripts/Movement/GroundMovementController.cs:27](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:27>)、[Assets/Scripts/Bird/CharacterSelectionManager.cs:65](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:65>)
- **額外一份未被目前遊戲選角載入的 PigeonData**：Assets/PigeonData.asset 與 Assets/BirdData/PigeonData.asset 值不同。Gameplay 明確讀後者；編輯同名錯檔可能誤以為調整無效。[Assets/PigeonData.asset:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/PigeonData.asset:15>)、[Assets/BirdData/PigeonData.asset:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/BirdData/PigeonData.asset:15>)、[Assets/Scenes/Gameplay.unity:10180](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:10180>)
- **所有死亡都被叫做 Starved**：撞擊或缺水扣血至零也發 OnStarved，MissionManager 一律記 Starved，結算原因無法區分真正死因。[Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:85](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:85>)、[Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:42](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:42>)、[Assets/Scripts/Gameplay/Mission/MissionManager.cs:141](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:141>)
- **多掛一個空的 SurvivalHUD**：Gameplay Health Bar 上另有一個沒有指定 Fill 的 SurvivalHUD；它會搜尋玩家並訂閱，但沒有可更新圖像。不是必然 NullReferenceException，因為程式有防護；是重複工作與維護雜訊。[Assets/Scenes/Gameplay.unity:133042](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:133042>)
- **重現食物仍算在生成上限**：maxActiveFoods 是尚未 Destroy 的追蹤物件數；隱藏不會讓它減少。[Assets/Scripts/Gameplay/Food/FoodSpawner.cs:35](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:35>)、[Assets/Scripts/Gameplay/Food/Food.cs:30](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/Food.cs:30>)

## 尚需條件或執行驗證的風險

1. **VR 尺度與接地**：Gameplay 的 BirdPlayer scale=0.1，射線長度與世界 Y 門檻未同比縮放，XR Rig 也繼承尺度。需量測眼高、碰撞膠囊、地板距離與移動速度；不直接宣稱已穿牆或暈眩。來源：[Assets/Scenes/Gameplay.unity:10164](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:10164>)、[Assets/Scripts/Movement/GroundMovementController.cs:37](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:37>)
2. **關閉重力後的落地**：FlightController 永久 useGravity=false，地面只保留 Y；走出低平台時可能懸停，需重現。來源：[Assets/Scripts/Movement/FlightController.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:20>)、[Assets/Scripts/Movement/GroundMovementController.cs:82](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:82>)
3. **掃描緩衝區容量**：OverlapSphereNonAlloc 只提供 16 格且 mask=全部；密集城市中可能裝不下所有候選，選到的「最近」只針對已回傳資料。建議縮小互動圖層並測飽和情境。來源：[Assets/Scripts/Gameplay/Survival/BirdEat.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:18>)、[Assets/Scripts/Gameplay/Survival/BirdEat.cs:82](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:82>)
4. **提示未即時收起**：喝水只設冷卻不發目標變更事件，EatPromptUI.Update 只在面板已隱藏時重算，故提示可能在冷卻／死亡時殘留直到其他事件。需要 UI 實測確認呈現與預期。來源：[Assets/Scripts/Gameplay/Survival/BirdEat.cs:166](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:166>)、[Assets/Scripts/UI/EatPromptUI.cs:45](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/EatPromptUI.cs:45>)
5. **返回主選單旗標**：GameStartMenu.hasStarted 一旦 true，沒有程式重設；若之後接上 BackToMainMenu，GameStartMenu.Start 會把 gameCanvas 關閉。這條返回 UI 在目前 Result 尚未綁定，所以列為可達流程補齊後的風險。來源：[Assets/Scripts/Core/GameStartMenu.cs:6](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Core/GameStartMenu.cs:6>)、[Assets/Scripts/UI/ResultUIController.cs:58](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultUIController.cs:58>)
6. **原地重玩分支未完成**：ResultRestartButton 的 ResetMission／ResetSurvival 呼叫都是註解；目前 Gameplay reloadCurrentScene=1 避開它，不能把未用分支當現在的重玩故障。若取消勾選會只開關 UI 而不重設任務。來源：[Assets/Scripts/UI/ResultRestartButton.cs:24](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultRestartButton.cs:24>)、[Assets/Scripts/UI/ResultRestartButton.cs:49](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultRestartButton.cs:49>)
7. **HUD 初始化搜尋時序**：SurvivalHUD／EatPromptUI 在 Awake 搜尋資料、OnEnable 訂閱；目前 Inspector 多數有綁定，但若改為晚生成玩家，沒有持續重試。不要把 FindFirstObjectByType 當成永遠找得到正確玩家的保證。

8. **水源碰撞形狀零厚度**：Assets/Food/Water.prefab的BoxCollider.m_Size.y=0。這是已確認配置，Trigger接觸及ClosestPoint在目標執行環境是否符合預期，尚未驗證。來源：[Assets/Food/Water.prefab:109](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Food/Water.prefab:109>)

## 上次問題的目前狀態

| 舊分析項目 | 目前判讀 |
|---|---|
| 沒有 HUD | 已改善；SurvivalHUD、HUDAvatarController、EatPromptUI 與 HUDToggleController 已配置 |
| 沒有場景切換／資料保存 | 已改變；SceneManager 與 PlayerPrefs 已導入，但 PlayerPrefs 是設定／結算摘要，不是完整存檔 |
| 沒有終點 Trigger | 已改善；Gameplay 有終點，且要求先完成食物目標 |
| 鳥種速度未套用 | 部分改善；BirdSpeciesLoader 已套地面與飛行數值，但其餘倍率仍未使用 |
| 生存初始化先通知後套資料 | Start 已改為先套資料、Clamp、NotifyAll；不再沿用舊批評 |
| 沒有結算／重玩 | 已改善；Gameplay 有 Overlay 與整場重載，但停止清單錯綁，獨立 Result UI 尚缺返回按鈕 |
| 手勢速度歷史值過早更新 | 仍存在 |
| 進食回復兩次 | 仍存在，第二次回復公式已改變 |
| 高度門檻比較世界 Y | 仍存在 |

## 建議修正順序

先處理主選單閒置死亡、VR 控制／手勢、5 對 2 選角資料、Overlay 停止清單及建築重複傷害；再統一進食與距離規則、按鈕綁定、結算策略。最後處理星數設計、資料資產去重、命名、尺度與效能量測。此次只提出建議，沒有實作任何修正。
