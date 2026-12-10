using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[RequireComponent(typeof(SurvivalManager))]
public class BirdEat : MonoBehaviour
{
    [Header("覓食設定")]
    [SerializeField] private float eatCooldown = 0.5f;
    [SerializeField] private bool autoEatOnTrigger = true;

    private SurvivalManager _survival;
    private Food _currentTargetFood;
    private float _cooldownTimer;

    public event Action<Food> OnFoodEaten;

    private void Awake()
    {
        _survival = GetComponent<SurvivalManager>();
    }

    private void Update()
    {
        if (_cooldownTimer > 0f)
        {
            _cooldownTimer -= Time.deltaTime;
        }
    }

    // 可由手把按鍵、啄食動作或狀態機呼叫
    public void TryEatTargetFood()
    {
        if (_cooldownTimer > 0f || _currentTargetFood == null || !_survival.IsAlive) return;

        float bonusMultiplier = 1f;
        // 範例：若之後加入鴿子「廣場拾荒者」等加成，可從角色屬性或技能系統取得倍率
        _survival.RestoreHunger(_currentTargetFood.HungerRestore * bonusMultiplier);

        OnFoodEaten?.Invoke(_currentTargetFood);
        _currentTargetFood.Consume();
        _currentTargetFood = null;
        _cooldownTimer = eatCooldown;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out Food food)) return;

        _currentTargetFood = food;
        if (autoEatOnTrigger)
        {
            TryEatTargetFood();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Food food) && _currentTargetFood == food)
        {
            _currentTargetFood = null;
        }
    }
}
