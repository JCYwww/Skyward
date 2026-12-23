# Gameplay 音效接入

## 使用與音量

開啟 `Assets/Scenes/Gameplay.unity`，選取 `BirdPlayer`，在新增的 `PlayerAudio` 元件調整：

| 欄位 | 預設 | 用途 |
| --- | --- | --- |
| Master Volume | 1 | 全部遊戲動作音效的總音量 |
| Flap Volume | 0.7 | 拍翅 |
| Eat Volume | 0.8 | 進食 |
| Drink Volume | 0.8 | 喝水 |
| Hit Building Volume | 0.8 | 撞建築 |
| Land Volume | 0.7 | 落地 |
| Wind Volume | 0.35 | 空中風聲 |

所有音量範圍皆為 0–1。設為 0 可靜音，Play Mode 調整可即時預聽；要保留設定，離開 Play Mode 後再於 Inspector 設定並儲存場景。

## 播放規則

- `flap_wings_1.wav`、`flap_wings_2.wav`、`flap_wings_3.wav`：每次實際施加拍翅推力時，隨機選一個播放。隨機選取可能連續抽到同一個；按住 Grip 而未成功拍翅不會播放。PC Space 測試拍翅同樣會觸發。
- `eat.mp3`：接到 `BirdEat.OnFoodEaten`，成功吃到一個食物播一次；鳥種任務計數倍率不會增加播放次數。
- `drink.mp3`：成功執行 `TryDrinkTargetWater()`、補充水量並進入冷卻後，透過 `OnWaterDrunk` 播放一次。距離不符、沒有水源或冷卻中不播放；水量已滿但仍符合既有喝水條件時，也會播放。
- `hit_building.wav`：玩家 `OnCollisionEnter` 碰到具有 `BuildingDamage` 的建築碰撞體時播放。與扣血速度門檻分開，輕碰也可發聲；持續貼牆沒有新的碰撞進入事件時不重播。離開再碰撞會再播。不同碰撞體各自觸發進入時可能各播一次。
- `land.mp3`：飛行狀態轉為地面狀態時播一次。開局已在地上、持續站立、停用控制器結算，不會因此誤播。
- `wind.mp3`：進入飛行狀態開始 loop，持續飛行不重新啟播；落地、停用玩法控制器或音效元件時停止。再次起飛會重新播放。

風聲使用獨立 AudioSource，避免被拍翅、進食等短音效中斷。短音效使用 PlayOneShot，能彼此重疊。兩個 AudioSource 在執行時建立，使用 2D 音效，不新增 AudioListener，也不修改系統音量。

## 修改檔案

- 新增 `Assets/Scripts/Gameplay/PlayerAudio.cs` 與 `.meta`：音檔、音量、事件訂閱、碰撞音效及風聲循環。
- 修改 `Assets/Scripts/Gameplay/Survival/BirdEat.cs`：成功喝水時發布 `OnWaterDrunk`，音效元件訂閱及取消訂閱。
- 修改 `Assets/Scripts/Movement/BirdController.cs`：提供 `OnFlapped`、`OnLanded`、`OnAirborneChanged`、`IsAirborne`，發布實際動作／狀態轉換事件。
- 修改 `Assets/Scenes/Gameplay.unity`：在 BirdPlayer 掛上 PlayerAudio，綁定八個音檔與七個音量設定。
- 為指定八個新音檔建立 AudioImporter `.meta`，使用唯一 GUID 與預載設定，確保場景參考可以隨版本一起保留。

原有音訊檔案內容沒有修改。`door_open.ogg`、`door_close.ogg`、`lever_move.wav` 未接入本次功能。

## 驗證

- 全部自訂 C# 透過現有 Unity Managed 參考組件編譯通過。
- 場景靜態檢查確認音效元件、八個非空音檔與 GUID、七個音量欄位有效，沒有重複 fileID。
- 使用實際飛行控制原始碼與 Unity／XR 測試替身，29 項邏輯檢查通過，其中新增五項音效事件檢查：空中進入僅一次、落地僅一次、成功拍翅事件、停用停止空中狀態且不誤報落地、開局站地不誤報落地。
- 測試替身不播放真實音訊。本次未執行 Unity Play Mode、APK 建置或 VR 真機聆聽測試。

## 聆聽驗收清單

1. 選 Pigeon 或 Sparrow 進 Gameplay，開局站立應無風聲、無落地聲。
2. 連續成功拍翅：每下聽到一個隨機拍翅音，不因持續握住 Grip 重播。
3. 空中滑翔及俯衝：風聲持續循環，拍翅音不打斷風聲。
4. 落地並站立數秒：落地音只播一次，風聲停止；再次起飛風聲恢復。
5. 成功吃一個食物：進食音一次；按互動鍵但未吃到食物時無進食音。
6. 撞建築：碰撞進入時發聲，持續貼牆不每幀播放；測試包含造成死亡的碰撞。
7. 結算或重新開始：風聲不殘留，新局不重複建立額外的風聲播放。
8. 調整各音量及 Master Volume：確認個別音效與總音量可控制；特別聆聽風聲循環接點與 VR 頭盔的音量平衡。

無聲時先查 PlayerAudio 音檔欄位、Master／個別音量、Unity Game 視窗 Mute Audio、AudioListener 及頭盔輸出。拍翅音只依成功拍翅事件播放；碰撞聲只辨識具有 BuildingDamage 的碰撞物件。

## 喝水音效追加驗收

靠近水源並成功喝水，應聽到一次 drink.mp3；冷卻中再次按鍵、遠離水源按鍵都不應發聲。在 BirdPlayer > PlayerAudio 調整 Drink Volume，確認只影響喝水音效，Master Volume 仍能控制所有音效。
