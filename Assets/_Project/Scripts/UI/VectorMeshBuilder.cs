using UnityEngine;
using UnityEngine.UI;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// Low-level 2D vector geometry builder for uGUI MaskableGraphic meshes via VertexHelper.
    /// Produces razor-sharp, resolution-independent flat geometric artwork without external sprites.
    /// </summary>
    public static class VectorMeshBuilder
    {
        public static void AddTriangle(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Color color)
        {
            Color32 col = color;
            int idx = vh.currentVertCount;
            vh.AddVert(a, col, Vector4.zero);
            vh.AddVert(b, col, Vector4.zero);
            vh.AddVert(c, col, Vector4.zero);
            vh.AddTriangle(idx, idx + 1, idx + 2);
        }

        public static void AddTriangle(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Color ca, Color cb, Color cc)
        {
            int idx = vh.currentVertCount;
            vh.AddVert(a, (Color32)ca, Vector4.zero);
            vh.AddVert(b, (Color32)cb, Vector4.zero);
            vh.AddVert(c, (Color32)cc, Vector4.zero);
            vh.AddTriangle(idx, idx + 1, idx + 2);
        }

        public static void AddQuad(VertexHelper vh, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Color color)
        {
            Color32 col = color;
            int idx = vh.currentVertCount;
            vh.AddVert(p0, col, Vector4.zero);
            vh.AddVert(p1, col, Vector4.zero);
            vh.AddVert(p2, col, Vector4.zero);
            vh.AddVert(p3, col, Vector4.zero);
            vh.AddTriangle(idx, idx + 1, idx + 2);
            vh.AddTriangle(idx, idx + 2, idx + 3);
        }

        public static void AddQuad(VertexHelper vh, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Color c0, Color c1, Color c2, Color c3)
        {
            int idx = vh.currentVertCount;
            vh.AddVert(p0, (Color32)c0, Vector4.zero);
            vh.AddVert(p1, (Color32)c1, Vector4.zero);
            vh.AddVert(p2, (Color32)c2, Vector4.zero);
            vh.AddVert(p3, (Color32)c3, Vector4.zero);
            vh.AddTriangle(idx, idx + 1, idx + 2);
            vh.AddTriangle(idx, idx + 2, idx + 3);
        }

        public static void AddRect(VertexHelper vh, Rect rect, Color color)
        {
            AddQuad(
                vh,
                new Vector2(rect.xMin, rect.yMin),
                new Vector2(rect.xMin, rect.yMax),
                new Vector2(rect.xMax, rect.yMax),
                new Vector2(rect.xMax, rect.yMin),
                color);
        }

        public static void AddLine(VertexHelper vh, Vector2 a, Vector2 b, float thickness, Color color)
        {
            AddLine(vh, a, b, thickness, color, color);
        }

        public static void AddLine(VertexHelper vh, Vector2 a, Vector2 b, float thickness, Color colorA, Color colorB)
        {
            Vector2 dir = b - a;
            float len = dir.magnitude;
            if (len < 0.0001f || thickness <= 0f) return;

            Vector2 n = new Vector2(-dir.y, dir.x) * (thickness * 0.5f / len);
            AddQuad(vh, a - n, a + n, b + n, b - n, colorA, colorA, colorB, colorB);
        }

        public static void AddConvexPolygon(VertexHelper vh, Vector2[] pts, Color color)
        {
            if (pts == null || pts.Length < 3) return;
            Color32 col = color;
            Vector2 center = Vector2.zero;
            for (int i = 0; i < pts.Length; i++)
                center += pts[i];
            center /= pts.Length;

            int centerIdx = vh.currentVertCount;
            vh.AddVert(center, col, Vector4.zero);

            for (int i = 0; i < pts.Length; i++)
                vh.AddVert(pts[i], col, Vector4.zero);

            for (int i = 0; i < pts.Length; i++)
            {
                int next = (i + 1) % pts.Length;
                vh.AddTriangle(centerIdx, centerIdx + 1 + i, centerIdx + 1 + next);
            }
        }

        public static void AddRegularPolygon(VertexHelper vh, Vector2 center, float radius, int sides, float rotationDeg, Color color)
        {
            if (sides < 3 || radius <= 0f) return;
            Color32 col = color;
            int centerIdx = vh.currentVertCount;
            vh.AddVert(center, col, Vector4.zero);

            float rotRad = rotationDeg * Mathf.Deg2Rad;
            float step = Mathf.PI * 2f / sides;
            for (int i = 0; i < sides; i++)
            {
                float a = rotRad + i * step;
                vh.AddVert(new Vector2(center.x + Mathf.Cos(a) * radius, center.y + Mathf.Sin(a) * radius), col, Vector4.zero);
            }

            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                vh.AddTriangle(centerIdx, centerIdx + 1 + i, centerIdx + 1 + next);
            }
        }

        public static void AddCircle(VertexHelper vh, Vector2 center, float radius, int segments, Color color)
        {
            AddRegularPolygon(vh, center, radius, Mathf.Max(8, segments), 0f, color);
        }

        public static void AddCircleRadialGradient(VertexHelper vh, Vector2 center, float radius, int segments, Color innerColor, Color outerColor)
        {
            if (radius <= 0f) return;
            int segs = Mathf.Max(8, segments);
            int centerIdx = vh.currentVertCount;
            vh.AddVert(center, (Color32)innerColor, Vector4.zero);

            Color32 outCol = outerColor;
            float step = Mathf.PI * 2f / segs;
            for (int i = 0; i < segs; i++)
            {
                float a = i * step;
                vh.AddVert(new Vector2(center.x + Mathf.Cos(a) * radius, center.y + Mathf.Sin(a) * radius), outCol, Vector4.zero);
            }

            for (int i = 0; i < segs; i++)
            {
                int next = (i + 1) % segs;
                vh.AddTriangle(centerIdx, centerIdx + 1 + i, centerIdx + 1 + next);
            }
        }

        public static void AddEllipse(VertexHelper vh, Vector2 center, float rx, float ry, float rotationDeg, int segments, Color color)
        {
            if (rx <= 0f || ry <= 0f) return;
            int segs = Mathf.Max(8, segments);
            Color32 col = color;
            float rot = rotationDeg * Mathf.Deg2Rad;
            float cosR = Mathf.Cos(rot);
            float sinR = Mathf.Sin(rot);

            int centerIdx = vh.currentVertCount;
            vh.AddVert(center, col, Vector4.zero);

            float step = Mathf.PI * 2f / segs;
            for (int i = 0; i < segs; i++)
            {
                float a = i * step;
                float lx = Mathf.Cos(a) * rx;
                float ly = Mathf.Sin(a) * ry;
                Vector2 p = new Vector2(
                    center.x + lx * cosR - ly * sinR,
                    center.y + lx * sinR + ly * cosR);
                vh.AddVert(p, col, Vector4.zero);
            }

            for (int i = 0; i < segs; i++)
            {
                int next = (i + 1) % segs;
                vh.AddTriangle(centerIdx, centerIdx + 1 + i, centerIdx + 1 + next);
            }
        }

        public static void AddRingArc(
            VertexHelper vh,
            Vector2 center,
            float innerRadius,
            float outerRadius,
            float startDeg,
            float endDeg,
            int segments,
            Color innerColor,
            Color outerColor)
        {
            if (segments < 1 || outerRadius <= innerRadius) return;
            Color32 cIn = innerColor;
            Color32 cOut = outerColor;
            int baseIdx = vh.currentVertCount;

            for (int i = 0; i <= segments; i++)
            {
                float t = i / (float)segments;
                float rad = Mathf.Lerp(startDeg, endDeg, t) * Mathf.Deg2Rad;
                float cs = Mathf.Cos(rad);
                float sn = Mathf.Sin(rad);
                vh.AddVert(new Vector2(center.x + cs * innerRadius, center.y + sn * innerRadius), cIn, Vector4.zero);
                vh.AddVert(new Vector2(center.x + cs * outerRadius, center.y + sn * outerRadius), cOut, Vector4.zero);
            }

            for (int i = 0; i < segments; i++)
            {
                int v = baseIdx + i * 2;
                vh.AddTriangle(v, v + 1, v + 3);
                vh.AddTriangle(v, v + 3, v + 2);
            }
        }

        public static void AddChamferedRect(
            VertexHelper vh,
            Rect r,
            float cTL,
            float cTR,
            float cBR,
            float cBL,
            Color color)
        {
            if (r.width <= 0.01f || r.height <= 0.01f) return;

            float maxC = Mathf.Min(r.width, r.height) * 0.48f;
            cTL = Mathf.Clamp(cTL, 0f, maxC);
            cTR = Mathf.Clamp(cTR, 0f, maxC);
            cBR = Mathf.Clamp(cBR, 0f, maxC);
            cBL = Mathf.Clamp(cBL, 0f, maxC);

            Vector2[] pts =
            {
                new Vector2(r.xMin + cTL, r.yMax),
                new Vector2(r.xMax - cTR, r.yMax),
                new Vector2(r.xMax, r.yMax - cTR),
                new Vector2(r.xMax, r.yMin + cBR),
                new Vector2(r.xMax - cBR, r.yMin),
                new Vector2(r.xMin + cBL, r.yMin),
                new Vector2(r.xMin, r.yMin + cBL),
                new Vector2(r.xMin, r.yMax - cTL),
            };

            AddConvexPolygon(vh, pts, color);
        }

        public static void AddChamferedBorder(
            VertexHelper vh,
            Rect r,
            float cTL,
            float cTR,
            float cBR,
            float cBL,
            float thickness,
            Color color)
        {
            if (thickness <= 0.01f || r.width <= thickness * 2f || r.height <= thickness * 2f) return;

            float maxC = Mathf.Min(r.width, r.height) * 0.48f;
            cTL = Mathf.Clamp(cTL, 0f, maxC);
            cTR = Mathf.Clamp(cTR, 0f, maxC);
            cBR = Mathf.Clamp(cBR, 0f, maxC);
            cBL = Mathf.Clamp(cBL, 0f, maxC);

            // Outer octagon
            Vector2[] outer =
            {
                new Vector2(r.xMin + cTL, r.yMax),
                new Vector2(r.xMax - cTR, r.yMax),
                new Vector2(r.xMax, r.yMax - cTR),
                new Vector2(r.xMax, r.yMin + cBR),
                new Vector2(r.xMax - cBR, r.yMin),
                new Vector2(r.xMin + cBL, r.yMin),
                new Vector2(r.xMin, r.yMin + cBL),
                new Vector2(r.xMin, r.yMax - cTL),
            };

            Rect ir = new Rect(r.xMin + thickness, r.yMin + thickness, r.width - thickness * 2f, r.height - thickness * 2f);
            float insetChamfer = thickness * 0.41421356f; // tan(22.5 deg) for exact parallel chamfer offset
            float iTL = Mathf.Max(0f, cTL - insetChamfer);
            float iTR = Mathf.Max(0f, cTR - insetChamfer);
            float iBR = Mathf.Max(0f, cBR - insetChamfer);
            float iBL = Mathf.Max(0f, cBL - insetChamfer);

            Vector2[] inner =
            {
                new Vector2(ir.xMin + iTL, ir.yMax),
                new Vector2(ir.xMax - iTR, ir.yMax),
                new Vector2(ir.xMax, ir.yMax - iTR),
                new Vector2(ir.xMax, ir.yMin + iBR),
                new Vector2(ir.xMax - iBR, ir.yMin),
                new Vector2(ir.xMin + iBL, ir.yMin),
                new Vector2(ir.xMin, ir.yMin + iBL),
                new Vector2(ir.xMin, ir.yMax - iTL),
            };

            Color32 col = color;
            int baseIdx = vh.currentVertCount;
            for (int i = 0; i < 8; i++)
            {
                vh.AddVert(outer[i], col, Vector4.zero);
                vh.AddVert(inner[i], col, Vector4.zero);
            }

            for (int i = 0; i < 8; i++)
            {
                int next = (i + 1) % 8;
                int o0 = baseIdx + i * 2;
                int i0 = o0 + 1;
                int o1 = baseIdx + next * 2;
                int i1 = o1 + 1;
                vh.AddTriangle(o0, o1, i1);
                vh.AddTriangle(o0, i1, i0);
            }
        }

        public static void AddTaperedRibbon(VertexHelper vh, Vector2[] spine, float[] halfWidths, Color[] colors)
        {
            if (spine == null || spine.Length < 2) return;
            int count = spine.Length;
            int baseIdx = vh.currentVertCount;

            for (int i = 0; i < count; i++)
            {
                Vector2 tangent;
                if (i == 0)
                    tangent = spine[1] - spine[0];
                else if (i == count - 1)
                    tangent = spine[count - 1] - spine[count - 2];
                else
                    tangent = spine[i + 1] - spine[i - 1];

                if (tangent.sqrMagnitude < 0.00001f)
                    tangent = Vector2.right;
                else
                    tangent.Normalize();

                Vector2 normal = new Vector2(-tangent.y, tangent.x);
                float hw = halfWidths[i];
                Color32 col = colors[i];

                vh.AddVert(spine[i] - normal * hw, col, Vector4.zero);
                vh.AddVert(spine[i] + normal * hw, col, Vector4.zero);
            }

            for (int i = 0; i < count - 1; i++)
            {
                int v = baseIdx + i * 2;
                vh.AddTriangle(v, v + 1, v + 3);
                vh.AddTriangle(v, v + 3, v + 2);
            }
        }

        /// <summary>
        /// Draws a sweeping crescent arc tapering smoothly to sharp tips at startDeg and endDeg.
        /// </summary>
        public static void AddCrescentArc(
            VertexHelper vh,
            Vector2 center,
            float outerRx,
            float outerRy,
            float rotationDeg,
            float startDeg,
            float endDeg,
            float maxThickness,
            float peakT,
            int segments,
            Color outerEdgeColor,
            Color innerEdgeColor)
        {
            if (segments < 2) return;
            float rotRad = rotationDeg * Mathf.Deg2Rad;
            float cosR = Mathf.Cos(rotRad);
            float sinR = Mathf.Sin(rotRad);
            int baseIdx = vh.currentVertCount;

            for (int i = 0; i <= segments; i++)
            {
                float t = i / (float)segments;
                float a = Mathf.Lerp(startDeg, endDeg, t) * Mathf.Deg2Rad;
                float ca = Mathf.Cos(a);
                float sa = Mathf.Sin(a);

                // Asymmetric smooth thickness profile peaking at peakT and tapering to 0 at ends
                float profile;
                if (t < peakT)
                {
                    float u = peakT > 0.001f ? t / peakT : 1f;
                    profile = Mathf.Sin(u * Mathf.PI * 0.5f);
                }
                else
                {
                    float u = peakT < 0.999f ? (1f - t) / (1f - peakT) : 1f;
                    profile = Mathf.Sin(u * Mathf.PI * 0.5f);
                }
                profile = Mathf.Pow(Mathf.Clamp01(profile), 0.85f);

                float thick = maxThickness * profile;
                float ox = ca * outerRx;
                float oy = sa * outerRy;
                float ix = ca * Mathf.Max(0f, outerRx - thick);
                float iy = sa * Mathf.Max(0f, outerRy - thick);

                Vector2 pOut = new Vector2(center.x + ox * cosR - oy * sinR, center.y + ox * sinR + oy * cosR);
                Vector2 pIn  = new Vector2(center.x + ix * cosR - iy * sinR, center.y + ix * sinR + iy * cosR);

                float tipAlpha = Mathf.SmoothStep(0f, 1f, Mathf.Min(t * 5f, (1f - t) * 5f));
                Color cOut = new Color(outerEdgeColor.r, outerEdgeColor.g, outerEdgeColor.b, outerEdgeColor.a * tipAlpha);
                Color cIn  = new Color(innerEdgeColor.r, innerEdgeColor.g, innerEdgeColor.b, innerEdgeColor.a * tipAlpha);

                vh.AddVert(pOut, (Color32)cOut, Vector4.zero);
                vh.AddVert(pIn,  (Color32)cIn,  Vector4.zero);
            }

            for (int i = 0; i < segments; i++)
            {
                int v = baseIdx + i * 2;
                vh.AddTriangle(v, v + 1, v + 3);
                vh.AddTriangle(v, v + 3, v + 2);
            }
        }

        public static void AddSpark4Point(VertexHelper vh, Vector2 center, float outerR, float innerR, float rotationDeg, Color color)
        {
            if (outerR <= 0f) return;
            Vector2[] pts = new Vector2[8];
            float rot = rotationDeg * Mathf.Deg2Rad;
            for (int i = 0; i < 8; i++)
            {
                float a = rot + i * (Mathf.PI * 0.25f);
                float r = (i % 2 == 0) ? outerR : innerR;
                pts[i] = new Vector2(center.x + Mathf.Cos(a) * r, center.y + Mathf.Sin(a) * r);
            }

            Color32 col = color;
            int centerIdx = vh.currentVertCount;
            vh.AddVert(center, col, Vector4.zero);
            for (int i = 0; i < 8; i++)
                vh.AddVert(pts[i], col, Vector4.zero);
            for (int i = 0; i < 8; i++)
                vh.AddTriangle(centerIdx, centerIdx + 1 + i, centerIdx + 1 + ((i + 1) % 8));
        }

        public static Vector2 EvalQuadBezier(Vector2 p0, Vector2 p1, Vector2 p2, float t)
        {
            float u = 1f - t;
            return u * u * p0 + 2f * u * t * p1 + t * t * p2;
        }
    }
}
