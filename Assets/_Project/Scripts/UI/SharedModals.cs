using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// Base pop-in animation helper for chamfered modal dialogs (uses unscaledDeltaTime so it works while paused).
    /// </summary>
    public class ModalCardAnimator : MonoBehaviour
    {
        private CanvasGroup _group;
        private RectTransform _card;
        private float _progress;

        public void Initialize(CanvasGroup group, RectTransform card)
        {
            _group = group;
            _card = card;
        }

        private void OnEnable()
        {
            _progress = 0f;
            Apply(0f);
        }

        private void Update()
        {
            if (_progress >= 1f) return;
            _progress = Mathf.MoveTowards(_progress, 1f, Mathf.Min(Time.unscaledDeltaTime, 0.05f) * 8.5f);
            Apply(_progress);
        }

        private void Apply(float t)
        {
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            if (_group != null)
                _group.alpha = eased;
            if (_card != null)
            {
                float s = Mathf.Lerp(0.94f, 1f, eased);
                _card.localScale = new Vector3(s, s, 1f);
            }
        }
    }

    /// <summary>
    /// Shared Settings modal used in both Main Menu and Pause Menu.
    /// Persists Master Volume, Fullscreen, VSync, and Screen Shake via GameSettings.
    /// </summary>
    public class SettingsModalView
    {
        public GameObject Root { get; }
        public UnityEngine.UI.Selectable DefaultSelectable { get; }

        private readonly UnityEngine.UI.Slider _volumeSlider;
        private readonly UnityEngine.UI.Text _volumeValueText;
        private readonly ChamferedPanelGraphic _volumeFillGraphic;

        private readonly ToggleRow _fullscreenRow;
        private readonly ToggleRow _vsyncRow;
        private readonly ToggleRow _shakeRow;

        private bool _suppressCallbacks;

        public SettingsModalView(Transform parent, Action onClose, Action onResetSave = null)
        {
            // Main Menu passes onResetSave to expose a SAVE DATA row; the in-run Pause menu omits it.
            bool hasSaveRow = onResetSave != null;
            RectTransform overlay = CreateModalOverlay("SettingsModal", parent, new Vector2(680f, hasSaveRow ? 650f : 560f), MenuTheme.Aqua, out RectTransform card);
            Root = overlay.gameObject;

            // Header
            CreateModalHeader(card, "SETTINGS", "AUDIO & DISPLAY PREFERENCES", MenuTheme.Aqua);

            // Content rows container
            RectTransform content = MenuTheme.CreateRect("Content", card);
            content.anchorMin = new Vector2(0f, 0f);
            content.anchorMax = new Vector2(1f, 1f);
            content.offsetMin = new Vector2(44f, 112f);
            content.offsetMax = new Vector2(-44f, -124f);

            // Row 1: Master Volume Slider
            RectTransform volRow = CreateSettingRowRect("VolumeRow", content, 0f, 84f);
            MenuTheme.CreateText("Label", volRow, "MASTER VOLUME", 20, MenuTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold)
                .rectTransform.SetAnchors(new Vector2(0f, 0.5f), new Vector2(0.45f, 1f));

            _volumeValueText = MenuTheme.CreateText("Value", volRow, "85%", 20, MenuTheme.Aqua, TextAnchor.MiddleRight, FontStyle.Bold);
            _volumeValueText.rectTransform.SetAnchors(new Vector2(0.75f, 0.5f), new Vector2(1f, 1f));

            CreateVectorSlider(volRow, out _volumeSlider, out _volumeFillGraphic);
            _volumeSlider.onValueChanged.AddListener(val =>
            {
                if (_suppressCallbacks) return;
                GameSettings.MasterVolume = val;
                UpdateVolumeDisplay(val);
            });

            // Row 2: Fullscreen
            _fullscreenRow = CreateToggleRow("FullscreenRow", content, 96f, "FULLSCREEN", "Borderless fullscreen window",
                () => GameSettings.Fullscreen = !GameSettings.Fullscreen);

            // Row 3: VSync
            _vsyncRow = CreateToggleRow("VSyncRow", content, 174f, "V-SYNC", "Sync frame rate with monitor refresh",
                () => GameSettings.VSync = !GameSettings.VSync);

            // Row 4: Screen Shake
            _shakeRow = CreateToggleRow("ShakeRow", content, 252f, "SCREEN SHAKE", "Camera shake impulse on blade hits",
                () => GameSettings.ScreenShake = !GameSettings.ScreenShake);

            // Row 5 (Main Menu only): destructive save reset, always routed through an explicit confirmation modal
            if (hasSaveRow)
                CreateSaveDataRow(content, 330f, onResetSave);

            // Footer buttons
            ArcadeButton resetBtn = ArcadeButton.Create(card, "ResetDefaultsButton", "RESET DEFAULTS",
                ArcadeButtonStyle.SecondaryOutlined, new Vector2(288f, 52f), VectorIconType.Restart,
                () =>
                {
                    GameSettings.ResetToDefaults();
                    RefreshFromSettings();
                });
            RectTransform resetRt = resetBtn.GetComponent<RectTransform>();
            resetRt.anchorMin = new Vector2(0f, 0f);
            resetRt.anchorMax = new Vector2(0f, 0f);
            resetRt.pivot = new Vector2(0f, 0f);
            resetRt.anchoredPosition = new Vector2(44f, 34f);

            ArcadeButton backBtn = ArcadeButton.Create(card, "BackButton", "BACK",
                ArcadeButtonStyle.PrimaryPlay, new Vector2(204f, 54f), VectorIconType.Back,
                () => onClose?.Invoke());
            RectTransform backRt = backBtn.GetComponent<RectTransform>();
            backRt.anchorMin = new Vector2(1f, 0f);
            backRt.anchorMax = new Vector2(1f, 0f);
            backRt.pivot = new Vector2(1f, 0f);
            backRt.anchoredPosition = new Vector2(-44f, 33f);

            DefaultSelectable = backBtn.Button;
            RefreshFromSettings();
            Root.SetActive(false);
        }

        private static void CreateSaveDataRow(Transform parent, float topOffset, Action onResetSave)
        {
            RectTransform rowRt = CreateSettingRowRect("SaveDataRow", parent, topOffset, 64f);

            ChamferedPanelGraphic bg = rowRt.gameObject.AddComponent<ChamferedPanelGraphic>();
            bg.SetChamfer(4f, 10f, 4f, 10f);
            bg.fillColor = new Color(0.055f, 0.092f, 0.190f, 0.65f);
            bg.borderColor = MenuTheme.WithAlpha(MenuTheme.Coral, 0.55f);
            bg.borderThickness = 1.25f;
            bg.drawShadow = false;
            bg.raycastTarget = false;

            UnityEngine.UI.Text titleTxt = MenuTheme.CreateText("Title", rowRt, "SAVE DATA", 19, MenuTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            titleTxt.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            titleTxt.rectTransform.anchorMax = new Vector2(0.6f, 1f);
            titleTxt.rectTransform.offsetMin = new Vector2(18f, -2f);
            titleTxt.rectTransform.offsetMax = new Vector2(0f, -6f);

            UnityEngine.UI.Text subTxt = MenuTheme.CreateText("Subtitle", rowRt, "Erase points, unlocks and upgrades", 14, MenuTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Normal);
            subTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
            subTxt.rectTransform.anchorMax = new Vector2(0.6f, 0.5f);
            subTxt.rectTransform.offsetMin = new Vector2(18f, 6f);
            subTxt.rectTransform.offsetMax = new Vector2(0f, 2f);

            ArcadeButton resetBtn = ArcadeButton.Create(rowRt, "ResetSaveButton", "RESET SAVE",
                ArcadeButtonStyle.Danger, new Vector2(160f, 40f), null, () => onResetSave?.Invoke());
            RectTransform btnRt = resetBtn.GetComponent<RectTransform>();
            btnRt.anchorMin = new Vector2(1f, 0.5f);
            btnRt.anchorMax = new Vector2(1f, 0.5f);
            btnRt.pivot = new Vector2(1f, 0.5f);
            btnRt.anchoredPosition = new Vector2(-16f, 0f);
        }

        public void Show()
        {
            RefreshFromSettings();
            Root.SetActive(true);
            if (EventSystem.current != null && DefaultSelectable != null)
                EventSystem.current.SetSelectedGameObject(DefaultSelectable.gameObject);
        }

        public void Hide()
        {
            Root.SetActive(false);
        }

        public void RefreshFromSettings()
        {
            _suppressCallbacks = true;
            float vol = GameSettings.MasterVolume;
            _volumeSlider.SetValueWithoutNotify(vol);
            UpdateVolumeDisplay(vol);
            _fullscreenRow.SetState(GameSettings.Fullscreen);
            _vsyncRow.SetState(GameSettings.VSync);
            _shakeRow.SetState(GameSettings.ScreenShake);
            _suppressCallbacks = false;
        }

        private void UpdateVolumeDisplay(float val)
        {
            _volumeValueText.text = $"{Mathf.RoundToInt(val * 100f)}%";
            if (_volumeFillGraphic != null)
                _volumeFillGraphic.Refresh();
        }

        private static RectTransform CreateSettingRowRect(string name, Transform parent, float topOffset, float height)
        {
            RectTransform rt = MenuTheme.CreateRect(name, parent);
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -topOffset);
            rt.sizeDelta = new Vector2(0f, height);
            return rt;
        }

        private static void CreateVectorSlider(
            RectTransform row,
            out UnityEngine.UI.Slider slider,
            out ChamferedPanelGraphic fillGraphic)
        {
            RectTransform sliderRt = MenuTheme.CreateRect("VolumeSlider", row);
            sliderRt.anchorMin = new Vector2(0f, 0f);
            sliderRt.anchorMax = new Vector2(1f, 0f);
            sliderRt.pivot = new Vector2(0.5f, 0f);
            sliderRt.anchoredPosition = new Vector2(0f, 6f);
            sliderRt.sizeDelta = new Vector2(0f, 34f);

            slider = sliderRt.gameObject.AddComponent<UnityEngine.UI.Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.wholeNumbers = false;
            slider.transition = UnityEngine.UI.Selectable.Transition.None;

            // Full-height hit target so dragging anywhere along the slider row feels effortless
            UnityEngine.UI.Image sliderHit = sliderRt.gameObject.AddComponent<UnityEngine.UI.Image>();
            sliderHit.color = new Color(1f, 1f, 1f, 0.001f);
            sliderHit.raycastTarget = true;

            // Track background
            RectTransform trackRt = MenuTheme.CreateRect("Track", sliderRt);
            trackRt.anchorMin = new Vector2(0f, 0.5f);
            trackRt.anchorMax = new Vector2(1f, 0.5f);
            trackRt.sizeDelta = new Vector2(0f, 12f);
            ChamferedPanelGraphic trackBg = trackRt.gameObject.AddComponent<ChamferedPanelGraphic>();
            trackBg.SetUniformChamfer(3f);
            trackBg.fillColor = MenuTheme.NavyDeep;
            trackBg.borderColor = MenuTheme.PanelBorder;
            trackBg.borderThickness = 1.5f;
            trackBg.drawShadow = false;
            trackBg.raycastTarget = true;

            // Fill area
            RectTransform fillArea = MenuTheme.CreateStretchRect("FillArea", sliderRt, 0f, 11f, 0f, 11f);
            RectTransform fillRt = MenuTheme.CreateStretchRect("Fill", fillArea);
            fillGraphic = fillRt.gameObject.AddComponent<ChamferedPanelGraphic>();
            fillGraphic.SetUniformChamfer(3f);
            fillGraphic.fillColor = MenuTheme.Aqua;
            fillGraphic.borderThickness = 0f;
            fillGraphic.drawShadow = false;
            fillGraphic.raycastTarget = false;

            // Handle slide area
            RectTransform handleArea = MenuTheme.CreateStretchRect("HandleSlideArea", sliderRt, 12f, 0f, 12f, 0f);
            RectTransform handleRt = MenuTheme.CreateRect("Handle", handleArea);
            handleRt.anchorMin = new Vector2(0.5f, 0.5f);
            handleRt.anchorMax = new Vector2(0.5f, 0.5f);
            handleRt.anchoredPosition = Vector2.zero;
            handleRt.sizeDelta = new Vector2(22f, 28f);
            ChamferedPanelGraphic handleBg = handleRt.gameObject.AddComponent<ChamferedPanelGraphic>();
            handleBg.SetUniformChamfer(5f);
            handleBg.fillColor = MenuTheme.TextPrimary;
            handleBg.borderColor = MenuTheme.Aqua;
            handleBg.borderThickness = 2.5f;
            handleBg.drawShadow = true;
            handleBg.shadowOffset = new Vector2(3f, -3f);
            handleBg.raycastTarget = true;

            slider.fillRect = fillRt;
            slider.handleRect = handleRt;
            slider.targetGraphic = handleBg;
        }

        private ToggleRow CreateToggleRow(string name, Transform parent, float topOffset, string title, string subtitle, Action onToggle)
        {
            RectTransform rowRt = CreateSettingRowRect(name, parent, topOffset, 64f);

            // Subtle row card backing
            ChamferedPanelGraphic bg = rowRt.gameObject.AddComponent<ChamferedPanelGraphic>();
            bg.SetChamfer(4f, 10f, 4f, 10f);
            bg.fillColor = new Color(0.055f, 0.092f, 0.190f, 0.65f);
            bg.borderColor = MenuTheme.WithAlpha(MenuTheme.PanelBorder, 0.55f);
            bg.borderThickness = 1.25f;
            bg.drawShadow = false;
            bg.raycastTarget = false;

            UnityEngine.UI.Text titleTxt = MenuTheme.CreateText("Title", rowRt, title, 19, MenuTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            titleTxt.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            titleTxt.rectTransform.anchorMax = new Vector2(0.72f, 1f);
            titleTxt.rectTransform.offsetMin = new Vector2(18f, -2f);
            titleTxt.rectTransform.offsetMax = new Vector2(0f, -6f);

            UnityEngine.UI.Text subTxt = MenuTheme.CreateText("Subtitle", rowRt, subtitle, 14, MenuTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Normal);
            subTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
            subTxt.rectTransform.anchorMax = new Vector2(0.72f, 0.5f);
            subTxt.rectTransform.offsetMin = new Vector2(18f, 6f);
            subTxt.rectTransform.offsetMax = new Vector2(0f, 2f);

            // Clickable ON/OFF pill switch on right
            RectTransform pillRt = MenuTheme.CreateRect("TogglePill", rowRt);
            pillRt.anchorMin = new Vector2(1f, 0.5f);
            pillRt.anchorMax = new Vector2(1f, 0.5f);
            pillRt.pivot = new Vector2(1f, 0.5f);
            pillRt.anchoredPosition = new Vector2(-16f, 0f);
            pillRt.sizeDelta = new Vector2(116f, 38f);

            ChamferedPanelGraphic pillBg = pillRt.gameObject.AddComponent<ChamferedPanelGraphic>();
            pillBg.SetChamfer(4f, 10f, 4f, 10f);
            pillBg.borderThickness = 2f;
            pillBg.drawShadow = false;
            pillBg.raycastTarget = true;

            UnityEngine.UI.Button pillBtn = pillRt.gameObject.AddComponent<UnityEngine.UI.Button>();
            pillBtn.transition = UnityEngine.UI.Selectable.Transition.None;
            pillBtn.targetGraphic = pillBg;

            UnityEngine.UI.Text pillTxt = MenuTheme.CreateText("StateLabel", pillRt, "ON", 17, MenuTheme.TextDarkInk, TextAnchor.MiddleCenter, FontStyle.Bold);
            pillTxt.rectTransform.anchorMin = Vector2.zero;
            pillTxt.rectTransform.anchorMax = Vector2.one;
            pillTxt.rectTransform.offsetMin = Vector2.zero;
            pillTxt.rectTransform.offsetMax = Vector2.zero;

            ToggleRow tr = new ToggleRow(pillBg, pillTxt);
            pillBtn.onClick.AddListener(() =>
            {
                MenuTheme.EmitSoundCue("ui_toggle");
                onToggle?.Invoke();
                RefreshFromSettings();
            });

            return tr;
        }

        private sealed class ToggleRow
        {
            private readonly ChamferedPanelGraphic _bg;
            private readonly UnityEngine.UI.Text _txt;

            public ToggleRow(ChamferedPanelGraphic bg, UnityEngine.UI.Text txt)
            {
                _bg = bg;
                _txt = txt;
            }

            public void SetState(bool enabled)
            {
                _txt.text = enabled ? "ON" : "OFF";
                _txt.color = enabled ? MenuTheme.TextDarkInk : MenuTheme.TextSecondary;
                _bg.fillColor = enabled ? MenuTheme.Aqua : MenuTheme.NavyDeep;
                _bg.borderColor = enabled ? MenuTheme.AquaPale : MenuTheme.PanelBorder;
                _bg.Refresh();
            }
        }

        internal static RectTransform CreateModalOverlay(
            string name,
            Transform parent,
            Vector2 cardSize,
            Color topAccentColor,
            out RectTransform cardRt)
        {
            RectTransform overlay = MenuTheme.CreateStretchRect(name, parent);

            // Dimmed backdrop absorbing clicks behind modal
            UnityEngine.UI.Image dim = overlay.gameObject.AddComponent<UnityEngine.UI.Image>();
            dim.color = MenuTheme.DimBackdrop;
            dim.raycastTarget = true;

            CanvasGroup cg = overlay.gameObject.AddComponent<CanvasGroup>();

            cardRt = MenuTheme.CreateRect("Card", overlay);
            cardRt.anchorMin = new Vector2(0.5f, 0.5f);
            cardRt.anchorMax = new Vector2(0.5f, 0.5f);
            cardRt.pivot = new Vector2(0.5f, 0.5f);
            cardRt.sizeDelta = cardSize;

            ChamferedPanelGraphic cardBg = cardRt.gameObject.AddComponent<ChamferedPanelGraphic>();
            cardBg.SetChamfer(8f, 22f, 8f, 22f);
            cardBg.fillColor = MenuTheme.PanelFill;
            cardBg.borderColor = MenuTheme.PanelBorder;
            cardBg.borderThickness = 2f;
            cardBg.drawShadow = true;
            cardBg.shadowOffset = new Vector2(12f, -12f);
            cardBg.drawTopAccent = true;
            cardBg.topAccentHeight = 5f;
            cardBg.topAccentColor = topAccentColor;
            cardBg.raycastTarget = true;

            ModalCardAnimator anim = overlay.gameObject.AddComponent<ModalCardAnimator>();
            anim.Initialize(cg, cardRt);
            return overlay;
        }

        internal static void CreateModalHeader(RectTransform card, string title, string subtitle, Color accentColor)
        {
            UnityEngine.UI.Text titleTxt = MenuTheme.CreateText("Title", card, title, 34, MenuTheme.TextPrimary, TextAnchor.UpperLeft, FontStyle.Bold);
            titleTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            titleTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            titleTxt.rectTransform.pivot = new Vector2(0.5f, 1f);
            titleTxt.rectTransform.anchoredPosition = new Vector2(0f, -32f);
            titleTxt.rectTransform.sizeDelta = new Vector2(-88f, 44f);

            UnityEngine.UI.Text subTxt = MenuTheme.CreateText("Subtitle", card, subtitle, 14, MenuTheme.TextSecondary, TextAnchor.UpperLeft, FontStyle.Bold);
            subTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            subTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            subTxt.rectTransform.pivot = new Vector2(0.5f, 1f);
            subTxt.rectTransform.anchoredPosition = new Vector2(0f, -74f);
            subTxt.rectTransform.sizeDelta = new Vector2(-88f, 24f);

            // Crisp divider rule
            RectTransform rule = MenuTheme.CreateRect("Divider", card);
            rule.anchorMin = new Vector2(0f, 1f);
            rule.anchorMax = new Vector2(1f, 1f);
            rule.pivot = new Vector2(0.5f, 1f);
            rule.anchoredPosition = new Vector2(0f, -104f);
            rule.sizeDelta = new Vector2(-88f, 2f);
            UnityEngine.UI.Image ruleImg = rule.gameObject.AddComponent<UnityEngine.UI.Image>();
            ruleImg.color = MenuTheme.WithAlpha(accentColor, 0.35f);
            ruleImg.raycastTarget = false;
        }
    }

    /// <summary>
    /// Credits modal featuring exact Vietnamese team credits.
    /// </summary>
    public class CreditsModalView
    {
        public GameObject Root { get; }
        public UnityEngine.UI.Selectable DefaultSelectable { get; }

        public CreditsModalView(Transform parent, Action onClose)
        {
            RectTransform overlay = SettingsModalView.CreateModalOverlay("CreditsModal", parent, new Vector2(640f, 470f), MenuTheme.Orange, out RectTransform card);
            Root = overlay.gameObject;

            SettingsModalView.CreateModalHeader(card, "CREDITS", "SHAPE 'N' SLASH — DEVELOPMENT TEAM", MenuTheme.Orange);

            RectTransform content = MenuTheme.CreateRect("Content", card);
            content.anchorMin = Vector2.zero;
            content.anchorMax = Vector2.one;
            content.offsetMin = new Vector2(44f, 108f);
            content.offsetMax = new Vector2(-44f, -124f);

            CreateAuthorCard(content, 0f,   "Tr\u1EA7n Trung Hi\u1EBFu",       "GAME DESIGN & ENGINEERING", MenuTheme.Aqua,   0);
            CreateAuthorCard(content, 102f, "Nghi\u00EAm L\u00EA Duy Anh",      "GAME DESIGN & ENGINEERING", MenuTheme.Orange, 3);

            UnityEngine.UI.Text footerNote = MenuTheme.CreateText(
                "EngineNote",
                content,
                "Built with Unity 6.6  |  Arcade Slingshot Combat MVP",
                15,
                MenuTheme.TextMuted,
                TextAnchor.MiddleLeft,
                FontStyle.Normal);
            footerNote.rectTransform.anchorMin = new Vector2(0f, 0f);
            footerNote.rectTransform.anchorMax = new Vector2(1f, 0f);
            footerNote.rectTransform.pivot = new Vector2(0.5f, 0f);
            footerNote.rectTransform.anchoredPosition = new Vector2(0f, 4f);
            footerNote.rectTransform.sizeDelta = new Vector2(0f, 28f);

            ArcadeButton backBtn = ArcadeButton.Create(card, "BackButton", "BACK",
                ArcadeButtonStyle.PrimaryPlay, new Vector2(204f, 54f), VectorIconType.Back,
                () => onClose?.Invoke());
            RectTransform backRt = backBtn.GetComponent<RectTransform>();
            backRt.anchorMin = new Vector2(1f, 0f);
            backRt.anchorMax = new Vector2(1f, 0f);
            backRt.pivot = new Vector2(1f, 0f);
            backRt.anchoredPosition = new Vector2(-44f, 32f);

            DefaultSelectable = backBtn.Button;
            Root.SetActive(false);
        }

        public void Show()
        {
            Root.SetActive(true);
            if (EventSystem.current != null && DefaultSelectable != null)
                EventSystem.current.SetSelectedGameObject(DefaultSelectable.gameObject);
        }

        public void Hide()
        {
            Root.SetActive(false);
        }

        private static void CreateAuthorCard(Transform parent, float topOffset, string authorName, string role, Color accent, int shapeSides)
        {
            RectTransform card = MenuTheme.CreateRect("AuthorCard", parent);
            card.anchorMin = new Vector2(0f, 1f);
            card.anchorMax = new Vector2(1f, 1f);
            card.pivot = new Vector2(0.5f, 1f);
            card.anchoredPosition = new Vector2(0f, -topOffset);
            card.sizeDelta = new Vector2(0f, 84f);

            ChamferedPanelGraphic bg = card.gameObject.AddComponent<ChamferedPanelGraphic>();
            bg.SetChamfer(5f, 14f, 5f, 14f);
            bg.fillColor = MenuTheme.PanelCardFill;
            bg.borderColor = MenuTheme.PanelBorder;
            bg.borderThickness = 1.5f;
            bg.drawShadow = false;
            bg.drawLeftAccent = true;
            bg.leftAccentWidth = 5f;
            bg.leftAccentColor = accent;
            bg.raycastTarget = false;

            // Geometric emblem matching the game's shapes (orb or triangle)
            RectTransform badgeRt = MenuTheme.CreateRect("Emblem", card);
            badgeRt.anchorMin = new Vector2(0f, 0.5f);
            badgeRt.anchorMax = new Vector2(0f, 0.5f);
            badgeRt.pivot = new Vector2(0f, 0.5f);
            badgeRt.anchoredPosition = new Vector2(24f, 0f);
            badgeRt.sizeDelta = new Vector2(36f, 36f);
            CreditEmblemGraphic emblem = badgeRt.gameObject.AddComponent<CreditEmblemGraphic>();
            emblem.sides = shapeSides;
            emblem.color = accent;
            emblem.raycastTarget = false;

            UnityEngine.UI.Text nameTxt = MenuTheme.CreateText("Name", card, authorName, 26, MenuTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold, vietnameseSafe: true);
            nameTxt.rectTransform.anchorMin = new Vector2(0f, 0.44f);
            nameTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            nameTxt.rectTransform.offsetMin = new Vector2(76f, 0f);
            nameTxt.rectTransform.offsetMax = new Vector2(-20f, -8f);

            UnityEngine.UI.Text roleTxt = MenuTheme.CreateText("Role", card, role, 14, MenuTheme.TextSecondary, TextAnchor.MiddleLeft, FontStyle.Bold);
            roleTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
            roleTxt.rectTransform.anchorMax = new Vector2(1f, 0.48f);
            roleTxt.rectTransform.offsetMin = new Vector2(76f, 8f);
            roleTxt.rectTransform.offsetMax = new Vector2(-20f, 0f);
        }

        private sealed class CreditEmblemGraphic : MaskableGraphic
        {
            public int sides;

            protected override void OnPopulateMesh(VertexHelper vh)
            {
                vh.Clear();
                Rect r = GetPixelAdjustedRect();
                float rad = Mathf.Min(r.width, r.height) * 0.46f;
                if (sides < 3)
                    VectorMeshBuilder.AddCircle(vh, r.center, rad, 20, color);
                else
                    VectorMeshBuilder.AddRegularPolygon(vh, r.center, rad, sides, 90f, color);
            }
        }
    }

    /// <summary>
    /// Clean quit confirmation dialog supporting both standalone quit and Unity Editor Exit Play Mode.
    /// </summary>
    public class QuitConfirmModalView
    {
        public GameObject Root { get; }
        public UnityEngine.UI.Selectable DefaultSelectable { get; }

        public QuitConfirmModalView(Transform parent, Action onCancel, Action onConfirmQuit)
        {
            RectTransform overlay = SettingsModalView.CreateModalOverlay("QuitConfirmModal", parent, new Vector2(540f, 290f), MenuTheme.Coral, out RectTransform card);
            Root = overlay.gameObject;

            SettingsModalView.CreateModalHeader(card, "QUIT GAME?", "EXIT SHAPE 'N' SLASH", MenuTheme.Coral);

            UnityEngine.UI.Text body = MenuTheme.CreateText(
                "Prompt",
                card,
                "Are you sure you want to exit to desktop?",
                20,
                MenuTheme.TextSecondary,
                TextAnchor.MiddleLeft,
                FontStyle.Normal);
            body.rectTransform.anchorMin = new Vector2(0f, 0f);
            body.rectTransform.anchorMax = new Vector2(1f, 1f);
            body.rectTransform.offsetMin = new Vector2(44f, 108f);
            body.rectTransform.offsetMax = new Vector2(-44f, -118f);

            ArcadeButton cancelBtn = ArcadeButton.Create(card, "CancelButton", "CANCEL",
                ArcadeButtonStyle.SecondaryOutlined, new Vector2(200f, 54f), null,
                () => onCancel?.Invoke());
            RectTransform cancelRt = cancelBtn.GetComponent<RectTransform>();
            cancelRt.anchorMin = new Vector2(0f, 0f);
            cancelRt.anchorMax = new Vector2(0f, 0f);
            cancelRt.pivot = new Vector2(0f, 0f);
            cancelRt.anchoredPosition = new Vector2(44f, 34f);

            ArcadeButton quitBtn = ArcadeButton.Create(card, "ConfirmQuitButton", "QUIT",
                ArcadeButtonStyle.Danger, new Vector2(200f, 54f), VectorIconType.Quit,
                () => onConfirmQuit?.Invoke());
            RectTransform quitRt = quitBtn.GetComponent<RectTransform>();
            quitRt.anchorMin = new Vector2(1f, 0f);
            quitRt.anchorMax = new Vector2(1f, 0f);
            quitRt.pivot = new Vector2(1f, 0f);
            quitRt.anchoredPosition = new Vector2(-44f, 34f);

            DefaultSelectable = cancelBtn.Button;
            Root.SetActive(false);
        }

        public void Show()
        {
            Root.SetActive(true);
            if (EventSystem.current != null && DefaultSelectable != null)
                EventSystem.current.SetSelectedGameObject(DefaultSelectable.gameObject);
        }

        public void Hide()
        {
            Root.SetActive(false);
        }

        public static void ExecuteQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    internal static class RectTransformAnchorExtensions
    {
        public static void SetAnchors(this RectTransform rt, Vector2 min, Vector2 max)
        {
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
