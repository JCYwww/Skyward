# Gameplay HUD與雙Grip飛行操作修改

## HUD沒有顯示的原因與修改

目前Gameplay的HUD Canvas仍為Screen Space - Overlay，且沒有呼叫VR顯示初始化；這種桌面顯示設定未被先前完整選單的修正涵蓋。場景內SurvivalHUD已參考有效的SurvivalManager及三個Filled Image，所以本次不重新建立血量系統或替換美術，而是修正Canvas呈現。

- HUDToggleController.Awake現在呼叫VRMenuCanvas.PrepareHUD，確保Gameplay一開始就排入XR顯示設定。
- VR啟用後HUD轉為World Space，依CanvasScaler保留1980×1080邏輯版面，放在相機前方2世界單位，有效寬2.4世界單位。
- HUD使用跟隨相機模式，補償Camera父階層的0.1等縮放；轉頭與飛行時數值仍留在視野內。
- 主選單、選角與結算的完整面板仍使用固定場景模式，不改回跟著頭轉；兩種UI用途分開處理。
- 沒有啟用XR時保留原本桌面HUD。原有數值訂閱、頭像與UI收合範圍不變。

## 新的Grip規則

左右Grip必須**同時按住**，才開放手勢拍翅及左右手高度差轉向。

| 左Grip | 右Grip | 揮動拍翅 | 傾斜轉向 | VR左Trigger拍翅 |
|---|---|---|---|---|
| 放開 | 放開 | 無效 | 無效 | 無效 |
| 按住 | 放開 | 無效 | 無效 | 無效 |
| 放開 | 按住 | 無效 | 無效 | 無效 |
| 按住 | 按住 | 有效（須超過速度門檻／冷卻） | 有效（須超過死區） | 按下邊緣有效 |

- 放開任一Grip、控制器失效或應用失去焦點，手勢門檻關閉。
- 按下／放開時ResetMotion清除歷史與未消耗樣本，保留原本0.25秒拍翅冷卻，避免重握造成假拍翅或繞過冷卻。
- 原先左Grip把Y速度改為-0.35的緩降行為移除，避免握住啟用手勢時又強制下降。
- 右搖桿轉向、左搖桿移動與飲食互動保持原有用途；右搖桿不受手勢Grip門檻限制。
- 放開Grip不會把剛體速度清零；仍依原滑翔／下沉物理移動，只是不再接受拍翅及傾斜手勢。
- enableKeyboardTest開啟時，非XR桌面仍可用Space測試起飛；XR已啟用時Space也不能繞過雙Grip拍翅門檻。

## 修改檔案

- [HUDToggleController.cs:32](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:32>)
- [VRMenuCanvas.cs:21](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/VRMenuCanvas.cs:21>)
- [BirdController.cs:57](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:57>)
- [FlightMotionDetector.cs:27](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightMotionDetector.cs:27>)

## 已完成驗證

25支自訂C#引用專案現有Unity managed assemblies進行Roslyn編譯，exit=0。確認HUD三個Fill與資料來源參考有效、Image為Filled且啟用；檢查Camera父層scale為0.1、1、2時，補償後HUD世界寬與距離維持2.4／2。原始碼條件檢查確認雙Grip門檻、切換重設與移除緩降；git diff --check通過。

上述為編譯、序列化與幾何／條件檢查，**沒有執行Unity Play Mode或VR硬體測試**，不等同四種Grip組合已在頭顯實測。

## 重新Build後的驗收

1. Build新APK（例如Skyward_7.apk）並安裝，從MainMenu選鳥進Gameplay。
2. 先不要按任何HUD收合鍵：確認生命、水分、飽食度三條資訊可見。轉頭、移動後仍應跟隨視野；吃食物／喝水與碰撞時數值及圖像變化一致。
3. 右搖桿置中、兩手同高，再依表測「都放開、只左Grip、只右Grip、雙Grip」四種情境。前三種揮手／傾斜不得觸發，最後一種才有效。
4. 在持續揮動中放開任一Grip：停止接受手勢；重新握住時不要揮手，不應平白拍翅。等待冷卻後再揮動應恢復。
5. 雙Grip按住時測Trigger拍翅；放開Grip再按Trigger不得拍翅。確認不再發生舊的固定-0.35緩降。
6. 結算及重玩一輪，HUD應重新初始化且可見，Grip狀態不沿用上一輪。另回到選角確認完整選單仍固定於場景中。

若HUD仍看不到，提供新APK名稱、[VRMenuCanvas]紀錄（Gameplay HUD應headLocked=True）、畫面與Console第一個錯誤；若手勢異常，請分開描述左右Grip狀態、是否同時動了搖桿、是否使用Trigger及當時是否已結算。
