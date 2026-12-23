using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewBirdSpecies", menuName = "Skyward VR/Bird Species Data")]
public class BirdSpeciesData : ScriptableObject
{
    [Header("基本資料")]
    public string speciesId = "pigeon";
    public string displayName = "鴿子";

    [Header("生存數值設定")]
    [Min(1f)] public float maxHunger = 100f;
    [Min(0f)] public float hungerDrainPerSecond = 100f / 180f;
    [Min(0.1f)] public float eatRestoreMultiplier = 1f;
    [Min(1)] public int missionCountMultiplier = 1;

    [Header("移動與飛行參考參數")]
    [Min(0.1f)] public float groundMoveSpeed = 4f;
    [Min(0.1f)] public float flightSpeed = 8f;
    [Min(0.1f)] public float flapImpulse = 5f;

    [Header("操控與手感差異")]
    [Min(0.1f)] public float turnSpeed = 120f;           // 轉向速度（度/秒）：Sparrow 可設較高
    [Range(0.1f, 2f)] public float hopImpulseMultiplier = 1f; // 地面加減速反應：Sparrow 可較高
    [Range(0.2f, 2f)] public float glideDrainMultiplier = 1f; // 滑翔耗能倍率：Pigeon 可較省力
    [Range(0.1f, 1f)] public float airDrag = 0.4f;            // 空中減速/煞車感
}
