using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FlightController : MonoBehaviour
{
    [Header("飛行與滑翔手感")]
    public float flapForwardImpulse = 6.5f; // 拍翅向前推力
    public float flapUpImpulse = 3.0f;      // 拍翅向上升力
    public float glideCruiseSpeed = 7.5f;   // 滑翔前進速度
    public float glideSinkSpeed = -1.0f;    // 滑翔自然下沉速度
    public float turnSpeedDegPerSec = 70f;  // 轉向速度（度/秒，先設溫和防暈眩）
    public float maxFlightSpeed = 14f;      // 最高速度上限
    public float horizontalResponsiveness = 2.0f;
    public float verticalResponsiveness = 2.5f;

    [Header("飛行轉向漸入／漸出（秒）")]
    [Min(0.01f)] public float turnAccelerationTime = 0.3f;
    [Min(0.01f)] public float turnDecelerationTime = 0.35f;
    private float _currentYawRate, _yawRateVelocity;
    public float CurrentYawRate => _currentYawRate;

    [Header("雙食指板機俯衝")]
    [Min(1f)] public float diveForwardSpeedMultiplier = 1.35f;
    public float diveSinkSpeed = -6f;
    [Min(0.1f)] public float diveVerticalResponsiveness = 4f;

    private Rigidbody _rb;
    private float _airDrag;
    public float GlideDrainMultiplier { get; private set; } = 1f;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.useGravity = false;
    }

    public void ApplySpeciesTuning(BirdSpeciesData data)
    {
        if (data == null) return;

        _airDrag = data.airDrag;
        GlideDrainMultiplier = data.glideDrainMultiplier;
        glideCruiseSpeed = data.flightSpeed;
        flapForwardImpulse = data.flapImpulse * 1.1f;
        flapUpImpulse = data.flapImpulse * 0.5f;
        turnSpeedDegPerSec = Mathf.Clamp(data.turnSpeed * 0.55f, 45f, 110f);
        glideSinkSpeed = -1f;
        maxFlightSpeed = Mathf.Max(glideCruiseSpeed * 1.5f, 10f);
        ResetTurnSmoothing();
    }

    public void ApplyFlapImpulse(float strength)
    {
        float p = Mathf.Clamp(strength, 0.2f, 1.2f);
        Vector3 flatForward = GetFlatForward();
        Vector3 impulse = flatForward * (flapForwardImpulse * p) + Vector3.up * (flapUpImpulse * p);
        _rb.AddForce(impulse, ForceMode.Impulse);
        ClampSpeed();
    }

    public void StepFlightPhysics(float rollInput, bool isDiving = false)
    {
        _rb.drag = _airDrag;
        float targetYawRate = Mathf.Clamp(rollInput, -1f, 1f) * turnSpeedDegPerSec;
        float smoothTime = Mathf.Abs(targetYawRate) < Mathf.Abs(_currentYawRate)
            ? turnDecelerationTime : turnAccelerationTime;
        _currentYawRate = Mathf.SmoothDamp(_currentYawRate, targetYawRate, ref _yawRateVelocity,
            Mathf.Max(0.01f, smoothTime), Mathf.Infinity, Time.fixedDeltaTime);
        if (targetYawRate == 0f && Mathf.Abs(_currentYawRate) < 0.01f) ResetTurnSmoothing();
        if (Mathf.Abs(_currentYawRate) > 0.001f)
        {
            float yawStep = _currentYawRate * Time.fixedDeltaTime;
            _rb.MoveRotation(_rb.rotation * Quaternion.Euler(0f, yawStep, 0f));
        }

        Vector3 flatForward = GetFlatForward();
        Vector3 vel = _rb.velocity;
        Vector3 flatVel = new Vector3(vel.x, 0f, vel.z);
        Vector3 targetFlatVel = flatForward * glideCruiseSpeed * (isDiving ? Mathf.Max(1f, diveForwardSpeedMultiplier) : 1f);

        Vector3 nextFlatVel = Vector3.Lerp(flatVel, targetFlatVel, horizontalResponsiveness * Time.fixedDeltaTime);
        float targetY = isDiving ? Mathf.Min(diveSinkSpeed, glideSinkSpeed) : glideSinkSpeed;
        float response = isDiving ? diveVerticalResponsiveness : verticalResponsiveness;
        float nextYVel = Mathf.Lerp(vel.y, targetY, response * Time.fixedDeltaTime);

        _rb.velocity = new Vector3(nextFlatVel.x, nextYVel, nextFlatVel.z);
        ClampSpeed();

        _rb.angularVelocity = new Vector3(0f, _rb.angularVelocity.y, 0f);
    }

    public void ResetTurnSmoothing()
    {
        _currentYawRate = _yawRateVelocity = 0f;
    }

    private void OnDisable()
    {
        ResetTurnSmoothing();
    }

    private Vector3 GetFlatForward()
    {
        Vector3 f = transform.forward;
        f.y = 0f;
        return f.sqrMagnitude > 0.0001f ? f.normalized : Vector3.forward;
    }

    private void ClampSpeed()
    {
        if (_rb.velocity.magnitude > maxFlightSpeed)
        {
            _rb.velocity = _rb.velocity.normalized * maxFlightSpeed;
        }
    }
}
