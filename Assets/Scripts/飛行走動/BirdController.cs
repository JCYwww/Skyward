using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(FlightMotionDetector), typeof(FlightController))]
public class BirdController : MonoBehaviour
{
    [Header("電腦鍵盤測試開關（接上真機手柄時請關掉）")]
    public bool enableKeyboardTest = false;

    [Header("VR 手柄搖桿輸入（請在 Inspector 綁定 Reference）")]
    public InputActionProperty moveAction; // 左搖桿 (Vector2)
    public InputActionProperty turnAction; // 右搖桿 (Vector2)
    public float thumbstickDeadZone = 0.15f;

    [Header("VR 手柄拍翅按鍵（與雙手揮動並行）")]
    public InputActionProperty flapAction; // 建議綁定左食指扳機鍵 (Trigger)

    [Header("VR 手柄握柄鍵（飛行時按住可緩慢降落）")]
    public InputActionProperty gripAction; // 建議綁定 Grip 按鍵
    public float slowDescentSpeed = -0.35f; // 緩降速度（負值為往下）

    [Header("起飛離地高度門檻（超過此高度視為在空中）")]
    public float takeoffAltitudeThreshold = 1.45f;

    [Header("若未掛 GroundMovementController 時的備援地面參數")]
    public float fallbackWalkSpeed = 3.0f;
    public float fallbackTurnSpeed = 45f;
    public float fallbackGroundCheckDistance = 1.15f;

    private Rigidbody _rb;
    private FlightMotionDetector _detector;
    private FlightController _flight;
    private GroundMovementController _ground;

    private bool _flapRequested;
    private bool _isAirborne;
    private bool _isGroundedFallback;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _detector = GetComponent<FlightMotionDetector>();
        _flight = GetComponent<FlightController>();
        _ground = GetComponent<GroundMovementController>();
    }

    private void OnEnable()
    {
        if (moveAction.action != null) moveAction.action.Enable();
        if (turnAction.action != null) turnAction.action.Enable();
        if (flapAction.action != null) flapAction.action.Enable();
        if (gripAction.action != null) gripAction.action.Enable();
    }

    private void OnDisable()
    {
        if (moveAction.reference == null && moveAction.action != null) moveAction.action.Disable();
        if (turnAction.reference == null && turnAction.action != null) turnAction.action.Disable();
        if (flapAction.reference == null && flapAction.action != null) flapAction.action.Disable();
        if (gripAction.reference == null && gripAction.action != null) gripAction.action.Disable();
    }

    private void Update()
    {
        if (flapAction.action != null && flapAction.action.WasPressedThisFrame())
        {
            _flapRequested = true;
        }

#if ENABLE_LEGACY_INPUT_MANAGER
        if (enableKeyboardTest && Input.GetKeyDown(KeyCode.Space))
        {
            _flapRequested = true;
        }
#endif
    }

    private void FixedUpdate()
    {
        // 1. 地面偵測與手勢取樣
        bool isGrounded = false;
        if (_ground != null)
        {
            _ground.CheckGround();
            isGrounded = _ground.IsGrounded;
        }
        else
        {
            _isGroundedFallback = Physics.Raycast(
                transform.position + Vector3.up * 0.1f,
                Vector3.down,
                fallbackGroundCheckDistance + 0.1f,
                ~0,
                QueryTriggerInteraction.Ignore
            );
            isGrounded = _isGroundedFallback;
        }

        _detector.SampleMotion();

        // 2. 檢查拍翅觸發（雙手體感 或 VR 拍翅鍵 / 空白鍵）
        bool hasFlap = false;
        float flapPower = 1f;

        if (_detector.TryConsumeFlap(out float motionPower))
        {
            hasFlap = true;
            flapPower = motionPower;
        }
        else if (_flapRequested)
        {
            hasFlap = true;
            flapPower = 1f;
        }
        _flapRequested = false;

        // 3. 取得轉向輸入（右搖桿在地面與空中都能轉；空中優先吃雙手 Roll，沒傾斜就用右搖桿）
        Vector2 rawTurnStick = turnAction.action != null
            ? turnAction.action.ReadValue<Vector2>()
            : Vector2.zero;
        float stickTurnInput = Mathf.Abs(rawTurnStick.x) >= thumbstickDeadZone ? rawTurnStick.x : 0f;

        float groundTurnInput = stickTurnInput;
        float airTurnInput = Mathf.Abs(_detector.RollInput) > 0.001f ? _detector.RollInput : stickTurnInput;

        bool isSlowDescending = gripAction.action != null && gripAction.action.IsPressed();

        // 4. 取得地面走動輸入（左搖桿）
        Vector2 groundMoveInput = moveAction.action != null
            ? moveAction.action.ReadValue<Vector2>()
            : Vector2.zero;
        if (groundMoveInput.magnitude < thumbstickDeadZone)
        {
            groundMoveInput = Vector2.zero;
        }

#if ENABLE_LEGACY_INPUT_MANAGER
        if (enableKeyboardTest)
        {
            if (Mathf.Abs(airTurnInput) < 0.001f)
            {
                if (Input.GetKey(KeyCode.J)) airTurnInput = -1f;
                else if (Input.GetKey(KeyCode.L)) airTurnInput = 1f;
            }
            if (Mathf.Abs(groundTurnInput) < 0.001f)
            {
                if (Input.GetKey(KeyCode.J)) groundTurnInput = -1f;
                else if (Input.GetKey(KeyCode.L)) groundTurnInput = 1f;
            }
            if (groundMoveInput.sqrMagnitude < 0.001f)
            {
                float h = 0f;
                float v = 0f;
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) h -= 1f;
                if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) h += 1f;
                if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) v += 1f;
                if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) v -= 1f;
                groundMoveInput = new Vector2(h, v);
            }
        }
