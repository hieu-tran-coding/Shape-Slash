using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ShapeNSlash.Core;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// Builds and drives the Main Menu screen:
    /// full-bleed midnight navy grid + starfield, left ~40% custom vector wordmark + vertical menu,
    /// right ~55% animated bespoke vector illustration, clean footer, and Settings / Credits / Quit modals.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        private enum ActiveModal
        {
            None,
            Settings,
            Credits,
            QuitConfirm
        }

        private CanvasGroup _starsGroupA;
        private CanvasGroup _starsGroupB;
        private RectTransform _wordmarkRt;

        private ArcadeButton _playButton;
        private ArcadeButton _settingsButton;
        private ArcadeButton _creditsButton;
        private ArcadeButton _quitButton;

        private SettingsModalView _settingsModal;
        private CreditsModalView _creditsModal;
        private QuitConfirmModalView _quitModal;

        private ActiveModal _activeModal = ActiveModal.None;
        private UnityEngine.UI.Selectable _returnSelectable;
        private float _idleTime;
        private bool _isLoadingScene;

        public void BuildUI(Transform canvasRoot)
        {
            // 1. Full-bleed midnight navy + square grid backdrop
            RectTransform bgRt = MenuTheme.CreateStretchRect("Backdrop", canvasRoot);
            MenuBackdropGraphic backdrop = bgRt.gameObject.AddComponent<MenuBackdropGraphic>();
            backdrop.raycastTarget = false;

            // Subtle twinkling starfield (two staggered static meshes modulated via CanvasGroup)
            _starsGroupA = CreateStarLayer("StarsLayerA", canvasRoot, 0);
            _starsGroupB = CreateStarLayer("StarsLayerB", canvasRoot, 1);

            // 2. Right ~55% bespoke animated vector illustration
            HeroIllustrationView heroView = HeroIllustrationView.Create(canvasRoot);
            RectTransform heroRt = heroView.GetComponent<RectTransform>();
            heroRt.anchorMin = new Vector2(0.435f, 0.080f);
            heroRt.anchorMax = new Vector2(0.985f, 0.945f);
            heroRt.offsetMin = Vector2.zero;
            heroRt.offsetMax = Vector2.zero;

            // 3. Left ~40% wordmark + vertical menu stack
            RectTransform leftCol = MenuTheme.CreateRect("LeftColumn", canvasRoot);
            leftCol.anchorMin = new Vector2(0.052f, 0.100f);
            leftCol.anchorMax = new Vector2(0.448f, 0.920f);
            leftCol.offsetMin = Vector2.zero;
            leftCol.offsetMax = Vector2.zero;

            // Custom tightly stacked italic bold uppercase vector wordmark
            _wordmarkRt = MenuTheme.CreateRect("Wordmark", leftCol);
            _wordmarkRt.anchorMin = new Vector2(0f, 0.565f);
            _wordmarkRt.anchorMax = new Vector2(1f, 0.965f);
            _wordmarkRt.offsetMin = Vector2.zero;
            _wordmarkRt.offsetMax = Vector2.zero;
            TitleWordmarkGraphic wordmark = _wordmarkRt.gameObject.AddComponent<TitleWordmarkGraphic>();
            wordmark.raycastTarget = false;

            // Subtle geometric accent bar & arcade tagline beneath wordmark
            BuildTagline(leftCol);

            // Vertical menu stack aligned cleanly under wordmark
            BuildMenuButtons(leftCol);

            // 4. Clean footer bar (version + controls hint)
            BuildFooter(canvasRoot);

            // 5. Topmost modal dialogs
            _settingsModal = new SettingsModalView(canvasRoot, CloseActiveModal);
            _creditsModal  = new CreditsModalView(canvasRoot, CloseActiveModal);
            _quitModal     = new QuitConfirmModalView(canvasRoot, CloseActiveModal, QuitConfirmModalView.ExecuteQuit);

            // Initial focus on PLAY for instant keyboard navigation
            SelectDefaultPlay();
        }

        private static CanvasGroup CreateStarLayer(string name, Transform parent, int groupIndex)
        {
            RectTransform rt = MenuTheme.CreateStretchRect(name, parent);
            MenuStarfieldGraphic stars = rt.gameObject.AddComponent<MenuStarfieldGraphic>();
            stars.groupIndex = groupIndex;
            stars.raycastTarget = false;

            CanvasGroup cg = rt.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            cg.interactable = false;
            return cg;
        }

        private static void BuildTagline(RectTransform leftCol)
        {
            RectTransform tagRow = MenuTheme.CreateRect("TaglineRow", leftCol);
            tagRow.anchorMin = new Vector2(0f, 0.500f);
            tagRow.anchorMax = new Vector2(1f, 0.545f);
            tagRow.offsetMin = Vector2.zero;
            tagRow.offsetMax = Vector2.zero;

            // Short orange + cyan accent pip
            RectTransform pipOrange = MenuTheme.CreateRect("PipOrange", tagRow);
            pipOrange.anchorMin = new Vector2(0f, 0.5f);
            pipOrange.anchorMax = new Vector2(0f, 0.5f);
            pipOrange.pivot = new Vector2(0f, 0.5f);
            pipOrange.anchoredPosition = new Vector2(2f, 0f);
            pipOrange.sizeDelta = new Vector2(26f, 4f);
            UnityEngine.UI.Image oImg = pipOrange.gameObject.AddComponent<UnityEngine.UI.Image>();
            oImg.color = MenuTheme.Orange;
            oImg.raycastTarget = false;

            RectTransform pipCyan = MenuTheme.CreateRect("PipCyan", tagRow);
            pipCyan.anchorMin = new Vector2(0f, 0.5f);
            pipCyan.anchorMax = new Vector2(0f, 0.5f);
            pipCyan.pivot = new Vector2(0f, 0.5f);
            pipCyan.anchoredPosition = new Vector2(34f, 0f);
            pipCyan.sizeDelta = new Vector2(54f, 4f);
            UnityEngine.UI.Image cImg = pipCyan.gameObject.AddComponent<UnityEngine.UI.Image>();
            cImg.color = MenuTheme.WithAlpha(MenuTheme.Aqua, 0.75f);
            cImg.raycastTarget = false;

            UnityEngine.UI.Text tagText = MenuTheme.CreateText(
                "Tagline",
                tagRow,
                "ARCADE SLINGSHOT COMBAT",
                15,
                MenuTheme.TextSecondary,
                TextAnchor.MiddleLeft,
                FontStyle.Bold);
            tagText.rectTransform.anchorMin = new Vector2(0f, 0f);
            tagText.rectTransform.anchorMax = new Vector2(1f, 1f);
            tagText.rectTransform.offsetMin = new Vector2(102f, 0f);
            tagText.rectTransform.offsetMax = Vector2.zero;
        }

        private void BuildMenuButtons(RectTransform leftCol)
        {
            RectTransform stack = MenuTheme.CreateRect("MenuStack", leftCol);
            stack.anchorMin = new Vector2(0f, 0.020f);
            stack.anchorMax = new Vector2(1f, 0.470f);
            stack.offsetMin = Vector2.zero;
            stack.offsetMax = Vector2.zero;

            UnityEngine.UI.VerticalLayoutGroup vlg = stack.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.spacing = 14f;
            vlg.padding = new RectOffset(2, 0, 6, 0);
            vlg.childControlWidth = false;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = false;
            vlg.childForceExpandHeight = false;

            // Primary wide bright aqua slightly chamfered PLAY button with custom triangular play icon
            _playButton = ArcadeButton.Create(
                stack,
                "PlayButton",
                "PLAY",
                ArcadeButtonStyle.PrimaryPlay,
                new Vector2(380f, 76f),
                VectorIconType.Play,
                OnPlayClicked);

            // Subtle breathing gap between primary CTA and secondary controls
            RectTransform spacer = MenuTheme.CreateRect("Spacer", stack);
            spacer.sizeDelta = new Vector2(10f, 6f);

            // Smaller dark outlined secondary buttons
            _settingsButton = ArcadeButton.Create(
                stack,
                "SettingsButton",
                "SETTINGS",
                ArcadeButtonStyle.SecondaryOutlined,
                new Vector2(276f, 52f),
                VectorIconType.Settings,
                () => OpenModal(ActiveModal.Settings, _settingsButton.Button));

            _creditsButton = ArcadeButton.Create(
                stack,
                "CreditsButton",
                "CREDITS",
                ArcadeButtonStyle.SecondaryOutlined,
                new Vector2(276f, 52f),
                VectorIconType.Credits,
                () => OpenModal(ActiveModal.Credits, _creditsButton.Button));

            _quitButton = ArcadeButton.Create(
                stack,
                "QuitButton",
                "QUIT",
                ArcadeButtonStyle.SecondaryOutlined,
                new Vector2(276f, 52f),
                VectorIconType.Quit,
                () => OpenModal(ActiveModal.QuitConfirm, _quitButton.Button));

            WireVerticalNavigation(_playButton.Button, _settingsButton.Button, _creditsButton.Button, _quitButton.Button);
        }

        private static void BuildFooter(Transform canvasRoot)
        {
            RectTransform footer = MenuTheme.CreateRect("Footer", canvasRoot);
            footer.anchorMin = new Vector2(0.052f, 0.016f);
            footer.anchorMax = new Vector2(0.948f, 0.064f);
            footer.offsetMin = Vector2.zero;
            footer.offsetMax = Vector2.zero;

            // Thin subtle top divider rule
            RectTransform line = MenuTheme.CreateRect("FooterRule", footer);
            line.anchorMin = new Vector2(0f, 1f);
            line.anchorMax = new Vector2(1f, 1f);
            line.pivot = new Vector2(0.5f, 1f);
            line.anchoredPosition = Vector2.zero;
            line.sizeDelta = new Vector2(0f, 1.5f);
            UnityEngine.UI.Image lineImg = line.gameObject.AddComponent<UnityEngine.UI.Image>();
            lineImg.color = MenuTheme.WithAlpha(MenuTheme.PanelBorder, 0.45f);
            lineImg.raycastTarget = false;

            string version = string.IsNullOrWhiteSpace(Application.version) ? "1.0" : Application.version;
            UnityEngine.UI.Text leftText = MenuTheme.CreateText(
                "VersionText",
                footer,
                $"SHAPE 'N' SLASH   |   v{version} MVP",
                14,
                MenuTheme.TextMuted,
                TextAnchor.MiddleLeft,
                FontStyle.Bold);
            leftText.rectTransform.anchorMin = new Vector2(0f, 0f);
            leftText.rectTransform.anchorMax = new Vector2(0.42f, 0.92f);
            leftText.rectTransform.offsetMin = Vector2.zero;
            leftText.rectTransform.offsetMax = Vector2.zero;

            UnityEngine.UI.Text rightText = MenuTheme.CreateText(
                "ControlsHint",
                footer,
                "DRAG & RELEASE TO SLASH   |   ESC BACK / PAUSE   |   ENTER SELECT",
                14,
                MenuTheme.TextMuted,
                TextAnchor.MiddleRight,
                FontStyle.Normal);
            rightText.rectTransform.anchorMin = new Vector2(0.42f, 0f);
            rightText.rectTransform.anchorMax = new Vector2(1f, 0.92f);
            rightText.rectTransform.offsetMin = Vector2.zero;
            rightText.rectTransform.offsetMax = Vector2.zero;
        }

        private void Update()
        {
            _idleTime += Mathf.Min(Time.unscaledDeltaTime, 0.05f);

            // Subtle twinkling stars
            if (_starsGroupA != null)
                _starsGroupA.alpha = 0.55f + 0.40f * Mathf.Sin(_idleTime * 1.4f);
            if (_starsGroupB != null)
                _starsGroupB.alpha = 0.55f + 0.40f * Mathf.Sin(_idleTime * 1.15f + 2.1f);

            // Gentle float on wordmark
            if (_wordmarkRt != null)
                _wordmarkRt.anchoredPosition = new Vector2(0f, Mathf.Sin(_idleTime * 1.35f) * 3.5f);

            // Escape / Cancel closes active modal cleanly back to Main Menu
            if (WasCancelPressedThisFrame() && _activeModal != ActiveModal.None)
            {
                MenuTheme.EmitSoundCue("ui_back");
                CloseActiveModal();
            }
        }

        private static bool WasCancelPressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
                return true;

            Gamepad gp = Gamepad.current;
            if (gp != null && gp.buttonEast.wasPressedThisFrame)
                return true;

            return false;
        }

        private void OnPlayClicked()
        {
            if (_isLoadingScene) return;
            _isLoadingScene = true;

            HitstopHelper.IsGamePaused = false;
            HitstopHelper.Cancel();
            Time.timeScale = 1f;

            SceneManager.LoadScene("Tutorial");
        }

        private void OpenModal(ActiveModal modal, UnityEngine.UI.Selectable returnTarget)
        {
            CloseAllModalViews();
            _activeModal = modal;
            _returnSelectable = returnTarget;

            switch (modal)
            {
                case ActiveModal.Settings:
                    _settingsModal.Show();
                    break;
                case ActiveModal.Credits:
                    _creditsModal.Show();
                    break;
                case ActiveModal.QuitConfirm:
                    _quitModal.Show();
                    break;
            }
        }

        private void CloseActiveModal()
        {
            CloseAllModalViews();
            _activeModal = ActiveModal.None;

            if (EventSystem.current != null)
            {
                GameObject target = _returnSelectable != null ? _returnSelectable.gameObject : _playButton?.gameObject;
                if (target != null)
                    EventSystem.current.SetSelectedGameObject(target);
            }
        }

        private void CloseAllModalViews()
        {
            _settingsModal?.Hide();
            _creditsModal?.Hide();
            _quitModal?.Hide();
        }

        private void SelectDefaultPlay()
        {
            if (EventSystem.current != null && _playButton != null)
                EventSystem.current.SetSelectedGameObject(_playButton.gameObject);
        }

        internal static void WireVerticalNavigation(params UnityEngine.UI.Selectable[] items)
        {
            if (items == null || items.Length < 2) return;
            for (int i = 0; i < items.Length; i++)
            {
                UnityEngine.UI.Navigation nav = new UnityEngine.UI.Navigation
                {
                    mode = UnityEngine.UI.Navigation.Mode.Explicit,
                    selectOnUp = items[(i - 1 + items.Length) % items.Length],
                    selectOnDown = items[(i + 1) % items.Length]
                };
                items[i].navigation = nav;
            }
        }
    }
}
