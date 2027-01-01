using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ShapeNSlash.Progression;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// Displays the pause-on-level-up overlay with 3 clickable upgrade cards and a Reroll button.
    /// Styled for high readability on the project's clean white theme.
    /// </summary>
    public class LevelUpUI : MonoBehaviour
    {
        [SerializeField] private UpgradeManager upgradeManager;

        private GameObject _overlayPanel;
        private RectTransform _cardsContainer;
        private Button _rerollButton;
        private TextMeshProUGUI _rerollText;
        private readonly List<GameObject> _activeCards = new List<GameObject>();

        private static readonly Color OverlayColor = new Color(0.020f, 0.039f, 0.094f, 0.62f);  // MenuTheme.DimBackdrop (softer)
        private static readonly Color CommonAccent = new Color(0.118f, 0.910f, 0.961f, 1f);   // MenuTheme.Aqua
        private static readonly Color RareAccent = new Color(1.00f, 0.478f, 0.102f, 1f);      // MenuTheme.Orange
        private static readonly Color CardBg = new Color(0.063f, 0.106f, 0.212f, 0.98f);      // MenuTheme.PanelFill
        private static readonly Color TextDark = new Color(0.969f, 0.984f, 1.00f, 1f);        // MenuTheme.TextPrimary
        private static readonly Color TextMuted = new Color(0.608f, 0.690f, 0.831f, 1f);      // MenuTheme.TextSecondary

        public void Bind(UpgradeManager manager)
        {
            Unsubscribe();
            upgradeManager = manager;
            Subscribe();
        }

        private void Awake()
        {
            HudController.EnsureEventSystem();
            EnsureOverlay();
            _overlayPanel.SetActive(false);
        }

        private void Start()
        {
            if (upgradeManager == null)
                upgradeManager = Object.FindAnyObjectByType<UpgradeManager>();
            Subscribe();
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            if (upgradeManager == null) return;
            upgradeManager.OnChoicesPresented += HandleChoicesPresented;
            upgradeManager.OnSelectionClosed += HandleSelectionClosed;
        }

        private void Unsubscribe()
        {
            if (upgradeManager == null) return;
            upgradeManager.OnChoicesPresented -= HandleChoicesPresented;
            upgradeManager.OnSelectionClosed -= HandleSelectionClosed;
        }

        private void HandleChoicesPresented(IReadOnlyList<UpgradeDefinition> choices, int rerollsLeft)
        {
            ClearCards();
            _overlayPanel.SetActive(true);

            for (int i = 0; i < choices.Count; i++)
            {
                int index = i;
                GameObject card = CreateCard(choices[i], () => upgradeManager.SelectUpgrade(index));
                _activeCards.Add(card);
            }

            if (_rerollButton != null)
                _rerollButton.interactable = rerollsLeft > 0;
            if (_rerollText != null)
                _rerollText.text = $"REROLL ({rerollsLeft})";
        }

        private void HandleSelectionClosed()
        {
            ClearCards();
            if (_overlayPanel != null)
                _overlayPanel.SetActive(false);
        }

        private void ClearCards()
        {
            for (int i = 0; i < _activeCards.Count; i++)
            {
                if (_activeCards[i] != null)
                    Destroy(_activeCards[i]);
            }
            _activeCards.Clear();
        }

        private GameObject CreateCard(UpgradeDefinition def, UnityEngine.Events.UnityAction onClick)
        {
            Color accent = def.rarity == UpgradeRarity.Rare ? RareAccent : CommonAccent;

            // Outer border frame
            GameObject cardObj = new GameObject($"Card_{def.id}");
            cardObj.transform.SetParent(_cardsContainer, false);

            RectTransform cardRect = cardObj.AddComponent<RectTransform>();
            cardRect.sizeDelta = new Vector2(320f, 350f);

            LayoutElement layout = cardObj.AddComponent<LayoutElement>();
            layout.minWidth = 320f;
            layout.preferredWidth = 320f;
            layout.minHeight = 350f;
            layout.preferredHeight = 350f;

            Image borderImg = cardObj.AddComponent<Image>();
            borderImg.color = accent;

            Button btn = cardObj.AddComponent<Button>();
            btn.targetGraphic = borderImg;
            btn.onClick.AddListener(onClick);

            // Hard offset shadow beneath card
            GameObject shadowObj = new GameObject("Shadow");
            shadowObj.transform.SetParent(cardObj.transform, false);
            RectTransform shRect = shadowObj.AddComponent<RectTransform>();
            shRect.anchorMin = Vector2.zero;
            shRect.anchorMax = Vector2.one;
            shRect.offsetMin = new Vector2(8f, -10f);
            shRect.offsetMax = new Vector2(8f, -10f);
            Image shImg = shadowObj.AddComponent<Image>();
            shImg.color = new Color(0.020f, 0.035f, 0.078f, 0.72f);
            shImg.raycastTarget = false;

            // Inner navy arcade panel with VerticalLayoutGroup so text never overlaps
            GameObject inner = new GameObject("Inner");
            inner.transform.SetParent(cardObj.transform, false);
            RectTransform innerRect = inner.AddComponent<RectTransform>();
            innerRect.anchorMin = Vector2.zero;
            innerRect.anchorMax = Vector2.one;
            innerRect.offsetMin = new Vector2(4f, 4f);
            innerRect.offsetMax = new Vector2(-4f, -4f);
            Image innerImg = inner.AddComponent<Image>();
            innerImg.color = CardBg;
            innerImg.raycastTarget = false;

            VerticalLayoutGroup vlg = inner.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(22, 22, 26, 22);
            vlg.spacing = 12f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Rarity badge
            CreateText(
                inner.transform,
                "Rarity",
                def.isTradeOff ? "RARE  •  TRADE-OFF" : def.rarity.ToString().ToUpper(),
                17f, FontStyles.Bold, accent, TextAlignmentOptions.Center,
                wrap: false, minHeight: 28f, autoSize: true, minFit: 12f, maxFit: 17f);

            // Title
            CreateText(
                inner.transform,
                "Title",
                def.title,
                30f, FontStyles.Bold, TextDark, TextAlignmentOptions.Center,
                wrap: true, minHeight: 54f, autoSize: true, minFit: 18f, maxFit: 30f);

            // Thin divider line
            GameObject dividerObj = new GameObject("Divider");
            dividerObj.transform.SetParent(inner.transform, false);
            Image dividerImg = dividerObj.AddComponent<Image>();
            dividerImg.color = new Color(accent.r, accent.g, accent.b, 0.25f);
            dividerImg.raycastTarget = false;
            LayoutElement dividerLayout = dividerObj.AddComponent<LayoutElement>();
            dividerLayout.minHeight = 2f;
            dividerLayout.preferredHeight = 2f;

            // Description (flexible height fills the middle of the card)
            TextMeshProUGUI desc = CreateText(
                inner.transform,
                "Description",
                def.description,
                22f, FontStyles.Normal, TextMuted, TextAlignmentOptions.Center,
                wrap: true, minHeight: 90f, autoSize: true, minFit: 14f, maxFit: 22f);
            desc.lineSpacing = 12f;
            LayoutElement descLayout = desc.GetComponent<LayoutElement>();
            descLayout.flexibleHeight = 1f;

            // Footer prompt
            CreateText(
                inner.transform,
                "SelectHint",
                "CLICK TO SELECT",
                16f, FontStyles.Bold, accent, TextAlignmentOptions.Center,
                wrap: false, minHeight: 28f, autoSize: true, minFit: 11f, maxFit: 16f);

            return cardObj;
        }

        private void EnsureOverlay()
        {
            Canvas canvas = GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 120;

                CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;

                gameObject.AddComponent<GraphicRaycaster>();
            }

            _overlayPanel = new GameObject("LevelUp_Overlay");
            _overlayPanel.transform.SetParent(transform, false);
            RectTransform overlayRect = _overlayPanel.AddComponent<RectTransform>();
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.offsetMin = Vector2.zero;
            overlayRect.offsetMax = Vector2.zero;
            Image overlayImg = _overlayPanel.AddComponent<Image>();
            overlayImg.color = OverlayColor;

            // Header
            TextMeshProUGUI header = CreateText(_overlayPanel.transform, "Header", "LEVEL UP!", 48f, FontStyles.Bold, TextDark, TextAlignmentOptions.Center);
            RectTransform headerRect = header.rectTransform;
            headerRect.anchorMin = new Vector2(0.5f, 0.5f);
            headerRect.anchorMax = new Vector2(0.5f, 0.5f);
            headerRect.anchoredPosition = new Vector2(0f, 250f);
            headerRect.sizeDelta = new Vector2(600f, 70f);

            TextMeshProUGUI sub = CreateText(_overlayPanel.transform, "Subtitle", "Choose an upgrade to continue", 22f, FontStyles.Normal, TextMuted, TextAlignmentOptions.Center);
            RectTransform subRect = sub.rectTransform;
            subRect.anchorMin = new Vector2(0.5f, 0.5f);
            subRect.anchorMax = new Vector2(0.5f, 0.5f);
            subRect.anchoredPosition = new Vector2(0f, 198f);
            subRect.sizeDelta = new Vector2(600f, 36f);

            // Cards container
            GameObject cardsObj = new GameObject("CardsContainer");
            cardsObj.transform.SetParent(_overlayPanel.transform, false);
            _cardsContainer = cardsObj.AddComponent<RectTransform>();
            _cardsContainer.anchorMin = new Vector2(0.5f, 0.5f);
            _cardsContainer.anchorMax = new Vector2(0.5f, 0.5f);
            _cardsContainer.anchoredPosition = new Vector2(0f, -10f);
            _cardsContainer.sizeDelta = new Vector2(1080f, 360f);

            HorizontalLayoutGroup hlg = cardsObj.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 36f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            // Reroll button
            GameObject rerollObj = new GameObject("RerollButton");
            rerollObj.transform.SetParent(_overlayPanel.transform, false);
            RectTransform rrRect = rerollObj.AddComponent<RectTransform>();
            rrRect.anchorMin = new Vector2(0.5f, 0.5f);
            rrRect.anchorMax = new Vector2(0.5f, 0.5f);
            rrRect.anchoredPosition = new Vector2(0f, -250f);
            rrRect.sizeDelta = new Vector2(240f, 58f);

            Image rrImg = rerollObj.AddComponent<Image>();
            rrImg.color = RareAccent;

            _rerollButton = rerollObj.AddComponent<Button>();
            _rerollButton.targetGraphic = rrImg;
            _rerollButton.onClick.AddListener(() => upgradeManager?.RerollChoices());

            _rerollText = CreateText(rerollObj.transform, "Label", "REROLL (2)", 20f, FontStyles.Bold, new Color(0.031f, 0.067f, 0.133f, 1f), TextAlignmentOptions.Center);
            RectTransform rrtRect = _rerollText.rectTransform;
            rrtRect.anchorMin = Vector2.zero;
            rrtRect.anchorMax = Vector2.one;
            rrtRect.offsetMin = Vector2.zero;
            rrtRect.offsetMax = Vector2.zero;
        }

        private TextMeshProUGUI CreateText(
            Transform parent,
            string name,
            string content,
            float size,
            FontStyles style,
            Color color,
            TextAlignmentOptions align,
            bool wrap = false,
            float minHeight = 0f,
            bool autoSize = false,
            float minFit = 12f,
            float maxFit = 48f)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            TextMeshProUGUI txt = obj.AddComponent<TextMeshProUGUI>();
            txt.text = content;
            txt.fontSize = size;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = align;
            txt.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            txt.overflowMode = TextOverflowModes.Overflow;
            txt.enableAutoSizing = autoSize;
            if (autoSize)
            {
                txt.fontSizeMin = minFit;
                txt.fontSizeMax = maxFit;
            }
            txt.raycastTarget = false;

            if (minHeight > 0f)
            {
                LayoutElement le = obj.AddComponent<LayoutElement>();
                le.minHeight = minHeight;
                le.preferredHeight = minHeight;
            }
            return txt;
        }
    }
}
