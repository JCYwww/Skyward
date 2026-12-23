using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    [Header("食物預製物與生成點")]
    [SerializeField] private List<GameObject> foodPrefabs = new List<GameObject>();
    [SerializeField] private List<Transform> spawnPoints = new List<Transform>();

    [Header("生成規則")]
    [Tooltip("Maximum retained spawned objects, including foods temporarily hidden for respawn.")]
    [SerializeField] private int maxActiveFoods = 5;
    [SerializeField] private float spawnInterval = 4f;
    [SerializeField] private bool useRandomOffset = true;
    [SerializeField] private float randomRadius = 1.5f;

    private readonly List<GameObject> _spawnedFoods = new List<GameObject>();
    private Coroutine _spawnRoutine;

    private void OnEnable()
    {
        _spawnRoutine = StartCoroutine(SpawnLoop());
    }

    private void OnDisable()
    {
        if (_spawnRoutine != null)
            StopCoroutine(_spawnRoutine);
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            CleanupDestroyedFoods();

            if (_spawnedFoods.Count < maxActiveFoods && foodPrefabs.Count > 0 && spawnPoints.Count > 0)
            {
                SpawnOneFood();
            }

            yield return new WaitForSeconds(Mathf.Max(0.02f, spawnInterval));
        }
    }

    private void SpawnOneFood()
    {
        GameObject prefab = foodPrefabs[Random.Range(0, foodPrefabs.Count)];
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Count)];
        if (prefab == null || point == null) return;

        Vector3 position = point.position;
        if (useRandomOffset)
        {
            Vector2 circle = Random.insideUnitCircle * randomRadius;
            position += new Vector3(circle.x, 0f, circle.y);
        }

        GameObject instance = Instantiate(prefab, position, point.rotation);
        _spawnedFoods.Add(instance);
    }

    private void CleanupDestroyedFoods()
    {
        for (int i = _spawnedFoods.Count - 1; i >= 0; i--)
        {
            if (_spawnedFoods[i] == null)
                _spawnedFoods.RemoveAt(i);
        }
    }
}
