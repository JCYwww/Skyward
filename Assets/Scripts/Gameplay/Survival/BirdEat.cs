using System;
using UnityEngine;
using UnityEngine.XR;

[RequireComponent(typeof(SurvivalManager))]
public class BirdEat : MonoBehaviour
{
    [SerializeField] private float eatCooldown = 0.5f;
    [SerializeField] private bool autoEatOnTrigger;
    [SerializeField] private KeyCode eatKey = KeyCode.E;
    [SerializeField] private float drinkMaxDistance = 4f;
    [SerializeField] private float eatMaxDistance = 0.6f;
    [SerializeField] private float promptRadius = 8f;
    [SerializeField] private float scanInterval = 0.15f;
    [SerializeField] private LayerMask interactLayerMask = ~0;
    private Collider[] _buffer = new Collider[16];
    private SurvivalManager _survival;
    private Food _food;
    private WaterSource _water;
    private float _cooldown, _nextScan;
    private bool _previousInteract;
    public Food CurrentTargetFood => _food;
    public WaterSource CurrentTargetWater => _water;
    public bool CanEatNow => Ready && _food != null && _food.IsAvailable && Distance(_food) <= eatMaxDistance;
    public bool CanDrinkNow => Ready && _water != null && Distance(_water) <= drinkMaxDistance;
    private bool Ready => enabled && _survival != null && _survival.enabled && _survival.IsAlive && _cooldown <= 0f;
    public event Action<Food> OnFoodEaten;
    public event Action OnWaterDrunk;
    public event Action<Food> OnTargetFoodChanged;
    public event Action<WaterSource> OnTargetWaterChanged;
    public event Action OnCooldownEnded;
    private void Awake() => _survival = GetComponent<SurvivalManager>();
    private void Update()
    {
        if (_cooldown > 0f)
        {
            _cooldown = Mathf.Max(0f, _cooldown - Time.deltaTime);
            if (_cooldown == 0f) OnCooldownEnded?.Invoke();
        }
        if (Time.time >= _nextScan)
        {
            RefreshTargets();
            _nextScan = Time.time + Mathf.Max(0.02f, scanInterval);
        }
        var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        device.TryGetFeatureValue(CommonUsages.primaryButton, out bool interact);
        if (autoEatOnTrigger || Input.GetKeyDown(eatKey) || (interact && !_previousInteract))
        {
            RefreshTargets();
            if (CanEatNow) TryEatTargetFood();
            else if (CanDrinkNow) TryDrinkTargetWater();
        }
        _previousInteract = interact;
    }
    private float Distance(Component target)
    {
        float distance = float.PositiveInfinity;
        foreach (var col in target.GetComponentsInChildren<Collider>())
            if (col.enabled && col.gameObject.activeInHierarchy)
                distance = Mathf.Min(distance, Vector3.Distance(transform.position, col.ClosestPoint(transform.position)));
        return distance;
    }
    private void RefreshTargets()
    {
        int count;
        while (true)
        {
            count = Physics.OverlapSphereNonAlloc(transform.position, Mathf.Max(promptRadius, Mathf.Max(eatMaxDistance, drinkMaxDistance)), _buffer, interactLayerMask, QueryTriggerInteraction.Collide);
            if (count < _buffer.Length) break;
            Array.Resize(ref _buffer, _buffer.Length * 2);
        }
        Food food = null;
        WaterSource water = null;
        float best = float.PositiveInfinity;
        for (int i = 0; i < count; i++)
        {
            var col = _buffer[i];
            var candidateFood = col.GetComponentInParent<Food>();
            var candidateWater = col.GetComponentInParent<WaterSource>();
            float distance = Vector3.Distance(transform.position, col.ClosestPoint(transform.position));
            bool edible = candidateFood != null && candidateFood.IsAvailable && distance <= eatMaxDistance;
            bool drinkable = candidateWater != null && distance <= drinkMaxDistance;
            if (distance >= best || (!edible && !drinkable)) continue;
            best = distance;
            food = edible ? candidateFood : null;
            water = edible ? null : candidateWater;
        }
        if (_food != food) { _food = food; OnTargetFoodChanged?.Invoke(food); }
        if (_water != water) { _water = water; OnTargetWaterChanged?.Invoke(water); }
    }
    public void TryEatTargetFood()
    {
        if (!CanEatNow) return;
        Food target = _food;
        if (!target.TryConsume()) return;
        _cooldown = Mathf.Max(0.01f, eatCooldown);
        _survival.RestoreHunger(target.HungerRestore * _survival.EatRestoreMultiplier);
        OnFoodEaten?.Invoke(target);
        RefreshTargets();
    }
    public void TryDrinkTargetWater()
    {
        if (!CanDrinkNow) return;
        _survival.RestoreHydration(_water.HydrationRestore);
        _cooldown = Mathf.Max(0.01f, _water.DrinkCooldown);
        OnWaterDrunk?.Invoke();
    }
}
