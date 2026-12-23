using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.UI;

// Full-page menus are placed once in the world, not attached to the moving head.
[DisallowMultipleComponent]
[RequireComponent(typeof(Canvas))]
public class VRMenuCanvas : MonoBehaviour
{
    private bool _headLocked;
    private bool _alwaysVisibleWorldMenu;
    private float _hudDistance = 1.2f, _hudWidth = 1.8f;
    private Camera _viewCamera, _overlayCamera;
    private Vector2 _layoutSize;
    private int _originalMask;
    private const int HUDLayer = 30;
    private const int ResultLayer = 29;
    private bool _resultMaskApplied, _mainIncludedResultLayer;
    private readonly Dictionary<XRRayInteractor, int> _rayMasks = new Dictionary<XRRayInteractor, int>();
    public static void Prepare(Canvas canvas)
    {
        if (canvas != null && canvas.GetComponent<VRMenuCanvas>() == null)
            canvas.gameObject.AddComponent<VRMenuCanvas>();
    }

    // Interactive result menus must not inherit the head-locked HUD's overlay layer.
    public static void PrepareWorldMenu(Canvas canvas)
    {
        if (canvas == null) return;
        canvas.transform.SetParent(null, false);
        SetLayer(canvas.transform, ResultLayer);
        canvas.overrideSorting = false;
        canvas.sortingOrder = 0;
        canvas.renderMode = XRSettings.isDeviceActive ? RenderMode.WorldSpace : RenderMode.ScreenSpaceOverlay;
        var raycaster = canvas.GetComponent<TrackedDeviceGraphicRaycaster>();
        if (raycaster == null) raycaster = canvas.gameObject.AddComponent<TrackedDeviceGraphicRaycaster>();
        raycaster.checkFor2DOcclusion = false;
        raycaster.checkFor3DOcclusion = false;
        Prepare(canvas);
        canvas.GetComponent<VRMenuCanvas>()._alwaysVisibleWorldMenu = true;
    }

    // Gameplay HUD follows the head; full-page menus remain fixed in the scene.
    public static void PrepareHUD(Canvas canvas, float distance = 1.2f, float width = 1.8f)
    {
        Prepare(canvas);
        if (canvas != null)
        {
            var presenter = canvas.GetComponent<VRMenuCanvas>();
            presenter._headLocked = true;
            presenter._hudDistance = Mathf.Max(0.3f, distance);
            presenter._hudWidth = Mathf.Max(0.3f, width);
        }
    }

