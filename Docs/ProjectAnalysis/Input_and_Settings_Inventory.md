# 輸入、設定與建置清單

依目前磁碟檔案盤點；沒有透過Editor載入InputActionReference子資產，故不單靠內嵌m_Action名稱斷言實際Action。

## 自訂輸入分工

| 功能 | 現在來源 | 限制 |
|---|---|---|
| 地面移動／轉向／拍翅 | BirdController：WASD/方向鍵、J/L、Space與手勢 | 沒有舊版VR搖桿／flap／grip欄位 |
| 進食／喝水 | BirdEat：Legacy鍵盤E；選填Trigger自動模式 | Gameplay自動模式為false，沒有VR互動Action |
| HUD收合 | HUDToggleController：頭像Button、Tab、VR InputActionProperty | 這個Action只切UI，不替代角色控制 |
| XR姿態 | XR Rig套件追蹤／Stabilized Transform | Gameplay的Locomotion System inactive，不能當成移動來源 |

## Input Action檔案

下列列出所有4份輸入資產的maps與bindings，供核對Inspector引用。

### Assets/XR Interaction Toolkit/2.5.4/Starter Assets/XRI Default Input Actions.inputactions

[Assets/XR Interaction Toolkit/2.5.4/Starter Assets/XRI Default Input Actions.inputactions:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR Interaction Toolkit/2.5.4/Starter Assets/XRI Default Input Actions.inputactions:1>)

