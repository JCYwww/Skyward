using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit.UI;

// Screen-space overlay UI is not a headset canvas. Convert only when XR is active.
[DisallowMultipleComponent]
public class VRMenuCanvas : MonoBehaviour
{
    public static void Prepare(Canvas canvas)
    {
        if (canvas != null && canvas.GetComponent<VRMenuCanvas>() == null)
            canvas.gameObject.AddComponent<VRMenuCanvas>();
    }

    private IEnumerator Start()
    {
        // XR loader/camera initialization can finish after the menu's Start.
        while (!XRSettings.isDeviceActive || Camera.main == null) yield return null;
        Canvas canvas = GetComponent<Canvas>();
        Camera camera = Camera.main;
        if (canvas == null) yield break;
        if (canvas.renderMode != RenderMode.WorldSpace)
        {
            canvas.renderMode = RenderMode.WorldSpace;
            var rect = (RectTransform)canvas.transform;
            rect.SetParent(camera.transform, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(1920f, 1080f);
            rect.position = camera.transform.position + camera.transform.forward * 2f;
            rect.rotation = camera.transform.rotation;
            // Compensate for the existing scaled XR parent; display width is 2.4 world units.
            Vector3 scale = camera.transform.lossyScale;
            rect.localScale = new Vector3(0.00125f / Mathf.Max(Mathf.Abs(scale.x), 0.0001f),
                0.00125f / Mathf.Max(Mathf.Abs(scale.y), 0.0001f),
                0.00125f / Mathf.Max(Mathf.Abs(scale.z), 0.0001f));
        }
        canvas.worldCamera = camera;
        if (canvas.GetComponent<TrackedDeviceGraphicRaycaster>() == null)
            canvas.gameObject.AddComponent<TrackedDeviceGraphicRaycaster>();

        var events = EventSystem.current;
        if (events != null)
        {
            // Keep exactly one active event system in this scene.
            foreach (var other in FindObjectsByType<EventSystem>(FindObjectsSortMode.None))
                if (other != events && other.gameObject.scene == gameObject.scene) other.enabled = false;
            foreach (var module in events.GetComponents<BaseInputModule>())
                if (!(module is XRUIInputModule)) module.enabled = false;
            var xr = events.GetComponent<XRUIInputModule>();
            if (xr == null) xr = events.gameObject.AddComponent<XRUIInputModule>();
            xr.enabled = true;
        }
        Debug.Log($"[VRMenuCanvas] scene={gameObject.scene.name}, canvas={canvas.name}, world-space UI ready");
    }
}
