using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterSource : MonoBehaviour
{
    [Header("補水設定")]
    [SerializeField] private float hydrationRestore = 25f;
    [SerializeField] private float drinkCooldown = 1.0f; // 避免一碰水面瞬間補滿

    public float HydrationRestore => hydrationRestore;
    public float DrinkCooldown => drinkCooldown;
}
