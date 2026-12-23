# WaterSource

[Assets/Scripts/Gameplay/Survival/WaterSource.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/WaterSource.cs:1>)

## 角色與配置

Class `WaterSource` 繼承 `MonoBehaviour`；沒有 Interface。所屬：飲水資料。提供 HydrationRestore 與 DrinkCooldown 的唯讀資料。

沒有生命週期／方法，掛在水源 Prefab；補水由 BirdEat 負責，水源本身不會主動碰到玩家就補。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Food/Water.prefab | 1 | [Assets/Food/Water.prefab:111](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Food/Water.prefab:111>) |
| Assets/Others/MyScene/Flat_Style_Vehicles/Prefabs/Enviroment/Water.prefab | 1 | [Assets/Others/MyScene/Flat_Style_Vehicles/Prefabs/Enviroment/Water.prefab:111](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Others/MyScene/Flat_Style_Vehicles/Prefabs/Enviroment/Water.prefab:111>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `hydrationRestore` | `[SerializeField] private float hydrationRestore = 25f;` | 是 | 宣告／Property／外部資料入口；詳前文 | [Assets/Scripts/Gameplay/Survival/WaterSource.cs:8](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/WaterSource.cs:8>) |
| `drinkCooldown` | `[SerializeField] private float drinkCooldown = 1.0f; // 避免一碰水面瞬間補滿` | 是 | 宣告／Property／外部資料入口；詳前文 | [Assets/Scripts/Gameplay/Survival/WaterSource.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/WaterSource.cs:9>) |

## Property、常數與事件

| 宣告 | 資料用途與關係 | 來源 |
|---|---|---|
| `public float HydrationRestore => hydrationRestore;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/WaterSource.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/WaterSource.cs:11>) |
| `public float DrinkCooldown => drinkCooldown;` | 唯讀查詢；不會複製出另一份Inspector值 | [Assets/Scripts/Gameplay/Survival/WaterSource.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/WaterSource.cs:12>) |

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|

此型別只有資料宣告，沒有Unity生命週期或Method。

## 代表性程式碼

目的與位置：沒有生命週期／方法，掛在水源 Prefab；補水由 BirdEat 負責，水源本身不會主動碰到玩家就補。

[Assets/Scripts/Gameplay/Survival/WaterSource.cs:7](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/WaterSource.cs:7>)（第7～12行）。

```csharp
    [Header("補水設定")]
    [SerializeField] private float hydrationRestore = 25f;
    [SerializeField] private float drinkCooldown = 1.0f; // 避免一碰水面瞬間補滿

    public float HydrationRestore => hydrationRestore;
    public float DrinkCooldown => drinkCooldown;
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

沒有生命週期／方法，掛在水源 Prefab；補水由 BirdEat 負責，水源本身不會主動碰到玩家就補。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
