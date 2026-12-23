using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
[DisallowMultipleComponent]
public class BuildingDamage : MonoBehaviour
{
    [Header("扣血設定")]
    [SerializeField] private float damagePerHit = 15f;
    [SerializeField] private float minImpactSpeed = 2.0f;   // 輕擦不扣血，避免貼牆微碰就扣
    [SerializeField] private float hitCooldown = 1.0f;      // 避免連續貼撞一秒扣好幾次
    [SerializeField] private bool scaleBySpeed = true;      // 越快撞越痛

    [Header("判定目標")]
    [SerializeField] private bool requirePlayerTag = false;
    [SerializeField] private string playerTag = "Player";

    private float _lastHitTime = -999f;

    private void OnCollisionEnter(Collision collision)
    {
        if (Time.time - _lastHitTime < hitCooldown) return;

        if (requirePlayerTag && !collision.gameObject.CompareTag(playerTag))
            return;

        // 抓 SurvivalManager（支援掛在 BirdPlayer 或子/父物件）
        SurvivalManager survival = collision.gameObject.GetComponentInParent<SurvivalManager>();
        if (survival == null || !survival.IsAlive) return;

        float impactSpeed = collision.relativeVelocity.magnitude;
        if (impactSpeed < minImpactSpeed) return;

        float finalDamage = damagePerHit;
        if (scaleBySpeed)
        {
            float speedFactor = Mathf.Clamp(impactSpeed / 6f, 0.5f, 2.5f);
            finalDamage *= speedFactor;
        }

        _lastHitTime = Time.time;
        survival.DamageHealth(finalDamage);
    }
}
