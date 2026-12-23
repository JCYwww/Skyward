# 食物位置光圈

## 行為

每顆可食用的Food在自身位置顯示金黃色水平光圈，半徑與透明度緩慢脈動。使用世界單位並補償物件縮放，適用Seed與Earthworm及動態Instantiate的食物；Scene預放的Food也會自動建立。

TryConsume立即關閉提示，食物隱藏等待期間不顯示；RespawnRoutine恢復食物後重新顯示。停用／銷毀食物也會隱藏／移除光圈。不為空的生成點持續顯示假提示，不改數量、位置、點數或回復量。光圈不含Collider，不影響進食範圍或玩家碰撞。

光圈是不受燈光影響的加色亮環，不是會照亮周圍建築的即時Light，也不額外引入Bloom。保留正常世界深度遮擋，並非穿牆透視提示。

## Unity調整

Project選Assets/Food/食物.prefab或EarthWarm_10.prefab，在Food元件的「食物位置光圈（世界單位）」調整：

| 欄位 | 預設 | 意義 |
|---|---|---|
| Show Location Halo | true | 開啟位置提示 |
| Halo Radius | 0.65 | 世界半徑，不隨模型尺寸縮小 |
| Halo Width | 0.05 | 環線寬度 |
| Halo Height | 0.08 | 食物位置上方偏移，減少與地面重疊 |
| Halo Color | 金黃色、alpha0.85 | 顏色與可見亮度，降低alpha會更淡 |
| Halo Pulse Speed | 0.8 | 每遊戲秒脈動次數，0為固定顯示 |

這些設定在Food.Awake建立光圈時套用；請停止Play後調整Prefab並儲存，再重新Play／Build，不是直接改執行期產生的LineRenderer。

## 檔案

- Assets/Scripts/Gameplay/Food/Food.cs：可調參數與可用狀態同步。
- Assets/Scripts/Gameplay/Food/FoodHalo.cs：64段世界座標環線、脈動與縮放補償；共用材質、重用頂點陣列。
- Assets/Resources/FoodHalo.mat與Assets/Shaders/FoodHalo.shader：明確材質／Shader資產參考，Resources載入避免只靠Shader.Find而被Build剔除。Shader包含XR立體顯示巨集。
- 兩個食物Prefab：明確保存光圈預設值。新增資產皆附.meta。

## 驗證

28支自訂C#引用既有Unity managed assemblies進行Roslyn編譯通過；材質到Shader的GUID、Resources位置、食物隱藏／恢復呼叫與Prefab欄位檢查通過。沒有啟動Unity做Shader編譯或VR渲染測試，因此仍需下列實機驗收。

1. 重新Build新APK，等FoodSpawner生成：每顆可吃食物均有金色光圈，Seed／Earthworm的環大小相近。
2. 吃一顆：光圈立即消失，8秒後與同顆食物一起出現；連按不能留下多個環。
3. 由上方、斜側與雙眼觀察，確認不呈粉紅色、沒有單眼缺失；站在建築背面時仍可被正常牆面遮住。
4. 食物停用或Destroy後不得留下孤立光圈，重玩不累積額外提示物件。
5. 若沒看見，查Food.Show Location Halo、IsAvailable、FoodHalo材質是否成功匯入、Console第一個Shader錯誤，以及生成點是否埋在地形下；不要只增加亮度掩蓋位置問題。
