# HUDAvatarController

[Assets/Scripts/UI/HUDAvatarController.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDAvatarController.cs:1>)

## 角色與配置

Class `HUDAvatarController` 繼承 `MonoBehaviour`；沒有 Interface。所屬：HUD頭像。依SelectedBird顯示頭像，與選角共享索引。

Awake可自找Image，Awake和OnEnable都RefreshAvatar。索引Clamp到自己的Sprite陣列；Gameplay陣列只有2張，第三至五種也顯示麻雀。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/Gameplay.unity | 1 | [Assets/Scenes/Gameplay.unity:90969](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:90969>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `avatarImage` | `[SerializeField] private Image avatarImage;` | 是 | Awake、RefreshAvatar | [Assets/Scripts/UI/HUDAvatarController.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDAvatarController.cs:9>) |
| `birdAvatars` | `[SerializeField] private Sprite[] birdAvatars;` | 是 | RefreshAvatar | [Assets/Scripts/UI/HUDAvatarController.cs:12](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDAvatarController.cs:12>) |

## Property、常數與事件

此類別未宣告Property或C# event；常數若存在已列於欄位表。

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `private void Awake()` | 缺Image時GetComponent，再RefreshAvatar。 | [Assets/Scripts/UI/HUDAvatarController.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDAvatarController.cs:14>) |
| `private void OnEnable()` | 重新讀選角刷新。 | [Assets/Scripts/UI/HUDAvatarController.cs:22](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDAvatarController.cs:22>) |
| `public void RefreshAvatar()` | 讀SelectedBird並Clamp到Sprite陣列，有圖才設定sprite。 | [Assets/Scripts/UI/HUDAvatarController.cs:27](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDAvatarController.cs:27>) |

## 代表性程式碼

目的與位置：Awake可自找Image，Awake和OnEnable都RefreshAvatar。索引Clamp到自己的Sprite陣列；Gameplay陣列只有2張，第三至五種也顯示麻雀。

[Assets/Scripts/UI/HUDAvatarController.cs:27](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/HUDAvatarController.cs:27>)（第27～36行）。

```csharp
    public void RefreshAvatar()
    {
        if (avatarImage == null || birdAvatars == null || birdAvatars.Length == 0)
            return;

        int selectedIndex = PlayerPrefs.GetInt("SelectedBird", 0);
        selectedIndex = Mathf.Clamp(selectedIndex, 0, birdAvatars.Length - 1);

        if (birdAvatars[selectedIndex] != null)
            avatarImage.sprite = birdAvatars[selectedIndex];
```

此片段的呼叫者、參數、回傳與影響見上方Method表；方法之間的先後關係見07，已確認錯誤與條件風險見09。

## 維護與驗證重點

Awake可自找Image，Awake和OnEnable都RefreshAvatar。索引Clamp到自己的Sprite陣列；Gameplay陣列只有2張，第三至五種也顯示麻雀。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
