using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ShapeNSlash.Core;
using ShapeNSlash.Enemies;
using ShapeNSlash.Player;
using ShapeNSlash.Progression;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// Displays the top-center Boss HP bar during the boss fight and the clean Victory / Game Over overlay with Retry.
    /// </summary>
    public class RunEndUI : MonoBehaviour
    {
        private PlayerHealth _playerHealth;
        private ExpManager _expManager;
        private WaveSpawner _waveSpawner;
        private PolygonBoss _activeBoss;

        private GameObject _bossBarRoot;
        private Image _bossFillImage;
        private TextMeshProUGUI _bossHpText;

        private GameObject _endOverlay;
        private ChamferedPanelGraphic _endCardBg;
        private TextMeshProUGUI _endTitleText;
        private TextMeshProUGUI _endSubtitleText;
        private TextMeshProUGUI _endTimeText;
        private TextMeshProUGUI _endLevelText;
        private TextMeshProUGUI _endPointsText;
        private TextMeshProUGUI _endTotalText;
        private TextMeshProUGUI _endBestText;
        private ArcadeButton _retryButton;
        private ArcadeButton _menuButton;
        private bool _runEnded;
        private bool _isTransitioning;

        /// <summary>True once Victory / Game Over has been shown. Pause menu uses this to never override the end overlay.</summary>
        public bool IsRunEnded => _runEnded;

        private static readonly Color TextDark = new Color(0.12f, 0.16f, 0.23f, 1f);
        private static readonly Color TextMuted = new Color(0.32f, 0.37f, 0.45f, 1f);
        private static readonly Color VictoryColor = new Color(0.1f, 0.62f, 0.32f, 1f);
        private static readonly Color DefeatColor = new Color(0.85f, 0.2f, 0.2f, 1f);

        public void Bind(PlayerHealth health, ExpManager exp, WaveSpawner spawner)
        {
            Unsubscribe();
            _playerHealth = health;
            _expManager = exp;
            _waveSpawner = spawner;
            Subscribe();
        }

        private void Awake()
        {
            HudController.EnsureEventSystem();
            EnsureCanvasAndUI();
            _bossBarRoot.SetActive(false);
            _endOverlay.SetActive(false);
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            if (_playerHealth != null)
                _playerHealth.OnPlayerDied += HandlePlayerDied;
            if (_waveSpawner != null)
                _waveSpawner.OnBossSpawned += HandleBossSpawned;
        }

        private void Unsubscribe()
        {
            if (_playerHealth != null)
                _playerHealth.OnPlayerDied -= HandlePlayerDied;
            if (_waveSpawner != null)
                _waveSpawner.OnBossSpawned -= HandleBossSpawned;
            if (_activeBoss != null)
            {
                _activeBoss.OnBossHealthChanged -= HandleBossHealthChanged;
                _activeBoss.OnBossDefeated -= HandleBossDefeated;
            }
        }

        private void HandleBossSpawned(PolygonBoss boss)
        {
            _activeBoss = boss;
            _activeBoss.OnBossHealthChanged += HandleBossHealthChanged;
            _activeBoss.OnBossDefeated += HandleBossDefeated;
            _bossBarRoot.SetActive(true);
            HandleBossHealthChanged(boss.CurrentHp, boss.MaxHp);
        }

        private void HandleBossHealthChanged(int current, int max)
        {
            float ratio = max > 0 ? Mathf.Clamp01((float)current / max) : 0f;
            if (_bossFillImage != null)
                _bossFillImage.rectTransform.anchorMax = new Vector2(ratio, 1f);
            if (_bossHpText != null)
                _bossHpText.text = $"BOSS  —  {current} / {max}";
        }

        private void HandleBossDefeated()
        {
            if (_bossBarRoot != null) _bossBarRoot.SetActive(false);
            ShowEndScreen(true);
        }

        private void HandlePlayerDied()
        {
            ShowEndScreen(false);
        }

        private void ShowEndScreen(bool victory)
        {
            if (_runEnded) return;
            _runEnded = true;

            // Freeze simulation; IsGamePaused also blocks any in-flight hitstop from restoring timeScale
            HitstopHelper.IsGamePaused = true;
            Time.timeScale = 0f;
            if (_bossBarRoot != null) _bossBarRoot.SetActive(false);

            float elapsed = _waveSpawner != null ? _waveSpawner.ElapsedTime : 0f;
            int total = Mathf.FloorToInt(elapsed);
            int level = _expManager != null ? _expManager.CurrentLevel : 1;

            int pointsEarned = 5 + (total / 30) + (victory ? 20 : 0);
            SaveData save = SaveSystem.Data;
            bool newBest = elapsed > save.bestTimeSeconds;
            save.upgradePoints += pointsEarned;
            if (newBest) save.bestTimeSeconds = elapsed;
            if (victory) save.bossDefeats++;
            SaveSystem.Save();

            Color accent = victory ? VictoryColor : DefeatColor;
            _endOverlay.SetActive(true);
            _endTitleText.text = victory ? "VICTORY!" : "GAME OVER";
            _endTitleText.color = accent;
            _endSubtitleText.text = victory ? "THE DECAGON HAS FALLEN" : "YOUR SHAPE WAS SHATTERED";
            if (_endCardBg != null)
            {
                _endCardBg.topAccentColor = accent;
                _endCardBg.Refresh();
            }

            _endTimeText.text = FormatTime(elapsed);
            _endLevelText.text = level.ToString();
            _endPointsText.text = $"+{pointsEarned}";
            _endTotalText.text = save.upgradePoints.ToString();
            _endBestText.text = newBest ? $"{FormatTime(save.bestTimeSeconds)}  NEW BEST!" : FormatTime(save.bestTimeSeconds);

            if (EventSystem.current != null && _retryButton != null)
                EventSystem.current.SetSelectedGameObject(_retryButton.gameObject);
        }

        private void RetryRun()
        {
            LoadScene(SceneManager.GetActiveScene().name);
        }

        private void GoToMainMenu()
        {
            LoadScene("MainMenu");
        }

        private void LoadScene(string sceneName)
        {
            if (_isTransitioning) return;
            _isTransitioning = true;
            HitstopHelper.IsGamePaused = false;
            HitstopHelper.Cancel();
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }

        private void EnsureCanvasAndUI()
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

            // Top-center Boss HP bar
            _bossBarRoot = new GameObject("BossBarRoot");
            _bossBarRoot.transform.SetParent(transform, false);
            RectTransform rootRect = _bossBarRoot.AddComponent<RectTransform>();
            rootRect.anchorMin = new Vector2(0.5f, 1f);
            rootRect.anchorMax = new Vector2(0.5f, 1f);
            rootRect.pivot = new Vector2(0.5f, 1f);
            rootRect.anchoredPosition = new Vector2(0f, -26f);
            rootRect.sizeDelta = new Vector2(560f, 52f);

            // Offset drop shadow behind Boss HP bar
            GameObject barShadow = new GameObject("BarShadow");
            barShadow.transform.SetParent(_bossBarRoot.transform, false);
            RectTransform bsRect = barShadow.AddComponent<RectTransform>();
            bsRect.anchorMin = new Vector2(0f, 0f);
            bsRect.anchorMax = new Vector2(1f, 0f);
            bsRect.pivot = new Vector2(0.5f, 0f);
            bsRect.anchoredPosition = new Vector2(4f, -4f);
            bsRect.sizeDelta = new Vector2(0f, 26f);
            barShadow.AddComponent<Image>().color = new Color(0.043f, 0.075f, 0.157f, 0.24f);

            // Ink-bordered Boss HP bar matching MenuTheme
            GameObject barBorder = new GameObject("BarBorder");
            barBorder.transform.SetParent(_bossBarRoot.transform, false);
            RectTransform bbRect = barBorder.AddComponent<RectTransform>();
            bbRect.anchorMin = new Vector2(0f, 0f);
            bbRect.anchorMax = new Vector2(1f, 0f);
            bbRect.pivot = new Vector2(0.5f, 0f);
            bbRect.anchoredPosition = Vector2.zero;
            bbRect.sizeDelta = new Vector2(0f, 26f);
            barBorder.AddComponent<Image>().color = MenuTheme.NavyBg;

            GameObject barBg = new GameObject("BarBg");
            barBg.transform.SetParent(barBorder.transform, false);
            RectTransform bgRect = barBg.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = new Vector2(3f, 3f);
            bgRect.offsetMax = new Vector2(-3f, -3f);
            Image bgImg = barBg.AddComponent<Image>();
            bgImg.color = MenuTheme.PanelCardFill;

            GameObject fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(barBg.transform, false);
            RectTransform fillRect = fillObj.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            _bossFillImage = fillObj.AddComponent<Image>();
            _bossFillImage.color = MenuTheme.Coral;

            _bossHpText = CreateTmp(_bossBarRoot.transform, "BossLabel", "BOSS", 22f, FontStyles.Bold, TextDark, TextAlignmentOptions.Center);
            RectTransform bTextRect = _bossHpText.rectTransform;
            bTextRect.anchorMin = new Vector2(0f, 1f);
            bTextRect.anchorMax = new Vector2(1f, 1f);
            bTextRect.pivot = new Vector2(0.5f, 1f);
            bTextRect.anchoredPosition = Vector2.zero;
            bTextRect.sizeDelta = new Vector2(0f, 26f);

            BuildEndOverlay();
        }

        private void BuildEndOverlay()
        {
            // Arcade-styled end overlay (navy chamfered card over a dim backdrop) shared with the menu/pause modals
            RectTransform overlay = SettingsModalView.CreateModalOverlay(
                "RunEndOverlay", transform, new Vector2(620f, 560f), MenuTheme.Aqua, out RectTransform card);
            _endOverlay = overlay.gameObject;
            _endCardBg = card.GetComponent<ChamferedPanelGraphic>();

            _endTitleText = MenuTheme.CreateTmp("RunEndTitle", card, "GAME OVER", 56f, MenuTheme.Coral, TextAlignmentOptions.Center);
            _endTitleText.rectTransform.anchorMin = new Vector2(0f, 1f);
            _endTitleText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _endTitleText.rectTransform.pivot = new Vector2(0.5f, 1f);
            _endTitleText.rectTransform.anchoredPosition = new Vector2(0f, -30f);
            _endTitleText.rectTransform.sizeDelta = new Vector2(-64f, 70f);

            _endSubtitleText = MenuTheme.CreateTmp("RunEndSubtitle", card, "", 16f, MenuTheme.TextSecondary, TextAlignmentOptions.Center);
            _endSubtitleText.rectTransform.anchorMin = new Vector2(0f, 1f);
            _endSubtitleText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _endSubtitleText.rectTransform.pivot = new Vector2(0.5f, 1f);
            _endSubtitleText.rectTransform.anchoredPosition = new Vector2(0f, -104f);
            _endSubtitleText.rectTransform.sizeDelta = new Vector2(-64f, 26f);

            RectTransform rule = MenuTheme.CreateRect("Divider", card);
            rule.anchorMin = new Vector2(0f, 1f);
            rule.anchorMax = new Vector2(1f, 1f);
            rule.pivot = new Vector2(0.5f, 1f);
            rule.anchoredPosition = new Vector2(0f, -140f);
            rule.sizeDelta = new Vector2(-88f, 2f);
            Image ruleImg = rule.gameObject.AddComponent<Image>();
            ruleImg.color = MenuTheme.WithAlpha(MenuTheme.Aqua, 0.35f);
            ruleImg.raycastTarget = false;

            _endTimeText = CreateStatRow(card, "TimeRow", "TIME SURVIVED", 160f, MenuTheme.TextPrimary);
            _endLevelText = CreateStatRow(card, "LevelRow", "LEVEL REACHED", 206f, MenuTheme.TextPrimary);
            _endPointsText = CreateStatRow(card, "PointsEarnedRow", "POINTS EARNED", 252f, MenuTheme.Orange);
            _endTotalText = CreateStatRow(card, "TotalPointsRow", "TOTAL POINTS", 298f, MenuTheme.Aqua);
            _endBestText = CreateStatRow(card, "BestTimeRow", "BEST TIME", 344f, MenuTheme.TextPrimary);

            _retryButton = ArcadeButton.Create(card, "RetryButton", "RETRY",
                ArcadeButtonStyle.PrimaryPlay, new Vector2(250f, 60f), VectorIconType.Restart, RetryRun);
            RectTransform retryRt = _retryButton.GetComponent<RectTransform>();
            retryRt.anchorMin = new Vector2(0f, 0f);
            retryRt.anchorMax = new Vector2(0f, 0f);
            retryRt.pivot = new Vector2(0f, 0f);
            retryRt.anchoredPosition = new Vector2(44f, 36f);

            _menuButton = ArcadeButton.Create(card, "MainMenuButton", "MAIN MENU",
                ArcadeButtonStyle.SecondaryOutlined, new Vector2(250f, 60f), VectorIconType.Back, GoToMainMenu);
            RectTransform menuRt = _menuButton.GetComponent<RectTransform>();
            menuRt.anchorMin = new Vector2(1f, 0f);
            menuRt.anchorMax = new Vector2(1f, 0f);
            menuRt.pivot = new Vector2(1f, 0f);
            menuRt.anchoredPosition = new Vector2(-44f, 36f);

            UnityEngine.UI.Navigation retryNav = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnLeft = _menuButton.Button,
                selectOnRight = _menuButton.Button
            };
            _retryButton.Button.navigation = retryNav;
            UnityEngine.UI.Navigation menuNav = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnLeft = _retryButton.Button,
                selectOnRight = _retryButton.Button
            };
            _menuButton.Button.navigation = menuNav;
        }

        private static TextMeshProUGUI CreateStatRow(RectTransform card, string name, string label, float topOffset, Color valueColor)
        {
            RectTransform row = MenuTheme.CreateRect(name, card);
            row.anchorMin = new Vector2(0f, 1f);
            row.anchorMax = new Vector2(1f, 1f);
            row.pivot = new Vector2(0.5f, 1f);
            row.anchoredPosition = new Vector2(0f, -topOffset);
            row.sizeDelta = new Vector2(-88f, 40f);

            TextMeshProUGUI labelTmp = MenuTheme.CreateTmp("Label", row, label, 19f, MenuTheme.TextSecondary, TextAlignmentOptions.Left);
            labelTmp.rectTransform.anchorMin = new Vector2(0f, 0f);
            labelTmp.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            labelTmp.rectTransform.offsetMin = Vector2.zero;
            labelTmp.rectTransform.offsetMax = Vector2.zero;

            TextMeshProUGUI valueTmp = MenuTheme.CreateTmp("Value", row, "-", 26f, valueColor, TextAlignmentOptions.Right);
            valueTmp.rectTransform.anchorMin = new Vector2(0.4f, 0f);
            valueTmp.rectTransform.anchorMax = new Vector2(1f, 1f);
            valueTmp.rectTransform.offsetMin = Vector2.zero;
            valueTmp.rectTransform.offsetMax = Vector2.zero;
            return valueTmp;
        }

        private static string FormatTime(float seconds)
        {
            int total = Mathf.FloorToInt(Mathf.Max(0f, seconds));
            return $"{total / 60:00}:{total % 60:00}";
        }
        private static TextMeshProUGUI CreateTmp(Transform parent, string name, string text, float size, FontStyles style, Color color, TextAlignmentOptions align)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            return tmp;
        }
    }
}
