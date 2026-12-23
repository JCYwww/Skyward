# SurvivalManager

[Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:1>)

## 角色與配置

Class `SurvivalManager` 繼承 `MonoBehaviour`；沒有 Interface。所屬：生存資料。唯一保存 Health／Hydration／Hunger 與存活狀態的元件。

Start 先套鳥種、Clamp並NotifyAll；Update 水與食物消耗，歸零後扣Health。DamageHealth 到0才設死亡並發OnStarved，故撞擊／缺水死亡也使用相同事件名稱。ApplySpeciesData 不等同復活或完整Reset。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/Gameplay.unity | 1 | [Assets/Scenes/Gameplay.unity:10139](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:10139>) |
| Assets/Scenes/MainMenu.unity | 1 | [Assets/Scenes/MainMenu.unity:119045](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:119045>) |
| Assets/Scenes/SampleScene.unity | 1 | [Assets/Scenes/SampleScene.unity:51683](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/SampleScene.unity:51683>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `maxHealth` | `[SerializeField] private float maxHealth = 100f;` | 是 | Start、DamageHealth、RestoreHealth、ApplySpeciesData、NotifyAll | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:7](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:7>) |
| `currentHealth` | `[SerializeField] private float currentHealth = 100f;` | 是 | Start、DamageHealth、RestoreHealth、ApplySpeciesData、NotifyAll | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:8](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:8>) |
| `maxHydration` | `[SerializeField] private float maxHydration = 100f;` | 是 | Start、DrainHydration、RestoreHydration、ApplySpeciesData、NotifyAll | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:11>) |
| `currentHydration` | `[SerializeField] private float currentHydration = 100f;` | 是 | Start、Update、DrainHydration、RestoreHydration、ApplySpeciesData、NotifyAll | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:12>) |
| `hydrationDrainPerSecond` | `[SerializeField] private float hydrationDrainPerSecond = 1.0f;` | 是 | Update、SetHydrationDrainMultiplier | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:13>) |
| `maxHunger` | `[SerializeField] private float maxHunger = 100f;` | 是 | Start、DrainHunger、RestoreHunger、ApplySpeciesData、NotifyAll | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:16](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:16>) |
| `currentHunger` | `[SerializeField] private float currentHunger = 100f;` | 是 | Start、Update、DrainHunger、RestoreHunger、ApplySpeciesData、NotifyAll | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:17>) |
| `hungerDrainPerSecond` | `[SerializeField] private float hungerDrainPerSecond = 1.5f;` | 是 | Update、SetHungerDrainMultiplier、ApplySpeciesData | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:18>) |
| `starvationDamagePerSecond` | `[SerializeField] private float starvationDamagePerSecond = 5f;` | 是 | Update | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:21](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:21>) |
| `dehydrationDamagePerSecond` | `[SerializeField] private float dehydrationDamagePerSecond = 5f;` | 是 | Update | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:22](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:22>) |
| `speciesData` | `[SerializeField] private BirdSpeciesData speciesData;` | 是 | Start、ApplySpeciesData | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:25](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:25>) |
| `isAlive` | `[SerializeField] private bool isAlive = true;` | 是 | Update、DamageHealth、RestoreHealth、DrainHydration、RestoreHydration、DrainHunger、RestoreHunger | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:28](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:28>) |
| `survivalTime` | `[SerializeField] private float survivalTime;` | 是 | Update | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:29](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:29>) |

## Property、常數與事件

