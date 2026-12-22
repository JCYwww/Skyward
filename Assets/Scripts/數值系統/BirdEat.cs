using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

[RequireComponent(typeof(SurvivalManager))]
public class BirdEat : MonoBehaviour
{
    [Header("覓食／喝水設定")]
    [SerializeField] private float eatCooldown = 0.5f;
    [SerializeField] private bool autoEatOnTrigger = false;
    [SerializeField] private KeyCode eatKey = KeyCode.E;
    [SerializeField] private float drinkMaxDistance = 4f; // 按 E 實際喝水的距離上限

    [Header("提示偵測設定")]
    [SerializeField] private float promptRadius = 8f;                 // 多遠會跳出提示字
    [SerializeField] private float scanInterval = 0.15f;               // 掃描間隔（秒）
    [SerializeField] private LayerMask interactLayerMask = ~0;         // 建議只勾 Food 與 WaterSource 的 Layer

    private readonly Collider[] _overlapBuffer = new Collider[16];
    private float _nextScanTime;

    private SurvivalManager _survival;
    private Food _currentTargetFood;
    private WaterSource _currentTargetWater;
    private bool _foodFromTrigger;
    private bool _waterFromTrigger;

    private float _cooldownTimer;
    private float _previousCooldownTimer;

    public Food CurrentTargetFood => _currentTargetFood;
    public WaterSource CurrentTargetWater => _currentTargetWater;

    public bool CanEatNow => _cooldownTimer <= 0f && _currentTargetFood != null && _survival != null && _survival.IsAlive;
    public bool CanDrinkNow => _cooldownTimer <= 0f && _currentTargetWater != null && _survival != null && _survival.IsAlive;

    public event Action<Food> OnFoodEaten;
    public event Action<Food> OnTargetFoodChanged;
    public event Action<WaterSource> OnTargetWaterChanged;
    public event Action OnCooldownEnded;

    private void Awake()
    {
        _survival = GetComponent<SurvivalManager>();
    }

    private void Update()
    {
        _previousCooldownTimer = _cooldownTimer;

        if (_cooldownTimer > 0f)
        {
            _cooldownTimer -= Time.deltaTime;
            if (_cooldownTimer <= 0f)
            {
                _cooldownTimer = 0f;
                if (_previousCooldownTimer > 0f)
                    OnCooldownEnded?.Invoke();
            }
        }

        if (!autoEatOnTrigger && Input.GetKeyDown(eatKey))
        {
            if (_currentTargetFood != null)
                TryEatTargetFood();
            else if (_currentTargetWater != null && IsWithinDrinkRange(_currentTargetWater))
                TryDrinkTargetWater();
        }
    }

    private void LateUpdate()
    {
        if (Time.time < _nextScanTime) return;
        _nextScanTime = Time.time + scanInterval;

        RefreshNearbyPromptTarget();
    }

    private void RefreshNearbyPromptTarget()
    {
        int count = Physics.OverlapSphereNonAlloc(
            transform.position,
            promptRadius,
            _overlapBuffer,
            interactLayerMask,
            QueryTriggerInteraction.Collide
        );

        Food bestFood = null;
        float bestFoodDist = float.MaxValue;

        WaterSource bestWater = null;
        float bestWaterDist = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            Collider col = _overlapBuffer[i];
            if (col == null || !col.enabled) continue;

            Food food = col.GetComponentInParent<Food>();
            if (food != null)
            {
                float d = Vector3.Distance(transform.position, food.transform.position);
                if (d < bestFoodDist)
                {
                    bestFoodDist = d;
                    bestFood = food;
                }
                continue;
            }

            WaterSource water = col.GetComponentInParent<WaterSource>();
            if (water != null)
            {
                Vector3 closest = col.ClosestPoint(transform.position);
                float d = Vector3.Distance(transform.position, closest);
                if (d < bestWaterDist)
                {
                    bestWaterDist = d;
                    bestWater = water;
                }
            }
        }

        if (bestFood != null)
        {
            SetTargetFood(bestFood, fromTrigger: false);
            if (!_waterFromTrigger) SetTargetWater(null, fromTrigger: false);
        }
        else if (bestWater != null)
        {
            SetTargetWater(bestWater, fromTrigger: false);
            if (!_foodFromTrigger) SetTargetFood(null, fromTrigger: false);
        }
        else
        {
            if (!_foodFromTrigger) SetTargetFood(null, fromTrigger: false);
            if (!_waterFromTrigger) SetTargetWater(null, fromTrigger: false);
        }
    }

    private bool IsWithinDrinkRange(WaterSource water)
    {
        if (water == null) return false;
        Collider col = water.GetComponentInChildren<Collider>();
        if (col == null) return true;

        float dist = Vector3.Distance(transform.position, col.ClosestPoint(transform.position));
        return dist <= drinkMaxDistance;
    }

    public void TryEatTargetFood()
    {
        if (!CanEatNow) return;

        Food target = _currentTargetFood;
        _survival.RestoreHunger(target.HungerRestore);
        OnFoodEaten?.Invoke(target);

        SetTargetFood(null, fromTrigger: false);
        target.Consume();
        _cooldownTimer = eatCooldown;
    }

    public void TryDrinkTargetWater()
    {
        if (!CanDrinkNow) return;

        WaterSource target = _currentTargetWater;
        _survival.RestoreHydration(target.HydrationRestore);
        _cooldownTimer = target.DrinkCooldown;
    }

    private void SetTargetFood(Food food, bool fromTrigger)
    {
        _foodFromTrigger = food != null && fromTrigger;
        if (_currentTargetFood == food) return;
        _currentTargetFood = food;
        OnTargetFoodChanged?.Invoke(_currentTargetFood);
    }

    private void SetTargetWater(WaterSource water, bool fromTrigger)
    {
        _waterFromTrigger = water != null && fromTrigger;
        if (_currentTargetWater == water) return;
        _currentTargetWater = water;
        OnTargetWaterChanged?.Invoke(_currentTargetWater);
    }

    private void OnTriggerEnter(Collider other)
    {
        Food food = other.GetComponentInParent<Food>();
        if (food != null)
        {
            SetTargetFood(food, fromTrigger: true);
            if (autoEatOnTrigger) TryEatTargetFood();
            return;
        }

        WaterSource water = other.GetComponentInParent<WaterSource>();
        if (water != null)
        {
            SetTargetWater(water, fromTrigger: true);
            if (autoEatOnTrigger) TryDrinkTargetWater();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        Food food = other.GetComponentInParent<Food>();
        if (_currentTargetFood == null && food != null)
            SetTargetFood(food, fromTrigger: true);

        WaterSource water = other.GetComponentInParent<WaterSource>();
        if (_currentTargetWater == null && water != null)
            SetTargetWater(water, fromTrigger: true);
    }

    private void OnTriggerExit(Collider other)
    {
        Food food = other.GetComponentInParent<Food>();
        if (food != null && _currentTargetFood == food)
        {
            _foodFromTrigger = false;
            SetTargetFood(null, fromTrigger: false);
        }

        WaterSource water = other.GetComponentInParent<WaterSource>();
        if (water != null && _currentTargetWater == water)
        {
            _waterFromTrigger = false;
            SetTargetWater(null, fromTrigger: false);
        }
    }
}