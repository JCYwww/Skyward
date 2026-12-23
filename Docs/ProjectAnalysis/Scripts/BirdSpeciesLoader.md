# BirdSpeciesLoader

[Assets/Scripts/Bird/BirdSpeciesLoader.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesLoader.cs:1>)

## 角色與配置

Class `BirdSpeciesLoader` 繼承 `MonoBehaviour`；沒有 Interface。所屬：鳥種載入。把選角索引轉成能力設定，套用玩家的三個元件。

Awake 讀 PlayerPrefs 並 Clamp，GetComponent 找地面、飛行與生存。allSpeciesData 長度2，所以索引2～4都會變1；以索引連結多陣列存在維護風險。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/Gameplay.unity | 1 | [Assets/Scenes/Gameplay.unity:10180](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:10180>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `allSpeciesData` | `[SerializeField] private BirdSpeciesData[] allSpeciesData;` | 是 | Awake | [Assets/Scripts/Bird/BirdSpeciesLoader.cs:8](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesLoader.cs:8>) |
| `survivalManager` | `[SerializeField] private SurvivalManager survivalManager;` | 是 | Awake | [Assets/Scripts/Bird/BirdSpeciesLoader.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesLoader.cs:11>) |

## Property、常數與事件

此類別未宣告Property或C# event；常數若存在已列於欄位表。

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `private void Awake()` | 讀SelectedBird並Clamp到資料陣列；同物件GetComponent後分別套設定。 | [Assets/Scripts/Bird/BirdSpeciesLoader.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesLoader.cs:13>) |

## 代表性程式碼

目的與位置：Awake 讀 PlayerPrefs 並 Clamp，GetComponent 找地面、飛行與生存。allSpeciesData 長度2，所以索引2～4都會變1；以索引連結多陣列存在維護風險。

[Assets/Scripts/Bird/BirdSpeciesLoader.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/BirdSpeciesLoader.cs:15>)（第15～34行）。

```csharp
        if (allSpeciesData == null || allSpeciesData.Length == 0) return;

        int selectedIndex = PlayerPrefs.GetInt("SelectedBird", 0);
        selectedIndex = Mathf.Clamp(selectedIndex, 0, allSpeciesData.Length - 1);
        BirdSpeciesData data = allSpeciesData[selectedIndex];
        if (data == null) return;

        if (survivalManager == null)
            survivalManager = GetComponent<SurvivalManager>();

        var ground = GetComponent<GroundMovementController>();
        if (ground != null) ground.ApplySpeciesTuning(data);

        var flight = GetComponent<FlightController>();
        if (flight != null) flight.ApplySpeciesTuning(data);

        if (survivalManager != null)
        {
            survivalManager.ApplySpeciesData(data, true);
        }
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

Awake 讀 PlayerPrefs 並 Clamp，GetComponent 找地面、飛行與生存。allSpeciesData 長度2，所以索引2～4都會變1；以索引連結多陣列存在維護風險。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
