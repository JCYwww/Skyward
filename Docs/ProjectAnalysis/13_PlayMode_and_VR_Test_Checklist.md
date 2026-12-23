# Unity Play Mode 與 VR 真機驗收清單

本文件是測試計畫，**所有項目初始均為未測試**，不是已通過報告。依目前修正後程式與場景制定，包含Skyward_4「只有城市沒有開始選單」的專項。實際Build後應記錄結果。

## 建議順序

先P01～P05排除編譯／選單／選角／控制阻塞，再P06～P17測數值與結算；重新Build新APK後先V01～V03。頭顯選單看不到或不能點，就先停止整輪玩法驗收，不用鍵盤替代通過。最後V04～V08。

## 測試前準備

- 使用Unity 2023.2.22f1；一般主流程從Assets/Scenes/MainMenu.unity進Play，避免單開Gameplay漏掉選角。
- Console開Error Pause，先記第一個新錯誤。Game視窗需取得鍵盤焦點；Play、Pause與Time.timeScale=0不是同一件事。
- 測試中的數值調整只改**Play Mode場景元件**，不要修改BirdData等專案資產。需要移平台／放大量碰撞器時，先複製一份不加入Build Settings的測試Scene。
- 開始每項前重新載入或重開Play，防止上一輪冷卻、終點_hasTriggered或結束旗標影響下一項。Inspector有時用空格顯示欄位名稱，例如currentHunger顯示Current Hunger。
- 用齒輪／選單切Inspector Debug可看部分private欄位；C# Property未必直接顯示，應看實際序列化欄位和Log。不要假設Console可以直接輸入C#呼叫方法。
- 先記錄SelectedBird與資料狀態；不要用PlayerPrefs.DeleteAll清理整個應用。正式完整回歸應保留預設數值，與人工設定的邊界測試分開。
- 按鍵：WASD/方向鍵移動、J/L轉向、Space拍翅、E互動、Tab切HUD。VR：左搖桿移動、右搖桿轉向、左Trigger拍翅、雙Grip啟用拍翅及傾斜手勢、右Primary/A互動。UI射線點擊的按鍵由XR UI輸入配置決定，不能把右A互動當成所有Button的點擊鍵。

## 結果標記

每項使用Pass / Fail / Blocked / Not Run。Fail需附操作、預期、實際、第一個錯誤及畫面；Blocked記錄前置阻塞。完整結果可填 [14_Test_Results.csv](14_Test_Results.csv)。

## [ ] P01 — Unity匯入與完整編譯

**操作步驟**：開啟專案使用的Unity 2023.2.22f1。等待匯入完成，開Window → General → Console；清除舊訊息後重新進Play。

**預期結果**：沒有紅色編譯或Missing Script錯誤。managed編譯通過不能代替這一步。

**出錯時檢查**：讀第一個紅色錯誤及完整stack trace，不要只記最後一個；確認套件已還原，VRMenuCanvas.cs與.meta存在。

## [ ] P02 — 主選單閒置

**操作步驟**：開Assets/Scenes/MainMenu.unity再Play；點Game視窗讓它取得焦點。不要開始遊戲，等待至少90秒，再按WASD/Space/E。

**預期結果**：可看見開始選單；不會自動進Result，不移動、不生成新食物、不扣生存。

**出錯時檢查**：MainMenu中BirdController、BirdEat、SurvivalManager、FoodSpawner、MissionManager及BuildingDamage應停用；GameStartMenu與XR追蹤保留。注意原本預放物不等於持續生成。

## [ ] P03 — 僅兩種角色開放

**操作步驟**：開始後依序點五種角色，再用鍵盤Tab/Submit嘗試導覽；分別以Pigeon與Sparrow按Next。

**預期結果**：只有Pigeon/Sparrow可選；另三個不改選擇，整塊半透明。兩個可選角色均能進Gameplay。

**出錯時檢查**：CharacterSelect的三個Button.interactable=false，CanvasGroup.alpha=0.45、interactable=false、blocksRaycasts=false。45%是CanvasGroup倍率，Disabled Color可能再影響最終外觀，不要求像素透明度剛好45%。

