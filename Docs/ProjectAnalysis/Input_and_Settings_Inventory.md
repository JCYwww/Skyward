# XR 輸入與事件設定補充

來源：[Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/XRI Default Input Actions.inputactions:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/XRI Default Input Actions.inputactions:1>)；本文件只記錄靜態綁定，不代表裝置已連接。

## Input Action maps

| Map | Action | 型別 | 預期控制型別 | Binding path | Processors / Interactions |
|---|---|---|---|---|---|
| XRI Head | Position | Value | Vector3 | `<XRHMD>/centerEyePosition<br><HandheldARInputDevice>/devicePosition` | 無 |
| XRI Head | Rotation | Value | Quaternion | `<XRHMD>/centerEyeRotation<br><HandheldARInputDevice>/deviceRotation` | 無 |
| XRI Head | Is Tracked | Button | Button | `<XRHMD>/isTracked` | 無 |
| XRI Head | Tracking State | Value | Integer | `<XRHMD>/trackingState` | 無 |
| XRI Head | Eye Gaze Position | Value | Vector3 | `Vector3Fallback<br><EyeGaze>/pose/position<br><XRHMD>/centerEyePosition<br>` | 無 |
| XRI Head | Eye Gaze Rotation | Value | Quaternion | `QuaternionFallback<br><EyeGaze>/pose/rotation<br><XRHMD>/centerEyeRotation<br>` | 無 |
| XRI Head | Eye Gaze Is Tracked | Button | Button | `ButtonFallback<br><EyeGaze>/pose/isTracked<br><XRHMD>/isTracked<br>` | 無 |
| XRI Head | Eye Gaze Tracking State | Value | Integer | `IntegerFallback<br><EyeGaze>/pose/trackingState<br><XRHMD>/trackingState<br>` | 無 |
| XRI LeftHand | Position | Value | Vector3 | `Vector3Fallback<br><XRController>{LeftHand}/pointerPosition<br><XRController>{LeftHand}/devicePosition<br><XRHandDevice>{LeftHand}/devicePosition` | 無 |
| XRI LeftHand | Rotation | Value | Quaternion | `QuaternionFallback<br><XRController>{LeftHand}/pointerRotation<br><XRController>{LeftHand}/deviceRotation<br><XRHandDevice>{LeftHand}/deviceRotation` | 無 |
| XRI LeftHand | Is Tracked | Button | Button | `<XRController>{LeftHand}/isTracked<br><XRHandDevice>{LeftHand}/isTracked` | 無 |
| XRI LeftHand | Tracking State | Value | Integer | `<XRController>{LeftHand}/trackingState<br><XRHandDevice>{LeftHand}/trackingState` | 無 |
| XRI LeftHand | Haptic Device | PassThrough |  | `<XRController>{LeftHand}/*` | 無 |
| XRI LeftHand | Aim Position | Value | Vector3 | `<MetaAimHand>{LeftHand}/devicePosition` | 無 |
| XRI LeftHand | Aim Rotation | Value | Quaternion | `<MetaAimHand>{LeftHand}/deviceRotation` | 無 |
| XRI LeftHand | Aim Flags | Value | Integer | `<MetaAimHand>{LeftHand}/aimFlags` | 無 |
| XRI LeftHand | Pinch Position | Value | Vector3 | `<XRHandDevice>{LeftHand}/pinchPosition` | 無 |
| XRI LeftHand | Poke Position | Value | Vector3 | `<XRHandDevice>{LeftHand}/pokePosition` | 無 |
| XRI LeftHand | Poke Rotation | Value | Quaternion | `<XRHandDevice>{LeftHand}/pokeRotation` | 無 |
| XRI LeftHand | Grip Position | Value | Vector3 | `<XRHandDevice>{LeftHand}/gripPosition` | 無 |
| XRI LeftHand | Grip Rotation | Value | Quaternion | `<XRHandDevice>{LeftHand}/gripRotation` | 無 |
| XRI LeftHand Interaction | Select | Button | Button | `<XRController>{LeftHand}/{GripButton}<br><MetaAimHand>{LeftHand}/indexPressed` | 無 |
| XRI LeftHand Interaction | Select Value | Value | Axis | `<XRController>{LeftHand}/{Grip}<br><MetaAimHand>{LeftHand}/pinchStrengthIndex` | 無 |
| XRI LeftHand Interaction | Activate | Button | Button | `<XRController>{LeftHand}/{TriggerButton}` | 無 |
| XRI LeftHand Interaction | Activate Value | Value | Axis | `<XRController>{LeftHand}/{Trigger}` | 無 |
| XRI LeftHand Interaction | UI Press | Button | Button | `<XRController>{LeftHand}/{TriggerButton}<br><MetaAimHand>{LeftHand}/indexPressed` | 無 |
| XRI LeftHand Interaction | UI Press Value | Value | Axis | `<XRController>{LeftHand}/{Trigger}<br><MetaAimHand>{LeftHand}/pinchStrengthIndex` | 無 |
| XRI LeftHand Interaction | UI Scroll | Value | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` | InvertVector2(invertY=false) |
| XRI LeftHand Interaction | Rotate Anchor | Value | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` | ScaleVector2(y=0),StickDeadzone |
| XRI LeftHand Interaction | Translate Anchor | Value | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` | ScaleVector2(x=0),StickDeadzone |
| XRI LeftHand Interaction | Scale Toggle | Button | Button | `<XRController>{LeftHand}/{Primary2DAxisClick}` | 無 |
| XRI LeftHand Interaction | Scale Delta | Value | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` | ScaleVector2(x=0),StickDeadzone |
| XRI LeftHand Locomotion | Teleport Select | Value | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` | Sector(directions=-1,sweepBehavior=3) |
| XRI LeftHand Locomotion | Teleport Mode Activate | Value | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` | Sector(directions=1) |
| XRI LeftHand Locomotion | Teleport Mode Cancel | Button | Button | `<XRController>{LeftHand}/{GripButton}` | 無 |
| XRI LeftHand Locomotion | Teleport Direction | Value | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` | 無 |
| XRI LeftHand Locomotion | Turn | Value | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` | Sector(directions=12,sweepBehavior=1),Sector(directions=2,sweepBehavior=2) |
| XRI LeftHand Locomotion | Move | Value | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` | StickDeadzone |
| XRI LeftHand Locomotion | Grab Move | Button | Button | `<XRController>{LeftHand}/{GripButton}` | 無 |
| XRI LeftHand Locomotion | Snap Turn | Value | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` | Sector(directions=12,sweepBehavior=1),Sector(directions=2,sweepBehavior=2) |
| XRI RightHand | Position | Value | Vector3 | `Vector3Fallback<br><XRController>{RightHand}/pointerPosition<br><XRController>{RightHand}/devicePosition<br><XRHandDevice>{RightHand}/devicePosition` | 無 |
| XRI RightHand | Rotation | Value | Quaternion | `QuaternionFallback<br><XRController>{RightHand}/pointerRotation<br><XRController>{RightHand}/deviceRotation<br><XRHandDevice>{RightHand}/deviceRotation` | 無 |
| XRI RightHand | Is Tracked | Button | Button | `<XRController>{RightHand}/isTracked<br><XRHandDevice>{RightHand}/isTracked` | 無 |
| XRI RightHand | Tracking State | Value | Integer | `<XRController>{RightHand}/trackingState<br><XRHandDevice>{RightHand}/trackingState` | 無 |
| XRI RightHand | Haptic Device | PassThrough |  | `<XRController>{RightHand}/*` | 無 |
| XRI RightHand | Aim Position | Value | Vector3 | `<MetaAimHand>{RightHand}/devicePosition` | 無 |
| XRI RightHand | Aim Rotation | Value | Quaternion | `<MetaAimHand>{RightHand}/deviceRotation` | 無 |
| XRI RightHand | Aim Flags | Value | Integer | `<MetaAimHand>{RightHand}/aimFlags` | 無 |
| XRI RightHand | Pinch Position | Value | Vector3 | `<XRHandDevice>{RightHand}/pinchPosition` | 無 |
| XRI RightHand | Poke Position | Value | Vector3 | `<XRHandDevice>{RightHand}/pokePosition` | 無 |
| XRI RightHand | Poke Rotation | Value | Quaternion | `<XRHandDevice>{RightHand}/pokeRotation` | 無 |
| XRI RightHand | Grip Position | Value | Vector3 | `<XRHandDevice>{RightHand}/gripPosition` | 無 |
| XRI RightHand | Grip Rotation | Value | Quaternion | `<XRHandDevice>{RightHand}/gripRotation` | 無 |
| XRI RightHand Interaction | Select | Button | Button | `<XRController>{RightHand}/{GripButton}<br><MetaAimHand>{RightHand}/indexPressed` | 無 |
| XRI RightHand Interaction | Select Value | Value | Axis | `<XRController>{RightHand}/{Grip}<br><MetaAimHand>{RightHand}/pinchStrengthIndex` | 無 |
| XRI RightHand Interaction | Activate | Button | Button | `<XRController>{RightHand}/{TriggerButton}` | 無 |
| XRI RightHand Interaction | Activate Value | Value | Axis | `<XRController>{RightHand}/{Trigger}` | 無 |
| XRI RightHand Interaction | UI Press | Button | Button | `<XRController>{RightHand}/{TriggerButton}<br><MetaAimHand>{RightHand}/indexPressed` | 無 |
| XRI RightHand Interaction | UI Press Value | Value | Axis | `<XRController>{RightHand}/{Trigger}<br><MetaAimHand>{RightHand}/pinchStrengthIndex` | 無 |
| XRI RightHand Interaction | UI Scroll | Value | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` | InvertVector2(invertY=false) |
| XRI RightHand Interaction | Rotate Anchor | Value | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` | ScaleVector2(y=0),StickDeadzone |
| XRI RightHand Interaction | Translate Anchor | Value | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` | ScaleVector2(x=0),StickDeadzone |
| XRI RightHand Interaction | Scale Toggle | Button | Button | `<XRController>{RightHand}/{Primary2DAxisClick}` | 無 |
| XRI RightHand Interaction | Scale Delta | Value | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` | ScaleVector2(x=0),StickDeadzone |
| XRI RightHand Locomotion | Teleport Select | Value | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` | Sector(directions=-1,sweepBehavior=3) |
| XRI RightHand Locomotion | Teleport Mode Activate | Value | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` | Sector(directions=1) |
| XRI RightHand Locomotion | Teleport Mode Cancel | Button | Button | `<XRController>{RightHand}/{GripButton}` | 無 |
| XRI RightHand Locomotion | Teleport Direction | Value | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` | 無 |
| XRI RightHand Locomotion | Turn | Value | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` | Sector(directions=12,sweepBehavior=1),Sector(directions=2,sweepBehavior=2) |
| XRI RightHand Locomotion | Move | Value | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` | StickDeadzone |
| XRI RightHand Locomotion | Grab Move | Button | Button | `<XRController>{RightHand}/{GripButton}` | 無 |
| XRI RightHand Locomotion | Snap Turn | Value | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` | Sector(directions=12,sweepBehavior=1),Sector(directions=2,sweepBehavior=2) |
| XRI UI | Navigate | PassThrough | Vector2 | `2DVector<br><Gamepad>/leftStick/up<br><Gamepad>/rightStick/up<br><Gamepad>/leftStick/down<br><Gamepad>/rightStick/down<br><Gamepad>/leftStick/left<br><Gamepad>/rightStick/left<br><Gamepad>/leftStick/right<br><Gamepad>/rightStick/right<br><Gamepad>/dpad<br>2DVector<br><Joystick>/stick/up<br><Joystick>/stick/down<br><Joystick>/stick/left<br><Joystick>/stick/right<br>2DVector<br><Keyboard>/w<br><Keyboard>/upArrow<br><Keyboard>/s<br><Keyboard>/downArrow<br><Keyboard>/a<br><Keyboard>/leftArrow<br><Keyboard>/d<br><Keyboard>/rightArrow` | 無 |
| XRI UI | Submit | Button | Button | `*/{Submit}` | 無 |
| XRI UI | Cancel | Button | Button | `*/{Cancel}` | 無 |
| XRI UI | Point | PassThrough | Vector2 | `<Mouse>/position<br><Pen>/position<br><Touchscreen>/position` | 無 |
| XRI UI | Click | PassThrough | Button | `<Mouse>/leftButton<br><Pen>/tip<br><Touchscreen>/Press` | 無 |
| XRI UI | ScrollWheel | PassThrough | Vector2 | `<Mouse>/scroll` | 無 |
| XRI UI | MiddleClick | PassThrough | Button | `<Mouse>/middleButton` | 無 |
| XRI UI | RightClick | PassThrough | Button | `<Mouse>/rightButton` | 無 |
| Touchscreen Gestures | Tap Start Position | Value | Vector2 | `<TouchscreenGestureInputController>/tapStartPosition` | 無 |
| Touchscreen Gestures | Drag Current Position | Value | Vector2 | `<TouchscreenGestureInputController>/dragCurrentPosition<br>OneModifier<br><Mouse>/press<br><Mouse>/position` | 無 |
| Touchscreen Gestures | Drag Delta | Value | Vector2 | `<TouchscreenGestureInputController>/dragDelta` | 無 |
| Touchscreen Gestures | Pinch Start Position | Value | Vector2 | `<TouchscreenGestureInputController>/pinchStartPosition1` | 無 |
| Touchscreen Gestures | Pinch Gap | Value | Axis | `<TouchscreenGestureInputController>/pinchGap` | 無 |
| Touchscreen Gestures | Pinch Gap Delta | Value | Axis | `<TouchscreenGestureInputController>/pinchGapDelta` | 無 |
| Touchscreen Gestures | Twist Start Position | Value | Vector2 | `<TouchscreenGestureInputController>/twistStartPosition1` | 無 |
| Touchscreen Gestures | Twist Delta Rotation | Value | Axis | `<TouchscreenGestureInputController>/twistDeltaRotation` | 無 |
| Touchscreen Gestures | Screen Touch Count | Value | Integer | `<TouchscreenGestureInputController>/fingerCount` | 無 |

