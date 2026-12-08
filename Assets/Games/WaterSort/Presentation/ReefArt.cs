using System;
using System.Collections.Generic;
using UnityEngine;

namespace Statue.WaterSort
{
    /// <summary>Original translucent glass and marine illustrations generated from analytic shapes.</summary>
    internal static class ReefArt
    {
        private static readonly Dictionary<string, Sprite> Items = new Dictionary<string, Sprite>();
        private static readonly Sprite[] Habitats = new Sprite[3];
        private static Sprite background;
        private static Sprite ring;
        private static Sprite glass;
        private static Sprite glassRim;
        private static Sprite tubeMask;
        private static Sprite liquidShade;

        private static readonly Branch[] Coral =
        {
            new Branch(0, -.82f, -.05f, .43f, .12f),
            new Branch(-.01f, .04f, -.48f, .38f, .09f),
            new Branch(-.48f, .38f, -.57f, .68f, .07f),
            new Branch(-.44f, .38f, -.83f, .62f, .065f),
            new Branch(-.04f, .36f, .13f, .72f, .09f),
            new Branch(.13f, .72f, .02f, .90f, .055f),
            new Branch(.01f, -.20f, .44f, .14f, .1f),
            new Branch(.44f, .14f, .69f, .50f, .07f),
            new Branch(.44f, .14f, .82f, .16f, .055f),
            new Branch(-.03f, -.35f, -.55f, -.23f, .09f),
            new Branch(-.55f, -.23f, -.72f, .07f, .065f)
        };

        private static readonly Vector2[] Star = RadialOutline(5, .84f, .35f);

        private readonly struct Branch
        {
            public readonly Vector2 Start;
            public readonly Vector2 End;
            public readonly float Width;

            public Branch(float x0, float y0, float x1, float y1, float width)
            {
                Start = new Vector2(x0, y0);
                End = new Vector2(x1, y1);
                Width = width;
            }
        }

        public static Sprite Background => background != null ? background :
            background = Raster("Open water", 256, 448, p => Water(p, 0, false));

        public static Sprite PlacementRing => ring != null ? ring :
            ring = Raster("Placement ring", 96, 96, p =>
                Alpha(Color.white, Ink(Mathf.Abs(p.magnitude - .78f) - .045f)));

        public static Sprite Glass => glass != null ? glass :
            glass = Raster("Tube glass", 114, 196, GlassInterior);

        public static Sprite GlassRim => glassRim != null ? glassRim :
            glassRim = Raster("Tube reflections", 114, 196, GlassEdges);

        public static Sprite TubeMask => tubeMask != null ? tubeMask :
            tubeMask = Raster("Tube interior mask", 92, 176, p =>
            {
                var local = new Vector2(p.x * 46, p.y * 88);
                float shape = TubeDistance(local, new Vector2(43, 86), 9, 29);
                return Alpha(Color.white, Mathf.Clamp01(.5f - shape));
            });

        public static Sprite LiquidShade => liquidShade != null ? liquidShade :
            liquidShade = Raster("Liquid refraction", 192, 52, p =>
            {
                float light = .75f + .18f * Mathf.Sqrt(Mathf.Clamp01(.5f + p.y * .5f));
                float gleam = .09f * Mathf.Pow(Mathf.Clamp01(p.y), 21);
                float caustic = .04f * Mathf.Sin(p.x * 8 + p.y * 4) * Mathf.Clamp01((p.y + 1) * .5f);
                return new Color(light + gleam + caustic, light + gleam, light + caustic, .99f);
            });

        public static Sprite Habitat(int zone)
        {
            zone = Mathf.Clamp(zone, 0, Habitats.Length - 1);
            if (Habitats[zone] == null)
                Habitats[zone] = Raster("Habitat " + zone, 336, 196, p => Water(p, zone, true), Vector4.one * 21);
            return Habitats[zone];
        }

        public static Sprite Item(string sku)
        {
            if (Items.TryGetValue(sku, out var sprite) && sprite != null)
                return sprite;

            Func<Vector2, Color> draw;
            switch (sku)
            {
                case "coral": draw = BranchingCoral; break;
                case "kelp": draw = Kelp; break;
                case "shell": draw = Shell; break;
                case "starfish": draw = Starfish; break;
                case "sea_fan": draw = SeaFan; break;
                case "anemone": draw = Anemone; break;
                case "moon_jelly": draw = MoonJelly; break;
                case "seahorse": draw = Seahorse; break;
                case "glass_sponge": draw = Sponge; break;
                default: draw = Shell; break;
            }
            return Items[sku] = Raster("Reef " + sku, 144, 144, draw);
        }

