using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit.UI;

// Full-page menus are placed once in the world, not attached to the moving head.
[DisallowMultipleComponent]
[RequireComponent(typeof(Canvas))]
public class VRMenuCanvas : MonoBehaviour
{
    private bool _headLocked;
    public static void Prepare(Canvas canvas)
    {
        if (canvas != null && canvas.GetComponent<VRMenuCanvas>() == null)
            canvas.gameObject.AddComponent<VRMenuCanvas>();
    }

    // Gameplay HUD follows the head; full-page menus remain fixed in the scene.
    public static void PrepareHUD(Canvas canvas)
    {
        Prepare(canvas);
        if (canvas != null) canvas.GetComponent<VRMenuCanvas>()._headLocked = true;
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
            Vector3 parentScale = camera.transform.lossyScale;
            rect.localRotation = Quaternion.identity;
            rect.localPosition = new Vector3(0f, 0f, 2f / Mathf.Max(Mathf.Abs(parentScale.z), 0.0001f));
            rect.localScale = new Vector3(worldScale / Mathf.Max(Mathf.Abs(parentScale.x), 0.0001f),
                worldScale / Mathf.Max(Mathf.Abs(parentScale.y), 0.0001f),
                worldScale / Mathf.Max(Mathf.Abs(parentScale.z), 0.0001f));
        }
        else
        {
            rect.localScale = Vector3.one * worldScale;
            Vector3 forward = Vector3.ProjectOnPlane(camera.transform.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
            forward.Normalize();
            rect.SetPositionAndRotation(camera.transform.position + forward * 2f,
                Quaternion.LookRotation(forward, Vector3.up));
        }
        canvas.worldCamera = camera;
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
        Debug.Log($"[VRMenuCanvas] scene={gameObject.scene.name}, canvas={canvas.name}, headLocked={_headLocked}, layout={layoutSize}, width=2.4m, distance=2m, world-space UI ready");
    }
}
