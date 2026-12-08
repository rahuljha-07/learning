using UnityEngine;
using UnityEngine.UI;

namespace Statue.WaterSort
{
    public sealed class PourStreamGraphic : Image
    {
        private const int Sections = 14;
        private Vector2 start;
        private Vector2 end;
        private float flow;
        private float time;

        public void Flow(Vector2 lip, Vector2 surface, float strength, float progress)
        {
            start = lip;
            end = surface;
            flow = strength;
            time = progress;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (flow <= .02f)
                return;

            var tangent = new Vector2((end.x - start.x) * .45f, -23);
            var control = start + tangent;
            Color sheen = Color.Lerp(color, Color.white, .52f);
            Vector2 previous = start;
            Vector2 previousNormal = new Vector2(-tangent.y, tangent.x).normalized;
            float previousWidth = flow * 3.8f;
            for (int i = 1; i <= Sections; i++)
            {
                float t = i / (float)Sections;
                var point = Vector2.Lerp(Vector2.Lerp(start, control, t), Vector2.Lerp(control, end, t), t);
                var delta = point - previous;
                var normal = new Vector2(-delta.y, delta.x).normalized;
                float width = flow * (3.8f - t * 1.25f + .46f * Mathf.Sin((t - time) * 43));
                Quad(mesh, previous - previousNormal * previousWidth, previous + previousNormal * previousWidth,
                    point + normal * width, point - normal * width, color);
                Quad(mesh, previous - previousNormal * previousWidth * .59f, previous - previousNormal * previousWidth * .20f,
                    point - normal * width * .20f, point - normal * width * .59f, sheen);
                previous = point;
                previousNormal = normal;
                previousWidth = width;
            }

            for (int i = 0; i < 4; i++)
            {
                float phase = Mathf.Repeat(time * 3.25f + i * .261f, 1);
                float side = i % 2 == 0 ? 1 : -1;
                var pos = end + new Vector2(side * phase * (9 + i * 3), 14 * Mathf.Sin(phase * Mathf.PI));
                float size = flow * (1 - phase) * (2 + i * .15f);
                Color splash = Color.Lerp(color, sheen, .43f);
                splash.a = 1 - phase;
                Quad(mesh, pos + Vector2.left * size, pos + Vector2.up * size,
                    pos + Vector2.right * size, pos + Vector2.down * size, splash);
            }
        }

        private static void Quad(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color tint)
        {
            int first = mesh.currentVertCount;
            var vertex = UIVertex.simpleVert;
            vertex.color = tint;
            vertex.uv0 = new Vector4(.5f, .5f, 0, 0);
            vertex.position = a;
            mesh.AddVert(vertex);
            vertex.position = b;
            mesh.AddVert(vertex);
            vertex.position = c;
            mesh.AddVert(vertex);
            vertex.position = d;
            mesh.AddVert(vertex);
            mesh.AddTriangle(first, first + 1, first + 2);
            mesh.AddTriangle(first, first + 2, first + 3);
        }
    }
}
