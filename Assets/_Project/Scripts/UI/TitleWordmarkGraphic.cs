using UnityEngine;
using UnityEngine.UI;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// Custom tightly stacked italic bold uppercase vector wordmark:
    /// SHAPE (crisp white) over SLASH (bright aqua) with a distinctive warm orange 'n' emblem
    /// seated on a diagonal orange slash cleanly bridging the two words.
    /// Rendered with pure VertexHelper triangles for infinite sharpness at any resolution.
    /// </summary>
    public class TitleWordmarkGraphic : MaskableGraphic
    {
        private const float ItalicShear = 0.21f;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            if (r.width <= 10f || r.height <= 10f) return;

            // Compute uniform letter scale so proportions never distort across aspect ratios.
            // Row width in letter-height units: ~4.95; total stacked height in letter-height units: ~2.18.
            float hFromW = r.width / 4.98f;
            float hFromH = r.height / 2.22f;
            float unitH = Mathf.Min(hFromW, hFromH);

            float totalW = unitH * 4.86f;
            float totalH = unitH * 2.16f;

            // Left-aligned inside the container, vertically centered
            float originX = r.xMin + Mathf.Max(0f, (r.width - totalW) * 0.08f);
            float originY = r.center.y - totalH * 0.5f;

            float slashY = originY;
            float shapeY = originY + unitH * 1.14f; // Tightly stacked
            float shapeX = originX + unitH * 0.06f;
            float slashX = originX;

            Vector2 shadowOffset = new Vector2(unitH * 0.075f, -unitH * 0.075f);
            Color tint = color;

            // --- 1. Hard offset dark-navy shadows for both rows ---
            DrawWord(vh, "SHAPE", shapeX + shadowOffset.x, shapeY + shadowOffset.y, unitH, MenuTheme.HardShadow * tint, false);
            DrawWord(vh, "SLASH", slashX + shadowOffset.x, slashY + shadowOffset.y, unitH, MenuTheme.HardShadow * tint, false);

            // --- 2. Subtle dark depth outline/rim behind letters ---
            Vector2 rimOff = new Vector2(unitH * 0.025f, -unitH * 0.028f);
            DrawWord(vh, "SHAPE", shapeX + rimOff.x, shapeY + rimOff.y, unitH, new Color(0.55f, 0.72f, 0.88f, 0.85f) * tint, false);
            DrawWord(vh, "SLASH", slashX + rimOff.x, slashY + rimOff.y, unitH, MenuTheme.AquaDeep * tint, false);

            // --- 3. Main crisp letter fills ---
            DrawWord(vh, "SHAPE", shapeX, shapeY, unitH, MenuTheme.TextPrimary * tint, true);
            DrawWord(vh, "SLASH", slashX, slashY, unitH, MenuTheme.Aqua * tint, true);

            // --- 4. Subtle cyan-white slash gleam across SLASH ---
            Vector2 gA = new Vector2(slashX - unitH * 0.08f, slashY + unitH * 0.14f);
            Vector2 gB = new Vector2(slashX + totalW * 0.96f, slashY + unitH * 0.78f);
            VectorMeshBuilder.AddLine(vh, gA, gB, unitH * 0.028f, MenuTheme.WithAlpha(Color.white, 0.0f), MenuTheme.WithAlpha(MenuTheme.AquaPale, 0.42f * tint.a));

            // --- 5. Distinctive warm orange diagonal slash bar + 'n' emblem bridging SHAPE and SLASH ---
            float seamY = originY + unitH * 1.07f;
            float badgeCx = originX + totalW * 0.505f;
            float badgeCy = seamY;

            // Sleek tapered warm-orange diagonal slash ribbon between the two stacked words
            Vector2[] slashRibbon =
            {
                new Vector2(originX + totalW * 0.04f, seamY - unitH * 0.075f),
                new Vector2(badgeCx,                  seamY + unitH * 0.005f),
                new Vector2(originX + totalW * 0.98f, seamY + unitH * 0.090f),
            };
            float[] slashW = { unitH * 0.008f, unitH * 0.042f, unitH * 0.010f };
            Color[] slashShadowCols =
            {
                MenuTheme.WithAlpha(MenuTheme.HardShadow, 0f),
                MenuTheme.HardShadow * tint,
                MenuTheme.WithAlpha(MenuTheme.HardShadow, 0f),
            };
            Vector2[] slashRibbonShadow =
            {
                slashRibbon[0] + new Vector2(4f, -4f),
                slashRibbon[1] + new Vector2(4f, -4f),
                slashRibbon[2] + new Vector2(4f, -4f),
            };
            VectorMeshBuilder.AddTaperedRibbon(vh, slashRibbonShadow, slashW, slashShadowCols);

            Color[] slashCols =
            {
                MenuTheme.WithAlpha(MenuTheme.OrangeDeep, 0.15f * tint.a),
                MenuTheme.Orange * tint,
                MenuTheme.WithAlpha(MenuTheme.OrangeBright, 0.25f * tint.a),
            };
            VectorMeshBuilder.AddTaperedRibbon(vh, slashRibbon, slashW, slashCols);

            // Chamfered tilted dark-navy backing plate for the orange 'n' emblem so it reads with razor contrast
            float plateW = unitH * 0.86f;
            float plateH = unitH * 0.54f;
            DrawShearedPlate(vh, badgeCx + unitH * 0.045f, badgeCy - unitH * 0.045f, plateW, plateH, MenuTheme.HardShadow * tint);
            DrawShearedPlate(vh, badgeCx, badgeCy, plateW + unitH * 0.07f, plateH + unitH * 0.07f, MenuTheme.Orange * tint);
            DrawShearedPlate(vh, badgeCx, badgeCy, plateW, plateH, MenuTheme.NavyDeep * tint);

            // Bold warm orange 'n' (stylized lowercase arcade 'n' with crisp flanking apostrophes: 'n')
            float nH = unitH * 0.34f;
            float nW = nH * 0.82f;
            float nX = badgeCx - nW * 0.5f - nH * ItalicShear * 0.5f;
            float nY = badgeCy - nH * 0.5f;

            // Tiny crisp flanking apostrophe ticks
            float tickH = nH * 0.34f;
            float tickW = nH * 0.16f;
            AddItalicQuad(vh, nX - nH * 0.28f, nY + nH * 0.66f, tickW, tickH, MenuTheme.OrangeBright * tint);
            AddItalicQuad(vh, nX + nW + nH * 0.16f, nY + nH * 0.66f, tickW, tickH, MenuTheme.OrangeBright * tint);

            // Lowercase geometric bold 'n': left stem, top shoulder arch bar, right stem
            float nt = nH * 0.27f;
            AddItalicQuad(vh, nX, nY, nt, nH, MenuTheme.Orange * tint);
            AddItalicQuad(vh, nX, nY + nH - nt * 0.92f, nW - nt * 0.25f, nt * 0.92f, MenuTheme.OrangeBright * tint);
            AddItalicQuad(vh, nX + nW - nt, nY, nt, nH - nt * 0.20f, MenuTheme.Orange * tint);
            // Small diagonal chamfer corner on top-right of 'n'
            VectorMeshBuilder.AddTriangle(
                vh,
                ShearPt(nX + nW - nt * 0.25f, nY + nH, nX, nY),
                ShearPt(nX + nW, nY + nH - nt * 0.25f, nX, nY),
                ShearPt(nX + nW - nt, nY + nH - nt * 0.92f, nX, nY),
                MenuTheme.Orange * tint);
        }

        private static void DrawShearedPlate(VertexHelper vh, float cx, float cy, float w, float h, Color col)
        {
            float hw = w * 0.5f;
            float hh = h * 0.5f;
            float sh = hh * ItalicShear;
            float ch = Mathf.Min(w, h) * 0.22f;

            Vector2[] pts =
            {
                new Vector2(cx - hw + sh + ch, cy + hh),
                new Vector2(cx + hw + sh,      cy + hh),
                new Vector2(cx + hw - sh,      cy - hh + ch),
                new Vector2(cx + hw - sh - ch, cy - hh),
                new Vector2(cx - hw - sh,      cy - hh),
                new Vector2(cx - hw + sh,      cy + hh - ch),
            };
            VectorMeshBuilder.AddConvexPolygon(vh, pts, col);
        }

        private static Vector2 ShearPt(float x, float y, float refX, float refY)
        {
            return new Vector2(x + (y - refY) * ItalicShear, y);
        }

        private static void AddItalicQuad(VertexHelper vh, float x, float y, float w, float h, Color col)
        {
            float sh = h * ItalicShear;
            VectorMeshBuilder.AddQuad(
                vh,
                new Vector2(x, y),
                new Vector2(x + sh, y + h),
                new Vector2(x + w + sh, y + h),
                new Vector2(x + w, y),
                col);
        }

        private static void DrawWord(VertexHelper vh, string word, float startX, float baseY, float h, Color col, bool addHighlight)
        {
            float cursorX = startX;
            float gap = h * 0.125f;

            for (int i = 0; i < word.Length; i++)
            {
                float advance = DrawLetter(vh, word[i], cursorX, baseY, h, col, addHighlight);
                cursorX += advance + gap;
            }
        }

        private static float DrawLetter(VertexHelper vh, char ch, float x, float y, float h, Color col, bool addHighlight)
        {
            Color hiCol = Color.Lerp(col, Color.white, 0.32f);

            // Local helper transforming normalized (u, v) in letter box into sheared screen coords
            Vector2 P(float u, float v) => new Vector2(x + u * h + v * h * ItalicShear, y + v * h);

            void Box(float u0, float v0, float u1, float v1, Color c)
            {
                VectorMeshBuilder.AddQuad(vh, P(u0, v0), P(u0, v1), P(u1, v1), P(u1, v0), c);
            }

            switch (ch)
            {
                case 'S':
                {
                    const float w = 0.80f;
                    // Top bar (chamfered top-left)
                    VectorMeshBuilder.AddConvexPolygon(vh, new[] { P(0.10f, 1f), P(w, 1f), P(w, 0.79f), P(0f, 0.79f), P(0f, 0.90f) }, col);
                    // Upper-left vertical
                    Box(0f, 0.44f, 0.235f, 0.89f, col);
                    // Middle bar
                    Box(0.06f, 0.41f, w - 0.06f, 0.60f, col);
                    // Lower-right vertical
                    Box(w - 0.235f, 0.11f, w, 0.56f, col);
                    // Bottom bar (chamfered bottom-right)
                    VectorMeshBuilder.AddConvexPolygon(vh, new[] { P(0f, 0.21f), P(w, 0.21f), P(w, 0.10f), P(w - 0.10f, 0f), P(0f, 0f) }, col);
                    if (addHighlight)
                        Box(0.10f, 0.93f, w, 1.0f, hiCol);
                    return w * h;
                }

                case 'H':
                {
                    const float w = 0.80f;
                    Box(0f, 0f, 0.235f, 1f, col);
                    Box(w - 0.235f, 0f, w, 1f, col);
                    Box(0.22f, 0.40f, w - 0.22f, 0.60f, col);
                    if (addHighlight)
                    {
                        Box(0f, 0.93f, 0.235f, 1f, hiCol);
                        Box(w - 0.235f, 0.93f, w, 1f, hiCol);
                    }
                    return w * h;
                }

                case 'A':
                {
                    const float w = 0.86f;
                    // Left leg
                    VectorMeshBuilder.AddQuad(vh, P(0f, 0f), P(0.32f, 1f), P(0.54f, 1f), P(0.21f, 0f), col);
                    // Right leg
                    VectorMeshBuilder.AddQuad(vh, P(w - 0.21f, 0f), P(0.32f, 1f), P(0.54f, 1f), P(w, 0f), col);
                    // Crossbar (kept cleanly inside both sloped legs)
                    Box(0.16f, 0.20f, w - 0.16f, 0.37f, col);
                    if (addHighlight)
                        VectorMeshBuilder.AddQuad(vh, P(0.30f, 0.93f), P(0.32f, 1f), P(0.54f, 1f), P(0.56f, 0.93f), hiCol);
                    return w * h;
                }

                case 'P':
                {
                    const float w = 0.78f;
                    Box(0f, 0f, 0.235f, 1f, col);
                    // Top bar (chamfered top-right)
                    VectorMeshBuilder.AddConvexPolygon(vh, new[] { P(0f, 1f), P(w - 0.10f, 1f), P(w, 0.90f), P(w, 0.80f), P(0f, 0.80f) }, col);
                    // Right bowl vertical
                    Box(w - 0.23f, 0.44f, w, 0.90f, col);
                    // Bottom of bowl (chamfered bottom-right)
                    VectorMeshBuilder.AddConvexPolygon(vh, new[] { P(0f, 0.56f), P(w, 0.56f), P(w, 0.46f), P(w - 0.10f, 0.37f), P(0f, 0.37f) }, col);
                    if (addHighlight)
                        Box(0f, 0.93f, w - 0.10f, 1f, hiCol);
                    return w * h;
                }

                case 'E':
                {
                    const float w = 0.74f;
                    Box(0f, 0f, 0.235f, 1f, col);
                    Box(0f, 0.80f, w, 1f, col);
                    Box(0f, 0.41f, w - 0.12f, 0.60f, col);
                    Box(0f, 0f, w, 0.20f, col);
                    if (addHighlight)
                        Box(0f, 0.93f, w, 1f, hiCol);
                    return w * h;
                }

                case 'L':
                {
                    const float w = 0.70f;
                    Box(0f, 0f, 0.235f, 1f, col);
                    Box(0f, 0f, w, 0.21f, col);
                    if (addHighlight)
                        Box(0f, 0.93f, 0.235f, 1f, hiCol);
                    return w * h;
                }

                default:
                    return 0.5f * h;
            }
        }
    }
}
