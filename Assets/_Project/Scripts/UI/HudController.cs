using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using ShapeNSlash.Player;
using ShapeNSlash.Progression;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// Builds and updates the core in-run HUD: top-left Hearts + green EXP bar, top-right survival timer (GDD §9.1).
    /// </summary>
    public class HudController : MonoBehaviour
    {
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private ExpManager expManager;

        private Canvas _canvas;
        private RectTransform _heartsContainer;
        private readonly List<Image> _heartImages = new List<Image>();
        private Image _expFillImage;
        private TextMeshProUGUI _expLabelText;
        private TextMeshProUGUI _timerText;
        private float _elapsedSeconds;

        private static readonly Color HeartFullColor = new Color(0.961f, 0.259f, 0.329f, 1f); // MenuTheme.Coral
        private static readonly Color HeartEmptyColor = new Color(0.84f, 0.87f, 0.91f, 1f);
        private static readonly Color ExpFillColor = new Color(0.118f, 0.84f, 0.56f, 1f);
        private static readonly Color ExpBgColor = new Color(0.082f, 0.137f, 0.270f, 1f);       // MenuTheme.PanelCardFill
        private static readonly Color TextDarkColor = new Color(0.043f, 0.075f, 0.157f, 1f);    // MenuTheme.NavyBg

        public Canvas RootCanvas => _canvas;

        public void Bind(PlayerHealth health, ExpManager exp)
        {
            Unsubscribe();
            playerHealth = health;
            expManager = exp;
            Subscribe();
            RefreshAll();
        }

        private void Awake()
        {
            EnsureEventSystem();
            EnsureCanvasAndHud();
        }

        private void Start()
        {
            if (playerHealth == null) playerHealth = Object.FindAnyObjectByType<PlayerHealth>();
            if (expManager == null) expManager = Object.FindAnyObjectByType<ExpManager>();
            Subscribe();
            RefreshAll();
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void Update()
        {
            if (Time.timeScale > 0f)
            {
                _elapsedSeconds += Time.deltaTime;
                UpdateTimerText();
            }
        }

        private void Subscribe()
        {
            if (playerHealth != null)
                playerHealth.OnHealthChanged += HandleHealthChanged;
            if (expManager != null)
                expManager.OnExpChanged += HandleExpChanged;
        }

        private void Unsubscribe()
        {
            if (playerHealth != null)
                playerHealth.OnHealthChanged -= HandleHealthChanged;
            if (expManager != null)
                expManager.OnExpChanged -= HandleExpChanged;
        }

        private void RefreshAll()
        {
            if (playerHealth != null)
                HandleHealthChanged(playerHealth.CurrentHp, playerHealth.MaxHp);
            if (expManager != null)
                HandleExpChanged(expManager.CurrentExp, expManager.ExpToNextLevel, expManager.CurrentLevel);
            UpdateTimerText();
        }

        private void HandleHealthChanged(int current, int max)
        {
            while (_heartImages.Count < max)
            {
                GameObject heartObj = new GameObject($"Heart_{_heartImages.Count}");
                heartObj.transform.SetParent(_heartsContainer, false);
                Image border = heartObj.AddComponent<Image>();
                border.color = TextDarkColor;

                LayoutElement layout = heartObj.AddComponent<LayoutElement>();
                layout.preferredWidth = 34f;
                layout.preferredHeight = 34f;

                GameObject inner = new GameObject("Fill");
                inner.transform.SetParent(heartObj.transform, false);
                RectTransform ir = inner.AddComponent<RectTransform>();
                ir.anchorMin = Vector2.zero;
                ir.anchorMax = Vector2.one;
                ir.offsetMin = new Vector2(3f, 3f);
                ir.offsetMax = new Vector2(-3f, -3f);
                Image img = inner.AddComponent<Image>();
                img.color = HeartFullColor;
                img.raycastTarget = false;

                _heartImages.Add(img);
            }

            for (int i = 0; i < _heartImages.Count; i++)
            {
                bool active = i < max;
                _heartImages[i].transform.parent.gameObject.SetActive(active);
                if (active)
                    _heartImages[i].color = i < current ? HeartFullColor : HeartEmptyColor;
            }
        }

        private void HandleExpChanged(int current, int required, int level)
        {
            float ratio = required > 0 ? Mathf.Clamp01((float)current / required) : 0f;
            if (_expFillImage != null)
            {
                RectTransform fillRect = _expFillImage.rectTransform;
                fillRect.anchorMax = new Vector2(ratio, 1f);
            }

            if (_expLabelText != null)
                _expLabelText.text = $"LV {level}   {current} / {required} EXP";
        }

        private void UpdateTimerText()
        {
            if (_timerText == null) return;
            int total = Mathf.FloorToInt(_elapsedSeconds);
            int mins = total / 60;
            int secs = total % 60;
            _timerText.text = $"{mins:00}:{secs:00}";
        }

        public static void EnsureEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() != null) return;

            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<InputSystemUIInputModule>();
        }

        private void EnsureCanvasAndHud()
        {
            _canvas = GetComponent<Canvas>();
            if (_canvas == null)
            {
                _canvas = gameObject.AddComponent<Canvas>();
                _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                _canvas.sortingOrder = 50;

                CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;

                gameObject.AddComponent<GraphicRaycaster>();
            }

            // Top-left container: Hearts + EXP bar
            GameObject topLeft = new GameObject("HUD_TopLeft");
            topLeft.transform.SetParent(transform, false);
            RectTransform tlRect = topLeft.AddComponent<RectTransform>();
            tlRect.anchorMin = new Vector2(0f, 1f);
            tlRect.anchorMax = new Vector2(0f, 1f);
            tlRect.pivot = new Vector2(0f, 1f);
            tlRect.anchoredPosition = new Vector2(32f, -28f);
            tlRect.sizeDelta = new Vector2(360f, 100f);

            // Hearts row
            GameObject heartsObj = new GameObject("Hearts");
            heartsObj.transform.SetParent(topLeft.transform, false);
            _heartsContainer = heartsObj.AddComponent<RectTransform>();
            _heartsContainer.anchorMin = new Vector2(0f, 1f);
            _heartsContainer.anchorMax = new Vector2(0f, 1f);
            _heartsContainer.pivot = new Vector2(0f, 1f);
            _heartsContainer.anchoredPosition = Vector2.zero;
            _heartsContainer.sizeDelta = new Vector2(340f, 36f);

            HorizontalLayoutGroup hlg = heartsObj.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            // EXP Bar with crisp dark ink border + offset shadow
            GameObject expShadowObj = new GameObject("EXP_Shadow");
            expShadowObj.transform.SetParent(topLeft.transform, false);
            RectTransform shRect = expShadowObj.AddComponent<RectTransform>();
            shRect.anchorMin = new Vector2(0f, 1f);
            shRect.anchorMax = new Vector2(0f, 1f);
            shRect.pivot = new Vector2(0f, 1f);
            shRect.anchoredPosition = new Vector2(4f, -48f);
            shRect.sizeDelta = new Vector2(328f, 28f);
            expShadowObj.AddComponent<Image>().color = new Color(0.043f, 0.075f, 0.157f, 0.22f);

            GameObject expBorderObj = new GameObject("EXP_Border");
            expBorderObj.transform.SetParent(topLeft.transform, false);
            RectTransform brRect = expBorderObj.AddComponent<RectTransform>();
            brRect.anchorMin = new Vector2(0f, 1f);
            brRect.anchorMax = new Vector2(0f, 1f);
            brRect.pivot = new Vector2(0f, 1f);
            brRect.anchoredPosition = new Vector2(0f, -44f);
            brRect.sizeDelta = new Vector2(328f, 28f);
            expBorderObj.AddComponent<Image>().color = TextDarkColor;

            GameObject expBgObj = new GameObject("EXP_Bar");
            expBgObj.transform.SetParent(expBorderObj.transform, false);
            RectTransform expBgRect = expBgObj.AddComponent<RectTransform>();
            expBgRect.anchorMin = Vector2.zero;
            expBgRect.anchorMax = Vector2.one;
            expBgRect.offsetMin = new Vector2(3f, 3f);
            expBgRect.offsetMax = new Vector2(-3f, -3f);

            Image expBgImg = expBgObj.AddComponent<Image>();
            expBgImg.color = ExpBgColor;

            // EXP Bar fill
            GameObject expFillObj = new GameObject("Fill");
            expFillObj.transform.SetParent(expBgObj.transform, false);
            RectTransform fillRect = expFillObj.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(0f, 1f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;

            _expFillImage = expFillObj.AddComponent<Image>();
            _expFillImage.color = ExpFillColor;

            // EXP Label
            GameObject expTextObj = new GameObject("EXP_Label");
            expTextObj.transform.SetParent(topLeft.transform, false);
            RectTransform expTextRect = expTextObj.AddComponent<RectTransform>();
            expTextRect.anchorMin = new Vector2(0f, 1f);
            expTextRect.anchorMax = new Vector2(0f, 1f);
            expTextRect.pivot = new Vector2(0f, 1f);
            expTextRect.anchoredPosition = new Vector2(0f, -72f);
            expTextRect.sizeDelta = new Vector2(320f, 26f);

            _expLabelText = expTextObj.AddComponent<TextMeshProUGUI>();
            _expLabelText.fontSize = 22f;
            _expLabelText.fontStyle = FontStyles.Bold;
            _expLabelText.color = TextDarkColor;
            _expLabelText.alignment = TextAlignmentOptions.MidlineLeft;
            _expLabelText.text = "LV 1   0 / 100 EXP";

            // Top-right timer (shifted left of the top-right pause button to avoid overlap)
            GameObject timerObj = new GameObject("HUD_Timer");
            timerObj.transform.SetParent(transform, false);
            RectTransform trRect = timerObj.AddComponent<RectTransform>();
            trRect.anchorMin = new Vector2(1f, 1f);
            trRect.anchorMax = new Vector2(1f, 1f);
            trRect.pivot = new Vector2(1f, 1f);
            trRect.anchoredPosition = new Vector2(-150f, -19f);
            trRect.sizeDelta = new Vector2(180f, 50f);

            _timerText = timerObj.AddComponent<TextMeshProUGUI>();
            _timerText.fontSize = 38f;
            _timerText.fontStyle = FontStyles.Bold;
            _timerText.color = TextDarkColor;
            _timerText.alignment = TextAlignmentOptions.MidlineRight;
            _timerText.text = "00:00";
        }
    }
}
