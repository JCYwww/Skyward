# 選角畫面裁切與手把無效：修正回報

## 錄影觀察

已透過Video Understanding檢視使用者提供的skyward_recording_1223_01.mp4（約16.7秒），取樣涵蓋0～16秒。只檢視影像，未分析聲音。

約6～14秒可看到選角面板隨視角變化，被一條斜線截去文字與背景。0～4秒及16秒另有Quest系統介面覆蓋，不能把系統介面啟用期間的按鍵無反應直接歸因於遊戲；手把問題以下以場景內確定缺失的綁定為依據。

## 已確認原因

### 1. 已是World Space的巨大Canvas被上次修正跳過

修正前CharacterCanvas為World Space，但RectTransform邏輯尺寸2200×1000、scale=1、位置Z=959，Camera far clip=1000。它實際是一張極大的遠處平面，而非合理大小的近距離VR介面。轉頭時平面部分落到遠裁切面之外，符合錄影的斜切外觀。例如簡化為相機原點、水平轉30度，邊緣深度約959×cos30°+1100×sin30°=1380，大於1000。

上次VRMenuCanvas只有在renderMode不是WorldSpace時才調整位置／尺寸，所以這個場景沒有獲得修正。這是前次程式處理範圍不足，不是使用者未照步驟操作。

### 2. 選角場景左右控制器沒有真正的Input Action來源

CharacterSelect的兩個ActionBasedController，其Position、Rotation、IsTracked、TrackingState、Select、UI Press等Action全為內嵌空綁定，Reference也是0。場景雖有InputActionManager啟用XRI Default Input Actions，但Controller沒有引用它，啟用資產不會自動補上空欄位。

因此「有XR Ray Interactor／Line Renderer／TrackedDeviceGraphicRaycaster」不代表Controller會追蹤位置或送出UI點擊。Result場景也有相同空綁定，本次一併修正。

## 做了哪些改動

- **VRMenuCanvas.cs**：所有完整選單Canvas都做世界尺寸與位置正規化，包括原本已是WorldSpace者；保留原本RectTransform尺寸比例，選角仍是2200×1000的邏輯版面。
- XR完成初始化後多等兩個frame讓新場景Camera取得初始Pose；以當下頭部水平朝向，在前方2世界單位放置寬2.4世界單位的面板。
- Canvas不再掛在Camera下跟著頭轉，而是放置一次、固定在場景內。正常轉頭讓面板離開視野是正常行為；不應再看到遠裁切面在面板內部斜切文字。
- 不透過增大Camera遠裁切面掩蓋巨大UI；不修改頭顯FOV，也不改原有XR Rig尺度。
- 改為找同場景已啟用的EventSystem，必要時建立，再配置XRUIInputModule；避免只依賴可能尚未更新的EventSystem.current。
- **CharacterSelect.unity**：序列化的CharacterCanvas也先改成合理尺寸／位置，不再保存Z=959的巨大配置。執行時會再依玩家初始視線定位。
- **CharacterSelect.unity、Result.unity**：以專案XR Starter Assets中有效的左右Controller綁定作為模板，補齊各手的追蹤、旋轉、選取、UI按下與數值等Reference；保留各Scene原有控制器物件、射線及InputActionManager，不新增第二套Rig。
- Pigeon/Sparrow按鈕保持可互動，其餘三個仍鎖定且45% CanvasGroup，不被本次修改解除。

## 原始碼與場景定位

- [Assets/Scripts/UI/VRMenuCanvas.cs:19](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/VRMenuCanvas.cs:19>)
- [Assets/Scripts/UI/VRMenuCanvas.cs:39](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/VRMenuCanvas.cs:39>)
- [Assets/Scenes/CharacterSelect.unity:340](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/CharacterSelect.unity:340>)
- [Assets/Scenes/CharacterSelect.unity:895](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/CharacterSelect.unity:895>)
- [Assets/Scenes/CharacterSelect.unity:1914](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/CharacterSelect.unity:1914>)

## 已執行驗證

- 全部25支自訂C#以Roslyn與專案現有Unity managed assemblies編譯，exit=0。
- CharacterSelect、Result各2個Controller的Pose、Tracking、Select、UI Press及UI Press Value都指向既有XRI資產，且InputActionManager確實存在。
- 兩個Scene本地fileID無重複，GameObject Component參考均有效。
- CharacterSelect邏輯比例不變，序列化世界寬約2.4、Z=2；新矩形角落距離小於3世界單位，與原遠裁切1000不再接近。
- 選角索引0/1可點，2/3/4不可點的設定檢查通過。
- 變更檔案git diff --check通過。

**尚未執行**：Unity Editor匯入／Play Mode、重新Build APK、頭顯實測。managed編譯與序列化檢查不能宣稱真機點擊已成功。

## 重新測試

1. Unity完成匯入、確認Console無編譯錯誤，再產出新APK（例如Skyward_6.apk）；舊APK不包含本次修正。
2. 冷啟動MainMenu、按Start，選角出現後稍待初始化。關閉Quest系統選單再測遊戲操作。
3. 正視面板並左右轉頭：面板固定在場景中，轉回來應可完整看到；不應出現影片中的斜線切掉內容。若玩家走離面板／把面板移出視野，並非裁切故障。
4. 左右手分別指向Pigeon、Sparrow，確認射線會隨手移動、按鈕有Hover回饋；以Trigger執行UI Press。三個未開放角色不可選。
5. 選Sparrow按Next，確認Gameplay及頭像正確；重玩，另測獨立Result的Play Again/Main Menu，檢查跨Scene後輸入仍有效。
6. 若仍失敗，回傳新APK名稱、影片與[VRMenuCanvas]紀錄；區分「射線不動」「射線動但無Hover」「Hover正常但無Click」，不要直接歸成同一類手把失效。