## [ ] P04 — 鳥種資料與頭像

**操作步驟**：每次從選單選不同鳥進Gameplay，查看BirdPlayer的SurvivalManager.speciesData、GroundMovementController.walkSpeed、FlightController.glideCruiseSpeed及HUD頭像。

**預期結果**：Pigeon：maxHunger100、walk2.4、cruise5.8；Sparrow：90、2、5；頭像對應。

**出錯時檢查**：BirdSpeciesLoader.allSpeciesData、HUDAvatarController.birdAvatars都按0=Pigeon/1=Sparrow；應使用Assets/BirdData資產，不是LegacyPigeonData。

## [ ] P05 — 地面與鍵盤起降

**操作步驟**：Gameplay按WASD/方向鍵，J/L轉向；按一下Space起飛，放開後滑翔並降落。若有高平台，在測試副本從平台站立、走出邊緣。

**預期結果**：走動與轉向正常；Space觸發一次拍翅；接地後可停住，不因世界Y超過1.45持續當成空中，走出邊緣應進飛行而非懸停。

**出錯時檢查**：BirdController.enableKeyboardTest需true；查看Rigidbody.isKinematic在遊戲中為false，GroundMovementController.CheckGround的Collider.bounds、地面Collider與Layer。不要只看Y座標。

## [ ] P06 — 進食只回復一次

**操作步驟**：進Gameplay後，在Play Mode Inspector將hungerDrainPerSecond和hydrationDrainPerSecond暫設0，currentHunger設30。靠近單獨Seed至Collider表面距離約0.4世界單位，按一次E；另一輪以Earthworm重測。

**預期結果**：倍率1且未達上限時：Seed約30→50，Earthworm約30→60；任務各加1。不是+40/+60。

**出錯時檢查**：BirdEat.TryEatTargetFood負責回復；MissionManager.HandleFoodEaten不得再RestoreHunger；檢查Food.hungerRestore與鳥種eatRestoreMultiplier。自然消耗未關閉時須扣除經過秒數。

## [ ] P07 — 互動距離與最近目標

**操作步驟**：把單獨食物放在距玩家Collider表面約0.8，再移至0.4；水源依序測4.2與3.8單位。將食物、水源同時置於可互動距離並交換遠近。

**預期結果**：食物0.8不能吃、0.4能吃；水4.2不能喝、3.8能喝；提示與操作一致，選最近可用目標，不固定食物優先。

**出錯時檢查**：距離從BirdPlayer.transform.position到Collider.ClosestPoint量，不是中心到中心或頭顯到物件。預設食物0.6、水4；Layer、enabled與activeInHierarchy也影響選擇。避免剛好在浮點邊界測量。

## [ ] P08 — 飲水、冷卻與提示

**操作步驟**：將currentHydration設30並關閉測試時自然消耗；靠近水源按E，快速再按，等待1秒後再按；走離水源。

**預期結果**：每次有效飲水+25，1秒冷卻內不重複回復；提示在冷卻／離開範圍時收起，恢復可用後再出現；水不會消失。

**出錯時檢查**：WaterSource.HydrationRestore/DrinkCooldown、BirdEat.CanDrinkNow、EatPromptUI.RefreshPrompt與資料參考；檢查水源Collider有厚度。

## [ ] P09 — 食物重入與重現

**操作步驟**：對同顆食物快速多次按E；觀察隱藏後8秒；重現後再次靠近吃取。

**預期結果**：第一次只計一次；隱藏時不能再吃，Renderer/Collider關閉；約8個遊戲秒後恢復且可再吃。

**出錯時檢查**：Food.IsAvailable/TryConsume/RespawnRoutine；Time.timeScale需1且未Pause。重現屬同一GameObject，不是生成器又產一顆。

## [ ] P10 — 生成上限與密集掃描

**操作步驟**：觀察FoodSpawner約20秒後的追蹤物件；另在測試副本於玩家附近放超過16個Collider，保留一個距離內食物，嘗試互動。

**預期結果**：生成器自己建立的物件至多5個，約每4秒一個；暫時隱藏食物仍占槽位。密集Collider不應讓可達食物永久漏選或卡住。

