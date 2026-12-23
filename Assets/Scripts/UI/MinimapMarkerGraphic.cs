using UnityEngine;
using UnityEngine.UI;

// Vector shapes stay sharp without additional textures or materials.
public class MinimapMarkerGraphic : MaskableGraphic
{
    public enum MarkerShape { Circle, Triangle, Diamond }
    public MarkerShape Shape { get; set; }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect r = rectTransform.rect;
        vh.AddVert(Vector3.zero, color, Vector2.zero);
        int count = Shape == MarkerShape.Circle ? 20 : Shape == MarkerShape.Triangle ? 3 : 4;
        for (int i = 0; i < count; i++)
        {
            float angle = Mathf.PI * 0.5f + i * Mathf.PI * 2f / count;
            vh.AddVert(new Vector3(Mathf.Cos(angle) * r.width * 0.5f,
                Mathf.Sin(angle) * r.height * 0.5f, 0f), color, Vector2.zero);
        }
        for (int i = 0; i < count; i++) vh.AddTriangle(0, i + 1, (i + 1) % count + 1);
    }
}
