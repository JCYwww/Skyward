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
    [Min(0f)] public float hungerDrainPerSecond = 1.5f;
    [Min(0.1f)] public float eatRestoreMultiplier = 1f;
    [Min(1)] public int missionCountMultiplier = 1;

    [Header("移動與飛行參考參數")]
    [Min(0.1f)] public float groundMoveSpeed = 4f;
    [Min(0.1f)] public float flightSpeed = 8f;
    [Min(0.1f)] public float flapImpulse = 5f;
}
