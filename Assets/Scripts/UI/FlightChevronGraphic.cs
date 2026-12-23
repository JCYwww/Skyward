using UnityEngine;
using UnityEngine.UI;

public class FlightChevronGraphic : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect r = rectTransform.rect;
        Vector2[] points = { new Vector2(-0.5f, -0.5f), new Vector2(0f, 0.5f),
            new Vector2(0.5f, -0.5f), new Vector2(0f, -0.12f) };
        for (int i = 0; i < points.Length; i++)
            vh.AddVert(new Vector3(points[i].x * r.width, points[i].y * r.height, 0f),
                new Color(1f, 1f, 1f, 0.7f), Vector2.zero);
        vh.AddTriangle(0, 1, 3); vh.AddTriangle(1, 2, 3);
    }
}
