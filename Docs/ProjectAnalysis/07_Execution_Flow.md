# 目前遊戲執行流程

## 正式入口與路徑

```mermaid
flowchart TD
    Boot[建置啟動] --> Main[MainMenu]
    Main -->|Button StartGame| Select[CharacterSelect]
    Select -->|SelectBird / Next 寫SelectedBird| Play[Gameplay]
    Play --> Init[Loader Awake套鳥種 / Start通知數值 / HUD訂閱]
    Init --> Run[移動 / 覓食 / 飲水 / 數值消耗]
    Run --> Food{食物點數達3?}
    Food -->|是| Ready[isMissionCompleted=true / 不立即結束]
    Ready --> Goal{進入終點Trigger?}
    Goal -->|是| Finish[EndGame ReachGoal / 保存摘要]
    Run --> Dead{生命值為0?}
    Dead -->|是| Fail[EndGame Starved / 保存摘要]
    Finish --> Overlay[Gameplay內Overlay / 不切Result]
    Fail --> Overlay
    Overlay -->|RestartGame整場重載| Play
    Main -.->|生存誤啟用 / 閒置死亡| Result[Result Scene]
    Result --> NoButton[目前沒有綁重玩或返回Button]
```

以上為目前序列化配置：Gameplay.useTimeLimit=0、endGameOnFoodGoal=0、loadResultSceneOnEnd=0；終點isGoalZone=1、requireFoodGoalBeforeFinish=1。MainMenu.loadResultSceneOnEnd=1是不同配置。SampleScene已停用，FlightTutorial未加入建置清單，不能把它們當自動經過的流程。

來源：[ProjectSettings/EditorBuildSettings.asset:7](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/EditorBuildSettings.asset:7>)、[Assets/Scenes/Gameplay.unity:129670](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:129670>)、[Assets/Scenes/Gameplay.unity:84563](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/Gameplay.unity:84563>)、[Assets/Scenes/MainMenu.unity:130433](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scenes/MainMenu.unity:130433>)

## 選角到能力套用

```mermaid
sequenceDiagram
    actor Player as 玩家
    participant Button as UGUI Button
    participant Select as CharacterSelectionManager
    participant Prefs as PlayerPrefs
    participant Scene as SceneManager
    participant Loader as BirdSpeciesLoader
    participant Movement as Ground / Flight
    participant Survival as SurvivalManager
    Player->>Button: 選鳥後按Next
    Button->>Select: SelectBird(index) / Next()
    Select->>Prefs: SetInt SelectedBird / SetString SelectedBirdName / Save
    Select->>Scene: LoadScene Gameplay
    Scene->>Loader: 新玩家Awake
    Loader->>Prefs: GetInt SelectedBird
    Loader->>Loader: Clamp到allSpeciesData陣列範圍
    Loader->>Movement: ApplySpeciesTuning(data)
    Loader->>Survival: ApplySpeciesData(data,true)
    Scene->>Survival: Start / 再套目前data / NotifyAll
```

SelectBird只更改顯示資料；真正能力直到Gameplay的Loader才套用。BirdSpeciesData不是selectedBird本身，PlayerPrefs只傳索引。第3～5種選角在Loader被Clamp到第2種，HUD頭像也有相同問題。

## 操作到物理

`Space → BirdController.Update → _testFlapRequested → FixedUpdate → FlightController.ApplyFlapImpulse → Rigidbody.AddForce`。WASD／方向鍵提供Vector2，J/L或雙手高低差提供turnInput；地面StepGroundMovement與空中StepFlightPhysics依分支選一。

每個物理步先CheckGround，再SampleMotion、TryConsumeFlap；手勢速度資料在SampleMotion已被覆寫，是目前拍翅缺陷。空中判斷看世界Y>1.45，不是相對地面高度。地面與飛行均以角色自身水平朝向，不是相機視線。沒有原本VR搖桿Action與Grip緩降程式。

依據：[Assets/Scripts/Movement/BirdController.cs:36](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:36>)、[Assets/Scripts/Movement/BirdController.cs:44](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/BirdController.cs:44>)、[Assets/Scripts/Movement/GroundMovementController.cs:63](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/GroundMovementController.cs:63>)、[Assets/Scripts/Movement/FlightController.cs:69](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Movement/FlightController.cs:69>)

## 操作到進食與任務

