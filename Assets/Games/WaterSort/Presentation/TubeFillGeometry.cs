using UnityEngine;

namespace Statue.WaterSort
{
    /// <summary>Finds horizontal fill surfaces that preserve the displayed area under rotation.</summary>
    internal sealed class TubeFillGeometry
    {
        private const int ArcPoints = 7;
        private static readonly Vector2[] Outline = MakeOutline();
        private static readonly float FullArea = AreaBelow(Outline, 67);
        private readonly Vector2[] tiltedOutline = new Vector2[Outline.Length];
        private float minY;
        private float maxY;

        public void Orient(float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            float sine = Mathf.Sin(radians);
            float cosine = Mathf.Cos(radians);
            minY = float.PositiveInfinity;
            maxY = float.NegativeInfinity;
            for (int i = 0; i < Outline.Length; i++)
            {
                var corner = Outline[i];
                var point = new Vector2(cosine * corner.x - sine * corner.y, sine * corner.x + cosine * corner.y);
                tiltedOutline[i] = point;
                minY = Mathf.Min(minY, point.y);
                maxY = Mathf.Max(maxY, point.y);
            }
        }

        public float HeightAt(float fraction)
        {
            if (fraction <= 0)
                return minY;

            float area = FullArea * Mathf.Clamp01(fraction);
            float low = minY;
            float high = maxY;
            for (int i = 0; i < 13; i++)
            {
                float mid = (low + high) * .5f;
                if (AreaBelow(tiltedOutline, mid) < area)
                    low = mid;
                else
                    high = mid;
            }
            return (low + high) * .5f;
        }

        private static float AreaBelow(Vector2[] polygon, float height)
        {
            var previous = polygon[polygon.Length - 1];
            var first = Vector2.zero;
            var last = Vector2.zero;
            bool hasPoint = false;
            float area = 0;
            foreach (var point in polygon)
            {
                bool inside = point.y <= height;
                if (inside != (previous.y <= height))
                {
                    float position = (height - previous.y) / (point.y - previous.y);
                    var intersection = Vector2.LerpUnclamped(previous, point, position);
                    AddPoint(intersection, ref first, ref last, ref hasPoint, ref area);
                }
                if (inside)
                    AddPoint(point, ref first, ref last, ref hasPoint, ref area);
                previous = point;
            }
            return (area + last.x * first.y - last.y * first.x) * .5f;
        }

        private static void AddPoint(Vector2 point, ref Vector2 first, ref Vector2 last, ref bool hasPoint,
            ref float area)
        {
            if (!hasPoint)
                first = point;
            else
                area += last.x * point.y - last.y * point.x;
            last = point;
            hasPoint = true;
        }

        private static Vector2[] MakeOutline()
        {
            const float halfWidth = 43;
            const float halfHeight = 86;
            const float rim = 9;
            const float baseRadius = 29;
            var points = new Vector2[ArcPoints * 4];
            AddArc(points, 0, new Vector2(halfWidth - rim, halfHeight - rim), rim, 0);
            AddArc(points, 1, new Vector2(-halfWidth + rim, halfHeight - rim), rim, 90);
            AddArc(points, 2, new Vector2(-halfWidth + baseRadius, -halfHeight + baseRadius), baseRadius, 180);
            AddArc(points, 3, new Vector2(halfWidth - baseRadius, -halfHeight + baseRadius), baseRadius, 270);
            return points;
        }

        private static void AddArc(Vector2[] points, int corner, Vector2 center, float radius, float start)
        {
            for (int i = 0; i < ArcPoints; i++)
            {
                float angle = (start + i * (90f / (ArcPoints - 1))) * Mathf.Deg2Rad;
                points[corner * ArcPoints + i] = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            }
        }
    }
}