## 所有 Scene／Prefab／asset 的自訂方法持久化綁定掃描

透過 m_MethodName 以及 m_TargetAssemblyTypeName 搜尋自訂類別／方法。C# event 不會序列化成 UnityEvent。下列非空方法只列出目前主場景及其 XR Rig 等重要來源。

| 來源 | 方法名稱 | 目標型別（若有） |
|---|---|---|
| [Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:72](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:72>) | set_aimTarget | 需依同一持久化呼叫的 m_Target 解析，非自訂核心方法 |
| [Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:399](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/Samples/XR Interaction Toolkit/2.5.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab:399>) | set_aimTarget | 需依同一持久化呼叫的 m_Target 解析，非自訂核心方法 |

自訂方法名稱／目標型別候選結果：未找到。

方法名稱候選只作初篩，不能單憑同名就斷言呼叫自訂方法。現在只有 MissionManager 的兩組 C# 訂閱形成自訂事件接收鏈。

## XR OpenXR Feature 啟用值

OpenXR Feature 真正的 feature 開關為小寫 m_enabled；不能拿 Unity 元件通用的 m_Enabled=1 當 Feature 已啟用。

| Feature 資產名稱 | m_enabled | 來源 |
|---|---|---|
| HandCommonPosesInteraction Android | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:3](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:3>) |
| MetaQuestFeature Android | 1 | [Assets/XR/Settings/OpenXR Package Settings.asset:23](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:23>) |
| HPReverbG2ControllerProfile Standalone | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:59](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:59>) |
| MetaQuestTouchProControllerProfile Android | 1 | [Assets/XR/Settings/OpenXR Package Settings.asset:79](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:79>) |
| HandInteractionProfile Android | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:99](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:99>) |
| KHRSimpleControllerProfile Standalone | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:119](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:119>) |
| MockRuntime Standalone | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:139](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:139>) |
| MicrosoftMotionControllerProfile Standalone | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:160](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:160>) |
| EyeGazeInteraction Android | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:180](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:180>) |
| OculusTouchControllerProfile Android | 1 | [Assets/XR/Settings/OpenXR Package Settings.asset:200](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:200>) |
| MockRuntime Android | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:253](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:253>) |
| MicrosoftHandInteraction Standalone | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:305](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:305>) |
| PalmPoseInteraction Android | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:325](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:325>) |
| ConformanceAutomationFeature Standalone | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:362](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:362>) |
| HandCommonPosesInteraction Standalone | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:417](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:417>) |
| PalmPoseInteraction Standalone | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:437](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:437>) |
| DPadInteraction Standalone | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:457](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:457>) |
| ConformanceAutomationFeature Android | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:490](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:490>) |
| RuntimeDebuggerOpenXRFeature Standalone | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:510](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:510>) |
| HTCViveControllerProfile Standalone | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:532](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:532>) |
| MetaQuestTouchProControllerProfile Standalone | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:552](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:552>) |
| RuntimeDebuggerOpenXRFeature Android | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:572](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:572>) |
| ValveIndexControllerProfile Standalone | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:594](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:594>) |
| HandInteractionProfile Standalone | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:614](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:614>) |
| OculusQuestFeature Android | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:634](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:634>) |
| EyeGazeInteraction Standalone | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:656](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:656>) |
| KHRSimpleControllerProfile Android | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:676](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:676>) |
| MicrosoftHandInteraction Android | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:696](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:696>) |
| OculusTouchControllerProfile Standalone | 1 | [Assets/XR/Settings/OpenXR Package Settings.asset:716](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:716>) |
| DPadInteraction Android | 0 | [Assets/XR/Settings/OpenXR Package Settings.asset:736](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR/Settings/OpenXR Package Settings.asset:736>) |

