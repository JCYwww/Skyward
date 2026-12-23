# 結算面板不受場景遮擋，以及飛行轉向漸入／漸出

本文件更新第 21 份報告：Pass／Fail 仍為可互動的固定世界空間面板，但現在由結算專用攝影機繪製，不再受建築深度遮擋。

## Pass／Fail 顯示與點擊

上次將 Result 移出 HUD，解除了 HUD 圖層與互動方式的混用；但一般世界空間 Canvas 仍會受到建築遮擋。只關閉射線的物理遮擋，無法改變畫面的深度測試。

這次在 `VRMenuCanvas` 將結算的「顯示」與「互動」分開：

1. `PrepareWorldMenu()` 標記為結算選單，使用第 29 層 `SkywardResultUI`；第 30 層 `SkywardHUD` 繼續只供遊戲 HUD 使用。
2. VR 初始化時建立 `Result Overlay Camera`，複製主要攝影機設定並跟隨其 Transform，只繪製第 29 層。它在主要攝影機後渲染，使用 `CameraClearFlags.Depth` 清除場景深度，因此建築不會遮住結算面板。
3. 主要攝影機排除第 29 層，避免同一面板重複渲染、透明背景重複混色。
4. Result 仍是實際的世界空間 Canvas，固定在結算當下的前方，不跟隨頭部。`Canvas.worldCamera` 保持主要攝影機，供 `TrackedDeviceGraphicRaycaster` 計算座標；顯示專用攝影機不取代輸入攝影機。
5. 同場景的 `XRRayInteractor.raycastMask` 加入第 29 層。XRI 的 UI 射線本身也會檢查圖形圖層，僅調整畫面可見性還不足以確保可點擊。
6. UI 射線維持關閉 2D／3D 物理遮擋；原本按鈕的 UnityEvent 綁定保留。結算時依上版流程隱藏遊戲 HUD。
7. 面板停用時關閉結算攝影機、還原主要攝影機的結算圖層位元與控制器射線遮罩；銷毀時清理攝影機。重新啟用時重新套用。

`Gameplay` 的 Pass 與 Fail 共用這個流程，獨立 `Result` 場景也使用相同入口。非 VR 的桌面顯示保留螢幕 Canvas。

控制器仍以射線命中實際 UI 位置，面板上的按鈕可接收 hover／press。控制器模型與射線不是由結算攝影機重新渲染；是否看得到射線末端及實機點擊回饋，仍需驗收。

## 飛行轉向為什麼生硬

原本 `FlightController.StepFlightPhysics()` 直接將 `rollInput × turnSpeedDegPerSec` 套成角速度。傾斜輸入突然出現或消失，角色就會立刻開始或停止旋轉。Gameplay 的 XR Rig 掛在 `BirdPlayer` 下，因此會連帶影響玩家感受到的視角轉向。

現在先計算目標角速度，再使用 `Mathf.SmoothDamp` 更新目前角速度，最後才交給 `Rigidbody.MoveRotation()`：

- 開始傾斜：角速度逐漸提高。
- 減少傾斜或放手：角速度逐漸降低，最後收斂為零。
- 反向傾斜：平滑切換方向，不會在單一物理更新中直接跳到相反的滿速。
- 落地、停用控制器、停用飛行元件或重新套用鳥種設定：清除平滑歷史，避免下次起飛沿用上一次的轉向速度。

平滑套用在角色的水平轉向；不修改頭盔追蹤的旋轉、不添加頭部延遲，也不額外強制傾斜攝影機。角色 Rigidbody 原本已啟用 Interpolate，這次保留該設定。地面行走轉向沒有套用本次飛行平滑。

### Unity 調整位置

開啟 `Assets/Scenes/Gameplay.unity`，選取 `BirdPlayer > FlightController`：

| 欄位 | 預設 | 作用 |
| --- | --- | --- |
| `Turn Acceleration Time` | 0.3 | 角速度增加時的平滑時間參數 |
| `Turn Deceleration Time` | 0.35 | 角速度降低時的平滑時間參數 |
| `Turn Speed Deg Per Sec` | 沿用既有鳥種設定 | 持續輸入時的目標轉向速度 |

