using System.Collections.Generic;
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
    /// Uses built-in LegacyRuntime.ttf so no TextMeshPro Essentials import is required.
    /// </summary>
    public class HudController : MonoBehaviour
    {
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private ExpManager expManager;

        private Canvas _canvas;
        private Font _uiFont;
        private RectTransform _heartsContainer;
        private readonly List<Image> _heartImages = new List<Image>();
        private Image _expFillImage;
        private Text _expLabelText;
        private Text _timerText;
        private float _elapsedSeconds;

        private static readonly Color HeartFullColor = new Color(0.9f, 0.22f, 0.22f, 1f);
        private static readonly Color HeartEmptyColor = new Color(0.84f, 0.87f, 0.9f, 1f);
        private static readonly Color ExpFillColor = new Color(0.14f, 0.74f, 0.36f, 1f);
        private static readonly Color ExpBgColor = new Color(0.86f, 0.89f, 0.93f, 1f);
        private static readonly Color TextDarkColor = new Color(0.12f, 0.16f, 0.23f, 1f);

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
            _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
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
                Image img = heartObj.AddComponent<Image>();
                img.color = HeartFullColor;

                LayoutElement layout = heartObj.AddComponent<LayoutElement>();
                layout.preferredWidth = 30f;
                layout.preferredHeight = 30f;

                _heartImages.Add(img);
            }

            for (int i = 0; i < _heartImages.Count; i++)
            {
                bool active = i < max;
                _heartImages[i].gameObject.SetActive(active);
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
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            // EXP Bar background
            GameObject expBgObj = new GameObject("EXP_Bar");
            expBgObj.transform.SetParent(topLeft.transform, false);
            RectTransform expBgRect = expBgObj.AddComponent<RectTransform>();
            expBgRect.anchorMin = new Vector2(0f, 1f);
            expBgRect.anchorMax = new Vector2(0f, 1f);
            expBgRect.pivot = new Vector2(0f, 1f);
            expBgRect.anchoredPosition = new Vector2(0f, -44f);
            expBgRect.sizeDelta = new Vector2(320f, 22f);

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

            _expLabelText = expTextObj.AddComponent<Text>();
            _expLabelText.font = _uiFont;
            _expLabelText.fontSize = 20;
            _expLabelText.fontStyle = FontStyle.Bold;
            _expLabelText.color = TextDarkColor;
            _expLabelText.alignment = TextAnchor.MiddleLeft;
            _expLabelText.text = "LV 1   0 / 100 EXP";

            // Top-right timer
            GameObject timerObj = new GameObject("HUD_Timer");
            timerObj.transform.SetParent(transform, false);
            RectTransform trRect = timerObj.AddComponent<RectTransform>();
            trRect.anchorMin = new Vector2(1f, 1f);
            trRect.anchorMax = new Vector2(1f, 1f);
            trRect.pivot = new Vector2(1f, 1f);
            trRect.anchoredPosition = new Vector2(-32f, -28f);
            trRect.sizeDelta = new Vector2(180f, 50f);

            _timerText = timerObj.AddComponent<Text>();
            _timerText.font = _uiFont;
            _timerText.fontSize = 36;
            _timerText.fontStyle = FontStyle.Bold;
            _timerText.color = TextDarkColor;
            _timerText.alignment = TextAnchor.MiddleRight;
            _timerText.text = "00:00";
        }
    }
}
