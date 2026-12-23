using UnityEngine;
using UnityEngine.UI;

// Projects actual velocity into the headset view. Looking around does not steer the bird.
[RequireComponent(typeof(Canvas))]
public class FlightDirectionIndicator : MonoBehaviour
{
    [SerializeField] private float minimumSpeed = 0.2f;
    private Rigidbody _body;
    private RectTransform _root, _marker;

    private void Start()
    {
        _root = (RectTransform)transform;
        var bird = FindFirstObjectByType<BirdController>();
        if (bird != null) _body = bird.GetComponent<Rigidbody>();
        var marker = new GameObject("Flight Direction Chevron", typeof(RectTransform), typeof(FlightChevronGraphic));
        _marker = (RectTransform)marker.transform;
        _marker.SetParent(transform, false);
        _marker.anchorMin = _marker.anchorMax = new Vector2(0.5f, 0.5f);
        _marker.sizeDelta = new Vector2(160f, 55f);
        marker.GetComponent<FlightChevronGraphic>().raycastTarget = false;
    }

    private void LateUpdate()
    {
        if (_body == null || _marker == null || Camera.main == null) return;
        Camera view = Camera.main;
        Vector3 direction = _body.velocity.sqrMagnitude >= minimumSpeed * minimumSpeed
            ? _body.velocity.normalized : _body.transform.forward;
        Vector3 local = view.transform.InverseTransformDirection(direction);
        Vector2 size = _root.rect.size;
        bool behind = local.z <= 0.01f;
        if (!behind)
        {
            Vector3 viewport = view.WorldToViewportPoint(view.transform.position + direction * 10f);
            _marker.anchoredPosition = new Vector2(Mathf.Clamp(viewport.x - 0.5f, -0.4f, 0.4f) * size.x,
                Mathf.Clamp(viewport.y - 0.5f, -0.38f, 0.38f) * size.y);
            _marker.localRotation = Quaternion.identity;
        }
        else
        {
            _marker.anchoredPosition = new Vector2((local.x >= 0f ? 0.4f : -0.4f) * size.x, -0.3f * size.y);
            _marker.localRotation = Quaternion.Euler(0f, 0f, local.x >= 0f ? -90f : 90f);
        }
    }
}

