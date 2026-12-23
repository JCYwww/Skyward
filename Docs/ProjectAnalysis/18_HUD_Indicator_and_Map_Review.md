# HUD調整、遮擋、食物數量、飛行指標與小地圖檢查

## 1. 在Unity調整HUD距離

開Assets/Scenes/Gameplay.unity，在Hierarchy搜尋並選取 **HUD Canvas**，Inspector展開 **HUDToggleController → VR HUD 距離與大小（世界單位）**：

- **Hud Distance**：目前預設1.2，之前是程式固定2。數字越小越靠近，建議先試1.0～1.2。
- **Hud World Width**：預設1.8；固定距離時增加寬度會讓文字變大，太大則邊角可能移出視野。先調距離，再視需要調寬度。
- 參數可於Play中調整觀察，但退出Play會還原；要保存在APK，需停止Play後設定並儲存Scene，再Build。
- XR啟用後會依參數重新定位，因此不要只手動拖HUD RectTransform的Z；父層XR尺度有補償。世界單位不宜直接當成個人配戴的實際焦距保證。

桌面未啟用XR仍保留原Screen Space顯示，所以頭盔距離參數主要需用XR預覽／真機確認。

## 2. 建築遮住HUD

原先HUD只是一般World Space幾何，與城市使用同一攝影機的深度測試，所以站在牆邊可能被擋住。現在保留Built-in Pipeline，使用獨立HUD Overlay Camera：

- 專用SkywardHUD圖層（30），主攝影機不畫此層。
- HUD攝影機跟隨主攝影機，深度排序較高，清除Depth後僅繪製HUD圖層；開啟雙眼，關閉遮蔽剔除。
- 血條、頭像、文字、小地圖與飛行指標都在HUD層；不用逐一替換Image／TMP的材質，保留UI Mask。
- 動態新增的HUD子物件也會分到此層。完整選單仍固定場景、Gameplay HUD跟隨頭部。

這是渲染上的頂層，不會改變建築碰撞或讓玩家穿牆。仍須在目標頭顯確認雙眼相同、無重影、原城市畫面不被第二攝影機清掉。

## 3. 食物不是只生成一個

目前Gameplay的 **FoodSpawn → FoodSpawner**：

| 欄位 | 現有設定／含義 |
|---|---|
| Food Prefabs | Seed與Earthworm兩種模板 |
| Spawn Points | 8個點，不等於每點都會各有一顆 |
| Max Active Foods | 5；追蹤本生成器尚未銷毀的物件，包含暫時隱藏等待重現的食物 |
| Spawn Interval | 4秒；每輪只新增一顆，不是開場一次生5顆 |
| Use Random Offset / Random Radius | 啟用，點位周圍XZ半徑1.5 |

無其他干擾、無銷毀時，大致在0、4、8、12、16秒達5顆。隨機點可能重複，食物可能在不同街區，Prefab尺寸也小，因此從當前視野只看到一顆不能證明總數只有一顆。吃掉後先隱藏8秒再回來，隱藏期間仍占上限。

若想增加數量，可在Inspector將Max Active Foods改8或10、Spawn Interval改2；這只是調整建議，**本次沒有擅自改動遊戲平衡或生成上限**。驗證時觀察Hierarchy的動態食物實例，不把預放食物算成生成器數量，也不只看視野或靜態小地圖。

## 4. 飛行方向提示

參考附圖加入半透明白色人字形指標，HUD啟動時自動建立 **Flight Direction Chevron**，不需要額外圖片。

- 優先以BirdPlayer.Rigidbody.velocity代表實際運動方向；速度低於0.2時改用鳥本體forward，避免靜止時方向抖動。
- 將方向投影到目前Camera視野。頭朝旁邊看時，標記相對移動，顯示飛行與視線的差異；不強制把飛行方向改成Camera朝向。
- 目標超出視野時限制在HUD邊緣；在視線後方時以側邊轉向箭頭表示，不繪製鏡像的後方投影。
- 指標不接收UI Raycast，避免擋住飲食或選單操作；也會由HUD頂層攝影機顯示。

新增FlightDirectionIndicator.cs、FlightChevronGraphic.cs及對應.meta，HUDToggleController負責啟動。

## 5. 小地圖為什麼不動

目前map是UGUI Image；子物件包含食物標記點、終點及Crosshair，但只掛RectTransform、Image／TMP等顯示元件。自訂程式中沒有Minimap更新器，也沒有將玩家世界XZ、旋轉或生成食物位置換算成地圖座標的呼叫鏈。

結論是**目前原本只有靜態排版，沒有動態位置設定**，不是已設定的追蹤功能因某個開關壞掉。此次照需求完成檢查，沒有假造一套未校準的地圖追蹤。若要後續實作，需先確定地圖圖片對應世界的邊界／旋轉（現有map本身旋轉90度）、玩家標記與實際食物標記；不能直接把世界座標當UI像素。靜態食物點也不能拿來證明當局真的有食物。

## 來源

- [Assets/Scripts/UI/HUDToggleController.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDToggleController.cs:26>)
- [Assets/Scripts/UI/VRMenuCanvas.cs:75](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/VRMenuCanvas.cs:75>)
- [Assets/Scripts/UI/FlightDirectionIndicator.cs:25](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/FlightDirectionIndicator.cs:25>)
- [Assets/Scripts/Gameplay/Food/FoodSpawner.cs:32](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/FoodSpawner.cs:32>)
- [Assets/Scenes/Gameplay.unity:57789](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:57789>)
- [Assets/Scenes/Gameplay.unity:56533](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:56533>)

## 驗證與重新Build

已完成27支自訂C#的managed assembly編譯（exit=0）、HUD圖層／攝影機遮罩檢查與父層scale=0.1/1/2的距離／寬度補償檢查，修正檔案diff whitespace檢查通過。這些不等於Unity Editor渲染、Android Build或VR硬體驗證，本次未生成APK。

重新Build後，依序測：HUD距離參數有效→貼近牆及降落仍顯示→左右眼無重影→轉頭時飛行標記反映方向差→等待20秒核對最多5個生成物。留意HUD頂層只應畫UI，不能把城市也畫第二次。小地圖圖標仍為靜態，這是已確認未實作的功能。
