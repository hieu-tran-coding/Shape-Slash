using System.Collections.Generic;
using UnityEngine;

namespace ShapeNSlash.Core
{
    /// <summary>
    /// Generates and caches crisp 2D arcade flat-vector sprites at runtime:
    /// dark ink contours, two-tone cel shading, glossy highlights, eyes, sparks, shadows,
    /// and a white 1:4 major/minor graph grid matching MenuTheme's visual language.
    /// </summary>
    public static class GeometricSpriteFactory
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();
        public static readonly Color InkColor = new Color(0.043f, 0.075f, 0.157f, 1f); // #0B1328 NavyBg/Ink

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
            Vector2[] vertices = BuildPolyVertices(sides, resolution, rotationDegrees, 0.45f);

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

        /// <summary>
        /// Cel-shaded circle sprite with crisp dark ink outline, lower-right shadow crescent, and glossy upper-left highlight.
        /// </summary>
        public static Sprite GetStyledCircle(Color baseColor, int resolution = 512)
        {
            string key = $"styled_circle_{ColorUtility.ToHtmlStringRGBA(baseColor)}_{resolution}";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            Texture2D tex = CreateTexture(resolution, resolution);
            float c = (resolution - 1) * 0.5f;
            float outerR = resolution * 0.46f;
            float borderW = resolution * 0.048f;
            float innerR = outerR - borderW;

            Color deepColor = Color.Lerp(baseColor, InkColor, 0.28f);
            Color highlightColor = Color.Lerp(baseColor, Color.white, 0.58f);

            // Light comes from upper-left (-0.4, +0.4)
            Vector2 litCenter = new Vector2(c - resolution * 0.05f, c + resolution * 0.055f);
            Vector2 glossCenter = new Vector2(c - resolution * 0.16f, c + resolution * 0.17f);
            Vector2 dotCenter = new Vector2(c - resolution * 0.25f, c + resolution * 0.05f);

            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    Vector2 p = new Vector2(x, y);
                    float dist = Vector2.Distance(p, new Vector2(c, c));
                    float outerAlpha = Mathf.Clamp01(outerR - dist + 0.75f);
                    if (outerAlpha <= 0f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    float innerMask = Mathf.Clamp01(innerR - dist + 0.75f);
                    Color col = InkColor;

                    if (innerMask > 0f)
                    {
                        // Base two-tone cel shade
                        float litDist = Vector2.Distance(p, litCenter);
                        float litMask = Mathf.Clamp01(innerR * 0.96f - litDist + 0.75f);
                        Color fill = Color.Lerp(deepColor, baseColor, litMask);

                        // Upper-left glossy specular oval
                        Vector2 g = p - glossCenter;
                        float gx = (g.x * 0.707f + g.y * 0.707f) / (resolution * 0.095f);
                        float gy = (-g.x * 0.707f + g.y * 0.707f) / (resolution * 0.044f);
                        float glossMask = Mathf.Clamp01(1f - Mathf.Sqrt(gx * gx + gy * gy) * 1.0f) * 0.92f;
                        glossMask = Mathf.Clamp01((glossMask - 0.15f) * 5f);

                        // Tiny companion specular dot
                        float dotDist = Vector2.Distance(p, dotCenter);
                        float dotMask = Mathf.Clamp01(resolution * 0.028f - dotDist + 0.75f);

                        fill = Color.Lerp(fill, Color.Lerp(highlightColor, Color.white, 0.7f), Mathf.Max(glossMask * 0.85f, dotMask * 0.75f));
                        col = Color.Lerp(InkColor, fill, innerMask);
                    }

                    col.a = outerAlpha;
                    tex.SetPixel(x, y, col);
                }
            }