**出錯時檢查**：不要把Scene預放食物算入生成清單；檢查FoodSpawner清單、spawnPoints及Prefab。密集掃描失敗查BirdEat緩衝擴容與interactLayerMask。

## [ ] P11 — 碰撞傷害與冷卻

**操作步驟**：生命／水／食物保持充足。在測試副本選單一建築，Play時暫將scaleBySpeed=false；速度高於2撞一次。退開後1秒內再碰，再隔1秒重新碰撞。

**預期結果**：單次有效撞擊扣15，不是30或45；同元件冷卻期間略過。恢復scaleBySpeed後按15×Clamp(相對速度/6,0.5,2.5)計傷。

**出錯時檢查**：同GameObject只能一個BuildingDamage；必須離開再進入才是OnCollisionEnter。不同建築冷卻各自獨立，不能期待全場共用1秒無敵。輕擦低於2不扣血。

## [ ] P12 — 三種死亡原因

**操作步驟**：各輪重新Play：飢餓輪設currentHunger=0、currentHydration=100、currentHealth=1；缺水輪反過來；撞擊輪水食充足、currentHealth=1再撞有效建築。

**預期結果**：原因依序Starved、Dehydrated、Collision；生命歸零才結束，失敗0星。

**出錯時檢查**：看Console結算reason與SurvivalManager.DeathReason。不要直接把currentHealth設0當作傷害呼叫；直接改Inspector不會觸發DamageHealth。不要同時把食物和水設0，以免兩種扣血混在同一輪。

## [ ] P13 — 食物門檻與終點

**操作步驟**：未吃滿3點先進終點；離開後吃滿再進終點。

**預期結果**：未達標不結束；吃滿本身也不立即結束；再進終點才顯示成功。

**出錯時檢查**：MissionTrigger.isGoalZone與requireFoodGoalBeforeFinish；MissionManager.endGameOnFoodGoal=false。OnTriggerEnter是進入事件，先前已站在終點內時需離開再進入。

## [ ] P14 — 星數與邊界

**操作步驟**：每輪先完成食物目標，關閉測試用消耗、避免碰撞，Pause後將currentHealth設為下表數值，再Resume進終點。每輪重載。

**預期結果**：maxHealth=100時：100/66→3星；65.99/33→2星；32.99/1→1星；失敗均0星。

**出錯時檢查**：MissionManager.CalculateStars讀生命比例，不再依食物比率評星。進終點路上若受傷，應以結束當下生命為準。不要只改HUD Fill造假數值。

## [ ] P15 — 結算後停止玩法

**操作步驟**：成功與失敗各做一次；結算後按移動／拍翅／互動，等待10秒，查看元件與剛體。

**預期結果**：控制、進食、生存、生成、提示停用；玩家velocity/angularVelocity=0、isKinematic=true。選單UI與頭顯追蹤保留。

**出錯時檢查**：MissionManager.StopGameplay、ResultOverlayController清單；停止生成只是不再生新物，既有Food的重現Coroutine可能仍恢復物件，這不是生成器沒停。

## [ ] P16 — 重玩與HUD

**操作步驟**：結算按重玩，連做3輪；遊戲中按Tab與點頭像收合再展開。

**預期結果**：每輪玩家回起點、剛體重新非kinematic、生命水食重新初始化、任務0且可操作；仍保留所選鳥種。HUD收合不破壞數值與頭像。

**出錯時檢查**：ResultRestartButton重載Scene、ClearResult、Scene中初始數值與HUDToggleController.uiRootsToToggle；不要沿用上一輪手動調整值當預期。

## [ ] P17 — 獨立Result與教學場景

**操作步驟**：停止Play再單獨開Result測試新產生的Play Again/Main Menu按鈕。回MainMenu後再開始；另單獨開FlightTutorial做移動測試。

**預期結果**：兩個Result按鈕可見可點，返回後選單不消失；FlightTutorial可獨立運作且列在建置清單末尾。

**出錯時檢查**：ResultUIController建立按鈕需Canvas與EventSystem；直接開Result可能讀到上一輪PlayerPrefs，沒有摘要時預設失敗。Gameplay正式通關使用Overlay，不必期待自動載Result。

