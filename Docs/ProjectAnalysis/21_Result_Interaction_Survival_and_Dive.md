# 結算點擊修正、三分鐘消耗與雙板機俯衝

## 1. Pass／Fail 結算介面

### 原因與修改

`Gameplay` 原本把 `Result` Canvas 放在 `HUD Canvas` 底下。HUD 的 `VRMenuCanvas.LateUpdate()` 會遞迴將子物件設為第 30 層 `SkywardHUD`，由清除深度的專用攝影機顯示。結算面板因此繼承了 HUD 的頂層呈現方式，沒有和一般可互動選單分開。

現在 `Result` 已在場景中移為根物件。顯示結算時，`ResultOverlayController` 呼叫新增的 `VRMenuCanvas.PrepareWorldMenu()`：

- 脫離父物件並將結算介面及子物件設為一般 `UI` 圖層（第 5 層）。
- VR 使用世界空間 Canvas，由主要攝影機渲染，放在結算當下頭部水平朝向前方約 2 個世界單位，寬度約 2.4 個世界單位。它不跟著頭部轉動。
- 不使用額外排序覆寫；指定正確的 UI 攝影機並建立 `TrackedDeviceGraphicRaycaster`。
- 結算 UI 的射線檢查關閉 2D／3D 物理遮擋，以免附近建築碰撞體攔住按鈕判定。這不會把畫面改成穿牆顯示；世界幾何仍可能在視覺上遮住面板。
- 結算時隱藏遊戲 HUD，並停用其專用攝影機，避免 HUD 繼續擋在控制器與面板之間。

獨立 `Result` 場景的 `ResultUIController` 也改用相同入口。非 VR 桌面預覽保留一般螢幕 Canvas；VR 仍使用上述世界空間設定。

`Gameplay` 現有的重新開始按鈕仍使用 `ResultRestartButton.RestartGame()`，它是 Pass／Fail 共用的按鈕，原本的 UnityEvent 綁定有保留。

## 2. 飽食度與水量約三分鐘耗盡

公式：**每秒消耗 = 最大值 ÷ 180 秒**。

| 數值 | 最大值 | 每秒消耗 | 滿值至零 |
| --- | --- | --- | --- |
| Pigeon 飽食度 | 100 | 約 0.555556 | 約 180 秒 |
| Sparrow 飽食度 | 90 | 0.5 | 約 180 秒 |
| 水量 | 100 | 約 0.555556 | 約 180 秒 |

`SurvivalManager` 的預設消耗值及 `Gameplay` 的序列化數值都已修改。`PigeonData`、`SparrowData` 也同步更新，因為選角後會套用鳥種資料，僅修改場景數值會被覆蓋。兩種鳥的 `glideDrainMultiplier` 改為 1，確保地面與飛行皆符合三分鐘規格。

`BirdSpeciesData` 的預設消耗改為 `100f / 180f`，對應預設最大飽食度 100。未使用的 `LegacyPigeonData` 與舊版停用場景未修改；日後若重新使用其他鳥種資料，需要一併設定最大值／180 與飛行消耗倍率。

這是持續線性下降：滿值開始後，90 秒約剩一半、180 秒附近見底；不是前三分鐘完全不扣值。進食／喝水仍依原本補充量恢復，不會無條件重設為滿值或重新保證 180 秒。生命值 Health 與碰撞傷害沒有變更，飽食度或水量見底後仍會依原本規則扣血。

計時沿用 `Time.deltaTime`，指遊戲執行時間；正常 `Time.timeScale = 1` 時對應實際三分鐘。

## 3. 飛行中雙食指板機俯衝

| 操作 | 行為 |
| --- | --- |
| 空中同時按住左右食指 Trigger | 啟動俯衝，不要求同時按住 Grip |
| 放開任一 Trigger | 停止俯衝，平滑恢復原滑翔速度 |
| 只按單邊 Trigger | 不觸發俯衝，也不觸發舊版左板機備援拍翅 |
| 在地面按住雙 Trigger | 不觸發俯衝 |
| 按住雙 Grip 並揮動手把 | 保留原本拍翅／傾斜操作；俯衝時暫停拍翅推力，避免上升與下降互相抵消 |

`BirdController` 在 `Update()` 與 `FixedUpdate()` 取樣控制器。優先讀 `CommonUsages.triggerButton`；裝置沒有這個功能時，使用類比 Trigger 值至少 0.75 的備援判定。失去應用程式焦點、任一控制器無效或元件停用時，不保留俯衝輸入。切換雙 Trigger／Grip 狀態時重設動作取樣歷史，避免累積動作在切換後誤觸拍翅。

`FlightController.StepFlightPhysics()` 新增 `isDiving` 參數，使用平滑速度變化，不旋轉頭盔攝影機。方向仍由角色朝向及既有轉向控制決定。