| Map | Action | 控制型別 | Binding |
|---|---|---|---|
| XRI Head | Position | Vector3 | `<XRHMD>/centerEyePosition` / `<HandheldARInputDevice>/devicePosition` |
| XRI Head | Rotation | Quaternion | `<XRHMD>/centerEyeRotation` / `<HandheldARInputDevice>/deviceRotation` |
| XRI Head | Is Tracked | Button | `<XRHMD>/isTracked` |
| XRI Head | Tracking State | Integer | `<XRHMD>/trackingState` |
| XRI Head | Eye Gaze Position | Vector3 | `Vector3Fallback` / `<EyeGaze>/pose/position` / `<XRHMD>/centerEyePosition` / `` |
| XRI Head | Eye Gaze Rotation | Quaternion | `QuaternionFallback` / `<EyeGaze>/pose/rotation` / `<XRHMD>/centerEyeRotation` / `` |
| XRI Head | Eye Gaze Is Tracked | Button | `ButtonFallback` / `<EyeGaze>/pose/isTracked` / `<XRHMD>/isTracked` / `` |
| XRI Head | Eye Gaze Tracking State | Integer | `IntegerFallback` / `<EyeGaze>/pose/trackingState` / `<XRHMD>/trackingState` / `` |
| XRI LeftHand | Position | Vector3 | `Vector3Fallback` / `<XRController>{LeftHand}/pointerPosition` / `<XRController>{LeftHand}/devicePosition` / `<XRHandDevice>{LeftHand}/devicePosition` |
| XRI LeftHand | Rotation | Quaternion | `QuaternionFallback` / `<XRController>{LeftHand}/pointerRotation` / `<XRController>{LeftHand}/deviceRotation` / `<XRHandDevice>{LeftHand}/deviceRotation` |
| XRI LeftHand | Is Tracked | Button | `<XRController>{LeftHand}/isTracked` / `<XRHandDevice>{LeftHand}/isTracked` |
| XRI LeftHand | Tracking State | Integer | `<XRController>{LeftHand}/trackingState` / `<XRHandDevice>{LeftHand}/trackingState` |
| XRI LeftHand | Haptic Device |  | `<XRController>{LeftHand}/*` |
| XRI LeftHand | Aim Position | Vector3 | `<MetaAimHand>{LeftHand}/devicePosition` |
| XRI LeftHand | Aim Rotation | Quaternion | `<MetaAimHand>{LeftHand}/deviceRotation` |
| XRI LeftHand | Aim Flags | Integer | `<MetaAimHand>{LeftHand}/aimFlags` |
| XRI LeftHand | Pinch Position | Vector3 | `<XRHandDevice>{LeftHand}/pinchPosition` |
| XRI LeftHand | Poke Position | Vector3 | `<XRHandDevice>{LeftHand}/pokePosition` |
| XRI LeftHand | Poke Rotation | Quaternion | `<XRHandDevice>{LeftHand}/pokeRotation` |
| XRI LeftHand | Grip Position | Vector3 | `<XRHandDevice>{LeftHand}/gripPosition` |
| XRI LeftHand | Grip Rotation | Quaternion | `<XRHandDevice>{LeftHand}/gripRotation` |
| XRI LeftHand Interaction | Select | Button | `<XRController>{LeftHand}/{GripButton}` / `<MetaAimHand>{LeftHand}/indexPressed` |
| XRI LeftHand Interaction | Select Value | Axis | `<XRController>{LeftHand}/{Grip}` / `<MetaAimHand>{LeftHand}/pinchStrengthIndex` |
| XRI LeftHand Interaction | Activate | Button | `<XRController>{LeftHand}/{TriggerButton}` |
| XRI LeftHand Interaction | Activate Value | Axis | `<XRController>{LeftHand}/{Trigger}` |
| XRI LeftHand Interaction | UI Press | Button | `<XRController>{LeftHand}/{TriggerButton}` / `<MetaAimHand>{LeftHand}/indexPressed` |
| XRI LeftHand Interaction | UI Press Value | Axis | `<XRController>{LeftHand}/{Trigger}` / `<MetaAimHand>{LeftHand}/pinchStrengthIndex` |
| XRI LeftHand Interaction | UI Scroll | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` |
| XRI LeftHand Interaction | Rotate Anchor | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` |
| XRI LeftHand Interaction | Translate Anchor | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` |
| XRI LeftHand Interaction | Scale Toggle | Button | `<XRController>{LeftHand}/{Primary2DAxisClick}` |
| XRI LeftHand Interaction | Scale Delta | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` |
| XRI LeftHand Locomotion | Teleport Select | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` |
| XRI LeftHand Locomotion | Teleport Mode Activate | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` |
| XRI LeftHand Locomotion | Teleport Mode Cancel | Button | `<XRController>{LeftHand}/{GripButton}` |
| XRI LeftHand Locomotion | Teleport Direction | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` |
| XRI LeftHand Locomotion | Turn | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` |
| XRI LeftHand Locomotion | Move | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` |
| XRI LeftHand Locomotion | Grab Move | Button | `<XRController>{LeftHand}/{GripButton}` |
| XRI LeftHand Locomotion | Snap Turn | Vector2 | `<XRController>{LeftHand}/{Primary2DAxis}` |
| XRI RightHand | Position | Vector3 | `Vector3Fallback` / `<XRController>{RightHand}/pointerPosition` / `<XRController>{RightHand}/devicePosition` / `<XRHandDevice>{RightHand}/devicePosition` |
| XRI RightHand | Rotation | Quaternion | `QuaternionFallback` / `<XRController>{RightHand}/pointerRotation` / `<XRController>{RightHand}/deviceRotation` / `<XRHandDevice>{RightHand}/deviceRotation` |
| XRI RightHand | Is Tracked | Button | `<XRController>{RightHand}/isTracked` / `<XRHandDevice>{RightHand}/isTracked` |
| XRI RightHand | Tracking State | Integer | `<XRController>{RightHand}/trackingState` / `<XRHandDevice>{RightHand}/trackingState` |
| XRI RightHand | Haptic Device |  | `<XRController>{RightHand}/*` |
| XRI RightHand | Aim Position | Vector3 | `<MetaAimHand>{RightHand}/devicePosition` |
| XRI RightHand | Aim Rotation | Quaternion | `<MetaAimHand>{RightHand}/deviceRotation` |
| XRI RightHand | Aim Flags | Integer | `<MetaAimHand>{RightHand}/aimFlags` |
| XRI RightHand | Pinch Position | Vector3 | `<XRHandDevice>{RightHand}/pinchPosition` |
| XRI RightHand | Poke Position | Vector3 | `<XRHandDevice>{RightHand}/pokePosition` |
| XRI RightHand | Poke Rotation | Quaternion | `<XRHandDevice>{RightHand}/pokeRotation` |
| XRI RightHand | Grip Position | Vector3 | `<XRHandDevice>{RightHand}/gripPosition` |
| XRI RightHand | Grip Rotation | Quaternion | `<XRHandDevice>{RightHand}/gripRotation` |
| XRI RightHand Interaction | Select | Button | `<XRController>{RightHand}/{GripButton}` / `<MetaAimHand>{RightHand}/indexPressed` |
| XRI RightHand Interaction | Select Value | Axis | `<XRController>{RightHand}/{Grip}` / `<MetaAimHand>{RightHand}/pinchStrengthIndex` |
| XRI RightHand Interaction | Activate | Button | `<XRController>{RightHand}/{TriggerButton}` |
| XRI RightHand Interaction | Activate Value | Axis | `<XRController>{RightHand}/{Trigger}` |
| XRI RightHand Interaction | UI Press | Button | `<XRController>{RightHand}/{TriggerButton}` / `<MetaAimHand>{RightHand}/indexPressed` |
| XRI RightHand Interaction | UI Press Value | Axis | `<XRController>{RightHand}/{Trigger}` / `<MetaAimHand>{RightHand}/pinchStrengthIndex` |
| XRI RightHand Interaction | UI Scroll | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` |
| XRI RightHand Interaction | Rotate Anchor | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` |
| XRI RightHand Interaction | Translate Anchor | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` |
| XRI RightHand Interaction | Scale Toggle | Button | `<XRController>{RightHand}/{Primary2DAxisClick}` |
| XRI RightHand Interaction | Scale Delta | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` |
| XRI RightHand Locomotion | Teleport Select | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` |
| XRI RightHand Locomotion | Teleport Mode Activate | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` |
| XRI RightHand Locomotion | Teleport Mode Cancel | Button | `<XRController>{RightHand}/{GripButton}` |
| XRI RightHand Locomotion | Teleport Direction | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` |
| XRI RightHand Locomotion | Turn | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` |
| XRI RightHand Locomotion | Move | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` |
| XRI RightHand Locomotion | Grab Move | Button | `<XRController>{RightHand}/{GripButton}` |
| XRI RightHand Locomotion | Snap Turn | Vector2 | `<XRController>{RightHand}/{Primary2DAxis}` |
| XRI UI | Navigate | Vector2 | `2DVector` / `<Gamepad>/leftStick/up` / `<Gamepad>/rightStick/up` / `<Gamepad>/leftStick/down` / `<Gamepad>/rightStick/down` / `<Gamepad>/leftStick/left` / `<Gamepad>/rightStick/left` / `<Gamepad>/leftStick/right` / `<Gamepad>/rightStick/right` / `<Gamepad>/dpad` / `2DVector` / `<Joystick>/stick/up` / `<Joystick>/stick/down` / `<Joystick>/stick/left` / `<Joystick>/stick/right` / `2DVector` / `<Keyboard>/w` / `<Keyboard>/upArrow` / `<Keyboard>/s` / `<Keyboard>/downArrow` / `<Keyboard>/a` / `<Keyboard>/leftArrow` / `<Keyboard>/d` / `<Keyboard>/rightArrow` |
| XRI UI | Submit | Button | `*/{Submit}` |
| XRI UI | Cancel | Button | `*/{Cancel}` |
| XRI UI | Point | Vector2 | `<Mouse>/position` / `<Pen>/position` / `<Touchscreen>/position` |
| XRI UI | Click | Button | `<Mouse>/leftButton` / `<Pen>/tip` / `<Touchscreen>/Press` |
| XRI UI | ScrollWheel | Vector2 | `<Mouse>/scroll` |
| XRI UI | MiddleClick | Button | `<Mouse>/middleButton` |
| XRI UI | RightClick | Button | `<Mouse>/rightButton` |
| Touchscreen Gestures | Tap Start Position | Vector2 | `<TouchscreenGestureInputController>/tapStartPosition` |
| Touchscreen Gestures | Drag Current Position | Vector2 | `<TouchscreenGestureInputController>/dragCurrentPosition` / `OneModifier` / `<Mouse>/press` / `<Mouse>/position` |
| Touchscreen Gestures | Drag Delta | Vector2 | `<TouchscreenGestureInputController>/dragDelta` |
| Touchscreen Gestures | Pinch Start Position | Vector2 | `<TouchscreenGestureInputController>/pinchStartPosition1` |
| Touchscreen Gestures | Pinch Gap | Axis | `<TouchscreenGestureInputController>/pinchGap` |
| Touchscreen Gestures | Pinch Gap Delta | Axis | `<TouchscreenGestureInputController>/pinchGapDelta` |
| Touchscreen Gestures | Twist Start Position | Vector2 | `<TouchscreenGestureInputController>/twistStartPosition1` |
| Touchscreen Gestures | Twist Delta Rotation | Axis | `<TouchscreenGestureInputController>/twistDeltaRotation` |
| Touchscreen Gestures | Screen Touch Count | Integer | `<TouchscreenGestureInputController>/fingerCount` |

### Assets/XR Interaction Toolkit/2.5.4/XR Device Simulator/XR Device Controller Controls.inputactions

[Assets/XR Interaction Toolkit/2.5.4/XR Device Simulator/XR Device Controller Controls.inputactions:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR Interaction Toolkit/2.5.4/XR Device Simulator/XR Device Controller Controls.inputactions:1>)

| Map | Action | 控制型別 | Binding |
|---|---|---|---|
| Controller | Axis 2D | Vector2 | `2DVector` / `<Keyboard>/w` / `<Keyboard>/s` / `<Keyboard>/a` / `<Keyboard>/d` |
| Controller | Resting Hand Axis 2D | Vector2 | `2DVector` / `<Keyboard>/i` / `<Keyboard>/k` / `<Keyboard>/j` / `<Keyboard>/l` / `2DVector` / `<Mouse>/forwardButton` / `<Mouse>/backButton` / `<Keyboard>/q` / `<Keyboard>/e` |
| Controller | Grip | Button | `<Keyboard>/g` |
| Controller | Trigger | Button | `<Mouse>/leftButton` |
| Controller | Primary Button | Button | `<Keyboard>/b` |
| Controller | Secondary Button | Button | `<Keyboard>/n` |
| Controller | Menu | Button | `<Keyboard>/m` |
| Controller | Primary 2D Axis Click | Button | `<Keyboard>/4` |
| Controller | Secondary 2D Axis Click | Button | `<Keyboard>/5` |
| Controller | Primary 2D Axis Touch | Button | `<Keyboard>/6` |
| Controller | Secondary 2D Axis Touch | Button | `<Keyboard>/7` |
| Controller | Primary Touch | Button | `<Keyboard>/8` |
| Controller | Secondary Touch | Button | `<Keyboard>/9` |

### Assets/XR Interaction Toolkit/2.5.4/XR Device Simulator/XR Device Hand Controls.inputactions

[Assets/XR Interaction Toolkit/2.5.4/XR Device Simulator/XR Device Hand Controls.inputactions:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR Interaction Toolkit/2.5.4/XR Device Simulator/XR Device Hand Controls.inputactions:1>)

| Map | Action | 控制型別 | Binding |
|---|---|---|---|
| Hands | Poke | Button | `<Keyboard>/n` |
| Hands | Pinch | Button | `<Keyboard>/m` |
| Hands | Grab | Button | `<Keyboard>/k` |
| Hands | Thumb | Button | `<Keyboard>/l` |
| Hands | Open | Button | `<Keyboard>/o` |
| Hands | Fist | Button | `<Keyboard>/p` |

### Assets/XR Interaction Toolkit/2.5.4/XR Device Simulator/XR Device Simulator Controls.inputactions

[Assets/XR Interaction Toolkit/2.5.4/XR Device Simulator/XR Device Simulator Controls.inputactions:1](<D:/Master/#Projects/Unity/VR class final/Skyward/Assets/XR Interaction Toolkit/2.5.4/XR Device Simulator/XR Device Simulator Controls.inputactions:1>)

| Map | Action | 控制型別 | Binding |
|---|---|---|---|
| Main | Keyboard X Translate | Axis | `1DAxis` / `<Keyboard>/a` / `<Keyboard>/d` |
| Main | Keyboard Z Translate | Axis | `1DAxis` / `<Keyboard>/s` / `<Keyboard>/w` |
| Main | Keyboard Y Translate | Axis | `1DAxis` / `<Keyboard>/q` / `<Keyboard>/e` |
| Main | Toggle Manipulate Left | Button | `<Keyboard>/t` |
| Main | Toggle Manipulate Right | Button | `<Keyboard>/y` |
| Main | Toggle Manipulate Body | Button | `<Keyboard>/u` |
| Main | Manipulate Left | Button | `<Keyboard>/leftShift` |
| Main | Manipulate Right | Button | `<Keyboard>/space` |
| Main | Manipulate Head | Button | `<Mouse>/rightButton` |
| Main | Hand-Controller Mode | Button | `<Keyboard>/h` |
| Main | Cycle Devices | Button | `<Keyboard>/tab` |
| Main | Stop Manipulation | Button | `<Keyboard>/escape` |
| Main | Mouse Delta | Vector2 | `<Mouse>/delta` |
| Main | Mouse Scroll | Vector2 | `<Mouse>/scroll` |
| Main | Rotate Mode Override | Button | `<Keyboard>/leftCtrl` |
| Main | Toggle Mouse Transformation Mode | Button | `<Keyboard>/r` |
| Main | Negate Mode | Button | `<Mouse>/middleButton` |
| Main | Z Constraint | Button | `<Keyboard>/z` |
| Main | X Constraint | Button | `<Keyboard>/x` |
| Main | Y Constraint | Button | `<Keyboard>/c` |
| Main | Reset | Button | `<Keyboard>/v` |
| Main | Toggle Cursor Lock | Button | `<Keyboard>/backslash` |
| Main | Toggle Primary 2D Axis Target | Button | `<Keyboard>/1` |
| Main | Toggle Secondary 2D Axis Target | Button | `<Keyboard>/2` |
| Main | Toggle Device Position Target | Button | `<Keyboard>/3` |

## 全部ProjectSettings

| 路徑 | 內容範圍 |
|---|---|
| [ProjectSettings/AudioManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/AudioManager.asset:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
| [ProjectSettings/ClusterInputManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/ClusterInputManager.asset:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
| [ProjectSettings/DynamicsManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/DynamicsManager.asset:1>) | 3D物理與碰撞矩陣 |
| [ProjectSettings/EditorBuildSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/EditorBuildSettings.asset:1>) | MainMenu、CharacterSelect、Gameplay、Result啟用；SampleScene停用，FlightTutorial未列入 |
| [ProjectSettings/EditorSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/EditorSettings.asset:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
| [ProjectSettings/GraphicsSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/GraphicsSettings.asset:1>) | Built-in，SRP未指派 |
| [ProjectSettings/InputManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/InputManager.asset:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
| [ProjectSettings/MemorySettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/MemorySettings.asset:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
| [ProjectSettings/MultiplayerManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/MultiplayerManager.asset:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
| [ProjectSettings/NavMeshAreas.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/NavMeshAreas.asset:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
| [ProjectSettings/PackageManagerSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/PackageManagerSettings.asset:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
| [ProjectSettings/Packages/com.unity.testtools.codecoverage/Settings.json:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/Packages/com.unity.testtools.codecoverage/Settings.json:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
| [ProjectSettings/Physics2DSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/Physics2DSettings.asset:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
| [ProjectSettings/PresetManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/PresetManager.asset:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
| [ProjectSettings/ProjectSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/ProjectSettings.asset:1>) | Both輸入、Android ARM64/IL2CPP與Player設定 |
| [ProjectSettings/ProjectVersion.txt:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/ProjectVersion.txt:1>) | Editor 2023.2.22f1 |
| [ProjectSettings/QualitySettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/QualitySettings.asset:1>) | 各平台品質與無SRP覆寫 |
| [ProjectSettings/SceneTemplateSettings.json:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/SceneTemplateSettings.json:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
| [ProjectSettings/TagManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/TagManager.asset:1>) | Layer與Tag，需與碰撞／範圍Mask一起看 |
| [ProjectSettings/TimeManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/TimeManager.asset:1>) | Fixed Timestep 0.02，timeScale=1 |
| [ProjectSettings/UnityConnectSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/UnityConnectSettings.asset:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
| [ProjectSettings/VersionControlSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/VersionControlSettings.asset:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
| [ProjectSettings/VFXManager.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/VFXManager.asset:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
| [ProjectSettings/XRPackageSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/XRPackageSettings.asset:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
| [ProjectSettings/XRSettings.asset:1](<D:/Master/#Projects/Unity/VR class final/Skyward/ProjectSettings/XRSettings.asset:1>) | Editor／引擎／套件輔助設定，不是玩家結算資料庫 |
