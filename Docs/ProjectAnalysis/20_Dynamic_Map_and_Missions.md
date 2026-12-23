# 動態小地圖與任務完成刪除線

本文件取代第 18 份報告中「小地圖僅有靜態標記」的現況描述。先前的 HUD 距離、頂層顯示與食物光圈功能仍保留。

## 這次改了什麼

原本 `Gameplay` 的 `map` 使用 `CityMap.png` 與固定位置的圖示，沒有任何追蹤位置的程式。任務面板三行文字也沒有訂閱任務完成事件。

現在小地圖顯示固定北向的城市俯視圖，搭配逐幀更新的位置標記；三項任務分別依實際完成條件加上刪除線。

| 修改檔案 | 用途 |
| --- | --- |
| `Assets/Scripts/UI/DynamicMinimap.cs`（新增） | 城市俯視背景、座標投影、食物追蹤與標記池、資源釋放 |
| `Assets/Scripts/UI/MinimapMarkerGraphic.cs`（新增） | 使用 UI 網格繪製三角形、圓點與菱形，無需額外貼圖 |
| `Assets/Scripts/UI/MissionPanelUI.cs`（新增） | 訂閱任務狀態，切換 TMP 的 `FontStyles.Strikethrough` |
| `Assets/Scripts/Gameplay/Mission/MissionManager.cs` | 提供三項任務的獨立完成狀態、記錄碰撞傷害、發布狀態變更事件 |
| `Assets/Scripts/Gameplay/Survival/SurvivalManager.cs` | 扣血時發布 `OnDamageTaken`，包含實際傷害與原因 |
| `Assets/Scenes/Gameplay.unity` | 掛載新元件並綁定玩家、終點、生成點、三行任務文字；校正小地圖矩形方向 |

新 Script 各自附有 `.meta`，場景使用對應 GUID 綁定。沒有變更第三方套件。

## 小地圖如何運作

| 標記 | 意義 | 更新方式 |
| --- | --- | --- |
| 藍色三角形 | `BirdPlayer` | 每幀更新位置，依角色朝向旋轉；單純轉頭不會改變角色朝向 |
| 黃色圓點 | 場景中可食用的 `Food` | 每幀更新已知食物的位置及可用狀態；每 0.5 秒尋找新增的食物 |
| 綠色菱形 | 實際終點 `MissionTrigger` | 每幀更新位置；終點停用或銷毀時隱藏 |

地圖上方有 Player／Food／Goal 圖例。北向為世界座標 `+Z`，右方為 `+X`。地圖維持固定總覽，不跟著頭盔旋轉或以玩家為中心捲動。

背景不是舊圖片：`DynamicMinimap.Start()` 建立一台停用自動渲染、沒有立體輸出的正交攝影機，用目前場景拍攝一次城市俯視圖。之後只更新 UI 標記，不持續渲染額外攝影機。拍攝時暫時排除玩家與現有食物的 Renderer，避免它們留在背景中變成假標記；並在 `finally` 還原 Renderer。

地圖範圍依玩家開局位置、終點、八個食物生成點與當時場景內食物計算，再加上 `World Padding`。範圍外的物件標記會停在邊緣，因此邊緣標記不代表精確距離。超出原範圍後地圖不會自動擴張。背景只拍攝一次，之後移動的建築或環境物件不會反映在背景中。

背景與標記使用同一台攝影機的投影，避免另外猜測 `CityMap.png` 與世界座標之間的比例。原本的固定食物、終點、Goal 標籤與 Crosshair 在執行時停用，避免假位置與動態標記重疊。

食物被吃掉後 `IsAvailable` 變成 `false`，黃點會在下一次標記更新時消失；同一食物重生後重新顯示。生成新物件最多約 0.5 秒後加入。被銷毀的物件會移出追蹤，標記回收供下一個食物使用。

場景退出時釋放 RenderTexture 與地圖攝影機。HUD 收合後地圖停止更新，重新展開時恢復追蹤。

### Unity 調整位置

開啟 `Assets/Scenes/Gameplay.unity`，選取 `HUD Canvas` 下的 `map`，查看 `DynamicMinimap`：

- `Player`：已綁定 `BirdPlayer` 的 Transform。
- `Goal`：已綁定 `終點` 上的 `MissionTrigger`，其 `isGoalZone` 為 `true`。
- `Overview Anchors`：已綁定八個生成點；新增遠處生成點時，也要加入這個陣列。
- `World Padding`：預設 20，增加可擴大地圖涵蓋區域，但圖示與建築相對變小。
- `Texture Resolution`：預設 512；影響開局俯視背景清晰度與記憶體用量。
- `Food Discovery Interval`：預設 0.5 秒；影響新生成食物加入標記的延遲，不影響玩家更新速度。

地圖位置與顯示大小仍由 `map` 的 RectTransform 調整。上述背景範圍與解析度在初始化時套用，修改後需重新進入 Play Mode。

## 三項任務的完成規則

| 任務文字 | 完成條件 | 刪除線出現時機 |
| --- | --- | --- |
| `Mission 1: Find Food` | `CurrentFoodCount >= TargetFoodCount` | 達到收集目標當下 |
| `Mission 2: Avoid Buildings` | 已抵達終點，且本局未受到建築碰撞傷害 | 無碰撞傷害地抵達終點時 |
| `Mission 3: Reach Habitat` | `CompleteAtGoal()` 實際被呼叫 | 終點成功接受玩家時 |