#endif

        // 5. 拍翅即施予衝量並進入空中狀態
        if (hasFlap)
        {
            _flight.ApplyFlapImpulse(flapPower);
            _isAirborne = true;
        }

        // 6. 切換「空中滑翔」與「地面走動」
        if (transform.position.y > takeoffAltitudeThreshold)
        {
            _isAirborne = true;
        }
        else if (isGrounded && _rb.velocity.y <= 0.1f && !hasFlap)
        {
            _isAirborne = false;
        }

        // 7. 執行對應狀態的物理更新
        if (_isAirborne)
        {
            _flight.StepFlightPhysics(airTurnInput);

            if (isSlowDescending)
            {
                Vector3 vel = _rb.velocity;
                float targetY = vel.y > slowDescentSpeed
                    ? Mathf.Lerp(vel.y, slowDescentSpeed, 4f * Time.fixedDeltaTime)
                    : Mathf.Max(vel.y, slowDescentSpeed);
                _rb.velocity = new Vector3(vel.x, targetY, vel.z);
            }
        }
        else if (_ground != null)
        {
            _ground.StepGroundMovement(groundMoveInput, groundTurnInput);
        }
        else
        {
            StepFallbackGroundMovement(groundMoveInput, groundTurnInput);
        }
    }

    private void StepFallbackGroundMovement(Vector2 moveInput, float turnInput)
    {
        if (Mathf.Abs(turnInput) > 0.001f)
        {
            float yawDelta = turnInput * fallbackTurnSpeed * Time.fixedDeltaTime;
            _rb.MoveRotation(_rb.rotation * Quaternion.Euler(0f, yawDelta, 0f));
        }

        Vector3 forward = transform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude > 0.0001f) forward.Normalize();

        Vector3 right = transform.right;
        right.y = 0f;
        if (right.sqrMagnitude > 0.0001f) right.Normalize();

        Vector3 desiredMove = forward * moveInput.y + right * moveInput.x;
        if (desiredMove.sqrMagnitude > 1f) desiredMove.Normalize();

        Vector3 targetHorizVel = desiredMove * fallbackWalkSpeed;
        Vector3 nextHorizVel = Vector3.Lerp(
            new Vector3(_rb.velocity.x, 0f, _rb.velocity.z),
            targetHorizVel,
            10f * Time.fixedDeltaTime
        );

        _rb.velocity = new Vector3(nextHorizVel.x, _rb.velocity.y, nextHorizVel.z);
    }
}