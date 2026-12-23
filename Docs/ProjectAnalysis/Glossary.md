# 重要名詞與 Unity／C# 術語

| 名詞 | 初學者說明與本專案例子 |
|---|---|
| GameObject（遊戲物件） | 場景中的容器；BirdPlayer 本身不是程式類別，而是掛了多個 Component 的物件 |
| Component（元件） | 提供一種資料或行為；Rigidbody 管物理，SurvivalManager 管生存數值 |
| Script / Class | .cs 是原始碼檔案，class 宣告型別；同一類別可以有多個元件實例 |
| MonoBehaviour | 可掛在 GameObject 上並接受 Unity 生命週期回呼的類別基底 |
| ScriptableObject | 獨立資產型別；BirdSpeciesData 以 PigeonData.asset 保存共用設定，不掛在玩家身上 |
| Scene（場景） | GameObject 階層與環境設定的集合；MainMenu 是目前建置入口，Gameplay 為主要玩法Scene |
| Prefab（預製物） | 可重複建立的物件模板；FoodSpawner 由食物.prefab 生成實例 |
| Prefab Instance / Override | 場景中的模板實例及其覆寫值；場景可覆寫模板數值，應核對目前 Scene 的實際值 |
| Inspector | 編輯元件序列化值與物件參考的視窗；可能覆蓋程式的欄位初始值 |
| 序列化 | 把資料寫入 Scene/Prefab/.asset，使 Unity 下次載入可還原 |
| YAML | Unity 文字序列化的檔案格式；用來追查掛載與欄位，這次只讀不改 |
| .meta / GUID | .meta 保存資產識別 GUID；場景引用腳本／Prefab 不靠檔名，而靠 GUID |
| fileID | 指向某個序列化檔案內的物件或子資產；須搭配 GUID 或所在檔案理解 |
| stripped 物件 | 場景只記錄它對原 Prefab 子物件的對應；真正內容要回到 Prefab 解析 |
| Transform / localPosition | 位置旋轉縮放元件；localPosition 相對父層，position 是世界空間 |
| XR / VR / OpenXR | XR 是延展實境統稱，VR 是虛擬實境；OpenXR 提供裝置／執行環境介面，本專案透過套件使用 |
| XR Origin / XR Rig | 組合 Camera 與左右控制器追蹤的階層；在本專案位於 BirdPlayer 下 |
| Input Action / Reference | 將裝置控制映射成操作；Reference 指向共用子資產，不能只看內嵌 m_Action 名稱判斷選到哪個 |
| Dead Zone（死區） | 忽略太小的輸入；thumbstickDeadZone 避免搖桿微小漂移造成移動 |
| Rigidbody（剛體） | 物理移動元件；本專案由衝量與直接速度更新控制 |
| Collider / Trigger | Collider 是碰撞形狀；Trigger 不做實體阻擋，用進入／離開事件通知，例如食物 |
| CharacterController | 專用角色碰撞與移動元件；XR Rig 保留它，不等同父物件 Rigidbody |
| Raycast（射線檢測） | 從原點往某方向查碰撞；CheckGround 向下查地面 |
| LayerMask | 指定哪些碰撞圖層會被射線考慮；目前地面偵測用全部圖層 |
| Vector2 / Vector3 | 二維／三維向量；搖桿是 Vector2，位置與速度是 Vector3 |
| Normalize / magnitude | 正規化保留方向讓長度成 1；magnitude 是長度，用於速度上限或斜向移動限制 |
| Quaternion / Yaw / Roll | Quaternion 表示旋轉；Yaw 是左右偏航，Roll 是滾轉。本專案 RollInput 名稱來自雙手高低差，但最終控制 Yaw，不是直接讓剛體側傾 |
| Impulse（衝量） | 瞬間施加的推動量；ApplyFlapImpulse 用 AddForce(ForceMode.Impulse) |
| Lerp（線性內插） | 由目前值朝目標靠近；每步使用 rate×fixedDeltaTime，形成平滑變化，不等同固定秒數到達目標 |
| Awake / OnEnable / Start | 分別用於建立參考、啟用／訂閱、初次開始；不同物件的相對順序須另有保證才能依賴 |
| Update / FixedUpdate | Update 隨畫面更新，FixedUpdate 隨物理步長更新；旗標保存瞬間按下避免物理步漏掉輸入 |
| deltaTime / fixedDeltaTime | 前者為畫面更新時間差，後者為物理步長；用秒作時間基準 |
| OnDisable / OnDestroy | 停用與銷毀時的回呼；本專案 OnDisable 停 Coroutine 或解除事件，沒有自訂 OnDestroy |
| Field / Variable / Property | Field 是類別欄位，Variable 泛指變數；Property 是可控制讀寫的介面，例如 CurrentHunger 只提供讀取 |
| public / private / readonly | public 允許外部存取，private 限本類別；readonly 清單參考不能換，但仍可改清單內容 |
| [SerializeField] / [Header] / [Min] | 控制 Inspector 序列化與顯示；Min 不是完整的執行期防護，Header 不改遊戲邏輯 |
| [RequireComponent] | 宣告同 GameObject 需要其他元件；BirdEat 需要 SurvivalManager，不代表任何情況都可省略 null 與配置檢查 |
| GetComponent / TryGetComponent | 從物件取得某型別元件；Try 版本用 bool 表示成功並透過 out 回傳結果 |
| GetComponentInParent | 往自己與父階層找元件；MissionTrigger 用它辨識玩家 |
| FindFirstObjectByType | 在已載入的可搜尋物件找一個類型；不保證是特定玩家，也不是 Singleton |
| event / Action / Delegate | Delegate 是可保存方法的型別；Action 表示無回傳值的方法型別；event 控制外部只能訂閱／解除。Food 事件同步呼叫 MissionManager |
| UnityEvent | 可在 Inspector 綁定的事件類型；自訂核心程式使用 C# event，兩者不可混用判讀 |
| += / -= | 對事件分別表示訂閱與解除；通常在 OnEnable/OnDisable 對稱處理 |
| ?. / => / out | ?. 在非 null 時才存取，=> 可簡寫 Property 或方法；out 是方法額外輸出參數，TryConsumeFlap 用它傳強度 |
| Coroutine / IEnumerator / yield | 將方法切成可等待後繼續的片段；不是另開執行緒。Food 等 8 秒後恢復元件 |
| WaitForSeconds | 等待受 Time.timeScale 影響的遊戲秒數；暫停時間也影響此等待 |
| Instantiate / Destroy | 生成物件實例／安排銷毀；Renderer.enabled=false 只隱藏，不等於 Destroy |
| null / NullReferenceException | 參考不存在／存取空參考的例外。?. 可避免某次空呼叫，但不保證遊戲功能已接妥 |
| Singleton / static | 常見的單一存取實例／類別共用資料；目前沒有自訂 Singleton；GameStartMenu.hasStarted 是 static 欄位 |
| Coupling（耦合） | 一個元件改動會牽動其他元件的程度；任務層又補飽食度就是責任交疊的例子 |
| State（狀態） | 程式目前所處情況；isAlive、isGameEnded、_isAirborne 各自獨立，沒有全域狀態自動同步 |
| asmdef / Assembly-CSharp | asmdef 決定程式編入哪個組件；自訂程式沒有 asmdef，使用預設 Assembly-CSharp |
| Render Pipeline / Built-in | 決定畫面渲染流程；目前無 SRP Asset，使用 Built-in，不是 URP/HDRP |
| Manifest / Lock | manifest 宣告相依套件，packages-lock 記錄解析版本與相依深度；安裝不等於遊戲已使用某項能力 |
| 靜態分析 / 執行驗證 | 前者只從檔案推理；後者實際編譯、Play Mode 或真機觀察。這次只做前者 |

名詞的具體實作、原始路徑與行號請由 [Script 索引](04_Script_Reference.md) 或 [場景說明](06_Scenes_and_Prefabs.md) 進入；本表用於讀文件時快速查詢。


新增重點：PlayerPrefs保存少量持久化鍵值，不能當成完整SaveGame；Overlay是同Scene中的結算面板，與LoadScene到Result不同；static旗標可跨Scene保留，但不等於跨應用重新啟動仍保存。
