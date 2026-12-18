using UnityEngine;
using UnityEngine.UI;

namespace CarMatch.View
{
    // Clip a simple atlas quad at the corners, including while the car turns or flies.
    public sealed class RoundedPiece : BaseMeshEffect
    {
        public float radius;

        public override void ModifyMesh(VertexHelper mesh)
        {
            if (!IsActive() || mesh.currentVertCount != 4 || radius <= 0f) return;
            var min = UIVertex.simpleVert;
            var max = UIVertex.simpleVert;
            mesh.PopulateUIVertex(ref min, 0);
            mesh.PopulateUIVertex(ref max, 2);
            mesh.Clear();
            var size = max.position - min.position;
            var uv = max.uv0 - min.uv0;
            mesh.AddVert(min.position + size * .5f, min.color, min.uv0 + uv * .5f);
            const int steps = 6, count = 4 * (steps + 1);
            for (int i = 0; i < count; i++)
            {
                int corner = i / (steps + 1);
                float a = (corner + i % (steps + 1) / (float)steps) * Mathf.PI * .5f;
                float u = (corner == 0 || corner == 3 ? 1 - radius : radius) + radius * Mathf.Cos(a);
                float v = (corner < 2 ? 1 - radius : radius) + radius * Mathf.Sin(a);
                mesh.AddVert(min.position + new Vector3(size.x * u, size.y * v), min.color,
                             new Vector2(min.uv0.x + uv.x * u, min.uv0.y + uv.y * v));
            }
            for (int i = 1; i <= count; i++) mesh.AddTriangle(0, i % count + 1, i);
        }
    }
}