    private IEnumerator Start()
    {
        while (!XRSettings.isDeviceActive || Camera.main == null) yield return null;
        // Allow the new scene's tracked camera to receive its first pose.
        yield return null;
        yield return null;
        Canvas canvas = GetComponent<Canvas>();
        Camera camera = Camera.main;
        if (canvas == null || camera == null) yield break;

        var rect = (RectTransform)canvas.transform;
        Vector2 layoutSize = rect.rect.size;
        var scaler = canvas.GetComponent<CanvasScaler>();
        if (canvas.renderMode != RenderMode.WorldSpace && scaler != null &&
            scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize)
            layoutSize = scaler.referenceResolution;
        if (layoutSize.x <= 0f || layoutSize.y <= 0f) layoutSize = new Vector2(1920f, 1080f);

        // Even an existing World Space canvas may have desktop-sized world geometry.
        // Preserve the layout's original aspect ratio, including CharacterSelect's 2200x1000.
        canvas.renderMode = RenderMode.WorldSpace;
        rect.SetParent(_headLocked ? camera.transform : null, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = layoutSize;
        float worldScale = 2.4f / layoutSize.x;
        if (_headLocked)
        {
            _viewCamera = camera;
            _layoutSize = layoutSize;
            ApplyHUDPose();
            _originalMask = camera.cullingMask;
            camera.cullingMask &= ~(1 << HUDLayer);
            var overlay = new GameObject("HUD Overlay Camera", typeof(Camera));
            overlay.transform.SetParent(camera.transform, false);
            _overlayCamera = overlay.GetComponent<Camera>();
            _overlayCamera.CopyFrom(camera);
            _overlayCamera.clearFlags = CameraClearFlags.Depth;
            _overlayCamera.cullingMask = 1 << HUDLayer;
            _overlayCamera.depth = camera.depth + 10f;
            _overlayCamera.nearClipPlane = 0.01f;
            _overlayCamera.farClipPlane = 10f;
            _overlayCamera.useOcclusionCulling = false;
            _overlayCamera.stereoTargetEye = StereoTargetEyeMask.Both;
            SetHUDLayer(transform);
        }
        else
        {
            SetLayer(transform, _alwaysVisibleWorldMenu ? ResultLayer : 5);
            if (!_alwaysVisibleWorldMenu) camera.cullingMask |= 1 << 5;
            rect.localScale = Vector3.one * worldScale;
            Vector3 forward = Vector3.ProjectOnPlane(camera.transform.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
            forward.Normalize();
            rect.SetPositionAndRotation(camera.transform.position + forward * 2f,
                Quaternion.LookRotation(forward, Vector3.up));
            if (_alwaysVisibleWorldMenu)
            {
                _viewCamera = camera;
                _mainIncludedResultLayer = (camera.cullingMask & (1 << ResultLayer)) != 0;
                var overlay = new GameObject("Result Overlay Camera", typeof(Camera));
                overlay.transform.SetParent(camera.transform, false);
                _overlayCamera = overlay.GetComponent<Camera>();
                _overlayCamera.CopyFrom(camera);
                _overlayCamera.clearFlags = CameraClearFlags.Depth;
                _overlayCamera.cullingMask = 1 << ResultLayer;
                _overlayCamera.depth = camera.depth + 20f;
                _overlayCamera.useOcclusionCulling = false;
                _overlayCamera.stereoTargetEye = StereoTargetEyeMask.Both;
                EnableResultRendering();
            }
        }
        canvas.worldCamera = _headLocked ? _overlayCamera : camera;
        if (canvas.GetComponent<TrackedDeviceGraphicRaycaster>() == null)
            canvas.gameObject.AddComponent<TrackedDeviceGraphicRaycaster>();

        // Locate/create an event system owned by this scene instead of trusting a stale static current.
        EventSystem events = null;
        foreach (var candidate in FindObjectsByType<EventSystem>(FindObjectsSortMode.None))
            if (candidate.gameObject.scene == gameObject.scene && candidate.enabled)
            { events = candidate; break; }
        if (events == null)
        {
            var root = new GameObject("XR Menu EventSystem", typeof(EventSystem));
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(root, gameObject.scene);
            events = root.GetComponent<EventSystem>();
        }
        foreach (var other in FindObjectsByType<EventSystem>(FindObjectsSortMode.None))
            if (other != events && other.gameObject.scene == gameObject.scene) other.enabled = false;
        foreach (var module in events.GetComponents<BaseInputModule>())
            if (!(module is XRUIInputModule)) module.enabled = false;
        var xr = events.GetComponent<XRUIInputModule>();
        if (xr == null) xr = events.gameObject.AddComponent<XRUIInputModule>();
        xr.enabled = true;
        Debug.Log($"[VRMenuCanvas] scene={gameObject.scene.name}, canvas={canvas.name}, headLocked={_headLocked}, layout={layoutSize}, width={(_headLocked ? _hudWidth : 2.4f)}, distance={(_headLocked ? _hudDistance : 2f)}, world-space UI ready");
    }
    private static void SetHUDLayer(Transform root)
    {
        SetLayer(root, HUDLayer);
    }

    private static void SetLayer(Transform root, int layer)
    {
        root.gameObject.layer = layer;
        foreach (Transform child in root) SetLayer(child, layer);
    }

    private void ApplyHUDPose()
    {
        if (_viewCamera == null || _layoutSize.x <= 0f) return;
        var rect = (RectTransform)transform;
        Vector3 scale = _viewCamera.transform.lossyScale;
        float pixelScale = _hudWidth / _layoutSize.x;
        rect.localRotation = Quaternion.identity;
        rect.localPosition = new Vector3(0f, 0f, _hudDistance / Mathf.Max(Mathf.Abs(scale.z), 0.0001f));
        rect.localScale = new Vector3(pixelScale / Mathf.Max(Mathf.Abs(scale.x), 0.0001f),
            pixelScale / Mathf.Max(Mathf.Abs(scale.y), 0.0001f), pixelScale / Mathf.Max(Mathf.Abs(scale.z), 0.0001f));
    }

    private void LateUpdate()
    {
        if (_alwaysVisibleWorldMenu && _viewCamera != null)
        {
            SetLayer(transform, ResultLayer);
            // Input uses the real world-space canvas and main camera; only drawing ignores world depth.
            GetComponent<Canvas>().worldCamera = _viewCamera;
            return;
        }
        if (!_headLocked || _viewCamera == null) return;
        ApplyHUDPose();
        if (_overlayCamera != null) _overlayCamera.farClipPlane = Mathf.Max(10f, _hudDistance + 5f);
        SetHUDLayer(transform); // Include indicator and UI created after initialization.
    }

    private void OnEnable()
    {
        if (_overlayCamera != null) _overlayCamera.enabled = true;
        if (_alwaysVisibleWorldMenu && _viewCamera != null) EnableResultRendering();
    }

    private void OnDisable()
    {
        if (_overlayCamera != null) _overlayCamera.enabled = false;
        if (_alwaysVisibleWorldMenu) RestoreResultRendering();
    }

    private void OnDestroy()
    {
        if (_alwaysVisibleWorldMenu) RestoreResultRendering();
        else if (_viewCamera != null) _viewCamera.cullingMask = _originalMask;
        if (_overlayCamera != null) Destroy(_overlayCamera.gameObject);
    }

    private void EnableResultRendering()
    {
        if (_viewCamera == null || _resultMaskApplied) return;
        _viewCamera.cullingMask &= ~(1 << ResultLayer);
        // XR UI tests the ray interactor mask separately from the camera culling mask.
        foreach (var ray in FindObjectsByType<XRRayInteractor>(FindObjectsSortMode.None))
        {
            if (ray.gameObject.scene != gameObject.scene) continue;
            _rayMasks[ray] = ray.raycastMask;
            ray.raycastMask |= 1 << ResultLayer;
        }
        _resultMaskApplied = true;
    }

    private void RestoreResultRendering()
    {
        if (!_resultMaskApplied) return;
        if (_viewCamera != null)
        {
            if (_mainIncludedResultLayer) _viewCamera.cullingMask |= 1 << ResultLayer;
            else _viewCamera.cullingMask &= ~(1 << ResultLayer);
        }
        foreach (var pair in _rayMasks) if (pair.Key != null) pair.Key.raycastMask = pair.Value;
        _rayMasks.Clear();
        _resultMaskApplied = false;
    }

}