        private static Sprite Raster(string name, int width, int height, Func<Vector2, Color> paint,
            Vector4 border = default)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = name,
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                pixels[y * width + x] = paint(new Vector2((x + .5f) * 2 / width - 1, (y + .5f) * 2 / height - 1));
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            var sprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(.5f, .5f), 100,
                0, SpriteMeshType.FullRect, border);
            sprite.name = name;
            sprite.hideFlags = HideFlags.HideAndDontSave;
            return sprite;
        }

        private static Color Water(Vector2 p, int zone, bool habitat)
        {
            var low = zone == 2 ? Rgb(15, 22, 49) : Rgb(7, 24, 39);
            var high = zone == 0 ? Rgb(23, 94, 105) : zone == 1 ? Rgb(21, 92, 80) : Rgb(54, 58, 106);
            float light = Mathf.Clamp01(.50f + .46f * p.y - .18f * Mathf.Abs(p.x));
            var color = Color.Lerp(low, high, light);
            float ray = Mathf.Max(0, Mathf.Cos((p.x + p.y * .31f) * 16))
                * Mathf.Clamp01(.30f + p.y * .45f);
            color += Rgb(14, 31, 29) * ray * (habitat ? 1.3f : .5f);
            float tileX = (p.x + 1) * 24;
            float tileY = (p.y + 1) * 21;
            float random = Hash(Mathf.Floor(tileX), Mathf.Floor(tileY));
            var mote = new Vector2(tileX - Mathf.Floor(tileX) - random, tileY - Mathf.Floor(tileY) - .5f);
            float spark = (1 - Mathf.SmoothStep(0, 1, mote.magnitude / .105f)) * Mathf.Pow(random, 5);
            // A hand-authored current anchors the bottom, leaving the center visually quiet behind type.
            float ledge = -.67f + .13f * Mathf.Sin(5.1f * p.x + zone)
                + .065f * Mathf.Cos(13 * p.x - zone);
            float backLedge = ledge + .08f + .055f * Mathf.Cos(8 * p.x);
            color = Color.Lerp(color, low, Mathf.Clamp01((backLedge - p.y) * 30) * .54f);
            if (habitat)
            {
                color = Color.Lerp(color, Rgb(13, 47, 57), Mathf.Clamp01((ledge - p.y) * 20) * .8f);
                float ripple = Mathf.Max(0, Mathf.Cos(15 * p.y + 2.3f * Mathf.Sin(7 * p.x)));
                color += Rgb(21, 73, 72) * ripple * Mathf.Clamp01(ledge - p.y) * .9f;
            }
            else
            {
                float distance = Mathf.Abs(p.x * 6.5f + Mathf.Sin(p.y * 13 + zone) * .24f);
                float sideGrass = Mathf.Abs(p.x) > .68f ? Mathf.Max(0, Mathf.Cos(distance * 15)) : 0;
                color = Color.Lerp(color, low, sideGrass * Mathf.Clamp01(ledge + .24f - p.y) * 1.6f);
            }
            color += Rgb(159, 233, 218) * spark * (habitat ? .7f : .36f);
            color.a = habitat ? Ink(RoundDistance(p, new Vector2(.998f, .997f), .10f)) : 1;
            return color;
        }

        private static Color GlassInterior(Vector2 p)
        {
            var local = new Vector2(p.x * 57, p.y * 98 - 3);
            float silhouette = TubeDistance(local, new Vector2(48, 91), 9, 33);
            float side = Mathf.Pow(Mathf.Abs(p.x), 2) * .24f;
            return Alpha(Color.Lerp(Rgb(10, 29, 48), Rgb(42, 96, 112), .34f + p.y * .2f + side),
                Mathf.Clamp01(.5f - silhouette) * .95f);
        }

        private static Color GlassEdges(Vector2 p)
        {
            var local = new Vector2(p.x * 57, p.y * 98 - 3);
            float wall = TubeDistance(local, new Vector2(48, 91), 9, 33);
            var body = Color.Lerp(Rgb(43, 116, 136), Rgb(179, 228, 230), .29f + .26f * p.y - .24f * p.x);
            float border = Mathf.Clamp01(.5f - wall) * Mathf.Clamp01(wall + 3.5f);
            float reflection = .20f * Ink(Mathf.Abs(p.x + .68f) - .021f) * Ink(Mathf.Abs(p.y + .04f) - .48f);
            float farReflection = .13f * Ink(Mathf.Abs(p.x - .70f) - .015f) * Ink(Mathf.Abs(p.y - .25f) - .27f);
            var glass = Alpha(body, border + reflection + farReflection);
            float top = RoundDistance(local - new Vector2(0, 87), new Vector2(53, 6), 5);
            float topEdge = Mathf.Clamp01(.5f - top);
            return Over(glass, Color.Lerp(Rgb(44, 106, 127), Rgb(190, 232, 232), Mathf.Clamp01((local.y - 83) / 10)),
                topEdge);
        }

        private static float TubeDistance(Vector2 p, Vector2 extent, float lipRadius, float baseRadius) =>
            RoundDistance(p, extent, p.y < 0 ? baseRadius : lipRadius);

        private static Color BranchingCoral(Vector2 p)
        {
            float distance = 10;
            foreach (var branch in Coral)
                distance = Mathf.Min(distance, Stroke(p, branch.Start, branch.End) - branch.Width);
            var color = Shade(p, Rgb(161, 49, 92), Rgb(255, 154, 137));
            color = Color.Lerp(color, Rgb(255, 240, 188), Spot(p, 34) * .28f);
            return Alpha(color, Ink(distance));
        }

        private static Color Kelp(Vector2 p)
        {
            var color = Color.clear;
            for (int i = 0; i < 5; i++)
            {
                float height = .51f + .10f * (i % 3);
                float localY = (p.y + .78f) / (1.70f - .10f * i);
                float splay = (i - 2) * localY * .33f;
                float wave = Mathf.Sin(localY * 6 + i * .8f) * localY * .14f;
                float x = p.x - splay - wave;
                float blade = Ellipse(new Vector2(x, p.y - (height - .80f)), new Vector2(.075f + i * .010f, height));
                var hue = Shade(p, Rgb(13, 103, 84), Rgb(167, 229, 104));
                color = Over(color, hue, Ink(blade));
                color = Over(color, Rgb(204, 246, 150), Ink(blade) * Ink(Mathf.Abs(x + .015f) - .009f) * .48f);
            }
            return color;
        }

        private static Color Shell(Vector2 p)
        {
            var center = new Vector2(0, -.63f);
            var q = p - center;
            float angle = Mathf.Atan2(q.x, q.y);
            float ribs = Mathf.Cos(angle * 17);
            float limit = 1.32f + .035f * ribs;
            float enclosure = Mathf.Max(q.magnitude - limit, Mathf.Abs(angle) - .79f);
            var color = Shade(p, Rgb(152, 79, 100), Rgb(253, 207, 152));
            color = Color.Lerp(color, Rgb(255, 231, 191), Mathf.Clamp01((ribs + .1f) * .47f));
            color = Color.Lerp(color, Rgb(146, 74, 106), Mathf.Pow(Mathf.Max(0, Mathf.Sin(q.magnitude * 31)), 9) * .19f);
            var result = Alpha(color, Ink(enclosure));
            return Over(result, Rgb(244, 182, 143), Ink(Ellipse(p - center, new Vector2(.20f, .12f))));
        }

        private static Color Starfish(Vector2 p)
        {
            float outline = PolygonDistance(p, Star);
            var color = Shade(p, Rgb(179, 73, 44), Rgb(255, 185, 96));
            color = Color.Lerp(color, Rgb(255, 234, 166), Spot(p + Vector2.one * .1f, 19) * .85f);
            return Alpha(color, Ink(outline));
        }

        private static Color SeaFan(Vector2 p)
        {
            var basePoint = new Vector2(0, -.81f);
            var q = p - basePoint;
            float angle = Mathf.Atan2(q.x, q.y);
            float rim = q.magnitude - 1.46f + .16f * Mathf.Cos(angle * 4);
            float fan = Mathf.Max(rim, Mathf.Abs(angle) - .66f);
            float ribs = Mathf.Abs(Mathf.Sin(angle * 38 + q.y * 3)) - .19f;
            float loops = Mathf.Abs(Mathf.Sin(q.magnitude * 29 - 3 * Mathf.Cos(angle * 11))) - .13f;
            float floor = Mathf.Abs(p.x) - .59f * Mathf.Clamp01(q.y);
            float veins = Mathf.Min(ribs, loops);
            var color = Shade(p, Rgb(122, 61, 162), Rgb(248, 167, 217));
            float veil = Ink(Mathf.Max(floor, fan)) * (.24f + .76f * Ink(veins * .11f));
            return Over(Alpha(color, veil), Rgb(210, 122, 202),
                Ink(Stroke(p, basePoint, new Vector2(.049f, .24f)) - .047f));
        }

        private static Color Anemone(Vector2 p)
        {
            var color = Alpha(Shade(p, Rgb(100, 49, 145), Rgb(209, 118, 188)),
                Ink(Ellipse(p - new Vector2(0, -.51f), new Vector2(.62f, .26f))));
            for (int i = 0; i < 13; i++)
            {
                float spineX = (i - 6) / 6f;
                float height = .56f + .28f * Mathf.Sin(i * 4.1f);
                var a = new Vector2(spineX * .45f, -.38f);
                var b = new Vector2(spineX * .56f - .07f, -.03f);
                var c = new Vector2(spineX * .8f + .05f, height - .18f);
                float tentacle = Mathf.Min(Stroke(p, a, b) - .056f, Stroke(p, b, c) - .045f);
                color = Over(color, Shade(p, Rgb(130, 55, 158), Rgb(238, 135, 220)), Ink(tentacle));
                color = Over(color, Rgb(251, 177, 211), Ink(Vector2.Distance(p, c) - .069f));
            }
            return color;
        }

        private static Color MoonJelly(Vector2 p)
        {
            var color = Color.clear;
            for (int i = 0; i < 7; i++)
            {
                float origin = (i - 3) * .139f;
                float x = p.x - origin - .06f * Mathf.Sin(p.y * 7 + i);
                float tail = Mathf.Max(Mathf.Abs(x) - .012f, -p.y - (.62f + .12f * (i % 3)));
                color = Over(color, Rgb(163, 193, 246), Ink(tail) * .68f);
            }
            var center = p - new Vector2(0, .10f);
            float bell = Mathf.Max(Ellipse(center, new Vector2(.74f, .57f)), -center.y - .065f);
            float trim = Ellipse(center + new Vector2(0, .040f), new Vector2(.73f, .083f));
            var shade = Shade(p, Rgb(103, 124, 236), Rgb(216, 242, 251));
            color = Over(color, shade, Ink(bell) * .87f);
            color = Over(color, Rgb(209, 217, 249), Ink(trim) * .85f);
            for (int i = 0; i < 4; i++)
            {
                var mark = new Vector2((i % 2 - .5f) * .22f, (i / 2 - .5f) * .11f + .30f);
                color = Over(color, Rgb(249, 207, 231), Ink(Ellipse(p - mark, new Vector2(.083f, .051f))) * .60f);
            }
            return color;
        }

        private static Color Seahorse(Vector2 p)
        {
            float head = Ellipse(p - new Vector2(.08f, .48f), new Vector2(.30f, .25f));
            float snout = RoundDistance(p - new Vector2(.37f, .43f), new Vector2(.20f, .086f), .079f);
            float neck = Stroke(p, new Vector2(.04f, .48f), new Vector2(-.17f, .09f)) - .16f;
            float belly = Ellipse(p - new Vector2(-.21f, .015f), new Vector2(.26f, .34f));
            float tailTop = Stroke(p, new Vector2(-.20f, -.16f), new Vector2(-.10f, -.42f)) - .12f;
            var tailCenter = new Vector2(.095f, -.51f);
            float tail = Mathf.Abs(Vector2.Distance(p, tailCenter) - .23f) - .068f;
            if (p.x < tailCenter.x && p.y > tailCenter.y + .055f)
                tail = Mathf.Max(tail, p.y - tailCenter.y - .12f);
            float shape = Mathf.Min(Mathf.Min(head, snout), Mathf.Min(Mathf.Min(neck, belly), Mathf.Min(tailTop, tail)));
            var hue = Shade(p, Rgb(196, 97, 64), Rgb(254, 215, 119));
            hue = Color.Lerp(hue, Rgb(255, 229, 156), Mathf.Max(0, Mathf.Sin((p.y + p.x * .24f) * 44)) * .32f);
            var color = Alpha(Rgb(250, 175, 128), Ink(Ellipse(p - new Vector2(-.46f, .07f), new Vector2(.16f, .12f))));
            color = Over(color, hue, Ink(shape));
            color = Over(color, Rgb(255, 243, 200), Ink(Vector2.Distance(p, new Vector2(.15f, .52f)) - .065f));
            return Over(color, Rgb(49, 45, 59), Ink(Vector2.Distance(p, new Vector2(.17f, .52f)) - .036f));
        }

        private static Color Sponge(Vector2 p)
        {
            var color = Color.clear;
            for (int i = 0; i < 5; i++)
            {
                float x = (i - 2) * .285f;
                float y = .60f - Mathf.Abs(i - 2) * .215f;
                float weave = (p.y + .7f) * x * .22f;
                var center = new Vector2(x + weave, (y - .66f) * .5f);
                float trunk = RoundDistance(p - center, new Vector2(.179f, (y + .75f) * .5f), .14f);
                float shade = .28f + .72f * Mathf.Clamp01(.47f + (p.x - center.x) * 3 + p.y * .23f);
                var hue = Color.Lerp(Rgb(35, 127, 165), Rgb(130, 232, 217), shade);
                hue = Color.Lerp(hue, Rgb(188, 247, 236), Spot(p, 34) * .60f);
                color = Over(color, hue, Ink(trunk));
                var mouth = new Vector2(x + (y + .7f) * x * .22f, y - .045f);
                color = Over(color, Rgb(170, 248, 225), Ink(Ellipse(p - mouth, new Vector2(.177f, .10f))));
                color = Over(color, Rgb(37, 131, 160), Ink(Ellipse(p - mouth, new Vector2(.122f, .057f))));
            }
            return color;
        }

        private static Color Rgb(byte red, byte green, byte blue) => new Color32(red, green, blue, 255);

        private static Color Shade(Vector2 p, Color low, Color high) =>
            Color.Lerp(low, high, Mathf.Clamp01(.5f + p.y * .47f - p.x * .19f));

        private static Color Alpha(Color color, float alpha)
        {
            color.a = Mathf.Clamp01(alpha);
            return color;
        }

        private static Color Over(Color under, Color over, float coverage)
        {
            float top = Mathf.Clamp01(coverage * over.a);
            float bottom = under.a * (1 - top);
            float alpha = top + bottom;
            return alpha > 0 ? Alpha((under * bottom + over * top) / alpha, alpha) : Color.clear;
        }

        private static float Ink(float distance) => Mathf.Clamp01(.5f - distance * 70);

        private static float Ellipse(Vector2 p, Vector2 halfSize) =>
            (new Vector2(p.x / halfSize.x, p.y / halfSize.y).magnitude - 1) * Mathf.Min(halfSize.x, halfSize.y);

        private static float RoundDistance(Vector2 p, Vector2 halfSize, float radius)
        {
            var q = new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y)) - halfSize + Vector2.one * radius;
            var outside = new Vector2(Mathf.Max(q.x, 0), Mathf.Max(q.y, 0));
            return outside.magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0) - radius;
        }

        private static float Stroke(Vector2 p, Vector2 a, Vector2 b)
        {
            var segment = b - a;
            float ratio = Mathf.Clamp01(Vector2.Dot(p - a, segment) / segment.sqrMagnitude);
            return Vector2.Distance(p, a + segment * ratio);
        }

        private static float PolygonDistance(Vector2 p, Vector2[] polygon)
        {
            bool inside = false;
            float best = 10;
            for (int i = 0; i < polygon.Length; i++)
            {
                var a = polygon[i];
                var b = polygon[(i + 1) % polygon.Length];
                best = Mathf.Min(best, Stroke(p, a, b));
                if ((a.y > p.y) != (b.y > p.y) && p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x)
                    inside = !inside;
            }
            return inside ? -best : best;
        }

        private static Vector2[] RadialOutline(int arms, float outer, float inner)
        {
            var points = new Vector2[arms * 2];
            for (int i = 0; i < points.Length; i++)
            {
                float angle = Mathf.PI * i / arms;
                float radius = i % 2 == 0 ? outer : inner;
                points[i] = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
            }
            return points;
        }

        private static float Spot(Vector2 p, float frequency)
        {
            var q = p * frequency;
            var cell = new Vector2(Mathf.Floor(q.x), Mathf.Floor(q.y));
            float noise = Hash(cell.x, cell.y);
            var point = cell + new Vector2(noise, Hash(cell.y, cell.x));
            return Mathf.Clamp01(1 - Vector2.Distance(q, point) * 4) * noise;
        }

        private static float Hash(float x, float y)
        {
            float value = 0.1031f * x + 0.11369f * y;
            value -= Mathf.Floor(value);
            value *= (value + 12.653f) * (value + 47.237f);
            return value - Mathf.Floor(value);
        }
    }
}