| 宣告 | 資料用途與關係 | 來源 |
|---|---|---|
| `public float CurrentHealth => currentHealth;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:31](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:31>) |
| `public float MaxHealth => maxHealth;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:32](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:32>) |
| `public float HealthNormalized => maxHealth > 0f ? currentHealth / maxHealth : 0f;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:33](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:33>) |
| `public float CurrentHydration => currentHydration;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:35](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:35>) |
| `public float MaxHydration => maxHydration;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:36](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:36>) |
| `public float HydrationNormalized => maxHydration > 0f ? currentHydration / maxHydration : 0f;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:37](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:37>) |
| `public float CurrentHunger => currentHunger;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:39](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:39>) |
| `public float MaxHunger => maxHunger;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:40](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:40>) |
| `public float HungerNormalized => maxHunger > 0f ? currentHunger / maxHunger : 0f;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:41](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:41>) |
| `public float SurvivalTime => survivalTime;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:43](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:43>) |
| `public bool IsAlive => isAlive;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:44](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:44>) |
| `public event Action<float, float> OnHealthChanged;` | C#同步事件；接收者見相依章節 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:46](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:46>) |
| `public event Action<float, float> OnHydrationChanged;` | C#同步事件；接收者見相依章節 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:47](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:47>) |
| `public event Action<float, float> OnHungerChanged;` | C#同步事件；接收者見相依章節 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:48](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:48>) |
| `public event Action OnStarved;` | C#同步事件；接收者見相依章節 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:49](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:49>) |

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `private void Start()` | 套speciesData、限制三數值、NotifyAll初始事件。 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:51](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:51>) |
| `private void Update()` | 活著時計時、扣水和飢餓，歸零者每秒額外扣生命。 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:65](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:65>) |
| `public void DamageHealth(float amount)` | 正數且活著才扣生命；到0設isAlive=false並發OnStarved，未區分死因。 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:85](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:85>) |
| `public void RestoreHealth(float amount)` | 正數且活著才補生命到最大，發事件。 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:99](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:99>) |
| `public void DrainHydration(float amount)` | 扣到至少0，發OnHydrationChanged；水零不在此方法立即死亡。 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:107](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:107>) |
| `public void RestoreHydration(float amount)` | 補到水分上限並發事件。 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:115](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:115>) |
| `public void DrainHunger(float amount)` | 扣到至少0並發事件；飢餓零不立即死亡。 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:123](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:123>) |
| `public void RestoreHunger(float amount)` | 補到飽食上限並發事件；BirdEat和MissionManager都會呼叫。 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:131](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:131>) |
| `public void SetHungerDrainMultiplier(float multiplier)` | 目前飢餓消耗率再乘multiplier，重複呼叫會累乘；目前無核心呼叫者。 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:139](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:139>) |
| `public void SetHydrationDrainMultiplier(float multiplier)` | 目前水分消耗率再乘multiplier；目前無核心呼叫者。 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:144](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:144>) |
| `public void ApplySpeciesData(BirdSpeciesData data, bool resetStats = true)` | 保存data、套飽食上限及消耗，可重設三值；不發事件、不復活。 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:149](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:149>) |
| `private void NotifyAll()` | 依序發生命、水分、飽食三事件，供HUD同步。 | [Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:165](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:165>) |

## 代表性程式碼

目的與位置：Start 先套鳥種、Clamp並NotifyAll；Update 水與食物消耗，歸零後扣Health。DamageHealth 到0才設死亡並發OnStarved，故撞擊／缺水死亡也使用相同事件名稱。ApplySpeciesData 不等同復活或完整Reset。

[Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:65](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:65>)（第65～82行）。

```csharp
    private void Update()
    {
        if (!isAlive) return;

        survivalTime += Time.deltaTime;

        DrainHydration(hydrationDrainPerSecond * Time.deltaTime);
        DrainHunger(hungerDrainPerSecond * Time.deltaTime);

        if (currentHunger <= 0f)
        {
            DamageHealth(starvationDamagePerSecond * Time.deltaTime);
        }

        if (currentHydration <= 0f)
        {
            DamageHealth(dehydrationDamagePerSecond * Time.deltaTime);
        }
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

Start 先套鳥種、Clamp並NotifyAll；Update 水與食物消耗，歸零後扣Health。DamageHealth 到0才設死亡並發OnStarved，故撞擊／缺水死亡也使用相同事件名稱。ApplySpeciesData 不等同復活或完整Reset。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
