# MissionTrigger

[Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:1>)

## 角色與配置

Class `MissionTrigger` 繼承 `MonoBehaviour`；沒有 Interface。所屬：終點／區域。以 Collider Trigger 登記區域並選擇完成關卡。

Awake設isTrigger並找Manager；OnTriggerEnter 檢查一次性與遊戲結束，辨識有SurvivalManager的玩家。Gameplay設isGoalZone=1且requireFoodGoalBeforeFinish=1。zoneId仍未在Manager去重。

### 實際掛載／資產

| 檔案 | 元件／實例數 | 第一筆 |
|---|---|---|
| Assets/Scenes/Gameplay.unity | 1 | [Assets/Scenes/Gameplay.unity:84563](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:84563>) |

精確 Inspector 值見 [Evidence_Inventory](../Evidence_Inventory.md)；所有重複掛載位置見 [Component_Attachments.csv](../Component_Attachments.csv)。

## 欄位與資料入口

public／[SerializeField] 代表可序列化的實例欄位；static、const、readonly 或 private 執行期資料不會因宣告存在就可在 Inspector 配置。下表保留宣告、初始值與使用位置；實際資料流及讀寫責任見本頁前文與 [08](../08_Data_Flow.md)。

| 欄位 | 型別／存取／初值（原宣告） | Inspector | 在哪些本類別方法使用 | 來源 |
|---|---|---|---|---|
| `zoneId` | `[SerializeField] private string zoneId = "Checkpoint_01";` | 是 | OnTriggerEnter | [Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:9](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:9>) |
| `triggerOnce` | `[SerializeField] private bool triggerOnce = true;` | 是 | OnTriggerEnter | [Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:10](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:10>) |
| `isGoalZone` | `[SerializeField] private bool isGoalZone = false;` | 是 | OnTriggerEnter | [Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:13](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:13>) |
| `requireFoodGoalBeforeFinish` | `[SerializeField] private bool requireFoodGoalBeforeFinish = false;` | 是 | OnTriggerEnter | [Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:14](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:14>) |
| `_hasTriggered` | `private bool _hasTriggered = false;` | 否 | OnTriggerEnter | [Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:16](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:16>) |
| `_missionManager` | `private MissionManager _missionManager;` | 否 | Awake、OnTriggerEnter | [Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:17>) |

## Property、常數與事件

此類別未宣告Property或C# event；常數若存在已列於欄位表。

## Method、生命週期與呼叫鏈

Unity 的 Awake／OnEnable／Start／Update／LateUpdate／FixedUpdate／OnDisable／OnDestroy 由引擎呼叫；其餘由按鈕、事件或其他方法呼叫。方法表保留參數與回傳型別，沒有參數且回傳void表示只產生副作用。

| Method（含參數／回傳） | 目的、呼叫者及影響 | 來源 |
|---|---|---|
| `private void Awake()` | 尋找Manager、把同物件Collider設Trigger。 | [Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:19](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:19>) |
| `private void OnTriggerEnter(Collider other)` | 一次性／結束檢查→玩家辨識→選填食物門檻→登記區域→選填CompleteAtGoal。 | [Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:26>) |

## 維護與驗證重點

Awake設isTrigger並找Manager；OnTriggerEnter 檢查一次性與遊戲結束，辨識有SurvivalManager的玩家。Gameplay設isGoalZone=1且requireFoodGoalBeforeFinish=1。zoneId仍未在Manager去重。

相關問題、證據與修正優先順序見 [09_Technical_Review](../09_Technical_Review.md)。修改Inspector值與修改C#預設值是兩件事；不要只改同名資產卻未核對GUID引用。

[返回 Script 索引](../04_Script_Reference.md)
