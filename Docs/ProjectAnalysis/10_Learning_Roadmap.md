# 初學者專案閱讀路線

目標是先把「場景設定如何讓程式運作」看懂，再追資料與方法呼叫。以下練習是未來建議，這次沒有執行任何修改；實作時先用版本控制另開分支或複製測試場景，不直接覆寫目前入口。

## 第 1 階段：先認識場景與元件

**目標**：分清 GameObject、Component、Prefab 與 .asset；知道程式必須掛載或被呼叫才會運作。

**閱讀**：[01](01_Project_Overview.md)、[02](02_Folder_Structure.md)、[06](06_Scenes_and_Prefabs.md)，再在 Unity 開 `Assets/Scenes/SampleScene.unity`。先找 EventSystem 底下 BirdPlayer、MissionManager、FoodSpawn；再展開 XR Origin 與 Main Camera。

**觀察練習**：逐一比對 BirdPlayer 的 6 個自訂元件、食物的 Trigger、MissionManager 的兩個參考。特別記下 C# 預設與 Inspector 不同之處。CityMap 目前是空場景，不適合作為第一個可玩範例；XR DemoScene 可稍後學套件用法，TMP 範例最後按需求看。

**需要概念**：Transform 父子階層、localPosition/world position、scale、Component、Inspector、序列化、Prefab Instance 與 override。

## 第 2 階段：先讀最小的資料與行為

**目標**：理解欄位如何透過 Property 提供資料，以及碰撞如何觸發方法。

**閱讀順序**：[Food](Scripts/Food.md) → [BirdSpeciesData](Scripts/BirdSpeciesData.md) → [SurvivalManager](Scripts/SurvivalManager.md) → [BirdEat](Scripts/BirdEat.md)。先理解食物提供資料，生存元件保存飽食度，進食元件負責把兩者連起來。

**追蹤練習**：用紙筆算一次 currentHunger=50 吃 Seed 的結果，寫出 50→70→90，並找出為什麼不是 70。接著算 currentHunger=90 為何最後只到 100。若之後建立測試場景，可試改食物回復量或 respawnDelay；注意 MissionManager 額外補 20 的現況，避免誤讀結果。

**需要語法**：class、MonoBehaviour/ScriptableObject、public/private、float/int/bool/string、[SerializeField]、Property、=>、if/return、Mathf.Min/Max/Clamp、物件參考與 null、?.。

## 第 3 階段：讀事件、任務與資料流

**目標**：看懂「發訊號」與「接訊號」如何跨元件工作。

**閱讀順序**：[MissionManager](Scripts/MissionManager.md) → [05](05_Script_Dependencies.md) → [08](08_Data_Flow.md) → [MissionTrigger](Scripts/MissionTrigger.md)。

**追蹤練習**：從 OnFoodEaten?.Invoke 找到 OnEnable 的 += 與 HandleFoodEaten，確認 OnDisable 的 -=。畫出最後一顆食物如何導致 OnMissionCompleted，再 EndGame。說出任務結束後為什麼仍能飛、為何 visitedZoneCount 不會自動完成食物任務。

**適合後續修改**：在測試場景調 targetFoodCount、useTimeLimit、timeLimitSeconds，觀察 Log 與旗標。若嘗試建立基本 HUD，先訂閱事件再讀目前值，並對稱解除訂閱；先從顯示 current/target 文字開始。

**需要語法**：event、Action、泛型參數、delegate 訂閱、方法作為回呼、同步呼叫、唯讀 Property。需要 Unity 概念：Awake/OnEnable/Start/Update/OnDisable 的責任，不假設不同物件的 Start 排序。

## 第 4 階段：看生成與等待

**目標**：分清「物件不見」、「停用元件」與「銷毀物件」。

**閱讀順序**：[FoodSpawner](Scripts/FoodSpawner.md) → 再讀 [Food.RespawnRoutine](Scripts/Food.md) → [07 的生成流程](07_Execution_Flow.md)。

**追蹤練習**：寫出開場到 16 秒的生成時間點（正常啟用、無銷毀時約 0、4、8、12、16 秒，這只是流程推導）；解釋隱藏一顆為何不會讓生成器 Count 減一。比對場景預放食物的 scale=1 與動態 Prefab 的 scale=0.1。

**適合後續修改**：先在測試場景調 spawnInterval、maxActiveFoods、randomRadius 或少量生成點，檢查點是否落在可達地面。不要一開始就做物件池或大批生成。

**需要語法**：`List<T>`、Count/Add/RemoveAt、readonly 的意義、for 倒序、IEnumerator、yield return、Coroutine、WaitForSeconds、Instantiate/Destroy。Coroutine 是分段等待，不是多執行緒。

## 第 5 階段：最後進入輸入與物理

**目標**：從一個按下事件追到速度改變，理解 Update 與 FixedUpdate 分工。

**閱讀順序**：[GroundMovementController](Scripts/GroundMovementController.md) → [FlightController](Scripts/FlightController.md) → [FlightMotionDetector](Scripts/FlightMotionDetector.md) → [BirdController](Scripts/BirdController.md)。BirdController 最長，先懂它呼叫的工具元件再回來看協調流程比較容易。

**追蹤練習**：找出 `WasPressedThisFrame → _flapRequested → ApplyFlapImpulse → AddForce`；再比較 `Camera.main.forward` 與 `transform.forward`。手算雙手高度差 0.175、rollHeightRange=0.35 時 rawRoll=0.5。最後指出為何目前的手勢速度計算常為 0。

**適合後續修改**：先在測試場景小幅改 walkSpeed 或 glideCruiseSpeed，一次只改一項並記錄實際 Inspector 值。鍵盤測試需開 enableKeyboardTest，且只在 Legacy Input 編譯條件成立時有作用；與 VR 真機測試分開紀錄。

**需要概念**：Vector2/Vector3、向量長度與正規化、Quaternion.Euler、Rigidbody.velocity、AddForce/Impulse、MoveRotation、Raycast、LayerMask、Trigger、deltaTime/fixedDeltaTime、Lerp、InputActionProperty、條件編譯、out 參數。

## 第 6 階段：把功能串成可維護的小改動

**目標**：在理解既有行為後，做一個能解釋原因、可驗證的改動。

**閱讀**：[09](09_Technical_Review.md) 與 [Glossary](Glossary.md)，再從需求挑一項，例如任務進度 HUD、不同食物點數、或調整重現時間。

**練習規則**：先寫出目前流程、預期新結果、要改的單一資料擁有者，以及如何觀察成功。驗證成功、失敗、重複進入、停用再啟用與空參考等真正相關情境；不要同時大改輸入、物理與數值，否則難以定位原因。

**暫時不建議直接修改**：XR Loader/OpenXR feature、Input Actions 的共用參考與處理器、XR Rig 縮放與 CharacterController、Rigidbody 移動狀態分派、跨場景保存、手勢取樣順序、UnityEvent/GUID 文字編輯、套件範例內部實作。這些會跨多個物件或更新階段，應先建立可重現測試並保留可還原版本。

## 全部 11 支的建議閱讀順序

`Food → BirdSpeciesData → SurvivalManager → BirdEat → MissionManager → MissionTrigger → FoodSpawner → GroundMovementController → FlightController → FlightMotionDetector → BirdController`

理解關鍵是四個角色：BirdController 協調移動、SurvivalManager 擁有生存資料、BirdEat 轉接接觸與進食、MissionManager 聚合事件。先能用自己的話講出這四者的責任，再研究更細的物理公式。
