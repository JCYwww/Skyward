using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class MissionTrigger : MonoBehaviour
{
    [Header("區域設定")]
    [SerializeField] private string zoneId = "Checkpoint_01";
    [SerializeField] private bool triggerOnce = true;

    private bool _hasTriggered = false;
    private MissionManager _missionManager;

    private void Awake()
    {
        _missionManager = FindFirstObjectByType<MissionManager>();
        var col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggerOnce && _hasTriggered) return;

        // 確認是玩家鳥角色進來
        if (other.GetComponentInParent<SurvivalManager>() == null) return;

        _hasTriggered = true;
        Debug.Log($"抵達任務區域：{zoneId}");
        _missionManager?.RegisterZoneVisited(zoneId);
    }
}