## [ ] V01 — 重新建置與辨識APK

**操作步驟**：完成P01後，在File → Build Settings確認啟用順序MainMenu、CharacterSelect、Gameplay、Result、FlightTutorial，SampleScene不勾。產出新檔Skyward_5.apk並記錄大小、時間與版本；安裝新檔，完全退出舊程序再啟動。

**預期結果**：冷啟動進MainMenu；不能把舊Skyward_4.apk的結果當本次UI修正的驗收。

**出錯時檢查**：核對實際安裝檔、package identifier是否裝到另一個同名App、是否只是從背景恢復。只有需要清資料時才卸載，因為卸載會清PlayerPrefs。

## [ ] V02 — 只有城市、看不到選單的專項

**操作步驟**：不按開始，戴頭顯檢查正前方選單；開發版收集adb logcat -s Unity，尋找Startup與VRMenuCanvas訊息。

**預期結果**：應看到開始選單；Startup應顯示scene=MainMenu、menu=True；隨XR初始化應有world-space UI ready。PC未啟用XR時仍用原本螢幕UI。

**出錯時檢查**：若scene不是MainMenu：查APK/建置順序。若MainMenu且menu=True卻無UI：查GameCanvas、VRMenuCanvas等待的XRSettings.isDeviceActive/Camera.main、Canvas World Space、worldCamera、Camera Culling Mask、父層Scale及UI位置。不要先加強制LoadScene迴圈。

## [ ] V03 — 純手把UI流程

**操作步驟**：不碰電腦滑鼠，用手把射線指向開始、Pigeon/Sparrow、Next；嘗試點三個鎖定選項。結算後點重玩，獨立Result測返回。

**預期結果**：所有必要流程可用手把完成；鎖定項不觸發，其他項有點擊回饋。僅能看見UI但不能點仍算Fail。

**出錯時檢查**：Canvas的TrackedDeviceGraphicRaycaster、當前EventSystem的XRUIInputModule、XR Ray Interactor UI設定／輸入、CanvasGroup與遮擋Image。世界Canvas可見不代表射線已接通。

## [ ] V04 — VR移動與雙Grip按鍵拍翅

**操作步驟**：測左搖桿移動、右搖桿轉向；依「都放開、只左、只右、雙Grip」四種狀態按左Trigger。

**預期**：搖桿不受手勢門檻限制；僅雙Grip時Trigger按下邊緣拍一次。按住Trigger不連拍，舊左Grip緩降已取消。

**出錯檢查**：BirdController.ReadGripState、裝置gripButton、應用焦點；右搖桿放中避免把搖桿轉向誤認成手勢。

## [ ] V05 — 雙Grip手勢與釋放

**操作步驟**：按17號回報的四狀態表測揮手及傾斜；揮動中放開一側Grip，停止揮動後重握，再等待冷卻測一次。結算重玩後再測。

**預期**：僅雙Grip有效；任一放開停止手勢輸入但仍可滑翔；重握不會因舊資料假拍翅。單手揮動仍不構成雙手拍翅。

**出錯檢查**：FlightMotionDetector.ResetMotion、手部Transform與門檻、BirdController輸入門檻；未通過前不先大改推力。

## [ ] V06 — VR互動與HUD操作

**操作步驟**：靠近單獨食物／水源，按右Primary按鈕（Quest通常為A），快速連按及按住；測頭像收合和HUD設定的VR Toggle Action。

**預期結果**：按下邊緣只觸發一次；距離與冷卻同P07/P08。A是飲食操作，不保證也是HUD Toggle；後者依Inspector的vrToggleAction設定。

**出錯時檢查**：BirdEat使用RightHand CommonUsages.primaryButton；HUDToggle使用Input System Reference，是不同輸入路徑。自動模式應關閉，避免誤把自動進食當按鍵成功。

## [ ] V07 — 追蹤、尺度與顯示

**操作步驟**：轉頭、上下看、小幅蹲下，觀察城市、選單與HUD；走至地面、高平台，進結算後繼續轉頭。

**預期結果**：影像與頭部追蹤正常；UI可讀且不被裁掉／擋住；結算後頭顯仍能轉動。主觀眼高／大小不合理要記錄，不直接當已通過。