## ProjectSettings 檢查清單

下表對全部 ProjectSettings 文字檔進行讀取與分類；未啟動 Unity，所以 Editor 的即時狀態不在此範圍。

| 設定檔 | 檢查重點 |
|---|---|
| [ProjectSettings/AudioManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/AudioManager.asset:1>) | 全域音量、音訊未停用、未指定 spatializer |
| [ProjectSettings/ClusterInputManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/ClusterInputManager.asset:1>) | Editor／引擎輔助設定；未找到自訂遊戲狀態保存於此 |
| [ProjectSettings/DynamicsManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/DynamicsManager.asset:1>) | 3D 重力、碰撞矩陣、物理設定 |
| [ProjectSettings/EditorBuildSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/EditorBuildSettings.asset:1>) | 建置 Scene 與 XR configObjects |
| [ProjectSettings/EditorSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/EditorSettings.asset:1>) | 文字序列化、Visible Meta Files、Play Mode 設定 |
| [ProjectSettings/GraphicsSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/GraphicsSettings.asset:1>) | Pipeline 未指派 SRP |
| [ProjectSettings/InputManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/InputManager.asset:1>) | Legacy 軸與按鍵定義，供條件鍵盤測試／舊 UI 模組 |
| [ProjectSettings/MemorySettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/MemorySettings.asset:1>) | Editor／引擎輔助設定；未找到自訂遊戲狀態保存於此 |
| [ProjectSettings/MultiplayerManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/MultiplayerManager.asset:1>) | Editor／引擎輔助設定；未找到自訂遊戲狀態保存於此 |
| [ProjectSettings/NavMeshAreas.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/NavMeshAreas.asset:1>) | Editor／引擎輔助設定；未找到自訂遊戲狀態保存於此 |
| [ProjectSettings/PackageManagerSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/PackageManagerSettings.asset:1>) | 套件管理設定 |
| [ProjectSettings/Packages/com.unity.testtools.codecoverage/Settings.json:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/Packages/com.unity.testtools.codecoverage/Settings.json:1>) | Code Coverage 設定，非玩法資料 |
| [ProjectSettings/Physics2DSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/Physics2DSettings.asset:1>) | 2D 設定；自訂玩法未使用 Collider2D |
| [ProjectSettings/PresetManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/PresetManager.asset:1>) | 預設元件／XR 設定樣板 |
| [ProjectSettings/ProjectSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/ProjectSettings.asset:1>) | Player、平台、Input、腳本後端 |
| [ProjectSettings/ProjectVersion.txt:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/ProjectVersion.txt:1>) | Editor 版本 |
| [ProjectSettings/QualitySettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/QualitySettings.asset:1>) | 平台預設品質與無 SRP 覆寫 |
| [ProjectSettings/SceneTemplateSettings.json:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/SceneTemplateSettings.json:1>) | Editor／引擎輔助設定；未找到自訂遊戲狀態保存於此 |
| [ProjectSettings/TagManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/TagManager.asset:1>) | 無自訂 tag，Layers 為內建名稱 |
| [ProjectSettings/TimeManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/TimeManager.asset:1>) | Fixed Timestep 0.02、timeScale=1 |
| [ProjectSettings/UnityConnectSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/UnityConnectSettings.asset:1>) | Editor／引擎輔助設定；未找到自訂遊戲狀態保存於此 |
| [ProjectSettings/VersionControlSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/VersionControlSettings.asset:1>) | Editor／引擎輔助設定；未找到自訂遊戲狀態保存於此 |
| [ProjectSettings/VFXManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/VFXManager.asset:1>) | Editor／引擎輔助設定；未找到自訂遊戲狀態保存於此 |
| [ProjectSettings/XRPackageSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/XRPackageSettings.asset:1>) | XR 套件升級設定記錄 |
| [ProjectSettings/XRSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/XRSettings.asset:1>) | 既存 XR 設定記錄 |