            tex.Apply();
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f), resolution);
            Cache[key] = sprite;
            return sprite;
        }

        /// <summary>
        /// Cel-shaded regular polygon sprite with crisp dark ink outline, lower-right shadow facet, and upper-left rim highlight.
        /// </summary>
        public static Sprite GetStyledPolygon(int sides, Color baseColor, int resolution = 512, float rotationDegrees = 0f)
        {
            sides = Mathf.Max(3, sides);
            string key = $"styled_poly_{sides}_{ColorUtility.ToHtmlStringRGBA(baseColor)}_{resolution}_{rotationDegrees:F1}";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            Texture2D tex = CreateTexture(resolution, resolution);
            float borderW = resolution * 0.046f;
            Vector2[] outerVerts = BuildPolyVertices(sides, resolution, rotationDegrees, 0.45f);
            Vector2[] innerVerts = BuildPolyVertices(sides, resolution, rotationDegrees, 0.45f - (borderW / resolution) * 1.15f);

            Color deepColor = Color.Lerp(baseColor, InkColor, 0.28f);
            Color rimColor = Color.Lerp(baseColor, Color.white, 0.52f);
            float c = resolution * 0.5f;

            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                    float outerSd = SignedDistanceToPolygon(p, outerVerts);
                    float outerAlpha = Mathf.Clamp01(0.75f - outerSd);
                    if (outerAlpha <= 0f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    float innerSd = SignedDistanceToPolygon(p, innerVerts);
                    float innerMask = Mathf.Clamp01(0.75f - innerSd);
                    Color col = InkColor;

                    if (innerMask > 0f)
                    {
                        // Diagonal cel facet (lower-right darker, upper-left brighter)
                        float diag = (p.x - c) - (p.y - c);
                        float shadeMask = Mathf.Clamp01(0.5f + diag / (resolution * 0.08f));
                        Color fill = Color.Lerp(baseColor, deepColor, shadeMask * 0.42f);

                        // Crisp upper-left inner bevel rim
                        bool isUpperLeft = diag < -resolution * 0.03f;
                        float rimBand = isUpperLeft ? Mathf.Clamp01(1f - Mathf.Abs(innerSd + resolution * 0.02f) / (resolution * 0.02f)) : 0f;
                        fill = Color.Lerp(fill, rimColor, rimBand * 0.65f);

                        col = Color.Lerp(InkColor, fill, innerMask);
                    }

                    col.a = outerAlpha;
                    tex.SetPixel(x, y, col);
                }
            }

            tex.Apply();
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f), resolution);
            Cache[key] = sprite;
            return sprite;
        }

        /// <summary>
        /// Crisp dark ink eyes with white sclera, focused pupils, tiny glint, and fierce slanted V-brows (matches Menu Hero/Boss).
        /// </summary>
        public static Sprite GetArcadeEyes(int width = 256, int height = 140)
        {
            string key = $"arcade_eyes_{width}_{height}";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            Texture2D tex = CreateTexture(width, height);
            Vector2 lCenter = new Vector2(width * 0.30f, height * 0.45f);
            Vector2 rCenter = new Vector2(width * 0.70f, height * 0.45f);
            float eyeRx = width * 0.13f;
            float eyeRy = height * 0.25f;
            float socketPad = 1.24f;

            Vector2 lookOff = new Vector2(width * 0.035f, height * 0.02f);
            float pupilR = height * 0.105f;
            float glintR = height * 0.042f;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = new Vector2(x, y);
                    Color outCol = Color.clear;

                    // Left & Right eye sockets + sclera
                    float dlSocket = EllipseDist(p, lCenter, eyeRx * socketPad, eyeRy * socketPad);
                    float drSocket = EllipseDist(p, rCenter, eyeRx * socketPad, eyeRy * socketPad);
                    float socketAlpha = Mathf.Clamp01((1f - Mathf.Min(dlSocket, drSocket)) * 10f);
                    if (socketAlpha > 0f)
                        outCol = new Color(InkColor.r, InkColor.g, InkColor.b, socketAlpha);

                    float dlSclera = EllipseDist(p, lCenter, eyeRx, eyeRy);
                    float drSclera = EllipseDist(p, rCenter, eyeRx, eyeRy);
                    float scleraAlpha = Mathf.Clamp01((1f - Mathf.Min(dlSclera, drSclera)) * 10f);
                    if (scleraAlpha > 0f)
                        outCol = Color.Lerp(outCol, Color.white, scleraAlpha);

                    // Pupils
                    float dlPupil = Vector2.Distance(p, lCenter + lookOff);
                    float drPupil = Vector2.Distance(p, rCenter + lookOff);
                    float pupilAlpha = Mathf.Clamp01(pupilR - Mathf.Min(dlPupil, drPupil) + 0.7f);
                    if (pupilAlpha > 0f)
                        outCol = Color.Lerp(outCol, InkColor, pupilAlpha);

                    // Glints
                    Vector2 glintOff = new Vector2(-pupilR * 0.35f, pupilR * 0.4f);
                    float dlGlint = Vector2.Distance(p, lCenter + lookOff + glintOff);
                    float drGlint = Vector2.Distance(p, rCenter + lookOff + glintOff);
                    float glintAlpha = Mathf.Clamp01(glintR - Mathf.Min(dlGlint, drGlint) + 0.7f);
                    if (glintAlpha > 0f)
                        outCol = Color.Lerp(outCol, Color.white, glintAlpha);

                    // Slanted fierce V-brows cutting cleanly across the top of the eyes
                    float dlBrow = SegmentDist(p, new Vector2(width * 0.08f, height * 0.84f), new Vector2(width * 0.46f, height * 0.57f));
                    float drBrow = SegmentDist(p, new Vector2(width * 0.92f, height * 0.84f), new Vector2(width * 0.54f, height * 0.57f));
                    float browHalf = height * 0.068f;
                    float browAlpha = Mathf.Clamp01(browHalf - Mathf.Min(dlBrow, drBrow) + 0.8f);
                    if (browAlpha > 0f)
                        outCol = Color.Lerp(outCol, InkColor, browAlpha);

                    tex.SetPixel(x, y, outCol);
                }
            }

            tex.Apply();
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), width);
            Cache[key] = sprite;
            return sprite;
        }

        /// <summary>
        /// Crisp 4-point arcade star spark sprite (matches Menu yellow impact sparks).
        /// </summary>
        public static Sprite GetSpark4Point(int resolution = 128)
        {
            string key = $"spark4_{resolution}";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            Texture2D tex = CreateTexture(resolution, resolution);
            float c = (resolution - 1) * 0.5f;
            float outer = resolution * 0.46f;
            float inner = resolution * 0.11f;

            Vector2[] verts = new Vector2[8];
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI * 0.25f;
                float r = (i % 2 == 0) ? outer : inner;
                verts[i] = new Vector2(c + Mathf.Cos(a) * r, c + Mathf.Sin(a) * r);
            }

            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float sd = SignedDistanceToPolygon(new Vector2(x + 0.5f, y + 0.5f), verts);
                    float alpha = Mathf.Clamp01(0.75f - sd);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            tex.Apply();
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f), resolution);
            Cache[key] = sprite;
            return sprite;
        }

        /// <summary>
        /// Tileable 4x4 cell white graph-paper grid with subtle minor lines, stronger major lines,
        /// and delicate intersection dots matching MenuBackdropGraphic's 1:4 structure on white.
        /// </summary>
        public static Sprite GetGridTileMajorMinor(int cellPixels = 128, Color? bgColor = null, Color? minorColor = null, Color? majorColor = null, Color? dotColor = null)
        {
            Color bg = bgColor ?? Color.white;
            Color minor = minorColor ?? new Color(0.89f, 0.91f, 0.95f, 1f);
            Color major = majorColor ?? new Color(0.78f, 0.83f, 0.90f, 1f);
            Color dot = dotColor ?? new Color(0.56f, 0.68f, 0.82f, 0.55f);

            int size = cellPixels * 4;
            string key = $"gridmm_{size}_{ColorUtility.ToHtmlStringRGBA(bg)}_{ColorUtility.ToHtmlStringRGBA(minor)}_{ColorUtility.ToHtmlStringRGBA(major)}";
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
                    bool isMajorX = x < 3;
                    bool isMajorY = y < 3;
                    bool isMinorX = (x % cellPixels) < 2;
                    bool isMinorY = (y % cellPixels) < 2;

                    Color col = bg;
                    if (isMinorX || isMinorY) col = minor;
                    if (isMajorX || isMajorY) col = major;

                    // Crisp 5x5 subtle dot at major grid intersections (corner wrap)
                    if (x < 6 && y < 6)
                        col = Color.Lerp(col, dot, dot.a);

                    tex.SetPixel(x, y, col);
                }
            }

            tex.Apply();
            // 1 full tile = 4 world-unit cells (scaled by InfiniteGridBackground.cellSize)
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), cellPixels);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetGridTile(int size = 256, int lineThickness = 3, Color? bgColor = null, Color? lineColor = null)
        {
            Color bg = bgColor ?? Color.white;
            Color line = lineColor ?? new Color(0.86f, 0.89f, 0.93f, 1f);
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

        private static Vector2[] BuildPolyVertices(int sides, int resolution, float rotationDegrees, float radiusRatio)
        {
            float half = resolution * 0.5f;
            float radius = resolution * radiusRatio;
            float rotRad = rotationDegrees * Mathf.Deg2Rad;
            Vector2[] vertices = new Vector2[sides];
            for (int i = 0; i < sides; i++)
            {
                float angle = rotRad + (i * Mathf.PI * 2f / sides);
                vertices[i] = new Vector2(half + Mathf.Cos(angle) * radius, half + Mathf.Sin(angle) * radius);
            }
            return vertices;
        }

        private static float EllipseDist(Vector2 p, Vector2 center, float rx, float ry)
        {
            float dx = (p.x - center.x) / rx;
            float dy = (p.y - center.y) / ry;
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        private static float SegmentDist(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(0.0001f, Vector2.Dot(ab, ab)));
            return Vector2.Distance(p, a + ab * t);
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
