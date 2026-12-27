using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ShapeNSlash.Core;
using ShapeNSlash.Progression;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// Esc-toggled Pause Menu for Gameplay and Tutorial scenes.
    /// Freezes simulation cleanly while avoiding conflicts with Level-Up and Run-End overlays.
    /// </summary>
    public class PauseMenuUI : MonoBehaviour
    {
        private UpgradeManager _upgradeManager;
        private CameraFollow2D _cameraFollow;

        private GameObject _overlay;
        private TextMeshProUGUI _shakeButtonText;
        private bool _isPaused;

        private static readonly Color TextDark = new Color(0.12f, 0.16f, 0.23f, 1f);
        private static readonly Color AccentBlue = new Color(0.08f, 0.58f, 0.95f, 1f);
        private static readonly Color OverlayBg = new Color(0.95f, 0.96f, 0.98f, 0.9f);

        public void Bind(UpgradeManager upgradeManager, CameraFollow2D cameraFollow)
        {
            _upgradeManager = upgradeManager;
            _cameraFollow = cameraFollow;
        }

        private void Awake()
        {
            HudController.EnsureEventSystem();
            BuildUI();
            _overlay.SetActive(false);
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null || !kb.escapeKey.wasPressedThisFrame) return;

            if (_isPaused)
            {
                Resume();
                return;
            }

            // Don't open Pause if another modal (Level-Up or Run-End) already froze the game
            if (_upgradeManager != null && _upgradeManager.IsSelectionOpen) return;
            if (Time.timeScale <= 0f) return;

            Pause();
        }

        private void Pause()
        {
            _isPaused = true;
            Time.timeScale = 0f;
            RefreshShakeLabel();
            _overlay.SetActive(true);
        }

        private void Resume()
        {
            _isPaused = false;
            Time.timeScale = 1f;
            _overlay.SetActive(false);
        }

        private void RestartScene()
        {
            _isPaused = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        private void ToggleScreenShake()
        {
            SaveData save = SaveSystem.Data;
            save.enableScreenShake = !save.enableScreenShake;
            SaveSystem.Save();
            if (_cameraFollow != null)
                _cameraFollow.EnableScreenShake = save.enableScreenShake;
            RefreshShakeLabel();
        }

        private void GoToMainMenu()
        {
            _isPaused = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }

        private void RefreshShakeLabel()
        {
            if (_shakeButtonText != null)
                _shakeButtonText.text = SaveSystem.Data.enableScreenShake ? "SCREEN SHAKE: ON" : "SCREEN SHAKE: OFF";
        }

        private void BuildUI()
        {
            Canvas canvas = GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 110;

                CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;

                gameObject.AddComponent<GraphicRaycaster>();
            }

            _overlay = new GameObject("PauseOverlay");
            _overlay.transform.SetParent(transform, false);
            RectTransform ovRect = _overlay.AddComponent<RectTransform>();
            ovRect.anchorMin = Vector2.zero;
            ovRect.anchorMax = Vector2.one;
            ovRect.offsetMin = Vector2.zero;
            ovRect.offsetMax = Vector2.zero;
            _overlay.AddComponent<Image>().color = OverlayBg;

            GameObject panel = new GameObject("MenuPanel");
            panel.transform.SetParent(_overlay.transform, false);
            RectTransform pRect = panel.AddComponent<RectTransform>();
            pRect.anchorMin = new Vector2(0.5f, 0.5f);
            pRect.anchorMax = new Vector2(0.5f, 0.5f);
            pRect.sizeDelta = new Vector2(400f, 440f);

            VerticalLayoutGroup vlg = panel.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 18f;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(panel.transform, false);
            TextMeshProUGUI title = titleObj.AddComponent<TextMeshProUGUI>();
            title.text = "PAUSED";
            title.fontSize = 52f;
            title.fontStyle = FontStyles.Bold;
            title.color = TextDark;
            title.alignment = TextAlignmentOptions.Center;
            LayoutElement titleLe = titleObj.AddComponent<LayoutElement>();
            titleLe.minHeight = 76f;
            titleLe.preferredHeight = 76f;

            CreateButton(panel.transform, "RESUME", AccentBlue, Color.white, Resume);
            CreateButton(panel.transform, "RESTART", TextDark, Color.white, RestartScene);
            _shakeButtonText = CreateButton(panel.transform, "SCREEN SHAKE: OFF", new Color(0.84f, 0.87f, 0.91f, 1f), TextDark, ToggleScreenShake);
            CreateButton(panel.transform, "MAIN MENU", new Color(0.84f, 0.87f, 0.91f, 1f), TextDark, GoToMainMenu);
        }

        private static TextMeshProUGUI CreateButton(Transform parent, string label, Color bg, Color fg, UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnObj = new GameObject($"Btn_{label}");
            btnObj.transform.SetParent(parent, false);
            Image img = btnObj.AddComponent<Image>();
            img.color = bg;

            Button btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);

            LayoutElement le = btnObj.AddComponent<LayoutElement>();
            le.minHeight = 60f;
            le.preferredHeight = 60f;

            GameObject txtObj = new GameObject("Label");
            txtObj.transform.SetParent(btnObj.transform, false);
            RectTransform tRect = txtObj.AddComponent<RectTransform>();
            tRect.anchorMin = Vector2.zero;
            tRect.anchorMax = Vector2.one;
            tRect.offsetMin = Vector2.zero;
            tRect.offsetMax = Vector2.zero;

            TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 22f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = fg;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            return tmp;
        }
    }
}
