using UnityEngine;
using UnityEngine.Rendering;

// A world-space ring: independent of tiny food prefab scales and synchronized with availability.
[DisallowMultipleComponent]
public class FoodHalo : MonoBehaviour
{
    private Food _food;
    private LineRenderer _ring;
    private float _radius, _width, _height, _pulseSpeed;
    private Color _color;
    private bool _visible;
    private const int Segments = 64;
    private readonly Vector3[] _positions = new Vector3[Segments];

    public void Configure(Food food, float radius, float width, float height, Color tint, float pulseSpeed)
    {
        _food = food;
        _radius = Mathf.Max(0.05f, radius);
        _width = Mathf.Clamp(width, 0.005f, _radius * 0.5f);
        _height = Mathf.Max(0.01f, height);
        _color = tint;
        _pulseSpeed = Mathf.Max(0f, pulseSpeed);
        if (_ring == null)
        {
            Material material = Resources.Load<Material>("FoodHalo");
            if (material == null)
            {
                Debug.LogWarning("FoodHalo material missing from Resources.", this);
                return;
            }
            var child = new GameObject("Food Location Halo", typeof(LineRenderer));
            child.transform.SetParent(transform, false);
            _ring = child.GetComponent<LineRenderer>();
            _ring.sharedMaterial = material;
            _ring.useWorldSpace = true;
            _ring.loop = true;
            _ring.positionCount = Segments;
            _ring.alignment = LineAlignment.TransformZ;
            // Ring normals face upward; parent scaling does not change world-space ring radius.
            child.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            _ring.shadowCastingMode = ShadowCastingMode.Off;
            _ring.receiveShadows = false;
        }
        SetVisible(food != null && food.IsAvailable && food.enabled);
        UpdateRing();
    }

    public void SetVisible(bool visible)
    {
        _visible = visible;
        if (_ring != null) _ring.enabled = visible && isActiveAndEnabled && _food != null && _food.enabled && _food.IsAvailable;
    }

    private void LateUpdate()
    {
        if (_ring == null) return;
        _ring.enabled = _visible && _food != null && _food.enabled && _food.IsAvailable;
        if (_ring.enabled) UpdateRing();
    }

    private void UpdateRing()
    {
        if (_ring == null) return;
        Vector3 scale = transform.lossyScale;
        _ring.transform.localScale = new Vector3(1f / Mathf.Max(Mathf.Abs(scale.x), 0.0001f),
            1f / Mathf.Max(Mathf.Abs(scale.y), 0.0001f), 1f / Mathf.Max(Mathf.Abs(scale.z), 0.0001f));
        _ring.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * _pulseSpeed * Mathf.PI * 2f);
        float radius = _radius * Mathf.Lerp(0.92f, 1.08f, pulse);
        Vector3 center = transform.position + Vector3.up * _height;
        _ring.widthMultiplier = _width;
        Color tint = _color;
        tint.a *= Mathf.Lerp(0.5f, 1f, pulse);
        _ring.startColor = _ring.endColor = tint;
        for (int i = 0; i < Segments; i++)
        {
            float angle = i * Mathf.PI * 2f / Segments;
            _positions[i] = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
        }
        _ring.SetPositions(_positions);
    }

    private void OnDisable() { if (_ring != null) _ring.enabled = false; }
    private void OnEnable() { if (_ring != null) SetVisible(_visible); }
    private void OnDestroy() { if (_ring != null) Destroy(_ring.gameObject); }
}
