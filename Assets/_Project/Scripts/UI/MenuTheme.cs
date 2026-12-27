using System;
using UnityEngine;
using UnityEngine.UI;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// Centralized palette, typography, and layout helpers for Shape'n'Slash runtime UGUI.
    /// Visual direction: high-end flat geometric indie arcade UI (midnight navy, bright aqua, warm orange, crisp white).
    /// </summary>
    public static class MenuTheme
    {
        // Core backgrounds & surfaces
        public static readonly Color NavyBg          = Hex(0x0B1328);
        public static readonly Color NavyDeep        = Hex(0x070C1B);
        public static readonly Color NavyGlow        = Hex(0x122248);
        public static readonly Color GridLine        = new Color(0.11f, 0.18f, 0.33f, 0.48f);
        public static readonly Color GridAccentLine  = new Color(0.12f, 0.56f, 0.72f, 0.16f);

        public static readonly Color PanelFill       = new Color(0.063f, 0.106f, 0.212f, 0.96f);
        public static readonly Color PanelCardFill   = new Color(0.082f, 0.137f, 0.270f, 0.94f);
        public static readonly Color PanelBorder     = Hex(0x284172);
        public static readonly Color PanelBorderHot  = Hex(0x1EE8F5);
        public static readonly Color DimBackdrop     = new Color(0.020f, 0.039f, 0.094f, 0.78f);
        public static readonly Color HardShadow      = new Color(0.020f, 0.035f, 0.078f, 0.78f);

        // Brand & semantic accents
        public static readonly Color Aqua            = Hex(0x1EE8F5);
        public static readonly Color AquaHover       = Hex(0x5CF4FF);
        public static readonly Color AquaPressed     = Hex(0x0FBCD1);
        public static readonly Color AquaDeep        = Hex(0x089DB8);
        public static readonly Color AquaPale        = Hex(0xB8FAFF);

        public static readonly Color Orange          = Hex(0xFF7A1A);
        public static readonly Color OrangeBright    = Hex(0xFFA63B);
        public static readonly Color OrangeDeep      = Hex(0xCC4A0A);

        public static readonly Color Coral           = Hex(0xF54254);
        public static readonly Color CoralDeep       = Hex(0xBC2236);
        public static readonly Color Purple          = Hex(0x9B51FF);
        public static readonly Color PurpleDeep      = Hex(0x6427B8);
        public static readonly Color SparkYellow     = Hex(0xFFE047);
        public static readonly Color SparkCream      = Hex(0xFFF6C2);

        // Text tokens
        public static readonly Color TextPrimary     = Hex(0xF7FBFF);
        public static readonly Color TextSecondary   = Hex(0x9BB0D4);
        public static readonly Color TextMuted       = Hex(0x6A80A8);
        public static readonly Color TextDarkInk     = Hex(0x081122);

        // Secondary button states
        public static readonly Color SecBtnNormal    = new Color(0.067f, 0.114f, 0.228f, 0.88f);
        public static readonly Color SecBtnHover     = new Color(0.105f, 0.185f, 0.350f, 0.96f);
        public static readonly Color SecBtnPressed   = new Color(0.047f, 0.082f, 0.168f, 0.98f);

        // Danger button states (Quit confirmation)
        public static readonly Color DangerNormal    = Hex(0xE83E52);
        public static readonly Color DangerHover     = Hex(0xFF5C6F);
        public static readonly Color DangerPressed   = Hex(0xB82538);

        // Optional audio hook for future SFX integration
        public static event Action<string> OnUiSoundCue;

        private static Font _legacyFont;
        private static Font _unicodeFallbackFont;
        private static bool _checkedVietnameseGlyphs;
        private static bool _legacySupportsVietnamese;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _legacyFont = null;
            _unicodeFallbackFont = null;
            _checkedVietnameseGlyphs = false;
            _legacySupportsVietnamese = false;
            OnUiSoundCue = null;
        }

        public static void EmitSoundCue(string cueName)
        {
            OnUiSoundCue?.Invoke(cueName);
        }

        public static Font GetFont()
        {
            if (_legacyFont == null)
                _legacyFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            return _legacyFont;
        }

        /// <summary>
        /// Uses Unity's built-in LegacyRuntime.ttf when it supports the needed Vietnamese diacritics;
        /// falls back to a crisp system sans-serif font only if LegacyRuntime.ttf lacks those glyphs on the current OS.
        /// </summary>
        public static Font GetVietnameseSafeFont(int size = 28)
        {
            Font legacy = GetFont();
            if (legacy != null)
            {
                if (!_checkedVietnameseGlyphs)
                {
                    _checkedVietnameseGlyphs = true;
                    _legacySupportsVietnamese =
                        legacy.HasCharacter('\u1EA7') && // ầ
                        legacy.HasCharacter('\u1EBF') && // ế
                        legacy.HasCharacter('\u00EA');   // ê
                }

                if (_legacySupportsVietnamese)
                    return legacy;
            }

            if (_unicodeFallbackFont == null)
            {
                try
                {
                    _unicodeFallbackFont = Font.CreateDynamicFontFromOSFont(
                        new[] { "Segoe UI", "Arial", "Helvetica Neue", "Noto Sans", "DejaVu Sans" },
                        Mathf.Max(16, size));
                }
                catch
                {
                    _unicodeFallbackFont = legacy;
                }
            }

            return _unicodeFallbackFont != null ? _unicodeFallbackFont : legacy;
        }

        public static Color Hex(uint rgb, float alpha = 1f)
        {
            float r = ((rgb >> 16) & 0xFF) / 255f;
            float g = ((rgb >> 8) & 0xFF) / 255f;
            float b = (rgb & 0xFF) / 255f;
            return new Color(r, g, b, alpha);
        }

        public static Color WithAlpha(Color c, float alpha)
        {
            return new Color(c.r, c.g, c.b, alpha);
        }

        public static RectTransform CreateRect(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.localScale = Vector3.one;
            rt.localRotation = Quaternion.identity;
            return rt;
        }

        public static RectTransform CreateStretchRect(string name, Transform parent, float left = 0f, float bottom = 0f, float right = 0f, float top = 0f)
        {
            RectTransform rt = CreateRect(name, parent);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        public static UnityEngine.UI.Text CreateText(
            string name,
            Transform parent,
            string content,
            int fontSize,
            Color color,
            TextAnchor alignment = TextAnchor.MiddleLeft,
            FontStyle style = FontStyle.Normal,
            bool vietnameseSafe = false)
        {
            RectTransform rt = CreateRect(name, parent);
            UnityEngine.UI.Text txt = rt.gameObject.AddComponent<UnityEngine.UI.Text>();
            txt.font = vietnameseSafe ? GetVietnameseSafeFont(fontSize) : GetFont();
            txt.text = content;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = alignment;
            txt.fontStyle = style;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.supportRichText = false;
            txt.raycastTarget = false;
            return txt;
        }

        /// <summary>
        /// TextMeshPro label for new arcade screens (crisp SDF). Single-line by default with auto-shrink so
        /// text never overflows its rect at 16:9 / 4:3 resolutions.
        /// </summary>
        public static TMPro.TextMeshProUGUI CreateTmp(
            string name,
            Transform parent,
            string content,
            float fontSize,
            Color color,
            TMPro.TextAlignmentOptions alignment = TMPro.TextAlignmentOptions.Left,
            TMPro.FontStyles style = TMPro.FontStyles.Bold,
            bool wrap = false)
        {
            RectTransform rt = CreateRect(name, parent);
            TMPro.TextMeshProUGUI tmp = rt.gameObject.AddComponent<TMPro.TextMeshProUGUI>();
            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.fontStyle = style;
            tmp.textWrappingMode = wrap ? TMPro.TextWrappingModes.Normal : TMPro.TextWrappingModes.NoWrap;
            tmp.overflowMode = TMPro.TextOverflowModes.Overflow;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMax = fontSize;
            tmp.fontSizeMin = Mathf.Max(8f, fontSize * 0.55f);
            tmp.raycastTarget = false;
            return tmp;
        }

        public static void ConfigureCanvasScaler(UnityEngine.UI.CanvasScaler scaler)
        {
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }
    }
}
