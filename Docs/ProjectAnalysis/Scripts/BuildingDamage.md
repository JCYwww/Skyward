# BuildingDamage

[Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:1>)

## 角色與配置

Class `BuildingDamage` 繼承 `MonoBehaviour`；沒有 Interface。所屬：碰撞傷害。建築收到碰撞時，依相對速度與冷卻扣玩家生命。

OnCollisionEnter 由 Unity 物理呼叫；GetComponentInParent 找 SurvivalManager，速度小於門檻略過，否則依 speed/6 的0.5～2.5倍扣血。每個元件冷卻獨立，重複掛載會重複處理。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/Gameplay.unity | 167 | [Assets/Scenes/Gameplay.unity:3299](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:3299>) |
| Assets/Scenes/MainMenu.unity | 167 | [Assets/Scenes/MainMenu.unity:1589](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:1589>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `damagePerHit` | `[SerializeField] private float damagePerHit = 15f;` | 是 | OnCollisionEnter | [Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:9>) |
| `minImpactSpeed` | `[SerializeField] private float minImpactSpeed = 2.0f;   // 輕擦不扣血，避免貼牆微碰就扣` | 是 | OnCollisionEnter | [Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:10>) |
| `hitCooldown` | `[SerializeField] private float hitCooldown = 1.0f;      // 避免連續貼撞一秒扣好幾次` | 是 | OnCollisionEnter | [Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:11>) |
| `scaleBySpeed` | `[SerializeField] private bool scaleBySpeed = true;      // 越快撞越痛` | 是 | OnCollisionEnter | [Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:12>) |
| `requirePlayerTag` | `[SerializeField] private bool requirePlayerTag = false;` | 是 | OnCollisionEnter | [Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:15>) |
| `playerTag` | `[SerializeField] private string playerTag = "Player";` | 是 | OnCollisionEnter | [Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:16](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:16>) |
| `_lastHitTime` | `private float _lastHitTime = -999f;` | 否 | OnCollisionEnter | [Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:18>) |

## Property、常數與事件

此類別未宣告Property或C# event；常數若存在已列於欄位表。

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `private void OnCollisionEnter(Collision collision)` | 檢查本元件冷卻、選填Tag、玩家存活與相對速度後計傷，記時間並DamageHealth。 | [Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:20>) |

## 代表性程式碼

目的與位置：OnCollisionEnter 由 Unity 物理呼叫；GetComponentInParent 找 SurvivalManager，速度小於門檻略過，否則依 speed/6 的0.5～2.5倍扣血。每個元件冷卻獨立，重複掛載會重複處理。

[Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:20>)（第20～42行）。

```csharp
    private void OnCollisionEnter(Collision collision)
    {
        if (Time.time - _lastHitTime < hitCooldown) return;

        if (requirePlayerTag && !collision.gameObject.CompareTag(playerTag))
            return;

        // 抓 SurvivalManager（支援掛在 BirdPlayer 或子/父物件）
        SurvivalManager survival = collision.gameObject.GetComponentInParent<SurvivalManager>();
        if (survival == null || !survival.IsAlive) return;

        float impactSpeed = collision.relativeVelocity.magnitude;
        if (impactSpeed < minImpactSpeed) return;

        float finalDamage = damagePerHit;
        if (scaleBySpeed)
        {
            float speedFactor = Mathf.Clamp(impactSpeed / 6f, 0.5f, 2.5f);
            finalDamage *= speedFactor;
        }

        _lastHitTime = Time.time;
        survival.DamageHealth(finalDamage);
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

OnCollisionEnter 由 Unity 物理呼叫；GetComponentInParent 找 SurvivalManager，速度小於門檻略過，否則依 speed/6 的0.5～2.5倍扣血。每個元件冷卻獨立，重複掛載會重複處理。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
