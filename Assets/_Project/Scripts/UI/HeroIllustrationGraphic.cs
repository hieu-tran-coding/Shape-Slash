using UnityEngine;
using UnityEngine.UI;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// Coordinates the multi-layered bespoke vector title illustration on the right ~55% of the Main Menu,
    /// animating subtle unscaled-time idle motion without rebuilding meshes every frame.
    /// </summary>
    public class HeroIllustrationView : MonoBehaviour
    {
        private RectTransform _streaksRt;
        private RectTransform _coralRt;
        private RectTransform _purpleRt;
        private RectTransform _orangeRt;
        private RectTransform _slashRt;
        private RectTransform _heroRt;
        private CanvasGroup _slashGroup;
        private CanvasGroup _sparksGroup;

        private float _time;

        public static HeroIllustrationView Create(Transform parent)
        {
            RectTransform root = MenuTheme.CreateRect("HeroIllustration", parent);
            HeroIllustrationView view = root.gameObject.AddComponent<HeroIllustrationView>();
            view.BuildLayers(root);
            return view;
        }

        private void BuildLayers(RectTransform root)
        {
            _streaksRt = CreateLayer<IllustrationStreaksLayer>("StreaksLayer", root);
            _coralRt   = CreateLayer<IllustrationCoralSquareLayer>("CoralEnemyLayer", root);
            _purpleRt  = CreateLayer<IllustrationPurpleHexLayer>("PurpleEnemyLayer", root);
            _orangeRt  = CreateLayer<IllustrationOrangeFoeLayer>("OrangeFoeLayer", root);

            _slashRt = CreateLayer<IllustrationSlashLayer>("CrescentSlashLayer", root);
            _slashGroup = _slashRt.gameObject.AddComponent<CanvasGroup>();
            _slashGroup.blocksRaycasts = false;
            _slashGroup.interactable = false;

            RectTransform sparksRt = CreateLayer<IllustrationSparksLayer>("SparksLayer", root);
            _sparksGroup = sparksRt.gameObject.AddComponent<CanvasGroup>();
            _sparksGroup.blocksRaycasts = false;
            _sparksGroup.interactable = false;

            _heroRt = CreateLayer<IllustrationHeroLayer>("CyanHeroLayer", root);
        }

        private static RectTransform CreateLayer<T>(string name, Transform parent) where T : MaskableGraphic
        {
            RectTransform rt = MenuTheme.CreateStretchRect(name, parent);
            T graphic = rt.gameObject.AddComponent<T>();
            graphic.raycastTarget = false;
            return rt;
        }

        private void Update()
        {
            _time += Mathf.Min(Time.unscaledDeltaTime, 0.05f);

            // Hero orb & speed streaks glide subtly along the +32 deg diagonal dash axis
            float heroWave = Mathf.Sin(_time * 1.9f);
            Vector2 dashAxis = new Vector2(0.848f, 0.530f);
            if (_heroRt != null)
            {
                _heroRt.anchoredPosition = dashAxis * (heroWave * 8f);
                float breathe = 1f + Mathf.Sin(_time * 2.4f) * 0.014f;
                _heroRt.localScale = new Vector3(breathe, breathe, 1f);
            }

            if (_streaksRt != null)
            {
                _streaksRt.anchoredPosition = dashAxis * (heroWave * 5.5f);
            }

            // Coral red tilted square bobs independently
            if (_coralRt != null)
            {
                float cWave = Mathf.Sin(_time * 1.45f + 0.9f);
                _coralRt.anchoredPosition = new Vector2(Mathf.Cos(_time * 1.1f) * 4f, cWave * 7f);
                _coralRt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(_time * 1.2f) * 2.4f);
            }

            // Purple hexagon floats gently on opposing phase
            if (_purpleRt != null)
            {
                float pWave = Mathf.Sin(_time * 1.35f + 2.6f);
                _purpleRt.anchoredPosition = new Vector2(-Mathf.Sin(_time * 0.95f) * 4f, pWave * 6.5f);
                _purpleRt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(_time * 1.05f + 1.4f) * 2.2f);
            }

            // Cleaved orange triangle shimmers slightly from slash impact
            if (_orangeRt != null)
            {
                float oWave = Mathf.Sin(_time * 2.1f + 0.5f);
                _orangeRt.anchoredPosition = new Vector2(oWave * 3.5f, Mathf.Cos(_time * 1.8f) * 3.5f);
            }

            // Crescent slash breathes in intensity
            if (_slashRt != null && _slashGroup != null)
            {
                _slashRt.anchoredPosition = dashAxis * (heroWave * 3.5f);
                _slashGroup.alpha = 0.90f + 0.10f * Mathf.Sin(_time * 3.2f);
            }

            // Yellow impact sparks twinkle smoothly
            if (_sparksGroup != null)
            {
                _sparksGroup.alpha = 0.78f + 0.22f * Mathf.Sin(_time * 4.4f + 0.7f);
            }
        }
    }

    internal static class IllustrationCoord
    {
        public static void GetSquareFrame(Rect r, out Vector2 origin, out float size)
        {
            size = Mathf.Min(r.width, r.height) * 0.96f;
            origin = r.center - new Vector2(size * 0.5f, size * 0.5f);
        }

        public static Vector2 Pt(Vector2 origin, float size, float nx, float ny)
        {
            return new Vector2(origin.x + nx * size, origin.y + ny * size);
        }

        public static Vector2 RotateAround(Vector2 pt, Vector2 pivot, float deg)
        {
            float rad = deg * Mathf.Deg2Rad;
            float c = Mathf.Cos(rad);
            float s = Mathf.Sin(rad);
            Vector2 d = pt - pivot;
            return new Vector2(pivot.x + d.x * c - d.y * s, pivot.y + d.x * s + d.y * c);
        }
    }

    /// <summary>
    /// Layer 1: Sweeping tapered turquoise and cyan speed streaks trailing diagonally behind the orb hero.
    /// </summary>
    public class IllustrationStreaksLayer : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            if (r.width <= 10f || r.height <= 10f) return;

            IllustrationCoord.GetSquareFrame(r, out Vector2 o, out float s);

            // Subtle dark directional launch shadow band
            DrawStreak(vh, o, s,
                new Vector2(0.05f, 0.21f), new Vector2(0.24f, 0.30f), new Vector2(0.45f, 0.44f),
                0.004f, 0.055f, 0.015f,
                MenuTheme.WithAlpha(MenuTheme.HardShadow, 0f),
                MenuTheme.WithAlpha(MenuTheme.HardShadow, 0.55f),
                MenuTheme.WithAlpha(MenuTheme.HardShadow, 0f));

            // Wide deep teal outer wake ribbon
            DrawStreak(vh, o, s,
                new Vector2(0.02f, 0.16f), new Vector2(0.23f, 0.28f), new Vector2(0.46f, 0.47f),
                0.002f, 0.052f, 0.012f,
                new Color(0.03f, 0.36f, 0.48f, 0f),
                new Color(0.05f, 0.56f, 0.70f, 0.72f),
                MenuTheme.WithAlpha(MenuTheme.AquaDeep, 0.10f));

            // Main bright turquoise upper streak
            DrawStreak(vh, o, s,
                new Vector2(0.06f, 0.29f), new Vector2(0.24f, 0.39f), new Vector2(0.44f, 0.52f),
                0.002f, 0.026f, 0.004f,
                MenuTheme.WithAlpha(MenuTheme.AquaDeep, 0f),
                MenuTheme.WithAlpha(MenuTheme.Aqua, 0.90f),
                MenuTheme.WithAlpha(MenuTheme.AquaPale, 0.25f));

            // Core bright aqua speed trail directly behind hero
            DrawStreak(vh, o, s,
                new Vector2(0.04f, 0.20f), new Vector2(0.23f, 0.32f), new Vector2(0.43f, 0.46f),
                0.001f, 0.030f, 0.006f,
                MenuTheme.WithAlpha(MenuTheme.Aqua, 0f),
                MenuTheme.WithAlpha(MenuTheme.Aqua, 0.95f),
                MenuTheme.WithAlpha(Color.white, 0.45f));

            // Crisp white-cyan inner filament streak
            DrawStreak(vh, o, s,
                new Vector2(0.11f, 0.26f), new Vector2(0.26f, 0.35f), new Vector2(0.41f, 0.46f),
                0.001f, 0.010f, 0.002f,
                MenuTheme.WithAlpha(Color.white, 0f),
                MenuTheme.WithAlpha(MenuTheme.AquaPale, 0.95f),
                MenuTheme.WithAlpha(Color.white, 0.30f));

            // Lower flanking turquoise streak
            DrawStreak(vh, o, s,
                new Vector2(0.10f, 0.13f), new Vector2(0.29f, 0.24f), new Vector2(0.48f, 0.38f),
                0.002f, 0.020f, 0.003f,
                new Color(0.04f, 0.45f, 0.60f, 0f),
                new Color(0.10f, 0.78f, 0.90f, 0.80f),
                MenuTheme.WithAlpha(MenuTheme.Aqua, 0.08f));

            // Crisp razor speed needles flanking the dash lane
            VectorMeshBuilder.AddLine(vh,
                IllustrationCoord.Pt(o, s, 0.12f, 0.42f),
                IllustrationCoord.Pt(o, s, 0.27f, 0.52f),
                s * 0.0055f,
                MenuTheme.WithAlpha(MenuTheme.Aqua, 0f),
                MenuTheme.WithAlpha(MenuTheme.AquaPale, 0.72f));

            VectorMeshBuilder.AddLine(vh,
                IllustrationCoord.Pt(o, s, 0.22f, 0.14f),
                IllustrationCoord.Pt(o, s, 0.38f, 0.25f),
                s * 0.0050f,
                MenuTheme.WithAlpha(MenuTheme.Aqua, 0f),
                MenuTheme.WithAlpha(MenuTheme.Aqua, 0.65f));
        }

        private static void DrawStreak(
            VertexHelper vh, Vector2 o, float s,
            Vector2 p0, Vector2 p1, Vector2 p2,
            float w0, float w1, float w2,
            Color c0, Color c1, Color c2)
        {
            const int segs = 16;
            Vector2[] spine = new Vector2[segs + 1];
            float[] widths = new float[segs + 1];
            Color[] cols = new Color[segs + 1];

            Vector2 a = IllustrationCoord.Pt(o, s, p0.x, p0.y);
            Vector2 b = IllustrationCoord.Pt(o, s, p1.x, p1.y);
            Vector2 c = IllustrationCoord.Pt(o, s, p2.x, p2.y);

            for (int i = 0; i <= segs; i++)
            {
                float t = i / (float)segs;
                spine[i] = VectorMeshBuilder.EvalQuadBezier(a, b, c, t);
                if (t < 0.65f)
                {
                    float u = t / 0.65f;
                    widths[i] = Mathf.Lerp(w0, w1, Mathf.Sin(u * Mathf.PI * 0.5f)) * s;
                    cols[i] = Color.Lerp(c0, c1, u);
                }
                else
                {
                    float u = (t - 0.65f) / 0.35f;
                    widths[i] = Mathf.Lerp(w1, w2, u) * s;
                    cols[i] = Color.Lerp(c1, c2, u);
                }
            }

            VectorMeshBuilder.AddTaperedRibbon(vh, spine, widths, cols);
        }
    }

    /// <summary>
    /// Layer 2A: Coral red tilted square enemy with faceted flat shading, offset shadow, and expressive eyes.
    /// </summary>
    public class IllustrationCoralSquareLayer : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            if (r.width <= 10f || r.height <= 10f) return;

            IllustrationCoord.GetSquareFrame(r, out Vector2 o, out float s);

            Vector2 center = IllustrationCoord.Pt(o, s, 0.21f, 0.75f);
            float radius = s * 0.098f;
            const float angle = 22f + 45f; // Tilted square

            // Hard offset shadow
            VectorMeshBuilder.AddRegularPolygon(vh, center + new Vector2(s * 0.018f, -s * 0.020f), radius * 1.04f, 4, angle, MenuTheme.HardShadow);
            // Crisp dark ink border
            VectorMeshBuilder.AddRegularPolygon(vh, center, radius * 1.07f, 4, angle, MenuTheme.NavyDeep);
            // Coral main body
            VectorMeshBuilder.AddRegularPolygon(vh, center, radius, 4, angle, MenuTheme.Coral);

            // Lower-right cel shadow facet
            Vector2[] corners = new Vector2[4];
            for (int i = 0; i < 4; i++)
            {
                float a = (angle + i * 90f) * Mathf.Deg2Rad;
                corners[i] = center + new Vector2(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius);
            }
            VectorMeshBuilder.AddTriangle(vh, corners[2], corners[3], corners[0], MenuTheme.WithAlpha(MenuTheme.CoralDeep, 0.60f));

            // Bright coral-pink top-left bevel highlight
            VectorMeshBuilder.AddLine(vh, corners[1], corners[0], s * 0.008f, MenuTheme.WithAlpha(new Color(1f, 0.65f, 0.70f, 1f), 0.70f));

            // Expressive angry/alarmed eyes looking down-right toward the charging hero
            DrawEnemyEyes(vh, center, s * 0.044f, 22f, new Vector2(0.008f, -0.006f) * s, angry: true);

            // Small ambient coral chip nearby
            Vector2 chip = IllustrationCoord.Pt(o, s, 0.11f, 0.64f);
            VectorMeshBuilder.AddRegularPolygon(vh, chip + new Vector2(4f, -4f), s * 0.015f, 4, 15f, MenuTheme.HardShadow);
            VectorMeshBuilder.AddRegularPolygon(vh, chip, s * 0.014f, 4, 15f, MenuTheme.Coral);
        }

        internal static void DrawEnemyEyes(VertexHelper vh, Vector2 center, float eyeSpan, float tiltDeg, Vector2 lookOffset, bool angry)
        {
            Vector2 leftEye = IllustrationCoord.RotateAround(center + new Vector2(-eyeSpan * 0.56f, eyeSpan * 0.06f), center, tiltDeg);
            Vector2 rightEye = IllustrationCoord.RotateAround(center + new Vector2(eyeSpan * 0.56f, eyeSpan * 0.06f), center, tiltDeg);
            float eyeR = eyeSpan * 0.34f;

            // Crisp dark ink socket ring + white sclera + dark pupil + tiny glint
            VectorMeshBuilder.AddCircle(vh, leftEye, eyeR * 1.18f, 14, MenuTheme.NavyDeep);
            VectorMeshBuilder.AddCircle(vh, rightEye, eyeR * 1.18f, 14, MenuTheme.NavyDeep);

            VectorMeshBuilder.AddCircle(vh, leftEye, eyeR, 14, MenuTheme.TextPrimary);
            VectorMeshBuilder.AddCircle(vh, rightEye, eyeR, 14, MenuTheme.TextPrimary);

            VectorMeshBuilder.AddCircle(vh, leftEye + lookOffset, eyeR * 0.52f, 12, MenuTheme.TextDarkInk);
            VectorMeshBuilder.AddCircle(vh, rightEye + lookOffset, eyeR * 0.52f, 12, MenuTheme.TextDarkInk);

            Vector2 glintOff = new Vector2(-eyeR * 0.24f, eyeR * 0.24f);
            VectorMeshBuilder.AddCircle(vh, leftEye + lookOffset + glintOff, eyeR * 0.18f, 8, Color.white);
            VectorMeshBuilder.AddCircle(vh, rightEye + lookOffset + glintOff, eyeR * 0.18f, 8, Color.white);

            // Slanted angry V-eyebrows
            float browThick = eyeR * 0.55f;
            float innerDrop = angry ? -eyeR * 0.35f : eyeR * 0.25f;
            float outerLift = angry ? eyeR * 0.45f : -eyeR * 0.10f;

            Vector2 lbA = IllustrationCoord.RotateAround(center + new Vector2(-eyeSpan * 1.05f, eyeSpan * 0.45f + outerLift), center, tiltDeg);
            Vector2 lbB = IllustrationCoord.RotateAround(center + new Vector2(-eyeSpan * 0.14f, eyeSpan * 0.36f + innerDrop), center, tiltDeg);
            VectorMeshBuilder.AddLine(vh, lbA, lbB, browThick, MenuTheme.TextDarkInk);

            Vector2 rbA = IllustrationCoord.RotateAround(center + new Vector2(eyeSpan * 0.14f, eyeSpan * 0.36f + innerDrop), center, tiltDeg);
            Vector2 rbB = IllustrationCoord.RotateAround(center + new Vector2(eyeSpan * 1.05f, eyeSpan * 0.45f + outerLift), center, tiltDeg);
            VectorMeshBuilder.AddLine(vh, rbA, rbB, browThick, MenuTheme.TextDarkInk);
        }
    }

    /// <summary>
    /// Layer 2B: Purple hexagon enemy with dark offset shadow, cel facets, and sharp focused eyes.
    /// </summary>
    public class IllustrationPurpleHexLayer : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            if (r.width <= 10f || r.height <= 10f) return;

            IllustrationCoord.GetSquareFrame(r, out Vector2 o, out float s);

            Vector2 center = IllustrationCoord.Pt(o, s, 0.80f, 0.24f);
            float radius = s * 0.102f;
            const float angle = 16f;

            // Offset shadow
            VectorMeshBuilder.AddRegularPolygon(vh, center + new Vector2(s * 0.020f, -s * 0.022f), radius * 1.04f, 6, angle, MenuTheme.HardShadow);
            // Crisp dark ink border
            VectorMeshBuilder.AddRegularPolygon(vh, center, radius * 1.07f, 6, angle, MenuTheme.NavyDeep);
            // Purple hexagon fill
            VectorMeshBuilder.AddRegularPolygon(vh, center, radius, 6, angle, MenuTheme.Purple);

            // Darker lower-right facet triangles for flat-vector depth
            Vector2[] verts = new Vector2[6];
            for (int i = 0; i < 6; i++)
            {
                float a = (angle + i * 60f) * Mathf.Deg2Rad;
                verts[i] = center + new Vector2(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius);
            }
            VectorMeshBuilder.AddTriangle(vh, center, verts[4], verts[5], MenuTheme.WithAlpha(MenuTheme.PurpleDeep, 0.65f));
            VectorMeshBuilder.AddTriangle(vh, center, verts[3], verts[4], MenuTheme.WithAlpha(MenuTheme.PurpleDeep, 0.45f));

            // Bright lavender upper rim highlight
            VectorMeshBuilder.AddLine(vh, verts[1], verts[2], s * 0.008f, new Color(0.84f, 0.67f, 1f, 0.72f));

            // Expressive eyes looking up-left toward the hero
            IllustrationCoralSquareLayer.DrawEnemyEyes(vh, center, s * 0.048f, -12f, new Vector2(-0.008f, 0.007f) * s, angry: true);

            // Small floating purple polygon shard nearby
            Vector2 shard = IllustrationCoord.Pt(o, s, 0.63f, 0.14f);
            VectorMeshBuilder.AddRegularPolygon(vh, shard + new Vector2(4f, -4f), s * 0.017f, 6, 30f, MenuTheme.HardShadow);
            VectorMeshBuilder.AddRegularPolygon(vh, shard, s * 0.015f, 6, 30f, MenuTheme.Purple);
        }
    }

    /// <summary>
    /// Layer 3: Orange triangular foe cleaved dramatically in two along the slash line,
    /// complete with offset shadows, glowing cut edges, surprised eyes, and flying polygon fragments.
    /// </summary>
    public class IllustrationOrangeFoeLayer : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            if (r.width <= 10f || r.height <= 10f) return;

            IllustrationCoord.GetSquareFrame(r, out Vector2 o, out float s);

            Vector2 baseCenter = IllustrationCoord.Pt(o, s, 0.74f, 0.67f);
            float rad = s * 0.132f;

            // Define equilateral triangle vertices (pointing up-slightly-left)
            Vector2 vTop   = baseCenter + new Vector2(-rad * 0.10f,  rad * 1.02f);
            Vector2 vLeft  = baseCenter + new Vector2(-rad * 0.96f, -rad * 0.62f);
            Vector2 vRight = baseCenter + new Vector2( rad * 0.98f, -rad * 0.48f);

            // Slash plane slices diagonally from left edge (t=0.45) to right edge (t=0.58)
            Vector2 cutLeft  = Vector2.Lerp(vLeft, vTop, 0.42f);
            Vector2 cutRight = Vector2.Lerp(vRight, vTop, 0.56f);

            // Upper half shifted up-left and slightly rotated by impact
            Vector2 offUpper = new Vector2(-s * 0.020f, s * 0.022f);
            Vector2 u0 = IllustrationCoord.RotateAround(vTop + offUpper, baseCenter + offUpper, 6f);
            Vector2 u1 = IllustrationCoord.RotateAround(cutLeft + offUpper, baseCenter + offUpper, 6f);
            Vector2 u2 = IllustrationCoord.RotateAround(cutRight + offUpper, baseCenter + offUpper, 6f);

            // Lower half shifted down-right and slightly rotated opposite
            Vector2 offLower = new Vector2(s * 0.022f, -s * 0.020f);
            Vector2 l0 = IllustrationCoord.RotateAround(cutLeft + offLower, baseCenter + offLower, -7f);
            Vector2 l1 = IllustrationCoord.RotateAround(vLeft + offLower, baseCenter + offLower, -7f);
            Vector2 l2 = IllustrationCoord.RotateAround(vRight + offLower, baseCenter + offLower, -7f);
            Vector2 l3 = IllustrationCoord.RotateAround(cutRight + offLower, baseCenter + offLower, -7f);

            Vector2 sh = new Vector2(s * 0.018f, -s * 0.020f);

            // --- Upper-left cleaved triangle piece ---
            VectorMeshBuilder.AddTriangle(vh, u0 + sh, u1 + sh, u2 + sh, MenuTheme.HardShadow);
            // Dark outline via slight expansion from piece centroid
            Vector2 uMid = (u0 + u1 + u2) / 3f;
            VectorMeshBuilder.AddTriangle(vh,
                uMid + (u0 - uMid) * 1.09f,
                uMid + (u1 - uMid) * 1.09f,
                uMid + (u2 - uMid) * 1.09f,
                MenuTheme.NavyDeep);
            VectorMeshBuilder.AddTriangle(vh, u0, u1, u2, MenuTheme.OrangeBright, MenuTheme.Orange, MenuTheme.Orange);
            // Glowing hot slash seam on cut edge
            VectorMeshBuilder.AddLine(vh, u1, u2, s * 0.0085f, MenuTheme.SparkCream, Color.white);

            // --- Lower-right cleaved quad piece ---
            Vector2[] lowerShadow = { l0 + sh, l1 + sh, l2 + sh, l3 + sh };
            VectorMeshBuilder.AddConvexPolygon(vh, lowerShadow, MenuTheme.HardShadow);

            Vector2 lMid = (l0 + l1 + l2 + l3) * 0.25f;
            Vector2[] lowerOutline =
            {
                lMid + (l0 - lMid) * 1.08f,
                lMid + (l1 - lMid) * 1.08f,
                lMid + (l2 - lMid) * 1.08f,
                lMid + (l3 - lMid) * 1.08f,
            };
            VectorMeshBuilder.AddConvexPolygon(vh, lowerOutline, MenuTheme.NavyDeep);
            VectorMeshBuilder.AddQuad(vh, l0, l1, l2, l3, MenuTheme.Orange, MenuTheme.Orange, MenuTheme.OrangeDeep, MenuTheme.Orange);
            // Glowing hot slash seam on lower cut edge
            VectorMeshBuilder.AddLine(vh, l0, l3, s * 0.0085f, Color.white, MenuTheme.SparkYellow);

            // Surprised/shocked arcade eyes split across the lower/upper pieces
            Vector2 eyeLeftPos = Vector2.Lerp(l0, l1, 0.35f) + new Vector2(s * 0.042f, -s * 0.006f);
            Vector2 eyeRightPos = Vector2.Lerp(l3, l2, 0.38f) + new Vector2(-s * 0.036f, s * 0.004f);
            float er = s * 0.017f;
            DrawShockedEye(vh, eyeLeftPos, er);
            DrawShockedEye(vh, eyeRightPos, er * 0.92f);

            // --- Bursting polygon fragments flying outward from the cleave ---
            DrawFragment(vh, IllustrationCoord.Pt(o, s, 0.87f, 0.80f), s * 0.028f, 3, 25f, MenuTheme.OrangeBright);
            DrawFragment(vh, IllustrationCoord.Pt(o, s, 0.91f, 0.72f), s * 0.019f, 3, 140f, MenuTheme.Orange);
            DrawFragment(vh, IllustrationCoord.Pt(o, s, 0.83f, 0.85f), s * 0.015f, 4, 48f, MenuTheme.SparkYellow);
            DrawFragment(vh, IllustrationCoord.Pt(o, s, 0.62f, 0.82f), s * 0.022f, 3, 75f, MenuTheme.Orange);
            DrawFragment(vh, IllustrationCoord.Pt(o, s, 0.89f, 0.56f), s * 0.020f, 3, 210f, MenuTheme.OrangeDeep);
            DrawFragment(vh, IllustrationCoord.Pt(o, s, 0.64f, 0.54f), s * 0.014f, 3, 10f, MenuTheme.OrangeBright);
            DrawFragment(vh, IllustrationCoord.Pt(o, s, 0.54f, 0.74f), s * 0.014f, 4, 20f, MenuTheme.Aqua);
        }

        private static void DrawShockedEye(VertexHelper vh, Vector2 pos, float r)
        {
            VectorMeshBuilder.AddCircle(vh, pos, r * 1.20f, 12, MenuTheme.NavyDeep);
            VectorMeshBuilder.AddCircle(vh, pos, r, 12, Color.white);
            VectorMeshBuilder.AddCircle(vh, pos, r * 0.42f, 10, MenuTheme.TextDarkInk);
        }

        private static void DrawFragment(VertexHelper vh, Vector2 pos, float radius, int sides, float rot, Color col)
        {
            VectorMeshBuilder.AddRegularPolygon(vh, pos + new Vector2(5f, -5f), radius, sides, rot, MenuTheme.HardShadow);
            VectorMeshBuilder.AddRegularPolygon(vh, pos, radius, sides, rot, col);
        }
    }

    /// <summary>
    /// Layer 4A: Dramatic sweeping white and cyan crescent sword slash cutting cleanly through the orange foe.
    /// </summary>
    public class IllustrationSlashLayer : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            if (r.width <= 10f || r.height <= 10f) return;

            IllustrationCoord.GetSquareFrame(r, out Vector2 o, out float s);

            // Arc geometry passes right through (0.74, 0.67) — the orange triangular foe!
            Vector2 arcCenter = IllustrationCoord.Pt(o, s, 0.47f, 0.47f);
            float outerRx = s * 0.345f;
            float outerRy = s * 0.320f;

            // 1. Soft wide luminous outer cyan aura crescent
            VectorMeshBuilder.AddCrescentArc(
                vh, arcCenter, outerRx * 1.05f, outerRy * 1.05f, 0f,
                -46f, 118f, s * 0.148f, 0.54f, 36,
                MenuTheme.WithAlpha(MenuTheme.Aqua, 0.30f),
                MenuTheme.WithAlpha(MenuTheme.AquaDeep, 0f));

            // 2. Main vibrant bright cyan crescent blade sweep
            VectorMeshBuilder.AddCrescentArc(
                vh, arcCenter, outerRx, outerRy, 0f,
                -42f, 114f, s * 0.104f, 0.55f, 36,
                MenuTheme.Aqua,
                MenuTheme.WithAlpha(MenuTheme.AquaDeep, 0.15f));

            // 3. Secondary bright pale-aqua mid blade layer
            VectorMeshBuilder.AddCrescentArc(
                vh, arcCenter, outerRx * 0.995f, outerRy * 0.995f, 0f,
                -34f, 108f, s * 0.068f, 0.56f, 32,
                MenuTheme.AquaPale,
                MenuTheme.WithAlpha(MenuTheme.Aqua, 0.25f));

            // 4. Blazing pure white razor leading cutting edge
            VectorMeshBuilder.AddCrescentArc(
                vh, arcCenter, outerRx * 0.998f, outerRy * 0.998f, 0f,
                -22f, 98f, s * 0.036f, 0.57f, 30,
                Color.white,
                MenuTheme.WithAlpha(MenuTheme.AquaPale, 0.65f));

            // 5. Piercing white-hot slash flash cutting cleanly through the orange triangle's cleave seam
            Vector2 impactA = IllustrationCoord.Pt(o, s, 0.57f, 0.55f);
            Vector2 impactMid = IllustrationCoord.Pt(o, s, 0.74f, 0.67f);
            Vector2 impactB = IllustrationCoord.Pt(o, s, 0.92f, 0.79f);
            VectorMeshBuilder.AddTaperedRibbon(
                vh,
                new[] { impactA, impactMid, impactB },
                new[] { s * 0.002f, s * 0.015f, s * 0.002f },
                new[] { MenuTheme.WithAlpha(MenuTheme.Aqua, 0f), Color.white, MenuTheme.WithAlpha(MenuTheme.SparkYellow, 0f) });
        }
    }

    /// <summary>
    /// Layer 4B: Scattered bright yellow sparks and crisp impact streaks radiating from the slash.
    /// </summary>
    public class IllustrationSparksLayer : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            if (r.width <= 10f || r.height <= 10f) return;

            IllustrationCoord.GetSquareFrame(r, out Vector2 o, out float s);

            // Crisp 4-point yellow star bursts around the cleave & slash arc
            DrawSpark(vh, IllustrationCoord.Pt(o, s, 0.72f, 0.69f), s * 0.044f, 12f, MenuTheme.SparkCream);
            DrawSpark(vh, IllustrationCoord.Pt(o, s, 0.84f, 0.74f), s * 0.032f, 28f, MenuTheme.SparkYellow);
            DrawSpark(vh, IllustrationCoord.Pt(o, s, 0.66f, 0.78f), s * 0.026f, 8f,  MenuTheme.SparkYellow);
            DrawSpark(vh, IllustrationCoord.Pt(o, s, 0.80f, 0.55f), s * 0.028f, 36f, MenuTheme.SparkYellow);
            DrawSpark(vh, IllustrationCoord.Pt(o, s, 0.59f, 0.61f), s * 0.022f, 18f, MenuTheme.SparkCream);
            DrawSpark(vh, IllustrationCoord.Pt(o, s, 0.90f, 0.66f), s * 0.020f, 0f,  MenuTheme.SparkYellow);
            DrawSpark(vh, IllustrationCoord.Pt(o, s, 0.49f, 0.80f), s * 0.020f, 22f, MenuTheme.SparkYellow);
            DrawSpark(vh, IllustrationCoord.Pt(o, s, 0.73f, 0.42f), s * 0.018f, 14f, MenuTheme.SparkYellow);

            // Sharp directional yellow spark needles bursting outward from impact
            Vector2[] needleStarts =
            {
                new Vector2(0.77f, 0.71f),
                new Vector2(0.80f, 0.64f),
                new Vector2(0.69f, 0.73f),
                new Vector2(0.76f, 0.59f),
                new Vector2(0.61f, 0.68f),
            };
            Vector2[] needleEnds =
            {
                new Vector2(0.87f, 0.82f),
                new Vector2(0.92f, 0.68f),
                new Vector2(0.63f, 0.85f),
                new Vector2(0.85f, 0.50f),
                new Vector2(0.54f, 0.76f),
            };

            for (int i = 0; i < needleStarts.Length; i++)
            {
                Vector2 a = IllustrationCoord.Pt(o, s, needleStarts[i].x, needleStarts[i].y);
                Vector2 b = IllustrationCoord.Pt(o, s, needleEnds[i].x, needleEnds[i].y);
                Vector2 mid = (a + b) * 0.5f;
                VectorMeshBuilder.AddTaperedRibbon(
                    vh,
                    new[] { a, mid, b },
                    new[] { s * 0.001f, s * 0.006f, s * 0.001f },
                    new[] { MenuTheme.SparkCream, MenuTheme.SparkYellow, MenuTheme.WithAlpha(MenuTheme.Orange, 0.25f) });
            }
        }

        private static void DrawSpark(VertexHelper vh, Vector2 center, float outerR, float rotDeg, Color col)
        {
            VectorMeshBuilder.AddSpark4Point(vh, center, outerR, outerR * 0.24f, rotDeg, col);
            VectorMeshBuilder.AddCircle(vh, center, outerR * 0.22f, 8, Color.white);
        }
    }

    /// <summary>
    /// Layer 5: Centerpiece large cyan orb hero with glossy specular highlights, cel rim,
    /// offset shadow, and determined angry arcade eyes flying diagonally upper-right.
    /// </summary>
    public class IllustrationHeroLayer : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            if (r.width <= 10f || r.height <= 10f) return;

            IllustrationCoord.GetSquareFrame(r, out Vector2 o, out float s);

            Vector2 center = IllustrationCoord.Pt(o, s, 0.41f, 0.46f);
            const float dashAngle = 31f;
            float rx = s * 0.148f;
            float ry = s * 0.136f;

            // 1. Soft cyan outer kinetic glow halo
            VectorMeshBuilder.AddCircleRadialGradient(
                vh, center, rx * 1.48f, 32,
                MenuTheme.WithAlpha(MenuTheme.Aqua, 0.24f),
                MenuTheme.WithAlpha(MenuTheme.Aqua, 0f));

            // 2. Bold offset dark shadow
            VectorMeshBuilder.AddEllipse(vh, center + new Vector2(s * 0.022f, -s * 0.026f), rx * 1.02f, ry * 1.02f, dashAngle, 36, MenuTheme.HardShadow);

            // 3. Crisp dark ink outer contour
            VectorMeshBuilder.AddEllipse(vh, center, rx * 1.055f, ry * 1.055f, dashAngle, 36, MenuTheme.NavyDeep);

            // 4. Deep cyan cel-shaded base orb
            VectorMeshBuilder.AddEllipse(vh, center, rx, ry, dashAngle, 36, MenuTheme.AquaDeep);

            // 5. Vibrant main aqua lit body shifted slightly up-left to reveal crisp flat cel shadow on bottom-right
            Vector2 litCenter = center + new Vector2(-s * 0.010f, s * 0.012f);
            VectorMeshBuilder.AddEllipse(vh, litCenter, rx * 0.92f, ry * 0.90f, dashAngle, 36, MenuTheme.Aqua);

            // 6. Bright pale-cyan upper specular crescent + crisp white glossy highlight oval
            VectorMeshBuilder.AddCrescentArc(
                vh, center, rx * 0.87f, ry * 0.85f, dashAngle,
                82f, 178f, s * 0.028f, 0.50f, 20,
                MenuTheme.WithAlpha(MenuTheme.AquaPale, 0.88f),
                MenuTheme.WithAlpha(MenuTheme.AquaPale, 0.15f));

            Vector2 glintPos = center + new Vector2(-s * 0.056f, s * 0.068f);
            VectorMeshBuilder.AddEllipse(vh, glintPos, s * 0.030f, s * 0.014f, 44f, 16, MenuTheme.WithAlpha(Color.white, 0.92f));
            VectorMeshBuilder.AddCircle(vh, center + new Vector2(-s * 0.088f, s * 0.034f), s * 0.010f, 10, MenuTheme.WithAlpha(Color.white, 0.85f));

            // 7. Determined angry eyes locked onto the upper-right orange target!
            Vector2 faceCenter = center + new Vector2(s * 0.036f, s * 0.024f);
            const float faceTilt = 22f;
            float eyeSpan = s * 0.066f;

            Vector2 leftEye = IllustrationCoord.RotateAround(faceCenter + new Vector2(-eyeSpan * 0.52f, 0f), faceCenter, faceTilt);
            Vector2 rightEye = IllustrationCoord.RotateAround(faceCenter + new Vector2(eyeSpan * 0.52f, 0f), faceCenter, faceTilt);

            // Fierce dark ink eye sockets
            VectorMeshBuilder.AddEllipse(vh, leftEye, s * 0.025f, s * 0.029f, faceTilt - 8f, 16, MenuTheme.TextDarkInk);
            VectorMeshBuilder.AddEllipse(vh, rightEye, s * 0.023f, s * 0.027f, faceTilt + 6f, 16, MenuTheme.TextDarkInk);

            // Crisp luminous white lower eye crescents / bright arcade sclera
            VectorMeshBuilder.AddEllipse(vh, leftEye + new Vector2(s * 0.003f, -s * 0.002f), s * 0.017f, s * 0.020f, faceTilt - 8f, 14, Color.white);
            VectorMeshBuilder.AddEllipse(vh, rightEye + new Vector2(s * 0.003f, -s * 0.002f), s * 0.015f, s * 0.018f, faceTilt + 6f, 14, Color.white);

            // Focused dark ink pupils aimed right at the target
            Vector2 look = new Vector2(s * 0.008f, s * 0.005f);
            VectorMeshBuilder.AddCircle(vh, leftEye + look, s * 0.0105f, 12, MenuTheme.TextDarkInk);
            VectorMeshBuilder.AddCircle(vh, rightEye + look, s * 0.0095f, 12, MenuTheme.TextDarkInk);

            // Sharp tiny bright glints in eyes
            VectorMeshBuilder.AddCircle(vh, leftEye + look + new Vector2(-s * 0.0035f, s * 0.004f), s * 0.0038f, 8, Color.white);
            VectorMeshBuilder.AddCircle(vh, rightEye + look + new Vector2(-s * 0.0035f, s * 0.004f), s * 0.0035f, 8, Color.white);

            // Bold heavy V-slanted angry eyebrows (cutting cleanly across upper eyes for fierce determination!)
            Vector2 lBrowOuter = IllustrationCoord.RotateAround(faceCenter + new Vector2(-eyeSpan * 1.06f, s * 0.044f), faceCenter, faceTilt);
            Vector2 lBrowInner = IllustrationCoord.RotateAround(faceCenter + new Vector2(-eyeSpan * 0.06f, s * 0.004f), faceCenter, faceTilt);
            Vector2 lBrowTop   = IllustrationCoord.RotateAround(faceCenter + new Vector2(-eyeSpan * 0.92f, s * 0.064f), faceCenter, faceTilt);
            Vector2 lBrowInTop = IllustrationCoord.RotateAround(faceCenter + new Vector2(-eyeSpan * 0.04f, s * 0.026f), faceCenter, faceTilt);
            VectorMeshBuilder.AddQuad(vh, lBrowOuter, lBrowTop, lBrowInTop, lBrowInner, MenuTheme.TextDarkInk);

            Vector2 rBrowInner = IllustrationCoord.RotateAround(faceCenter + new Vector2(eyeSpan * 0.06f, s * 0.004f), faceCenter, faceTilt);
            Vector2 rBrowOuter = IllustrationCoord.RotateAround(faceCenter + new Vector2(eyeSpan * 1.04f, s * 0.040f), faceCenter, faceTilt);
            Vector2 rBrowOutTop = IllustrationCoord.RotateAround(faceCenter + new Vector2(eyeSpan * 0.92f, s * 0.060f), faceCenter, faceTilt);
            Vector2 rBrowInTop  = IllustrationCoord.RotateAround(faceCenter + new Vector2(eyeSpan * 0.04f, s * 0.026f), faceCenter, faceTilt);
            VectorMeshBuilder.AddQuad(vh, rBrowInner, rBrowInTop, rBrowOutTop, rBrowOuter, MenuTheme.TextDarkInk);
        }
    }
}
