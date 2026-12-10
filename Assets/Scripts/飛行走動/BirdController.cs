using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(FlightMotionDetector), typeof(FlightController))]
public class BirdController : MonoBehaviour
{
    [Header("電腦鍵盤測試開關（接上真機手柄時可關掉）")]
    public bool enableKeyboardTest = true;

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

    private bool _testFlapRequested;
    private bool _isAirborne;
    private bool _isGroundedFallback;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _detector = GetComponent<FlightMotionDetector>();
        _flight = GetComponent<FlightController>();
        _ground = GetComponent<GroundMovementController>();
    }

    private void Update()
    {
        if (enableKeyboardTest && Input.GetKeyDown(KeyCode.Space))
        {
            _testFlapRequested = true;
        }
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

        // 2. 檢查拍翅觸發（手勢或 Space 測試鍵）
        bool hasFlap = false;
        float flapPower = 1f;

        if (_detector.TryConsumeFlap(out float motionPower))
        {
            hasFlap = true;
            flapPower = motionPower;
        }
        else if (enableKeyboardTest && _testFlapRequested)
        {
            hasFlap = true;
            flapPower = 1f;
        }
        _testFlapRequested = false;

        // 3. 取得轉向輸入（先讀手勢 Roll，沒傾斜則用 J / L 測試）
        float turnInput = _detector.RollInput;
        if (enableKeyboardTest && Mathf.Abs(turnInput) < 0.001f)
        {
            if (Input.GetKey(KeyCode.J)) turnInput = -1f;
            else if (Input.GetKey(KeyCode.L)) turnInput = 1f;
        }

        // 4. 取得地面走動輸入（WASD 或方向鍵）
        Vector2 groundMoveInput = Vector2.zero;
        if (enableKeyboardTest)
        {
            float h = 0f;
            float v = 0f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) h -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) h += 1f;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) v += 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) v -= 1f;
            groundMoveInput = new Vector2(h, v);
        }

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
            _flight.StepFlightPhysics(turnInput);
        }
        else if (_ground != null)
        {
            _ground.StepGroundMovement(groundMoveInput, turnInput);
        }
        else
        {
            StepFallbackGroundMovement(groundMoveInput, turnInput);
        }

        // Debug.Log($"air={_isAirborne}, pos={transform.position}, vel={_rb.velocity}, yaw={transform.eulerAngles.y:F1}");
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