```mermaid
sequenceDiagram
    participant Physics as Physics / LateUpdate
    participant Eat as BirdEat
    actor Player as 玩家鍵盤E
    participant Survival as SurvivalManager
    participant Mission as MissionManager
    participant Food as Food
    participant Prompt as EatPromptUI
    Physics->>Eat: Trigger或OverlapSphereNonAlloc選目標
    Eat-->>Prompt: OnTargetFoodChanged / OnTargetWaterChanged
    Player->>Eat: Update讀Input.GetKeyDown E
    Eat->>Eat: Food優先 / CanEatNow
    Eat->>Survival: RestoreHunger(Food.HungerRestore)
    Eat-->>Mission: OnFoodEaten(Food) 同步事件
    Mission->>Survival: 再次RestoreHunger
    Mission->>Mission: 食物點數加Max(1,value)
    opt 達目標
        Mission->>Mission: isMissionCompleted=true / OnMissionCompleted
        Note over Mission: Gameplay不在此立即結束
    end
    Mission-->>Eat: 返回
    Eat->>Eat: 清目標並發變更事件
    Eat->>Food: Consume
    Food->>Food: 關Renderer/Collider / 等待 / 再開
    Eat->>Eat: 設0.5秒冷卻
```

飲水是 `選到WaterSource → E且無Food → IsWithinDrinkRange → TryDrinkTargetWater → RestoreHydration → 設水源冷卻`，不消耗／隱藏水源，也不增加食物任務。公開TryDrinkTargetWater方法本身少了距離判斷；Food則整條最終呼叫都沒有近距離檢查，詳09。

依據：[Assets/Scripts/Gameplay/Survival/BirdEat.cs:63](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:63>)、[Assets/Scripts/Gameplay/Survival/BirdEat.cs:153](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:153>)、[Assets/Scripts/Gameplay/Mission/MissionManager.cs:94](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:94>)、[Assets/Scripts/Gameplay/Food/Food.cs:17](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Food/Food.cs:17>)

## 生存、撞擊與結算

```mermaid
sequenceDiagram
    participant Damage as 時間消耗 / BuildingDamage
    participant Survival as SurvivalManager
    participant Mission as MissionManager
    participant Prefs as PlayerPrefs
    participant Overlay as ResultOverlayController
    participant Scene as SceneManager
    Damage->>Survival: 飢餓或水分為0後DamageHealth / 碰撞DamageHealth
    Survival->>Survival: 生命值到0 / isAlive=false
    Survival-->>Mission: OnStarved
    Mission->>Mission: EndGame Starved / isGameEnded=true
    Mission->>Prefs: 原因 / 食物數 / 目標 / 星 / Save
    opt loadResultSceneOnEnd=true
        Mission->>Scene: 立即或Invoke延遲LoadScene Result
    end
    Mission-->>Overlay: OnGameEnded(reason)
    Overlay->>Overlay: 停用指定清單 / 取當局星 / 顯示pass或fall
    Note over Overlay: Gameplay目前停止清單只有Image，玩法未停止
```

終點成功則由 `MissionTrigger.OnTriggerEnter → 檢查IsMissionCompleted → RegisterZoneVisited → CompleteAtGoal → EndGame ReachGoal` 進入同一個保存／通知流程。星數成功才計算；目前終點要求先吃滿，正常成功會3星。

Gameplay重玩按鈕確實呼叫ResultRestartButton.RestartGame，reloadCurrentScene=1，所以不是原地Reset；整場重載會重建玩家、物件與計數，SelectedBird仍保留。獨立Result場景的方法雖已寫，尚無UI綁定到返回／重玩，不能描述成已完成的可操作出口。

來源：[Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:65](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/SurvivalManager.cs:65>)、[Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:20](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BuildingDamage.cs:20>)、[Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:26](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionTrigger.cs:26>)、[Assets/Scripts/Gameplay/Mission/MissionManager.cs:149](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Mission/MissionManager.cs:149>)、[Assets/Scripts/UI/ResultRestartButton.cs:19](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/UI/ResultRestartButton.cs:19>)

## 代表性程式閱讀

目的：看清楚食物回復先於事件、事件同步回到任務，因此同一顆食物會補兩次。

[Assets/Scripts/Gameplay/Survival/BirdEat.cs:153](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Scripts/Gameplay/Survival/BirdEat.cs:153>)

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
```

第155行防止冷卻／無目標／死亡；第157行先保存目標參考，避免後續清除後無法消耗；第158行第一次回復；第159行同步執行所有訂閱者，其中MissionManager第101行第二次回復；第161～163行最後才清目標、消耗、設冷卻。`?.Invoke`只是沒有接收者時略過，不是非同步排程。
