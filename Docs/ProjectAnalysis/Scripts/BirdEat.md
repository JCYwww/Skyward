# BirdEat

[Assets/Scripts/Gameplay/Survival/BirdEat.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:1>)

## 角色與配置

Class `BirdEat` 繼承 `MonoBehaviour`；沒有 Interface。所屬：進食／飲水。整合Trigger、附近掃描、鍵盤互動、共用冷卻與提示事件。

Awake 快取生存。Update 倒數與讀E；LateUpdate 每0.15秒用16格 NonAlloc 緩衝掃8單位。Food 優先，飲水按鍵另檢查4單位；食物未限制最終互動距離。事件同步發送，所以任務額外回復會在Consume前發生。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/Gameplay.unity | 1 | [Assets/Scenes/Gameplay.unity:9941](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:9941>) |
| Assets/Scenes/MainMenu.unity | 1 | [Assets/Scenes/MainMenu.unity:119024](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119024>) |
| Assets/Scenes/SampleScene.unity | 1 | [Assets/Scenes/SampleScene.unity:51669](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51669>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `eatCooldown` | `[SerializeField] private float eatCooldown = 0.5f;` | 是 | TryEatTargetFood | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:10>) |
| `autoEatOnTrigger` | `[SerializeField] private bool autoEatOnTrigger = false;` | 是 | Update、OnTriggerEnter | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:11>) |
| `eatKey` | `[SerializeField] private KeyCode eatKey = KeyCode.E;` | 是 | Update | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:12>) |
| `drinkMaxDistance` | `[SerializeField] private float drinkMaxDistance = 4f; // 按 E 實際喝水的距離上限` | 是 | IsWithinDrinkRange | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:13>) |
| `promptRadius` | `[SerializeField] private float promptRadius = 8f;                 // 多遠會跳出提示字` | 是 | RefreshNearbyPromptTarget | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:16](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:16>) |
| `scanInterval` | `[SerializeField] private float scanInterval = 0.15f;               // 掃描間隔（秒）` | 是 | LateUpdate | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:17>) |
| `interactLayerMask` | `[SerializeField] private LayerMask interactLayerMask = ~0;         // 建議只勾 Food 與 WaterSource 的 Layer` | 是 | RefreshNearbyPromptTarget | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:18>) |
| `_overlapBuffer` | `private readonly Collider[] _overlapBuffer = new Collider[16];` | 否 | RefreshNearbyPromptTarget | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:20>) |
| `_nextScanTime` | `private float _nextScanTime;` | 否 | LateUpdate | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:21](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:21>) |
| `_survival` | `private SurvivalManager _survival;` | 否 | Awake、TryEatTargetFood、TryDrinkTargetWater | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:23](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:23>) |
| `_currentTargetFood` | `private Food _currentTargetFood;` | 否 | Update、TryEatTargetFood、SetTargetFood、OnTriggerStay、OnTriggerExit | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:24](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:24>) |
| `_currentTargetWater` | `private WaterSource _currentTargetWater;` | 否 | Update、TryDrinkTargetWater、SetTargetWater、OnTriggerStay、OnTriggerExit | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:25](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:25>) |
| `_foodFromTrigger` | `private bool _foodFromTrigger;` | 否 | RefreshNearbyPromptTarget、SetTargetFood、OnTriggerExit | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:26>) |
| `_waterFromTrigger` | `private bool _waterFromTrigger;` | 否 | RefreshNearbyPromptTarget、SetTargetWater、OnTriggerExit | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:27](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:27>) |
| `_cooldownTimer` | `private float _cooldownTimer;` | 否 | Update、TryEatTargetFood、TryDrinkTargetWater | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:29](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:29>) |
| `_previousCooldownTimer` | `private float _previousCooldownTimer;` | 否 | Update | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:30](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:30>) |

## Property、常數與事件

