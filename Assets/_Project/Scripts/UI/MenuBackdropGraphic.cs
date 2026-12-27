using UnityEngine;
using UnityEngine.UI;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// Full-bleed midnight navy backdrop with atmospheric depth, true 1:1 thin square grid,
    /// subtle diagonal arcade framing accents, and crisp starfield specks.
    /// </summary>
    public class MenuBackdropGraphic : MaskableGraphic
    {
        public float gridCellSize = 64f;
        public float gridLineThickness = 1.25f;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            if (r.width <= 1f || r.height <= 1f) return;

            // 1. Base midnight navy with subtle directional depth
            Color cBL = MenuTheme.NavyDeep;
            Color cTL = MenuTheme.NavyBg;
            Color cTR = MenuTheme.NavyGlow;
            Color cBR = MenuTheme.NavyBg;
            VectorMeshBuilder.AddQuad(
                vh,
                new Vector2(r.xMin, r.yMin),
                new Vector2(r.xMin, r.yMax),
                new Vector2(r.xMax, r.yMax),
                new Vector2(r.xMax, r.yMin),
                cBL, cTL, cTR, cBR);

            // 2. Soft radial teal-navy ambient aura behind the right-side hero illustration
            Vector2 glowCenter = new Vector2(r.xMin + r.width * 0.70f, r.yMin + r.height * 0.54f);
            float glowR = Mathf.Max(r.width, r.height) * 0.44f;
            VectorMeshBuilder.AddCircleRadialGradient(
                vh,
                glowCenter,
                glowR,
                40,
                new Color(0.06f, 0.24f, 0.36f, 0.42f),
                new Color(0.04f, 0.08f, 0.16f, 0f));

            // 3. Subtle diagonal graphic band sweeping across the right composition
            Color bandCol = new Color(0.10f, 0.48f, 0.62f, 0.06f);
            VectorMeshBuilder.AddQuad(
                vh,
                new Vector2(r.xMin + r.width * 0.36f, r.yMin),
                new Vector2(r.xMin + r.width * 0.72f, r.yMax),
                new Vector2(r.xMin + r.width * 0.90f, r.yMax),
                new Vector2(r.xMin + r.width * 0.54f, r.yMin),
                bandCol);

            // 4. Crisp thin square grid (anchored to center so squares stay exact 1:1 at 16:9 and 4:3)
            float cell = Mathf.Max(24f, gridCellSize);
            float halfT = gridLineThickness * 0.5f;
            Color lineCol = MenuTheme.GridLine;
            Color majorCol = new Color(0.14f, 0.23f, 0.42f, 0.55f);

            float cx = r.center.x;
            float cy = r.center.y;

            int minIx = Mathf.FloorToInt((r.xMin - cx) / cell);
            int maxIx = Mathf.CeilToInt((r.xMax - cx) / cell);
            for (int ix = minIx; ix <= maxIx; ix++)
            {
                float x = cx + ix * cell;
                if (x < r.xMin - 1f || x > r.xMax + 1f) continue;
                bool major = (ix % 4 == 0);
                VectorMeshBuilder.AddRect(vh, new Rect(x - halfT, r.yMin, gridLineThickness, r.height), major ? majorCol : lineCol);
            }

            int minIy = Mathf.FloorToInt((r.yMin - cy) / cell);
            int maxIy = Mathf.CeilToInt((r.yMax - cy) / cell);
            for (int iy = minIy; iy <= maxIy; iy++)
            {
                float y = cy + iy * cell;
                if (y < r.yMin - 1f || y > r.yMax + 1f) continue;
                bool major = (iy % 4 == 0);
                VectorMeshBuilder.AddRect(vh, new Rect(r.xMin, y - halfT, r.width, gridLineThickness), major ? majorCol : lineCol);
            }

            // Subtle cross dots on major intersections
            Color dotCol = new Color(0.20f, 0.56f, 0.72f, 0.26f);
            for (int ix = minIx; ix <= maxIx; ix++)
            {
                if (ix % 4 != 0) continue;
                float x = cx + ix * cell;
                if (x < r.xMin || x > r.xMax) continue;
                for (int iy = minIy; iy <= maxIy; iy++)
                {
                    if (iy % 4 != 0) continue;
                    float y = cy + iy * cell;
                    if (y < r.yMin || y > r.yMax) continue;
                    VectorMeshBuilder.AddRect(vh, new Rect(x - 2f, y - 2f, 4f, 4f), dotCol);
                }
            }

            // 5. Left-side dark readability vignette behind wordmark & buttons
            VectorMeshBuilder.AddQuad(
                vh,
                new Vector2(r.xMin, r.yMin),
                new Vector2(r.xMin, r.yMax),
                new Vector2(r.xMin + r.width * 0.44f, r.yMax),
                new Vector2(r.xMin + r.width * 0.44f, r.yMin),
                new Color(0.025f, 0.045f, 0.105f, 0.52f),
                new Color(0.025f, 0.045f, 0.105f, 0.34f),
                new Color(0.025f, 0.045f, 0.105f, 0f),
                new Color(0.025f, 0.045f, 0.105f, 0f));

            // 6. Subtle bottom footer grounding bar tint
            VectorMeshBuilder.AddQuad(
                vh,
                new Vector2(r.xMin, r.yMin),
                new Vector2(r.xMin, r.yMin + 72f),
                new Vector2(r.xMax, r.yMin + 72f),
                new Vector2(r.xMax, r.yMin),
                new Color(0.020f, 0.036f, 0.085f, 0.72f),
                new Color(0.020f, 0.036f, 0.085f, 0f),
                new Color(0.020f, 0.036f, 0.085f, 0f),
                new Color(0.020f, 0.036f, 0.085f, 0.72f));
        }
    }

    /// <summary>
    /// Sparse decorative starfield layer (instanced in two staggered groups for zero-rebuild twinkling).
    /// </summary>
    public class MenuStarfieldGraphic : MaskableGraphic
    {
        public int groupIndex;

        private static readonly Vector4[] StarsGroupA =
        {
            new Vector4(0.06f, 0.88f, 3.8f, 0f),
            new Vector4(0.16f, 0.94f, 2.2f, 1f),
            new Vector4(0.32f, 0.86f, 3.2f, 0f),
            new Vector4(0.45f, 0.92f, 4.4f, 2f),
            new Vector4(0.58f, 0.89f, 2.6f, 1f),
            new Vector4(0.84f, 0.91f, 4.2f, 0f),
            new Vector4(0.94f, 0.84f, 2.8f, 1f),
            new Vector4(0.91f, 0.56f, 3.6f, 2f),
            new Vector4(0.51f, 0.18f, 3.2f, 0f),
            new Vector4(0.66f, 0.12f, 2.4f, 1f),
            new Vector4(0.95f, 0.18f, 3.8f, 0f),
            new Vector4(0.04f, 0.42f, 2.5f, 1f),
        };

        private static readonly Vector4[] StarsGroupB =
        {
            new Vector4(0.11f, 0.16f, 3.0f, 1f),
            new Vector4(0.27f, 0.12f, 2.4f, 0f),
            new Vector4(0.41f, 0.24f, 3.6f, 0f),
            new Vector4(0.49f, 0.74f, 2.6f, 1f),
            new Vector4(0.63f, 0.94f, 3.4f, 0f),
            new Vector4(0.75f, 0.90f, 2.4f, 2f),
            new Vector4(0.96f, 0.68f, 3.2f, 0f),
            new Vector4(0.88f, 0.42f, 2.5f, 1f),
            new Vector4(0.89f, 0.12f, 4.0f, 0f),
            new Vector4(0.42f, 0.62f, 2.2f, 1f),
            new Vector4(0.07f, 0.68f, 3.4f, 2f),
            new Vector4(0.54f, 0.34f, 2.3f, 0f),
        };

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            if (r.width <= 1f || r.height <= 1f) return;

            Vector4[] stars = groupIndex == 0 ? StarsGroupA : StarsGroupB;
            Color tint = color;

            for (int i = 0; i < stars.Length; i++)
            {
                Vector4 st = stars[i];
                Vector2 pos = new Vector2(r.xMin + r.width * st.x, r.yMin + r.height * st.y);
                float radius = st.z;

                Color col;
                if (st.w < 0.5f)
                    col = new Color(0.92f, 0.97f, 1f, 0.75f);
                else if (st.w < 1.5f)
                    col = MenuTheme.WithAlpha(MenuTheme.AquaPale, 0.65f);
                else
                    col = MenuTheme.WithAlpha(MenuTheme.OrangeBright, 0.70f);

                col *= tint;
                if (radius >= 3.2f)
                    VectorMeshBuilder.AddSpark4Point(vh, pos, radius * 1.45f, radius * 0.36f, 0f, col);
                else
                    VectorMeshBuilder.AddRegularPolygon(vh, pos, radius, 4, 45f, col);
            }
        }
    }
}