可在 `Gameplay > BirdPlayer > FlightController` 調整：

| Inspector 欄位 | 預設 | 用途 |
| --- | --- | --- |
| `Dive Forward Speed Multiplier` | 1.35 | 俯衝前進目標速度相對一般滑翔的倍率 |
| `Dive Sink Speed` | -6 | 俯衝垂直目標速度，負值向下 |
| `Dive Vertical Responsiveness` | 4 | 接近俯衝垂直目標速度的反應速度 |

總速度仍受 `Max Flight Speed` 限制。放開 Trigger 代表恢復滑翔目標，並非瞬間消除所有向下速度。

## 修改檔案

- `Assets/Scenes/Gameplay.unity`：Result 移出 HUD、綁定 `gameplayHUD`、耗損與俯衝參數。
- `Assets/Scripts/UI/VRMenuCanvas.cs`：世界空間互動結算入口、一般 UI 圖層、HUD 攝影機啟停。
- `Assets/Scripts/UI/ResultOverlayController.cs`：切換結算介面並隱藏 HUD。
- `Assets/Scripts/UI/ResultUIController.cs`：獨立結算場景採用相同互動選單設定。
- `Assets/Scripts/Gameplay/Survival/SurvivalManager.cs`：預設飽食度、水量消耗。
- `Assets/Scripts/Bird/BirdSpeciesData.cs`：預設鳥種消耗。
- `Assets/BirdData/PigeonData.asset`、`Assets/BirdData/SparrowData.asset`：實際使用的消耗率與飛行倍率。
- `Assets/Scripts/Movement/BirdController.cs`：雙 Trigger 判定、俯衝與拍翅優先順序。
- `Assets/Scripts/Movement/FlightController.cs`：俯衝物理目標與參數。

## 驗證結果與實機測試

已以現有建置的 Unity Managed 參考組件編譯全部自訂 Script，沒有 C# 編譯錯誤。場景 YAML 檢查確認 Result 已脫離 HUD、根物件清單正確、重新開始按鈕可互動且事件目標有效，新增參考與兩鳥種耗損設定正確；`git diff --check` 通過。

使用實際原始碼搭配 Unity／XR／TMP 測試替身，31 項任務及生存邏輯檢查、12 項飛行控制檢查通過。耗損測試涵蓋兩種鳥在模擬 50／72／90 FPS 下的 90、179、181 秒；飛行涵蓋雙／單板機、放開恢復、地面限制、速度上限、失焦、斷線、類比備援與拍翅衝突。

這些不是 Unity 執行階段或裝置測試，不能證明實際射線命中、渲染與手感。本次尚未執行 Unity Play Mode、APK 建置或 VR 真機測試。

| 測試步驟 | 預期結果／異常時檢查 |
| --- | --- |
| VR 中故意失敗，瞄準 Fail 的重新開始按鈕，按控制器選取鍵 | 射線可命中、按鈕可點擊並重載 Gameplay。檢查 Result 是否為根物件、第 5 層、Canvas 的 World Camera、TrackedDeviceGraphicRaycaster 與 XRUIInputModule |
| 成功完成任務，再測試 Pass 的同一個按鈕 | 與 Fail 相同，HUD 已隱藏；不會因遞迴圖層設定再次變回第 30 層 |
| 結算時原地轉頭 | 結算面板固定在出現時的位置，沒有跟著頭部走；鏡頭前不再有遊戲 HUD |
| Pigeon、Sparrow 各開一局，避免碰撞、不要補充資源 | 90 秒兩條約剩 50%，約 180 秒歸零。若消耗不同，檢查鳥種資料及飛行倍率是否為 1；避免用 Health 歸零時間判斷 |
| 中途進食或喝水 | 對應數值依原補充量回升，之後維持同一消耗率 |
| 起飛後只按左 Trigger、只按右 Trigger | 不進入俯衝，左 Trigger 不再額外拍翅 |
| 空中同時按雙 Trigger，分別測試有／沒有握住 Grip | 皆能俯衝，下降加快、前進加速；不需要用頭部朝下帶動攝影機 |
| 俯衝時鬆開任一 Trigger | 平滑回到一般滑翔，沒有殘留的俯衝輸入 |
| 在地面按雙 Trigger | 不施加俯衝向下速度 |
| 正常雙 Grip 拍翅／傾斜，再切換俯衝 | 原操作仍有效；俯衝時拍翅上升推力不與下降互相抵消 |
| 俯衝中開系統選單，返回後放開手把按鍵 | 沒有卡住俯衝；若異常檢查裝置按鍵回報與應用程式焦點 |

若結算面板剛好在建築後面，它仍可能受到世界幾何遮蔽，這是取消頂層顯示後的限制；需在真機確認結算出現位置是否適合目前關卡。