| 宣告 | 資料用途與關係 | 來源 |
|---|---|---|
| `public Food CurrentTargetFood => _currentTargetFood;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:32](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:32>) |
| `public WaterSource CurrentTargetWater => _currentTargetWater;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:33](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:33>) |
| `public bool CanEatNow => _cooldownTimer <= 0f && _currentTargetFood != null && _survival != null && _survival.IsAlive;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:35](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:35>) |
| `public bool CanDrinkNow => _cooldownTimer <= 0f && _currentTargetWater != null && _survival != null && _survival.IsAlive;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:36](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:36>) |
| `public event Action<Food> OnFoodEaten;` | C#同步事件；接收者見相依章節 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:38](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:38>) |
| `public event Action<Food> OnTargetFoodChanged;` | C#同步事件；接收者見相依章節 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:39](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:39>) |
| `public event Action<WaterSource> OnTargetWaterChanged;` | C#同步事件；接收者見相依章節 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:40](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:40>) |
| `public event Action OnCooldownEnded;` | C#同步事件；接收者見相依章節 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:41](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:41>) |

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `private void Awake()` | GetComponent取得同物件SurvivalManager。 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:43](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:43>) |
| `private void Update()` | 冷卻剛結束時發事件；手動模式讀E，先食物後水；只有鍵盤飲水路徑檢查距離。 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:48](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:48>) |
| `private void LateUpdate()` | 達下次掃描時間才RefreshNearbyPromptTarget。 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:72](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:72>) |
| `private void RefreshNearbyPromptTarget()` | NonAlloc掃描，分別找返回候選中的最近Food／Water；只要有Food就優先，不比較跨類型距離。 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:80](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:80>) |
| `private bool IsWithinDrinkRange(WaterSource water)` | 用水源第一個子Collider.ClosestPoint量距；沒有Collider時回true。 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:143](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:143>) |
| `public void TryEatTargetFood()` | 通過CanEatNow後回復、同步發事件、清目標、Consume並設冷卻；未再次確認距離。 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:153](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:153>) |
| `public void TryDrinkTargetWater()` | 通過CanDrinkNow後回水並設水源冷卻；方法本身未檢查飲水距離。 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:166](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:166>) |
| `private void SetTargetFood(Food food, bool fromTrigger)` | 寫來源旗標，目標有變才發OnTargetFoodChanged。 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:175](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:175>) |
| `private void SetTargetWater(WaterSource water, bool fromTrigger)` | 寫來源旗標，目標有變才發OnTargetWaterChanged。 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:183](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:183>) |
| `private void OnTriggerEnter(Collider other)` | 往父層找Food／Water，設目標並依自動模式嘗試互動。 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:191](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:191>) |
| `private void OnTriggerStay(Collider other)` | 當目前目標為null才補回接觸中的候選；不自動重試吃／喝。 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:209](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:209>) |
| `private void OnTriggerExit(Collider other)` | 離開的是當前目標才清除；之後附近掃描仍可能選回。 | [Assets/Scripts/Gameplay/Survival/BirdEat.cs:220](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:220>) |

## 代表性程式碼

目的與位置：Awake 快取生存。Update 倒數與讀E；LateUpdate 每0.15秒用16格 NonAlloc 緩衝掃8單位。Food 優先，飲水按鍵另檢查4單位；食物未限制最終互動距離。事件同步發送，所以任務額外回復會在Consume前發生。

[Assets/Scripts/Gameplay/Survival/BirdEat.cs:153](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:153>)（第153～173行）。

```csharp
    public void TryEatTargetFood()
    {
        if (!CanEatNow) return;

        Food target = _currentTargetFood;
        _survival.RestoreHunger(target.HungerRestore);
        OnFoodEaten?.Invoke(target);

        SetTargetFood(null, fromTrigger: false);
        target.Consume();
        _cooldownTimer = eatCooldown;
    }

    public void TryDrinkTargetWater()
    {
        if (!CanDrinkNow) return;

        WaterSource target = _currentTargetWater;
        _survival.RestoreHydration(target.HydrationRestore);
        _cooldownTimer = target.DrinkCooldown;
    }
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

Awake 快取生存。Update 倒數與讀E；LateUpdate 每0.15秒用16格 NonAlloc 緩衝掃8單位。Food 優先，飲水按鍵另檢查4單位；食物未限制最終互動距離。事件同步發送，所以任務額外回復會在Consume前發生。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
