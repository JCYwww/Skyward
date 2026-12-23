using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GroundMovementController : MonoBehaviour
{
    [Header("地面行走手感")]
    public float walkSpeed = 3.0f;            // 地面行走速度（先設慢一點比較穩、不易暈）
    public float groundTurnSpeed = 45f;       // 地面轉向速度（度/秒）
    public float moveAcceleration = 10f;      // 加速反應
    public float stopDeceleration = 12f;      // 放開按鍵時停下來的速度

    [Header("離地偵測")]
    public float groundCheckDistance = 1.15f; // Capsule 中心往下偵測地面的距離
    public LayerMask groundLayer = ~0;        // 地面圖層（預設全部，之後可指定地板 Layer）

    private Rigidbody _rb;

    public bool IsGrounded { get; private set; }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    public void ApplySpeciesTuning(BirdSpeciesData data)
    {
        if (data == null) return;

        walkSpeed = data.groundMoveSpeed;
        groundTurnSpeed = Mathf.Clamp(data.turnSpeed * 0.45f, 35f, 95f); // 地面轉向別太快，防 VR 暈
        moveAcceleration = Mathf.Lerp(8f, 14f, Mathf.Clamp01(data.hopImpulseMultiplier - 0.5f));
        stopDeceleration = Mathf.Lerp(10f, 18f, Mathf.Clamp01(data.hopImpulseMultiplier - 0.5f));
    }

    public void CheckGround()
    {
        // 稍微往上抬一點再往下打射線，避免貼地太緊時漏判
        Collider body = GetComponent<Collider>();
        Vector3 origin = body != null ? body.bounds.center : transform.position;
        float distance = body != null ? body.bounds.extents.y + 0.05f : groundCheckDistance;
        IsGrounded = Physics.Raycast(
            origin,
            Vector3.down,
            distance,
            groundLayer,
            QueryTriggerInteraction.Ignore
        );
    }

    /// <summary>
    /// moveInput: x = 左右, y = 前後
    /// turnInput: -1 左轉, +1 右轉
    /// </summary>
    public void StepGroundMovement(Vector2 moveInput, float turnInput)
    {
        _rb.drag = 0f;
        // 1. 地面轉向
        if (Mathf.Abs(turnInput) > 0.001f)
        {
            float yawDelta = turnInput * groundTurnSpeed * Time.fixedDeltaTime;
            _rb.MoveRotation(_rb.rotation * Quaternion.Euler(0f, yawDelta, 0f));
        }

        // 2. 依 Capsule 水平朝向計算地面移動方向
        Vector3 forward = transform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude > 0.0001f) forward.Normalize();

        Vector3 right = transform.right;
        right.y = 0f;
        if (right.sqrMagnitude > 0.0001f) right.Normalize();

        Vector3 desiredMove = forward * moveInput.y + right * moveInput.x;
        if (desiredMove.sqrMagnitude > 1f) desiredMove.Normalize();

        Vector3 targetHorizVel = desiredMove * walkSpeed;
        Vector3 currentVel = _rb.velocity;
        Vector3 currentHorizVel = new Vector3(currentVel.x, 0f, currentVel.z);

        float rate = desiredMove.sqrMagnitude > 0.001f ? moveAcceleration : stopDeceleration;
        Vector3 nextHorizVel = Vector3.Lerp(currentHorizVel, targetHorizVel, rate * Time.fixedDeltaTime);

        if (IsGrounded && currentVel.y <= 0f) currentVel.y = -0.1f;
        // Preserve vertical motion; airborne motion is handled by FlightController.
        _rb.velocity = new Vector3(nextHorizVel.x, currentVel.y, nextHorizVel.z);
    }
}
