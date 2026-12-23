using System.Collections.Generic;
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

        private Font _uiFont;
        private GameObject _overlayPanel;
        private RectTransform _cardsContainer;
        private Button _rerollButton;
        private Text _rerollText;
        private readonly List<GameObject> _activeCards = new List<GameObject>();

        private static readonly Color OverlayColor = new Color(0.95f, 0.96f, 0.98f, 0.88f);
        private static readonly Color CommonAccent = new Color(0.12f, 0.48f, 0.88f, 1f);
        private static readonly Color RareAccent = new Color(0.88f, 0.42f, 0.08f, 1f);
        private static readonly Color CardBg = Color.white;
        private static readonly Color TextDark = new Color(0.12f, 0.16f, 0.23f, 1f);
        private static readonly Color TextMuted = new Color(0.32f, 0.37f, 0.45f, 1f);

        public void Bind(UpgradeManager manager)
        {
            Unsubscribe();
            upgradeManager = manager;
            Subscribe();
        }

        private void Awake()
        {
            _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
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

            LayoutElement layout = cardObj.AddComponent<LayoutElement>();
            layout.preferredWidth = 310f;
            layout.preferredHeight = 320f;

            Image borderImg = cardObj.AddComponent<Image>();
            borderImg.color = accent;

            Button btn = cardObj.AddComponent<Button>();
            btn.targetGraphic = borderImg;
            btn.onClick.AddListener(onClick);

            // Inner white panel
            GameObject inner = new GameObject("Inner");
            inner.transform.SetParent(cardObj.transform, false);
            RectTransform innerRect = inner.AddComponent<RectTransform>();
            innerRect.anchorMin = Vector2.zero;
            innerRect.anchorMax = Vector2.one;
            innerRect.offsetMin = new Vector2(5f, 5f);
            innerRect.offsetMax = new Vector2(-5f, -5f);
            Image innerImg = inner.AddComponent<Image>();
            innerImg.color = CardBg;
            innerImg.raycastTarget = false;

            // Rarity badge
            Text badge = CreateText(inner.transform, "Rarity", def.isTradeOff ? "RARE  •  TRADE-OFF" : def.rarity.ToString().ToUpper(), 16, FontStyle.Bold, accent, TextAnchor.MiddleCenter);
            RectTransform badgeRect = badge.rectTransform;
            badgeRect.anchorMin = new Vector2(0f, 1f);
            badgeRect.anchorMax = new Vector2(1f, 1f);
            badgeRect.pivot = new Vector2(0.5f, 1f);
            badgeRect.anchoredPosition = new Vector2(0f, -22f);
            badgeRect.sizeDelta = new Vector2(-24f, 28f);

            // Title
            Text title = CreateText(inner.transform, "Title", def.title, 28, FontStyle.Bold, TextDark, TextAnchor.MiddleCenter);
            RectTransform titleRect = title.rectTransform;
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0f, -66f);
            titleRect.sizeDelta = new Vector2(-28f, 44f);

            // Description
            Text desc = CreateText(inner.transform, "Description", def.description, 21, FontStyle.Normal, TextMuted, TextAnchor.MiddleCenter);
            desc.lineSpacing = 1.25f;
            RectTransform descRect = desc.rectTransform;
            descRect.anchorMin = new Vector2(0f, 0.2f);
            descRect.anchorMax = new Vector2(1f, 0.65f);
            descRect.offsetMin = new Vector2(20f, 0f);
            descRect.offsetMax = new Vector2(-20f, 0f);

            // Footer prompt
            Text selectHint = CreateText(inner.transform, "SelectHint", "CLICK TO SELECT", 15, FontStyle.Bold, accent, TextAnchor.MiddleCenter);
            RectTransform hintRect = selectHint.rectTransform;
            hintRect.anchorMin = new Vector2(0f, 0f);
            hintRect.anchorMax = new Vector2(1f, 0f);
            hintRect.pivot = new Vector2(0.5f, 0f);
            hintRect.anchoredPosition = new Vector2(0f, 18f);
            hintRect.sizeDelta = new Vector2(-24f, 28f);

            return cardObj;
        }

        private void EnsureOverlay()
        {
            Canvas canvas = GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 100;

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
            Text header = CreateText(_overlayPanel.transform, "Header", "LEVEL UP!", 48, FontStyle.Bold, TextDark, TextAnchor.MiddleCenter);
            RectTransform headerRect = header.rectTransform;
            headerRect.anchorMin = new Vector2(0.5f, 0.5f);
            headerRect.anchorMax = new Vector2(0.5f, 0.5f);
            headerRect.anchoredPosition = new Vector2(0f, 250f);
            headerRect.sizeDelta = new Vector2(600f, 70f);

            Text sub = CreateText(_overlayPanel.transform, "Subtitle", "Choose an upgrade to continue", 22, FontStyle.Normal, TextMuted, TextAnchor.MiddleCenter);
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
            _cardsContainer.anchoredPosition = new Vector2(0f, 0f);
            _cardsContainer.sizeDelta = new Vector2(1060f, 340f);

            HorizontalLayoutGroup hlg = cardsObj.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 32f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            // Reroll button
            GameObject rerollObj = new GameObject("RerollButton");
            rerollObj.transform.SetParent(_overlayPanel.transform, false);
            RectTransform rrRect = rerollObj.AddComponent<RectTransform>();
            rrRect.anchorMin = new Vector2(0.5f, 0.5f);
            rrRect.anchorMax = new Vector2(0.5f, 0.5f);
            rrRect.anchoredPosition = new Vector2(0f, -230f);
            rrRect.sizeDelta = new Vector2(220f, 54f);

            Image rrImg = rerollObj.AddComponent<Image>();
            rrImg.color = TextDark;

            _rerollButton = rerollObj.AddComponent<Button>();
            _rerollButton.targetGraphic = rrImg;
            _rerollButton.onClick.AddListener(() => upgradeManager?.RerollChoices());

            _rerollText = CreateText(rerollObj.transform, "Label", "REROLL (2)", 20, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            RectTransform rrtRect = _rerollText.rectTransform;
            rrtRect.anchorMin = Vector2.zero;
            rrtRect.anchorMax = Vector2.one;
            rrtRect.offsetMin = Vector2.zero;
            rrtRect.offsetMax = Vector2.zero;
        }

        private Text CreateText(Transform parent, string name, string content, int size, FontStyle style, Color color, TextAnchor align)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            Text txt = obj.AddComponent<Text>();
            txt.font = _uiFont;
            txt.text = content;
            txt.fontSize = size;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = align;
            txt.raycastTarget = false;
            return txt;
        }
    }
}