前兩個數字是 `SmoothDamp` 的平滑時間參數，不代表經過該秒數就一定完全到達目標。數值越大越柔和，但轉向反應與停止會更慢；數值越小越直接。放手後會有短暫的減速轉向，這是漸出的效果。修改鳥種的最高轉向速度時，平滑參數仍保留。

## 修改檔案

| 檔案 | 修改內容 |
| --- | --- |
| `Assets/Scripts/UI/VRMenuCanvas.cs` | 結算專用渲染、世界空間點擊攝影機、射線圖層遮罩、啟停與還原 |
| `ProjectSettings/TagManager.asset` | 將原本空白的第 29 層命名為 `SkywardResultUI` |
| `Assets/Scripts/Movement/FlightController.cs` | 轉向角速度平滑、公開參數與重設方法 |
| `Assets/Scripts/Movement/BirdController.cs` | 落地及停用時清除飛行轉向歷史 |
| `Assets/Scenes/Gameplay.unity` | 明確儲存兩個轉向平滑參數 |

三分鐘飽食度／水量設定、雙 Trigger 俯衝、動態地圖與任務完成標示皆保留。

## 驗證與限制

- 全部自訂 C# 以現有 Unity Managed 參考組件編譯通過，無編譯錯誤。
- 靜態檢查圖層編號、結算深度清除攝影機、Canvas 輸入攝影機、射線遮罩加入與還原、場景根物件、按鈕綁定、平滑參數與 Rigidbody Interpolate。
- 實際 `FlightController`、`BirdController` 原始碼搭配 Unity／XR 測試替身，24 項邏輯檢查通過，涵蓋既有俯衝與 Grip 拍翅，以及轉向漸入、漸出、反向、重設、落地與不同物理時間步長。測試替身提供 SmoothDamp 的數值模擬，不是 Unity 真實渲染或物理環境。
- `git diff --check` 通過。本次尚未執行 Unity Play Mode、APK 建置或 VR 真機測試；結算實際顯示、射線命中及舒適度仍待真機驗證。

## 驗收清單

| 操作 | 預期結果／異常檢查 |
| --- | --- |
| 靠近建築後觸發 Pass；另一局在建築旁觸發 Fail | 兩種面板都完整可見，不被場景切掉。查看執行階段是否建立 `Result Overlay Camera`，面板是否在第 29 層 |
| 用左右控制器分別瞄準按鈕、按下選取鍵 | hover／點擊有效，重新開始能載入新局。查看射線遮罩是否包含第 29 層、Canvas World Camera 是否為主攝影機、TrackedDeviceGraphicRaycaster 是否存在 |
| 結算時轉頭、移動頭部 | 面板維持固定世界位置，頭部追蹤即時，沒有跟著視角黏住 |
| 結算後重新開始、回到其他場景 | 沒有殘留的結算攝影機或舊畫面，控制器仍能操作新場景 |
| 空中按住雙 Grip，從水平逐漸傾斜手把 | 轉向平滑加速，不突然切到滿速 |
| 持續傾斜後回正，或放開 Grip 且不推轉向搖桿 | 角速度逐漸降低，最後停止；不是立刻停住 |
| 持續向右後改為向左 | 轉向連續地切換方向，不瞬間翻轉角速度 |
| 轉向中落地，重新起飛 | 沒有殘留轉向；地面操控與原本一致 |
| 在轉向時進入雙 Trigger 俯衝，再放開 Trigger | 俯衝與轉向平滑可同時運作，放開恢復滑翔 |
| 分別選 Pigeon、Sparrow 重複測試 | 保留原本鳥種的速度差異，兩種都具有漸入／漸出效果 |

若停止轉向後仍持續滿速，先確認另一側搖桿或鍵盤 J／L 是否仍在提供輸入；平滑不會覆蓋仍然存在的轉向命令。
