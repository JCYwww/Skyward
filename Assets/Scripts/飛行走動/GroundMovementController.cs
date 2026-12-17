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

    public void CheckGround()
    {
        // 稍微往上抬一點再往下打射線，避免貼地太緊時漏判
        Vector3 origin = transform.position + Vector3.up * 0.1f;
        IsGrounded = Physics.Raycast(
            origin,
            Vector3.down,
            groundCheckDistance + 0.1f,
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
        // 1. 地面轉向
        if (Mathf.Abs(turnInput) > 0.001f)
        {
            float yawDelta = turnInput * groundTurnSpeed * Time.fixedDeltaTime;
            _rb.MoveRotation(_rb.rotation * Quaternion.Euler(0f, yawDelta, 0f));
        }

        // 2. 依 VR 頭顯（Main Camera）水平朝向計算地面移動方向
        Transform refTransform = Camera.main != null ? Camera.main.transform : transform;

        Vector3 forward = refTransform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude > 0.0001f) forward.Normalize();

        Vector3 right = refTransform.right;
        right.y = 0f;
        if (right.sqrMagnitude > 0.0001f) right.Normalize();

        Vector3 desiredMove = forward * moveInput.y + right * moveInput.x;
        if (desiredMove.sqrMagnitude > 1f) desiredMove.Normalize();

        Vector3 targetHorizVel = desiredMove * walkSpeed;
        Vector3 currentVel = _rb.velocity;
        Vector3 currentHorizVel = new Vector3(currentVel.x, 0f, currentVel.z);

        float rate = desiredMove.sqrMagnitude > 0.001f ? moveAcceleration : stopDeceleration;
        Vector3 nextHorizVel = Vector3.Lerp(currentHorizVel, targetHorizVel, rate * Time.fixedDeltaTime);

        // 保留原本 Y 軸速度，避免把落地貼合蓋掉
        _rb.velocity = new Vector3(nextHorizVel.x, currentVel.y, nextHorizVel.z);
    }
}