`Avoid Buildings` 原本只有文字，沒有獨立判定。這次採用「沒有受到建築碰撞傷害並抵達終點」的規則：尚未抵達前保持未完成；已受碰撞傷害則本局保持未完成。既有 `BuildingDamage` 使用 `DamageHealth(..., "Collision")`；低於扣血速度門檻的擦碰不計入。飢餓與缺水傷害不計入建築碰撞。

這項紀錄沒有新增「碰撞一次就直接判負」的規則，也沒有改動原本星數算法。即使第二項未完成，玩家仍依原本終點／生命值規則結算。

目前終點仍要求先達成食物收集條件。提前碰到終點不會劃掉第三項。食物計數沿用鳥種倍率，應以 `CurrentFoodCount` 判讀，不一定要吃到三個實體物件。

`MissionPanelUI` 掛在 `HUD Canvas`，參考三個現有 TMP 文字元件，使用字型旗標加上刪除線，保留文字及其他字型樣式。訂閱 `OnTaskStatusChanged` 後更新，不需要每幀輪詢任務文字。元件重新啟用時也會讀取最新狀態；場景重新載入後恢復新一局進度。

```mermaid
flowchart LR
    Player[BirdPlayer Transform] -->|位置與朝向| Map[DynamicMinimap]
    Food[Food.IsAvailable / Transform] -->|位置與可用狀態| Map
    Goal[終點 MissionTrigger] -->|位置| Map
    Eat[BirdEat.OnFoodEaten] -->|食物任務點數| Mission[MissionManager]
    Damage[BuildingDamage] -->|DamageHealth| Survival[SurvivalManager]
    Survival -->|OnDamageTaken / Collision| Mission
    Goal -->|CompleteAtGoal| Mission
    Mission -->|OnTaskStatusChanged| Panel[MissionPanelUI]
    Panel -->|FontStyles.Strikethrough| Text[三行任務文字]
```

## 驗證結果與限制

- 使用專案現有建置的 116 個 Managed 參考組件，透過 Roslyn 編譯全部 31 支自訂 Script：0 個編譯錯誤。仍有 Inspector 序列化欄位的 CS0649 警告；新元件的場景參考另行檢查。
- 場景 YAML 靜態檢查：新元件的 GameObject／Component、玩家、真正終點、生成點、任務文字及 Script GUID 參考均有效，沒有重複 fileID。
- 使用實際 `MissionManager`、`SurvivalManager`、`MissionPanelUI` 原始碼，搭配 Unity／TMP 測試替身執行 13 項邏輯檢查，全部通過：初始狀態、未達標、達標、保留字型、無碰撞抵達、既有結算、碰撞後抵達、飢餓缺水排除、失敗結算、新局重置、停用取消訂閱及重新啟用同步等。
- 測試替身不會執行 Unity 的渲染、物理或真實場景生命週期，不能視為 Play Mode 或 VR 測試通過。本次尚未執行 Unity Play Mode、Android 建置或 VR 真機測試。

## Play Mode 與 VR 驗收

| 步驟 | 操作 | 預期結果／異常檢查 |
| --- | --- | --- |
| 1 | 由 MainMenu 選角並進入 Gameplay | 小地圖有城市俯視背景、藍色玩家三角形、綠色終點及已生成的黃點。空白時查 Console 與 `DynamicMinimap` 參考 |
| 2 | 向兩個不同方向移動，再轉向；原地轉頭 | 玩家圖示與城市位置對齊，角色轉向時圖示旋轉。只有頭部轉動時地圖仍固定北向 |
| 3 | 等待 FoodSpawner 持續生成食物 | 新物件約 0.5 秒內加入黃點，不會固定顯示所有生成點。重疊生成的食物可能重疊為一個黃點 |
| 4 | 沿黃點找到並吃掉食物，停留等候重生 | 被吃食物的黃點立即隨更新隱藏，預設約 8 秒重生後恢復。查 `Food.IsAvailable` 與實體是否真被吃到 |
| 5 | 開關 HUD，隱藏時繼續移動與吃食物，再打開 | 地圖恢復正確位置，任務文字反映目前進度，沒有多出第二組標記 |
| 6 | 食物未達標時進入終點 | 第三項不劃線，也不完成本局。查終點 `Require Food Goal Before Finish` |
| 7 | 收集達到目標點數 | 只有第一項立即劃線。查 `MissionManager.CurrentFoodCount`、`TargetFoodCount` 與鳥種倍率 |
| 8 | 重新開始，無建築碰撞傷害地完成收集並抵達終點 | 三項都劃線；第二與第三項在抵達時完成。結算面板可能蓋住任務面板，可在 Inspector 查看 TMP 的 Font Style |
| 9 | 另一局受到建築碰撞傷害後，存活並完成收集、抵達終點 | 第一與第三項劃線，第二項不劃線。若碰撞直接死亡，可在 Play Mode 暫時提高生命值或降低建築傷害以測試；離開 Play Mode 不保留測試參數 |
| 10 | 用飢餓或缺水扣血，但避免建築碰撞，再抵達終點 | 第二項仍可完成；查扣血原因是否為 `Starved`／`Dehydrated` |
| 11 | 失敗結算後重新開始，再回主選單進入新局 | 未完成任務不會被結算誤劃線；新局沒有上局的線與標記物件 |
| 12 | 在 VR 重複步驟 1–9，並靠近牆壁、移動頭部 | 地圖與任務仍隨 HUD 正常顯示；觀察開局俯視快照耗時與圖示清晰度，必要時降低解析度或調整 HUD 大小 |

若未劃線，檢查 `HUD Canvas > MissionPanelUI` 的三個文字參考與 `MissionManager`。若未生成標記，檢查場景中的 `Food` 元件是否啟用，而不是僅有模型或未被生成的 Prefab。
