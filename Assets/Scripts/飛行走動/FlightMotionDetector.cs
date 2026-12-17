using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlightMotionDetector : MonoBehaviour
{
    [Header("左右手控制器 Transform")]
    public Transform leftHand;
    public Transform rightHand;

    [Header("拍翅與傾斜參數")]
    public float flapDownSpeedThreshold = 1.2f; // 向下揮動速度門檻 (m/s)
    public float flapCooldown = 0.25f;          // 防重複觸發冷卻 (秒)
    public float rollHeightRange = 0.35f;       // 雙手高度差滿轉向基準 (m)
    public float rollDeadZone = 0.05f;          // 輕微手抖死區

    private Vector3 _prevLeftPos;
    private Vector3 _prevRightPos;
    private bool _initialized;
    private float _lastFlapTime = -10f;

    public float RollInput { get; private set; } // -1 左轉 ~ +1 右轉

    public void SampleMotion()
    {
        if (leftHand == null || rightHand == null)
        {
            RollInput = 0f;
            return;
        }

        Vector3 lPos = leftHand.localPosition;
        Vector3 rPos = rightHand.localPosition;

        if (!_initialized)
        {
            _prevLeftPos = lPos;
            _prevRightPos = rPos;
            _initialized = true;
            RollInput = 0f;
            return;
        }

        // 左手高於右手 -> 往右轉 (+1)；反之往左轉 (-1)
        float diff = lPos.y - rPos.y;
        float rawRoll = Mathf.Clamp(diff / Mathf.Max(rollHeightRange, 0.01f), -1f, 1f);
        RollInput = Mathf.Abs(rawRoll) < rollDeadZone ? 0f : rawRoll;

        _prevLeftPos = lPos;
        _prevRightPos = rPos;
    }

    public bool TryConsumeFlap(out float power)
    {
        power = 0f;
        if (leftHand == null || rightHand == null || !_initialized) return false;

        float dt = Mathf.Max(Time.fixedDeltaTime, 0.0001f);
        float leftDownSpeed = (_prevLeftPos.y - leftHand.localPosition.y) / dt;
        float rightDownSpeed = (_prevRightPos.y - rightHand.localPosition.y) / dt;

        // 暫時除錯用：雙手只要有一點往下動就印出來
        if (leftDownSpeed > 0.2f || rightDownSpeed > 0.2f)
        {
            Debug.Log($"[Flap] L={leftDownSpeed:F2}, R={rightDownSpeed:F2}, Threshold={flapDownSpeedThreshold}");
        }

        bool bothDown = leftDownSpeed >= flapDownSpeedThreshold && rightDownSpeed >= flapDownSpeedThreshold;
        if (bothDown && Time.time - _lastFlapTime >= flapCooldown)
        {
            _lastFlapTime = Time.time;
            float avgSpeed = (leftDownSpeed + rightDownSpeed) * 0.5f;
            power = Mathf.Clamp01(avgSpeed / 3.0f);
            return true;
        }
        return false;
    }
}
