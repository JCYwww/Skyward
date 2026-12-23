using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class DynamicMinimap : MonoBehaviour
{
    [Header("Tracked objects")]
    [SerializeField] private Transform player;
    [SerializeField] private MissionTrigger goal;
    [SerializeField] private Transform[] overviewAnchors;
    [SerializeField] private GameObject[] legacyMarkers;

    [Header("North-up city overview")]
    [SerializeField, Min(1f)] private float worldPadding = 20f;
    [SerializeField, Range(128, 1024)] private int textureResolution = 512;
    [SerializeField, Min(0.1f)] private float foodDiscoveryInterval = 0.5f;
    [SerializeField] private TMP_Text legendFontSource;

    private RectTransform _rect;
    private Camera _mapCamera;
    private RenderTexture _texture;
    private RectTransform _playerMarker, _goalMarker;
    private readonly Dictionary<Food, RectTransform> _foodMarkers = new Dictionary<Food, RectTransform>();
    private readonly List<Food> _removedFoods = new List<Food>();
    private readonly Stack<RectTransform> _markerPool = new Stack<RectTransform>();
    private readonly List<Renderer> _hiddenRenderers = new List<Renderer>();
    private float _nextDiscovery;
    private bool _ready;

    private void Start()
    {
        _rect = (RectTransform)transform;
        if (player == null)
        {
            var survival = FindFirstObjectByType<SurvivalManager>();
            if (survival != null) player = survival.transform;
        }
        if (player == null || goal == null)
        {
            Debug.LogError("[DynamicMinimap] Assign Player and the final MissionTrigger.", this);
            enabled = false;
            return;
        }

        // All scene Awake/OnEnable calls (including the food spawner) have already run.
        if (legacyMarkers != null)
            foreach (var old in legacyMarkers) if (old != null) old.SetActive(false);
        var oldImage = GetComponent<Image>();
        if (oldImage != null) oldImage.enabled = false;

        CreateOverview();
        _goalMarker = CreateMarker("Goal marker", MinimapMarkerGraphic.MarkerShape.Diamond,
            new Color(0.25f, 1f, 0.4f), 12f);
        DiscoverFoods();
        // The player is always drawn above food and goal markers.
        _playerMarker = CreateMarker("Player marker", MinimapMarkerGraphic.MarkerShape.Triangle,
            new Color(0.1f, 0.85f, 1f), 13f);
        CreateLegend();
        _ready = true;
    }

    private void CreateOverview()
    {
        Bounds area = new Bounds(player.position, Vector3.zero);
        area.Encapsulate(goal.transform.position);
        if (overviewAnchors != null)
            foreach (var anchor in overviewAnchors) if (anchor != null) area.Encapsulate(anchor.position);
        foreach (var food in FindObjectsByType<Food>(FindObjectsSortMode.None))
            if (food.gameObject.scene == gameObject.scene) area.Encapsulate(food.transform.position);

        var cameraObject = new GameObject("Minimap snapshot camera", typeof(Camera));
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(cameraObject, gameObject.scene);
        _mapCamera = cameraObject.GetComponent<Camera>();
        _mapCamera.enabled = false;
        _mapCamera.stereoTargetEye = StereoTargetEyeMask.None;
        _mapCamera.orthographic = true;
        _mapCamera.aspect = _rect.rect.width / Mathf.Max(1f, _rect.rect.height);
        _mapCamera.orthographicSize = Mathf.Max(area.extents.z + worldPadding,
            (area.extents.x + worldPadding) / _mapCamera.aspect);
        _mapCamera.transform.SetPositionAndRotation(new Vector3(area.center.x, area.max.y + 300f,
            area.center.z), Quaternion.Euler(90f, 0f, 0f));
        _mapCamera.nearClipPlane = 0.1f;
        _mapCamera.farClipPlane = 1000f;
        _mapCamera.cullingMask = ~((1 << 5) | (1 << 30));
        _mapCamera.clearFlags = CameraClearFlags.SolidColor;
        _mapCamera.backgroundColor = new Color(0.06f, 0.15f, 0.2f);
        _mapCamera.allowHDR = false;
        _mapCamera.allowMSAA = false;
        _mapCamera.useOcclusionCulling = false;

        int resolution = Mathf.Clamp(textureResolution, 128, 1024);
        _texture = new RenderTexture(resolution, resolution, 16, RenderTextureFormat.ARGB32);
        _texture.name = "Minimap city overview";
        _texture.Create();
        _mapCamera.targetTexture = _texture;

        // Only the static city is baked into the background. Dynamic objects use UI markers.
        HideForSnapshot(player);
        foreach (var food in FindObjectsByType<Food>(FindObjectsSortMode.None))
            if (food.gameObject.scene == gameObject.scene) HideForSnapshot(food.transform);
        try { _mapCamera.Render(); }
        finally
        {
            foreach (var renderer in _hiddenRenderers) if (renderer != null) renderer.forceRenderingOff = false;
            _hiddenRenderers.Clear();
        }

        var background = new GameObject("City overview", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        background.layer = gameObject.layer;
        background.transform.SetParent(transform, false);
        var rect = (RectTransform)background.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        var image = background.GetComponent<RawImage>();
        image.texture = _texture;
        image.raycastTarget = false;
    }

    private void HideForSnapshot(Transform root)
    {
        foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            if (renderer.forceRenderingOff) continue;
            renderer.forceRenderingOff = true;
            _hiddenRenderers.Add(renderer);
        }
    }

    private RectTransform CreateMarker(string label, MinimapMarkerGraphic.MarkerShape shape, Color color, float size)
    {
        var marker = new GameObject(label, typeof(RectTransform), typeof(CanvasRenderer), typeof(MinimapMarkerGraphic));
        marker.layer = gameObject.layer;
        marker.transform.SetParent(transform, false);
        var rect = (RectTransform)marker.transform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = Vector2.one * size;
        var graphic = marker.GetComponent<MinimapMarkerGraphic>();
        graphic.Shape = shape;
        graphic.color = color;
        graphic.raycastTarget = false;
        return rect;
    }

    private void CreateLegend()
    {
        if (legendFontSource == null) return;
        var label = new GameObject("Map legend", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        label.layer = gameObject.layer;
        label.transform.SetParent(transform, false);
        var rect = (RectTransform)label.transform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0f);
        rect.sizeDelta = new Vector2(0f, 22f);
        var text = label.GetComponent<TextMeshProUGUI>();
        text.font = legendFontSource.font;
        text.fontSize = 8f;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        text.text = "N: +Z\n<color=#1AD9FF>Player</color>  <color=#FFCC26>Food</color>  <color=#40FF66>Goal</color>";
    }

    private void DiscoverFoods()
    {
        foreach (var food in FindObjectsByType<Food>(FindObjectsSortMode.None))
        {
            if (food.gameObject.scene != gameObject.scene || _foodMarkers.ContainsKey(food)) continue;
            var marker = _markerPool.Count > 0 ? _markerPool.Pop() : CreateMarker("Food marker",
                MinimapMarkerGraphic.MarkerShape.Circle, new Color(1f, 0.8f, 0.15f), 8f);
            _foodMarkers.Add(food, marker);
        }
        if (_playerMarker != null) _playerMarker.SetAsLastSibling();
        _nextDiscovery = Time.unscaledTime + Mathf.Max(0.1f, foodDiscoveryInterval);
    }

    private void LateUpdate()
    {
        if (!_ready) return;
        if (Time.unscaledTime >= _nextDiscovery) DiscoverFoods();
        PlaceMarker(_playerMarker, player != null ? player.position : Vector3.zero,
            player != null && player.gameObject.activeInHierarchy);
        if (player != null)
        {
            Vector3 heading = player.forward;
            _playerMarker.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Atan2(heading.x, heading.z) * Mathf.Rad2Deg);
        }
        PlaceMarker(_goalMarker, goal != null ? goal.transform.position : Vector3.zero,
            goal != null && goal.isActiveAndEnabled);

        _removedFoods.Clear();
        foreach (var pair in _foodMarkers)
        {
            if (pair.Key == null)
            {
                pair.Value.gameObject.SetActive(false);
                _markerPool.Push(pair.Value);
                _removedFoods.Add(pair.Key);
                continue;
            }
            PlaceMarker(pair.Value, pair.Key.transform.position, pair.Key.IsAvailable && pair.Key.isActiveAndEnabled);
        }
        foreach (var food in _removedFoods) _foodMarkers.Remove(food);
    }

    private void PlaceMarker(RectTransform marker, Vector3 worldPosition, bool visible)
    {
        marker.gameObject.SetActive(visible);
        if (!visible) return;
        Vector3 viewport = _mapCamera.WorldToViewportPoint(worldPosition);
        Rect r = _rect.rect;
        float marginX = marker.rect.width * 0.5f / r.width;
        float marginY = marker.rect.height * 0.5f / r.height;
        // Clamp off-map objects to the border so the final destination is never lost.
        marker.anchoredPosition = new Vector2((Mathf.Clamp(viewport.x, marginX, 1f - marginX) - 0.5f) * r.width,
            (Mathf.Clamp(viewport.y, marginY, 1f - marginY) - 0.5f) * r.height);
    }

    private void OnDestroy()
    {
        if (_mapCamera != null)
        {
            _mapCamera.targetTexture = null;
            Destroy(_mapCamera.gameObject);
        }
        if (_texture != null) { _texture.Release(); Destroy(_texture); }
    }
}
