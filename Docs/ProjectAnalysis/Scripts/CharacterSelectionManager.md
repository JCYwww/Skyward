# CharacterSelectionManager

[Assets/Scripts/Bird/CharacterSelectionManager.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:1>)

## 角色與配置

Class `CharacterSelectionManager` 繼承 `MonoBehaviour`；沒有 Interface。所屬：鳥種／選角。管理選角文字與圖片，保存索引並切換玩法。

巢狀 [Serializable] BirdData 保存顯示文字，不是 BirdSpeciesData 能力設定。Start 預設選0；SelectBird 更新7個UI參考；Next 保存 SelectedBird/Name 並切 Gameplay。場景有5種但玩法只有2份能力資料。

`BirdData` 為 [System.Serializable] 巢狀 class，沒有繼承 MonoBehaviour；其 public string／Sprite 欄位由 Inspector 編輯，UI 描述與玩法能力資產分別保存。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/CharacterSelect.unity | 1 | [Assets/Scenes/CharacterSelect.unity:2695](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/CharacterSelect.unity:2695>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `birdName` | `public string birdName;` | 是 | SelectBird、Next | [Assets/Scripts/Bird/CharacterSelectionManager.cs:11](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:11>) |
| `birdImage` | `public Sprite birdImage;` | 是 | SelectBird | [Assets/Scripts/Bird/CharacterSelectionManager.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:12>) |
| `groundMovement` | `public string groundMovement;` | 是 | SelectBird | [Assets/Scripts/Bird/CharacterSelectionManager.cs:15](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:15>) |
| `flightSpeed` | `public string flightSpeed;` | 是 | SelectBird | [Assets/Scripts/Bird/CharacterSelectionManager.cs:18](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:18>) |
| `flightControl` | `public string flightControl;` | 是 | SelectBird | [Assets/Scripts/Bird/CharacterSelectionManager.cs:21](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:21>) |
| `fieldOfView` | `public string fieldOfView;` | 是 | SelectBird | [Assets/Scripts/Bird/CharacterSelectionManager.cs:24](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:24>) |
| `survivalDifficulty` | `public string survivalDifficulty;` | 是 | SelectBird | [Assets/Scripts/Bird/CharacterSelectionManager.cs:27](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:27>) |
| `birds` | `public BirdData[] birds;` | 是 | Start、SelectBird、Next | [Assets/Scripts/Bird/CharacterSelectionManager.cs:31](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:31>) |
| `displayImage` | `public Image displayImage;` | 是 | SelectBird | [Assets/Scripts/Bird/CharacterSelectionManager.cs:34](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:34>) |
| `displayName` | `public TMP_Text displayName;` | 是 | SelectBird | [Assets/Scripts/Bird/CharacterSelectionManager.cs:35](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:35>) |
| `groundMovementText` | `public TMP_Text groundMovementText;` | 是 | SelectBird | [Assets/Scripts/Bird/CharacterSelectionManager.cs:37](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:37>) |
| `flightSpeedText` | `public TMP_Text flightSpeedText;` | 是 | SelectBird | [Assets/Scripts/Bird/CharacterSelectionManager.cs:38](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:38>) |
| `flightControlText` | `public TMP_Text flightControlText;` | 是 | SelectBird | [Assets/Scripts/Bird/CharacterSelectionManager.cs:39](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:39>) |
| `fieldOfViewText` | `public TMP_Text fieldOfViewText;` | 是 | SelectBird | [Assets/Scripts/Bird/CharacterSelectionManager.cs:40](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:40>) |
| `survivalDifficultyText` | `public TMP_Text survivalDifficultyText;` | 是 | SelectBird | [Assets/Scripts/Bird/CharacterSelectionManager.cs:41](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:41>) |
| `selectedBird` | `private int selectedBird = -1;` | 否 | SelectBird、Next | [Assets/Scripts/Bird/CharacterSelectionManager.cs:43](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:43>) |

## Property、常數與事件

此類別未宣告Property或C# event；常數若存在已列於欄位表。

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `void Start()` | birds有資料時預設SelectBird(0)，不還原上次選擇。 | [Assets/Scripts/Bird/CharacterSelectionManager.cs:45](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:45>) |
| `public void SelectBird(int index)` | 由選角Button傳int index；界限有效才寫selectedBird與所有UI文字／圖像；未防護UI空參考。 | [Assets/Scripts/Bird/CharacterSelectionManager.cs:53](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:53>) |
| `public void Next()` | Button呼叫；保存索引及名稱、Save、設開始旗標並LoadScene Gameplay。 | [Assets/Scripts/Bird/CharacterSelectionManager.cs:72](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:72>) |

## 代表性程式碼

目的與位置：巢狀 [Serializable] BirdData 保存顯示文字，不是 BirdSpeciesData 能力設定。Start 預設選0；SelectBird 更新7個UI參考；Next 保存 SelectedBird/Name 並切 Gameplay。場景有5種但玩法只有2份能力資料。

[Assets/Scripts/Bird/CharacterSelectionManager.cs:72](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Bird/CharacterSelectionManager.cs:72>)（第72～82行）。

```csharp
    public void Next()
    {
        if (selectedBird < 0) return;

        PlayerPrefs.SetInt("SelectedBird", selectedBird);
        PlayerPrefs.SetString("SelectedBirdName", birds[selectedBird].birdName);
        PlayerPrefs.Save();

        GameStartMenu.hasStarted = true;

        SceneManager.LoadScene("Gameplay");
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

巢狀 [Serializable] BirdData 保存顯示文字，不是 BirdSpeciesData 能力設定。Start 預設選0；SelectBird 更新7個UI參考；Next 保存 SelectedBird/Name 並切 Gameplay。場景有5種但玩法只有2份能力資料。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
