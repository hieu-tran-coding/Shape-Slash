using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ShapeNSlash.UI
{
    public enum VectorIconType
    {
        Play,
        Settings,
        Credits,
        Quit,
        Pause,
        DragArrow,
        Restart,
        Back,
        Volume,
        ChevronRight
    }

    /// <summary>
    /// Crisp chamfered flat-graphic UI panel with optional border, top accent bar, and hard offset shadow.
    /// </summary>
    public class ChamferedPanelGraphic : MaskableGraphic
    {
        public float chamferTL = 8f;
        public float chamferTR = 14f;
        public float chamferBR = 8f;
        public float chamferBL = 14f;

        public Color fillColor = MenuTheme.PanelFill;
        public Color borderColor = MenuTheme.PanelBorder;
        public float borderThickness = 2f;

        public bool drawShadow = true;
        public Vector2 shadowOffset = new Vector2(6f, -6f);
        public Color shadowColor = MenuTheme.HardShadow;

        public bool drawTopAccent;
        public float topAccentHeight = 4f;
        public Color topAccentColor = MenuTheme.Aqua;

        public bool drawLeftAccent;
        public float leftAccentWidth = 5f;
        public Color leftAccentColor = MenuTheme.Aqua;

        public void SetChamfer(float tl, float tr, float br, float bl)
        {
            chamferTL = tl;
            chamferTR = tr;
            chamferBR = br;
            chamferBL = bl;
            SetVerticesDirty();
        }

        public void SetUniformChamfer(float c)
        {
            SetChamfer(c, c, c, c);
        }

        public void Refresh()
        {
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            if (r.width <= 0.5f || r.height <= 0.5f) return;

            Color tint = color;

            if (drawShadow && shadowColor.a > 0.001f)
            {
                Rect sr = new Rect(r.x + shadowOffset.x, r.y + shadowOffset.y, r.width, r.height);
                VectorMeshBuilder.AddChamferedRect(vh, sr, chamferTL, chamferTR, chamferBR, chamferBL, shadowColor * tint);
            }

            if (fillColor.a > 0.001f)
            {
                VectorMeshBuilder.AddChamferedRect(vh, r, chamferTL, chamferTR, chamferBR, chamferBL, fillColor * tint);
            }

            if (drawTopAccent && topAccentHeight > 0.5f && topAccentColor.a > 0.001f)
            {
                Rect ar = new Rect(r.xMin + chamferTL, r.yMax - topAccentHeight, Mathf.Max(0f, r.width - chamferTL - chamferTR), topAccentHeight);
                VectorMeshBuilder.AddRect(vh, ar, topAccentColor * tint);
            }

            if (drawLeftAccent && leftAccentWidth > 0.5f && leftAccentColor.a > 0.001f)
            {
                Rect lr = new Rect(r.xMin, r.yMin + chamferBL, leftAccentWidth, Mathf.Max(0f, r.height - chamferBL - chamferTL));
                VectorMeshBuilder.AddRect(vh, lr, leftAccentColor * tint);
            }

            if (borderThickness > 0.1f && borderColor.a > 0.001f)
            {
                VectorMeshBuilder.AddChamferedBorder(vh, r, chamferTL, chamferTR, chamferBR, chamferBL, borderThickness, borderColor * tint);
            }
        }
    }

    /// <summary>
    /// Resolution-independent vector icons built with VertexHelper triangles (no emoji or external icon fonts).
    /// </summary>
    public class VectorIconGraphic : MaskableGraphic
    {
        public VectorIconType iconType = VectorIconType.Play;

        public void SetIcon(VectorIconType type, Color iconColor)
        {
            iconType = type;
            color = iconColor;
            raycastTarget = false;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            float size = Mathf.Min(r.width, r.height);
            if (size <= 1f) return;

            Vector2 c = r.center;
            float s = size * 0.5f;
            Color col = color;

            switch (iconType)
            {
                case VectorIconType.Play:
                    // Crisp dynamic arcade play triangle shifted slightly right for optical centering
                    VectorMeshBuilder.AddTriangle(
                        vh,
                        c + new Vector2(-s * 0.62f, s * 0.78f),
                        c + new Vector2(s * 0.84f, 0f),
                        c + new Vector2(-s * 0.62f, -s * 0.78f),
                        col);
                    break;

                case VectorIconType.Pause:
                    float barW = s * 0.44f;
                    float barH = s * 1.48f;
                    float gap = s * 0.24f;
                    VectorMeshBuilder.AddRect(vh, new Rect(c.x - gap - barW, c.y - barH * 0.5f, barW, barH), col);
                    VectorMeshBuilder.AddRect(vh, new Rect(c.x + gap, c.y - barH * 0.5f, barW, barH), col);
                    break;

                case VectorIconType.Settings:
                    // Clean 3-slider graphic (immediately readable at small icon sizes)
                    float lineT = Mathf.Max(2f, s * 0.20f);
                    float knobR = s * 0.24f;
                    float[] ys = { s * 0.56f, 0f, -s * 0.56f };
                    float[] kx = { -s * 0.25f, s * 0.30f, -s * 0.08f };
                    for (int i = 0; i < 3; i++)
                    {
                        VectorMeshBuilder.AddLine(vh, c + new Vector2(-s * 0.80f, ys[i]), c + new Vector2(s * 0.80f, ys[i]), lineT, MenuTheme.WithAlpha(col, col.a * 0.55f));
                        VectorMeshBuilder.AddRegularPolygon(vh, c + new Vector2(kx[i], ys[i]), knobR, 4, 45f, col);
                    }
                    break;

                case VectorIconType.Credits:
                    // Crisp 4-point star emblem + subtle corner accent diamond
                    VectorMeshBuilder.AddSpark4Point(vh, c, s * 0.88f, s * 0.30f, 0f, col);
                    break;

                case VectorIconType.Quit:
                    // Crisp geometric exit frame + outward arrow
                    float t = Mathf.Max(2f, s * 0.20f);
                    VectorMeshBuilder.AddLine(vh, c + new Vector2(-s * 0.75f, s * 0.72f), c + new Vector2(s * 0.10f, s * 0.72f), t, col);
                    VectorMeshBuilder.AddLine(vh, c + new Vector2(-s * 0.75f, -s * 0.72f), c + new Vector2(s * 0.10f, -s * 0.72f), t, col);
                    VectorMeshBuilder.AddLine(vh, c + new Vector2(-s * 0.75f, -s * 0.72f - t * 0.5f), c + new Vector2(-s * 0.75f, s * 0.72f + t * 0.5f), t, col);
                    VectorMeshBuilder.AddLine(vh, c + new Vector2(-s * 0.15f, 0f), c + new Vector2(s * 0.62f, 0f), t, col);
                    VectorMeshBuilder.AddTriangle(
                        vh,
                        c + new Vector2(s * 0.38f, s * 0.44f),
                        c + new Vector2(s * 0.88f, 0f),
                        c + new Vector2(s * 0.38f, -s * 0.44f),
                        col);
                    break;

                case VectorIconType.DragArrow:
                    // Slingshot orb + diagonal launch arrow
                    VectorMeshBuilder.AddCircle(vh, c + new Vector2(-s * 0.45f, -s * 0.42f), s * 0.30f, 16, col);
                    float dt = Mathf.Max(2f, s * 0.20f);
                    VectorMeshBuilder.AddLine(vh, c + new Vector2(-s * 0.22f, -s * 0.20f), c + new Vector2(s * 0.52f, s * 0.50f), dt, col);
                    VectorMeshBuilder.AddTriangle(
                        vh,
                        c + new Vector2(s * 0.76f, s * 0.74f),
                        c + new Vector2(s * 0.16f, s * 0.62f),
                        c + new Vector2(s * 0.62f, s * 0.16f),
                        col);
                    break;

                case VectorIconType.Restart:
                    // Circular arc + arrow head
                    VectorMeshBuilder.AddRingArc(vh, c, s * 0.48f, s * 0.76f, 45f, 325f, 18, col, col);
                    VectorMeshBuilder.AddTriangle(
                        vh,
                        c + new Vector2(s * 0.22f, s * 0.88f),
                        c + new Vector2(s * 0.86f, s * 0.56f),
                        c + new Vector2(s * 0.32f, s * 0.24f),
                        col);
                    break;

                case VectorIconType.Back:
                    float bt = Mathf.Max(2f, s * 0.22f);
                    VectorMeshBuilder.AddLine(vh, c + new Vector2(-s * 0.48f, 0f), c + new Vector2(s * 0.76f, 0f), bt, col);
                    VectorMeshBuilder.AddTriangle(
                        vh,
                        c + new Vector2(-s * 0.84f, 0f),
                        c + new Vector2(-s * 0.22f, s * 0.54f),
                        c + new Vector2(-s * 0.22f, -s * 0.54f),
                        col);
                    break;

                case VectorIconType.Volume:
                    VectorMeshBuilder.AddRect(vh, new Rect(c.x - s * 0.76f, c.y - s * 0.30f, s * 0.36f, s * 0.60f), col);
                    VectorMeshBuilder.AddQuad(
                        vh,
                        c + new Vector2(-s * 0.42f, -s * 0.30f),
                        c + new Vector2(-s * 0.42f, s * 0.30f),
                        c + new Vector2(s * 0.10f, s * 0.70f),
                        c + new Vector2(s * 0.10f, -s * 0.70f),
                        col);
                    VectorMeshBuilder.AddRingArc(vh, c + new Vector2(s * 0.10f, 0f), s * 0.30f, s * 0.44f, -42f, 42f, 10, col, col);
                    VectorMeshBuilder.AddRingArc(vh, c + new Vector2(s * 0.10f, 0f), s * 0.58f, s * 0.72f, -48f, 48f, 12, col, col);
                    break;

                case VectorIconType.ChevronRight:
                    float ct = Mathf.Max(2f, s * 0.22f);
                    VectorMeshBuilder.AddLine(vh, c + new Vector2(-s * 0.32f, s * 0.56f), c + new Vector2(s * 0.38f, 0f), ct, col);
                    VectorMeshBuilder.AddLine(vh, c + new Vector2(-s * 0.32f, -s * 0.56f), c + new Vector2(s * 0.38f, 0f), ct, col);
                    break;
            }
        }
    }

    public enum ArcadeButtonStyle
    {
        PrimaryPlay,
        SecondaryOutlined,
        Danger,
        CompactHud
    }

    /// <summary>
    /// Responsive flat-arcade button with unscaled-time hover lift, glow border, and tactile press compression.
    /// </summary>
    public class ArcadeButton : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler,
        IPointerDownHandler, IPointerUpHandler,
        ISelectHandler, IDeselectHandler
    {
        public UnityEngine.UI.Button Button { get; private set; }
        public ChamferedPanelGraphic Background { get; private set; }
        public UnityEngine.UI.Text Label { get; private set; }
        public VectorIconGraphic Icon { get; private set; }
        public RectTransform VisualContainer { get; private set; }

        private ArcadeButtonStyle _style;
        private bool _isHovered;
        private bool _isSelected;
        private bool _isPressed;
        private float _hoverBlend;
        private float _pressBlend;

        private Color _fillNormal;
        private Color _fillHover;
        private Color _fillPressed;
        private Color _borderNormal;
        private Color _borderHover;
        private Color _textNormal;
        private Color _textHover;
        private Vector2 _baseShadowOffset;

        public static ArcadeButton Create(
            Transform parent,
            string name,
            string labelText,
            ArcadeButtonStyle style,
            Vector2 size,
            VectorIconType? iconType,
            UnityEngine.Events.UnityAction onClick)
        {
            RectTransform root = MenuTheme.CreateRect(name, parent);
            root.sizeDelta = size;

            // Invisible hit target covering the full button bounds
            UnityEngine.UI.Image hitTarget = root.gameObject.AddComponent<UnityEngine.UI.Image>();
            hitTarget.color = new Color(1f, 1f, 1f, 0.001f);
            hitTarget.raycastTarget = true;

            UnityEngine.UI.Button btn = root.gameObject.AddComponent<UnityEngine.UI.Button>();
            btn.transition = UnityEngine.UI.Selectable.Transition.None;
            btn.targetGraphic = hitTarget;
            if (onClick != null)
            {
                btn.onClick.AddListener(() =>
                {
                    MenuTheme.EmitSoundCue("ui_click");
                    onClick.Invoke();
                });
            }

            ArcadeButton ab = root.gameObject.AddComponent<ArcadeButton>();
            ab.BuildVisuals(root, btn, labelText, style, size, iconType);
            return ab;
        }

        private void BuildVisuals(
            RectTransform root,
            UnityEngine.UI.Button btn,
            string labelText,
            ArcadeButtonStyle style,
            Vector2 size,
            VectorIconType? iconType)
        {
            Button = btn;
            _style = style;

            VisualContainer = MenuTheme.CreateStretchRect("Visual", root);

            GameObject bgObj = new GameObject("ChamferBG", typeof(RectTransform), typeof(CanvasRenderer));
            RectTransform bgRt = bgObj.GetComponent<RectTransform>();
            bgRt.SetParent(VisualContainer, false);
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;

            Background = bgObj.AddComponent<ChamferedPanelGraphic>();
            Background.raycastTarget = false;

            int fontSize;
            float iconSize;
            float leftPad;

            switch (style)
            {
                case ArcadeButtonStyle.PrimaryPlay:
                    _fillNormal = MenuTheme.Aqua;
                    _fillHover = MenuTheme.AquaHover;
                    _fillPressed = MenuTheme.AquaPressed;
                    _borderNormal = MenuTheme.AquaPale;
                    _borderHover = Color.white;
                    _textNormal = MenuTheme.TextDarkInk;
                    _textHover = MenuTheme.TextDarkInk;
                    _baseShadowOffset = new Vector2(8f, -8f);

                    Background.SetChamfer(6f, 22f, 6f, 22f);
                    Background.borderThickness = 2f;
                    Background.drawShadow = true;
                    Background.shadowOffset = _baseShadowOffset;
                    Background.shadowColor = MenuTheme.HardShadow;
                    Background.drawTopAccent = true;
                    Background.topAccentHeight = 3f;
                    Background.topAccentColor = MenuTheme.WithAlpha(Color.white, 0.55f);

                    fontSize = 30;
                    iconSize = 26f;
                    leftPad = 30f;
                    break;

                case ArcadeButtonStyle.Danger:
                    _fillNormal = MenuTheme.DangerNormal;
                    _fillHover = MenuTheme.DangerHover;
                    _fillPressed = MenuTheme.DangerPressed;
                    _borderNormal = MenuTheme.WithAlpha(Color.white, 0.25f);
                    _borderHover = Color.white;
                    _textNormal = MenuTheme.TextPrimary;
                    _textHover = Color.white;
                    _baseShadowOffset = new Vector2(6f, -6f);

                    Background.SetChamfer(5f, 14f, 5f, 14f);
                    Background.borderThickness = 2f;
                    Background.drawShadow = true;
                    Background.shadowOffset = _baseShadowOffset;
                    Background.shadowColor = MenuTheme.HardShadow;

                    fontSize = 22;
                    iconSize = 18f;
                    leftPad = 22f;
                    break;

                case ArcadeButtonStyle.CompactHud:
                    _fillNormal = new Color(0.055f, 0.095f, 0.195f, 0.82f);
                    _fillHover = new Color(0.095f, 0.165f, 0.320f, 0.96f);
                    _fillPressed = new Color(0.045f, 0.078f, 0.160f, 0.98f);
                    _borderNormal = MenuTheme.WithAlpha(MenuTheme.Aqua, 0.50f);
                    _borderHover = MenuTheme.Aqua;
                    _textNormal = MenuTheme.TextPrimary;
                    _textHover = MenuTheme.AquaPale;
                    _baseShadowOffset = new Vector2(4f, -4f);

                    Background.SetChamfer(5f, 12f, 5f, 12f);
                    Background.borderThickness = 2f;
                    Background.drawShadow = true;
                    Background.shadowOffset = _baseShadowOffset;
                    Background.shadowColor = MenuTheme.HardShadow;

                    fontSize = 16;
                    iconSize = 16f;
                    leftPad = 14f;
                    break;

                default: // SecondaryOutlined
                    _fillNormal = MenuTheme.SecBtnNormal;
                    _fillHover = MenuTheme.SecBtnHover;
                    _fillPressed = MenuTheme.SecBtnPressed;
                    _borderNormal = MenuTheme.PanelBorder;
                    _borderHover = MenuTheme.Aqua;
                    _textNormal = MenuTheme.TextPrimary;
                    _textHover = MenuTheme.AquaPale;
                    _baseShadowOffset = new Vector2(5f, -5f);

                    Background.SetChamfer(4f, 14f, 4f, 14f);
                    Background.borderThickness = 2f;
                    Background.drawShadow = true;
                    Background.shadowOffset = _baseShadowOffset;
                    Background.shadowColor = MenuTheme.HardShadow;
                    Background.drawLeftAccent = true;
                    Background.leftAccentWidth = 4f;
                    Background.leftAccentColor = MenuTheme.WithAlpha(MenuTheme.Aqua, 0.45f);

                    fontSize = 21;
                    iconSize = 18f;
                    leftPad = 22f;
                    break;
            }

            if (iconType.HasValue)
            {
                RectTransform iconRt = MenuTheme.CreateRect("Icon", VisualContainer);
                iconRt.anchorMin = new Vector2(0f, 0.5f);
                iconRt.anchorMax = new Vector2(0f, 0.5f);
                iconRt.pivot = new Vector2(0f, 0.5f);
                iconRt.anchoredPosition = new Vector2(leftPad, 0f);
                iconRt.sizeDelta = new Vector2(iconSize, iconSize);
                Icon = iconRt.gameObject.AddComponent<VectorIconGraphic>();
                Icon.SetIcon(iconType.Value, _textNormal);
            }

            bool centerText = !iconType.HasValue && (style == ArcadeButtonStyle.Danger || size.x <= 240f);
            Label = MenuTheme.CreateText(
                "Label",
                VisualContainer,
                labelText,
                fontSize,
                _textNormal,
                centerText ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft,
                FontStyle.Bold);

            RectTransform labelRt = Label.rectTransform;
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            if (centerText)
            {
                labelRt.offsetMin = new Vector2(12f, 0f);
                labelRt.offsetMax = new Vector2(-12f, 0f);
            }
            else
            {
                float textLeft = iconType.HasValue ? leftPad + iconSize + (style == ArcadeButtonStyle.PrimaryPlay ? 18f : 14f) : leftPad;
                labelRt.offsetMin = new Vector2(textLeft, 0f);
                labelRt.offsetMax = new Vector2(-16f, 0f);
            }

            if (style == ArcadeButtonStyle.PrimaryPlay)
            {
                // Subtle dynamic chevron on right side of PLAY button
                RectTransform chevRt = MenuTheme.CreateRect("Chevron", VisualContainer);
                chevRt.anchorMin = new Vector2(1f, 0.5f);
                chevRt.anchorMax = new Vector2(1f, 0.5f);
                chevRt.pivot = new Vector2(1f, 0.5f);
                chevRt.anchoredPosition = new Vector2(-24f, 0f);
                chevRt.sizeDelta = new Vector2(18f, 18f);
                VectorIconGraphic chev = chevRt.gameObject.AddComponent<VectorIconGraphic>();
                chev.SetIcon(VectorIconType.ChevronRight, MenuTheme.WithAlpha(MenuTheme.TextDarkInk, 0.65f));
            }

            ApplyVisualState(true);
        }

        private void OnDisable()
        {
            _isHovered = false;
            _isSelected = false;
            _isPressed = false;
            _hoverBlend = 0f;
            _pressBlend = 0f;
            ApplyVisualState(true);
        }

        private void Update()
        {
            float targetHover = (_isHovered || _isSelected) ? 1f : 0f;
            float targetPress = _isPressed ? 1f : 0f;

            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            float nextHover = Mathf.MoveTowards(_hoverBlend, targetHover, dt * 10f);
            float nextPress = Mathf.MoveTowards(_pressBlend, targetPress, dt * 16f);

            if (!Mathf.Approximately(nextHover, _hoverBlend) || !Mathf.Approximately(nextPress, _pressBlend))
            {
                _hoverBlend = nextHover;
                _pressBlend = nextPress;
                ApplyVisualState(false);
            }
        }

        private void ApplyVisualState(bool force)
        {
            if (Background == null) return;

            Color fill = Color.Lerp(_fillNormal, _fillHover, _hoverBlend);
            fill = Color.Lerp(fill, _fillPressed, _pressBlend);

            Color border = Color.Lerp(_borderNormal, _borderHover, _hoverBlend);
            Color fg = Color.Lerp(_textNormal, _textHover, _hoverBlend);

            Background.fillColor = fill;
            Background.borderColor = border;

            if (_style == ArcadeButtonStyle.SecondaryOutlined)
            {
                Background.leftAccentColor = Color.Lerp(
                    MenuTheme.WithAlpha(MenuTheme.Aqua, 0.45f),
                    MenuTheme.Orange,
                    _hoverBlend);
            }

            float nudgeX = _style == ArcadeButtonStyle.CompactHud ? 0f : Mathf.Lerp(0f, 6f, _hoverBlend) - _pressBlend * 2f;
            float nudgeY = Mathf.Lerp(0f, 2f, _hoverBlend) - _pressBlend * 4f;
            VisualContainer.anchoredPosition = new Vector2(nudgeX, nudgeY);

            float shadowScale = Mathf.Lerp(1f, 1.18f, _hoverBlend) * Mathf.Lerp(1f, 0.35f, _pressBlend);
            Background.shadowOffset = _baseShadowOffset * shadowScale;
            Background.Refresh();

            if (Label != null) Label.color = fg;
            if (Icon != null) Icon.color = fg;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _isHovered = true;
            MenuTheme.EmitSoundCue("ui_hover");
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isHovered = false;
            _isPressed = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
                _isPressed = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _isPressed = false;
        }

        public void OnSelect(BaseEventData eventData)
        {
            _isSelected = true;
        }

        public void OnDeselect(BaseEventData eventData)
        {
            _isSelected = false;
        }
    }
}
