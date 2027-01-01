using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ShapeNSlash.Core;
using ShapeNSlash.Player;
using ShapeNSlash.Progression;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// In-game HUD & Pause Menu overlay for Tutorial:
    /// - Unobtrusive top-right pause button (never triggers slingshot drags)
    /// - Short fading bottom drag hint (non-raycast-blocking, auto-fades or dismisses after first dash)
    /// - ESC pause/resume, Settings modal, Restart, Main Menu, and guaranteed timeScale restoration
    /// - Single pause implementation shared by Gameplay and Tutorial; never overrides Level-Up or Run-End overlays
    /// </summary>
    public class PauseMenuController : MonoBehaviour
    {
        private ArcadeButton _hudPauseButton;
        private CanvasGroup _dragHintGroup;
        private GameObject _dragHintRoot;

        private GameObject _pauseOverlay;
        private ArcadeButton _resumeButton;
        private ArcadeButton _settingsButton;
        private ArcadeButton _restartButton;
        private ArcadeButton _mainMenuButton;

        private SettingsModalView _settingsModal;

        private bool _isPaused;
        private bool _isSettingsOpen;
        private bool _isTransitioning;
        private bool _sceneSettingsApplied;

        // Drag hint fade timeline
        private float _hintElapsed;
        private bool _hintDismissEarly;
        private float _hintDismissTime;
        private SlingshotController _trackedSlingshot;
        private UpgradeManager _upgradeManager;
        private RunEndUI _runEndUi;

        private const float HintFadeInDuration  = 0.35f;
        private const float HintHoldDuration    = 4.50f;
        private const float HintFadeOutDuration = 1.10f;

        public void BuildUI(Transform canvasRoot)
        {
            BuildHudPauseButton(canvasRoot);
            BuildDragHint(canvasRoot);
            BuildPauseModal(canvasRoot);
            _settingsModal = new SettingsModalView(canvasRoot, CloseSettings);
        }

        private void Start()
        {
            _sceneSettingsApplied = GameSettings.ApplySceneSettings();
            TryBindSlingshotHintDismiss();
        }

        private void OnDestroy()
        {
            UnbindSlingshot();

            // Always restore game time cleanly if destroyed while paused (e.g., scene reload or Play Mode exit)
            if (_isPaused || HitstopHelper.IsGamePaused)
            {
                HitstopHelper.IsGamePaused = false;
                HitstopHelper.Cancel();
                Time.timeScale = 1f;
            }
        }

        private void BuildHudPauseButton(Transform canvasRoot)
        {
            _hudPauseButton = ArcadeButton.Create(
                canvasRoot,
                "HudPauseButton",
                "ESC",
                ArcadeButtonStyle.CompactHud,
                new Vector2(106f, 44f),
                VectorIconType.Pause,
                PauseGame);

            RectTransform rt = _hudPauseButton.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-24f, -22f);
        }

        private void BuildDragHint(Transform canvasRoot)
        {
            RectTransform pill = MenuTheme.CreateRect("DragHintPill", canvasRoot);
            pill.anchorMin = new Vector2(0.5f, 0f);
            pill.anchorMax = new Vector2(0.5f, 0f);
            pill.pivot = new Vector2(0.5f, 0f);
            pill.anchoredPosition = new Vector2(0f, 36f);
            pill.sizeDelta = new Vector2(464f, 46f);

            _dragHintRoot = pill.gameObject;
            _dragHintGroup = pill.gameObject.AddComponent<CanvasGroup>();
            _dragHintGroup.alpha = 0f;
            _dragHintGroup.blocksRaycasts = false;
            _dragHintGroup.interactable = false;

            ChamferedPanelGraphic bg = pill.gameObject.AddComponent<ChamferedPanelGraphic>();
            bg.SetChamfer(5f, 14f, 5f, 14f);
            bg.fillColor = new Color(0.050f, 0.088f, 0.180f, 0.86f);
            bg.borderColor = MenuTheme.WithAlpha(MenuTheme.Aqua, 0.55f);
            bg.borderThickness = 1.5f;
            bg.drawShadow = true;
            bg.shadowOffset = new Vector2(4f, -4f);
            bg.raycastTarget = false;

            RectTransform iconRt = MenuTheme.CreateRect("DragIcon", pill);
            iconRt.anchorMin = new Vector2(0f, 0.5f);
            iconRt.anchorMax = new Vector2(0f, 0.5f);
            iconRt.pivot = new Vector2(0f, 0.5f);
            iconRt.anchoredPosition = new Vector2(18f, 0f);
            iconRt.sizeDelta = new Vector2(20f, 20f);
            VectorIconGraphic icon = iconRt.gameObject.AddComponent<VectorIconGraphic>();
            icon.SetIcon(VectorIconType.DragArrow, MenuTheme.Aqua);

            UnityEngine.UI.Text hintText = MenuTheme.CreateText(
                "HintText",
                pill,
                "DRAG & RELEASE TO SLINGSHOT SLASH",
                16,
                MenuTheme.TextPrimary,
                TextAnchor.MiddleLeft,
                FontStyle.Bold);
            hintText.rectTransform.anchorMin = Vector2.zero;
            hintText.rectTransform.anchorMax = Vector2.one;
            hintText.rectTransform.offsetMin = new Vector2(48f, 0f);
            hintText.rectTransform.offsetMax = new Vector2(-18f, 0f);
        }

        private void BuildPauseModal(Transform canvasRoot)
        {
            RectTransform overlay = SettingsModalView.CreateModalOverlay(
                "PauseModal",
                canvasRoot,
                new Vector2(468f, 476f),
                MenuTheme.Aqua,
                out RectTransform card);
            _pauseOverlay = overlay.gameObject;

            string sceneName = SceneManager.GetActiveScene().name;
            SettingsModalView.CreateModalHeader(card, "PAUSED", sceneName == "Tutorial" ? "TRAINING ROOM" : "RUN IN PROGRESS", MenuTheme.Aqua);

            RectTransform stack = MenuTheme.CreateRect("PauseButtons", card);
            stack.anchorMin = new Vector2(0f, 0f);
            stack.anchorMax = new Vector2(1f, 1f);
            stack.offsetMin = new Vector2(44f, 36f);
            stack.offsetMax = new Vector2(-44f, -128f);

            UnityEngine.UI.VerticalLayoutGroup vlg = stack.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.spacing = 14f;
            vlg.childControlWidth = false;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = false;
            vlg.childForceExpandHeight = false;

            const float btnW = 380f;

            _resumeButton = ArcadeButton.Create(
                stack, "ResumeButton", "RESUME",
                ArcadeButtonStyle.PrimaryPlay, new Vector2(btnW, 66f), VectorIconType.Play,
                ResumeGame);

            _settingsButton = ArcadeButton.Create(
                stack, "SettingsButton", "SETTINGS",
                ArcadeButtonStyle.SecondaryOutlined, new Vector2(btnW, 54f), VectorIconType.Settings,
                OpenSettings);

            _restartButton = ArcadeButton.Create(
                stack, "RestartButton", "RESTART",
                ArcadeButtonStyle.SecondaryOutlined, new Vector2(btnW, 54f), VectorIconType.Restart,
                RestartScene);

            _mainMenuButton = ArcadeButton.Create(
                stack, "MainMenuButton", "MAIN MENU",
                ArcadeButtonStyle.SecondaryOutlined, new Vector2(btnW, 54f), VectorIconType.Back,
                ReturnToMainMenu);

            MainMenuController.WireVerticalNavigation(
                _resumeButton.Button,
                _settingsButton.Button,
                _restartButton.Button,
                _mainMenuButton.Button);

            // Subtle ESC hint at bottom of pause card
            UnityEngine.UI.Text escNote = MenuTheme.CreateText(
                "EscNote",
                card,
                "PRESS ESC TO RESUME",
                13,
                MenuTheme.TextMuted,
                TextAnchor.MiddleCenter,
                FontStyle.Bold);
            escNote.rectTransform.anchorMin = new Vector2(0f, 0f);
            escNote.rectTransform.anchorMax = new Vector2(1f, 0f);
            escNote.rectTransform.pivot = new Vector2(0.5f, 0f);
            escNote.rectTransform.anchoredPosition = new Vector2(0f, 14f);
            escNote.rectTransform.sizeDelta = new Vector2(0f, 22f);

            _pauseOverlay.SetActive(false);
        }

        private void Update()
        {
            if (!_sceneSettingsApplied)
                _sceneSettingsApplied = GameSettings.ApplySceneSettings();

            if (_trackedSlingshot == null)
                TryBindSlingshotHintDismiss();

            UpdateDragHint();

            // Level-Up / Run-End own the simulation freeze: if one opens while paused (e.g. via Debug Menu), yield to it
            if (_isPaused && !_isTransitioning)
            {
                if (IsRunEnded())
                    YieldToOverlay(keepGamePausedFlag: true);
                else if (IsLevelUpSelectionOpen())
                    YieldToOverlay(keepGamePausedFlag: false);
            }

            if (WasPauseTogglePressedThisFrame())
            {
                if (_isSettingsOpen)
                {
                    MenuTheme.EmitSoundCue("ui_back");
                    CloseSettings();
                }
                else if (_isPaused)
                {
                    MenuTheme.EmitSoundCue("ui_back");
                    ResumeGame();
                }
                else if (!IsLevelUpSelectionOpen() && !IsRunEnded())
                {
                    MenuTheme.EmitSoundCue("ui_click");
                    PauseGame();
                }
            }
        }

        private static bool WasPauseTogglePressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
                return true;

            Gamepad gp = Gamepad.current;
            if (gp != null && gp.startButton.wasPressedThisFrame)
                return true;

            return false;
        }

        private void UpdateDragHint()
        {
            if (_dragHintRoot == null || !_dragHintRoot.activeSelf || _isPaused)
                return;

            _hintElapsed += Mathf.Min(Time.unscaledDeltaTime, 0.05f);

            float fadeStart = _hintDismissEarly ? _hintDismissTime : (HintFadeInDuration + HintHoldDuration);
            float fadeDuration = _hintDismissEarly ? 0.55f : HintFadeOutDuration;

            float alpha;
            if (_hintElapsed < HintFadeInDuration && !_hintDismissEarly)
            {
                alpha = Mathf.Clamp01(_hintElapsed / HintFadeInDuration);
            }
            else if (_hintElapsed < fadeStart)
            {
                alpha = 1f;
            }
            else
            {
                float t = (_hintElapsed - fadeStart) / fadeDuration;
                alpha = 1f - Mathf.Clamp01(t);
                if (t >= 1f)
                {
                    _dragHintRoot.SetActive(false);
                    return;
                }
            }

            _dragHintGroup.alpha = alpha;
        }

        private void TryBindSlingshotHintDismiss()
        {
            if (_trackedSlingshot != null) return;
            _trackedSlingshot = Object.FindAnyObjectByType<SlingshotController>();
            if (_trackedSlingshot != null)
                _trackedSlingshot.OnDashStarted += HandleFirstDash;
        }

        private void UnbindSlingshot()
        {
            if (_trackedSlingshot != null)
            {
                _trackedSlingshot.OnDashStarted -= HandleFirstDash;
                _trackedSlingshot = null;
            }
        }

        private void HandleFirstDash(Vector2 dir, float dist)
        {
            if (!_hintDismissEarly)
            {
                _hintDismissEarly = true;
                _hintDismissTime = _hintElapsed + 0.35f;
            }
            UnbindSlingshot();
        }

        private bool IsLevelUpSelectionOpen()
        {
            if (_upgradeManager == null)
                _upgradeManager = Object.FindAnyObjectByType<UpgradeManager>();
            return _upgradeManager != null && _upgradeManager.IsSelectionOpen;
        }

        private bool IsRunEnded()
        {
            if (_runEndUi == null)
                _runEndUi = Object.FindAnyObjectByType<RunEndUI>();
            return _runEndUi != null && _runEndUi.IsRunEnded;
        }

        private void YieldToOverlay(bool keepGamePausedFlag)
        {
            _isPaused = false;
            _isSettingsOpen = false;
            _settingsModal.Hide();
            _pauseOverlay.SetActive(false);
            if (_hudPauseButton != null)
                _hudPauseButton.gameObject.SetActive(true);

            // Time.timeScale is now owned by the Level-Up / Run-End overlay; only release the hitstop guard for Level-Up
            if (!keepGamePausedFlag)
                HitstopHelper.IsGamePaused = false;
        }

        public void PauseGame()
        {
            if (_isPaused || _isTransitioning || IsLevelUpSelectionOpen() || IsRunEnded()) return;

            _isPaused = true;
            _isSettingsOpen = false;

            HitstopHelper.IsGamePaused = true;
            HitstopHelper.Cancel();
            Time.timeScale = 0f;

            SlingshotController slingshot = Object.FindAnyObjectByType<SlingshotController>();
            if (slingshot != null)
                slingshot.CancelDrag();

            if (_hudPauseButton != null)
                _hudPauseButton.gameObject.SetActive(false);

            _settingsModal.Hide();
            _pauseOverlay.SetActive(true);

            if (EventSystem.current != null && _resumeButton != null)
                EventSystem.current.SetSelectedGameObject(_resumeButton.gameObject);
        }

        public void ResumeGame()
        {
            if (!_isPaused || _isTransitioning) return;

            _isPaused = false;
            _isSettingsOpen = false;

            _settingsModal.Hide();
            _pauseOverlay.SetActive(false);

            if (_hudPauseButton != null)
                _hudPauseButton.gameObject.SetActive(true);

            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);

            HitstopHelper.IsGamePaused = false;
            HitstopHelper.Cancel();
            Time.timeScale = 1f;
        }

        private void OpenSettings()
        {
            if (!_isPaused || _isTransitioning) return;
            _isSettingsOpen = true;
            _pauseOverlay.SetActive(false);
            _settingsModal.Show();
        }

        private void CloseSettings()
        {
            if (!_isSettingsOpen) return;
            _isSettingsOpen = false;
            _settingsModal.Hide();

            if (_isPaused)
            {
                _pauseOverlay.SetActive(true);
                if (EventSystem.current != null && _settingsButton != null)
                    EventSystem.current.SetSelectedGameObject(_settingsButton.gameObject);
            }
        }

        private void RestartScene()
        {
            if (_isTransitioning) return;
            _isTransitioning = true;
            _isPaused = false;
            _isSettingsOpen = false;

            HitstopHelper.IsGamePaused = false;
            HitstopHelper.Cancel();
            Time.timeScale = 1f;

            string currentScene = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(string.IsNullOrEmpty(currentScene) ? "Tutorial" : currentScene);
        }

        private void ReturnToMainMenu()
        {
            if (_isTransitioning) return;
            _isTransitioning = true;
            _isPaused = false;
            _isSettingsOpen = false;

            HitstopHelper.IsGamePaused = false;
            HitstopHelper.Cancel();
            Time.timeScale = 1f;

            SceneManager.LoadScene("MainMenu");
        }
    }
}