**出錯時檢查**：保留既有BirdPlayer scale=0.1，檢查XR Origin父層與Camera Offset、近裁切及UI有效世界大小。VRMenuCanvas會依初始視線定位後固定在場景內；轉頭可自然將面板移出視野，轉回應完整顯示。

## [ ] V08 — 完整真機回歸

**操作步驟**：各以Pigeon與Sparrow做一輪：冷啟動→選角→走路→拍翅→吃喝→撞擊→到終點→星級結算→重玩；另做死亡輪及退出App後再開。

**預期結果**：不用鍵盤可完成全流程；不出現黑畫面、UI無法按、連續錯誤、重玩仍鎖住剛體等阻塞。

**出錯時檢查**：保留裝置型號、APK檔、發生階段、影片及log；移動／UI／生命／場景切換分別定位，無法完成前置項時後續標Blocked，不標Pass。

## 第一輪驗收門檻

- 編譯無Error，沒有Missing Script／Missing Reference造成的阻塞。
- 頭顯能看到且操作MainMenu、選角與結算；不是只有桌面鏡像有UI。
- 三個未開放角色不可選且半透明，兩個已開放角色均可玩。
- 手勢／按鍵控制、單次回復、距離／冷卻、碰撞與重玩皆符合預期。
- 成功與三種失敗原因正確；結算停止玩法但保留XR追蹤。
- 不要求在未量測時填寫固定FPS。若有卡頓，先記錄裝置與重現位置，再用Development Build／Profiler量測，不把桌面順暢當頭顯效能通過。

## Bug回報模板

```text
測試ID：
Unity版本／裝置型號：
APK檔名、產生時間、版本：
從冷啟動還是背景恢復：
選擇鳥種／場景：
是否有人工改過Play Mode數值：
重現步驟：1. ... 2. ... 3. ...
預期：
實際：
出現頻率：例如3次中2次
Console或log第一個錯誤（含stack trace）：
[Startup]及[VRMenuCanvas]訊息：
截圖／影片與時間點：
```

## 依據與定位

- [12_Fix_Report.md](12_Fix_Report.md)：前一輪修正範圍與未做的真機驗證。
- [15_VR_Menu_Display_Fix.md](15_VR_Menu_Display_Fix.md)：本次Skyward_4選單顯示問題與重新Build要求。
- [VRMenuCanvas.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/VRMenuCanvas.cs:18>)
- [GameStartMenu.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Core/GameStartMenu.cs:10>)
- [BirdController.cs:39](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:39>)
- [FlightMotionDetector.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:26>)
- [BirdEat.cs:24](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:24>)
- [MissionManager.cs:197](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:197>)


## [ ] V09 — 選角畫面斜切與跨場景手把回歸

**步驟**：安裝包含16號修正的新APK；MainMenu→Start→CharacterSelect，先關閉Quest系統選單，再左右／上下轉頭。分別以左右手指向Pigeon／Sparrow並按Trigger，最後Next進Gameplay。另測Result返回MainMenu。

**預期**：面板約2.4世界單位寬、初始位於前方2單位且不追著頭轉；沒有遠裁切斜切文字。兩手射線隨追蹤移動、可Hover／Click；角色鎖定不變。

**排錯**：看VRMenuCanvas的layout／距離Log；確認兩手ActionBasedController不是空Action、InputActionManager有XRI Default資產；射線UI功能與EventSystem XRUIInputModule啟用。只在Quest系統介面開啟時無遊戲輸入，應先退出系統介面再判讀。

## [ ] V10 — Gameplay頭顯HUD

**操作步驟**：新APK從主選單進Gameplay，不按收合鍵；看三條生存值、轉頭、吃喝及碰撞，再結算重玩。

**預期**：HUD可見、跟隨視野，值與Fill同步；重玩後重新初始化。選角完整面板維持固定場景模式。

**出錯檢查**：Gameplay HUD的[VRMenuCanvas]應headLocked=True；HUDToggleController應呼叫PrepareHUD，Canvas.worldCamera、UI圖層與三個Fill參考有效。
