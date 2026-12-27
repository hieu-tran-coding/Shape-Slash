using System.Collections.Generic;
using UnityEngine;

namespace ShapeNSlash.Core
{
    /// <summary>
    /// Generates and caches crisp 2D geometric sprites at runtime so shapes render cleanly without external art files.
    /// </summary>
    public static class GeometricSpriteFactory
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static Sprite GetCircle(int resolution = 512)
        {
            string key = $"circle_{resolution}";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            Texture2D tex = CreateTexture(resolution, resolution);
            float center = (resolution - 1) * 0.5f;
            float radius = resolution * 0.46f;

            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    float alpha = Mathf.Clamp01(radius - dist + 0.5f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            tex.Apply();
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f), resolution);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetPolygon(int sides, int resolution = 512, float rotationDegrees = 0f)
        {
            sides = Mathf.Max(3, sides);
            string key = $"poly_{sides}_{resolution}_{rotationDegrees:F1}";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            Texture2D tex = CreateTexture(resolution, resolution);
            float half = resolution * 0.5f;
            float radius = resolution * 0.45f;
            float rotRad = rotationDegrees * Mathf.Deg2Rad;

            Vector2[] vertices = new Vector2[sides];
            for (int i = 0; i < sides; i++)
            {
                float angle = rotRad + (i * Mathf.PI * 2f / sides);
                vertices[i] = new Vector2(
                    half + Mathf.Cos(angle) * radius,
                    half + Mathf.Sin(angle) * radius
                );
            }

            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float signedDist = SignedDistanceToPolygon(new Vector2(x + 0.5f, y + 0.5f), vertices);
                    float alpha = Mathf.Clamp01(0.5f - signedDist);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            tex.Apply();
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f), resolution);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetGridTile(int size = 256, int lineThickness = 3, Color? bgColor = null, Color? lineColor = null)
        {
            Color bg = bgColor ?? new Color(0.08f, 0.09f, 0.12f, 1f);
            Color line = lineColor ?? new Color(0.16f, 0.18f, 0.24f, 1f);
            string key = $"grid_{size}_{lineThickness}_{ColorUtility.ToHtmlStringRGBA(bg)}_{ColorUtility.ToHtmlStringRGBA(line)}";

            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true)
            {
                filterMode = FilterMode.Trilinear,
                wrapMode = TextureWrapMode.Repeat,
                anisoLevel = 4
            };

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool isLine = x < lineThickness || y < lineThickness;
                    tex.SetPixel(x, y, isLine ? line : bg);
                }
            }

            tex.Apply();
            // 1 grid cell = 1 world unit
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            Cache[key] = sprite;
            return sprite;
        }

        private static Texture2D CreateTexture(int width, int height)
        {
            return new Texture2D(width, height, TextureFormat.RGBA32, true)
            {
                filterMode = FilterMode.Trilinear,
                wrapMode = TextureWrapMode.Clamp,
                anisoLevel = 4
            };
        }

        private static float SignedDistanceToPolygon(Vector2 p, Vector2[] v)
        {
            int n = v.Length;
            float d = Vector2.Dot(p - v[0], p - v[0]);
            float s = 1f;

            for (int i = 0, j = n - 1; i < n; j = i, i++)
            {
                Vector2 e = v[j] - v[i];
                Vector2 w = p - v[i];
                float t = Mathf.Clamp01(Vector2.Dot(w, e) / Vector2.Dot(e, e));
                Vector2 b = w - e * t;
                d = Mathf.Min(d, Vector2.Dot(b, b));

                bool c1 = p.y >= v[i].y;
                bool c2 = p.y < v[j].y;
                bool c3 = e.x * w.y > e.y * w.x;
                if ((c1 && c2 && c3) || (!c1 && !c2 && !c3))
                    s *= -1f;
            }

            return s * Mathf.Sqrt(d);
        }
    }
}
