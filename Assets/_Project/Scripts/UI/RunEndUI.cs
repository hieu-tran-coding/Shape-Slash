using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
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
        private TextMeshProUGUI _endTitleText;
        private TextMeshProUGUI _endSummaryText;
        private bool _runEnded;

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
            Time.timeScale = 0f;

            _endOverlay.SetActive(true);
            _endTitleText.text = victory ? "VICTORY!" : "GAME OVER";
            _endTitleText.color = victory ? VictoryColor : DefeatColor;

            float elapsed = _waveSpawner != null ? _waveSpawner.ElapsedTime : 0f;
            int total = Mathf.FloorToInt(elapsed);
            int level = _expManager != null ? _expManager.CurrentLevel : 1;

            int pointsEarned = 5 + (total / 30) + (victory ? 20 : 0);
            SaveData save = SaveSystem.Data;
            save.upgradePoints += pointsEarned;
            if (elapsed > save.bestTimeSeconds) save.bestTimeSeconds = elapsed;
            if (victory) save.bossDefeats++;
            SaveSystem.Save();

            _endSummaryText.text = $"Time: {total / 60:00}:{total % 60:00}   •   Level: {level}   •   +{pointsEarned} Upgrade Pts";
        }

        private void RetryRun()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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

            GameObject barBg = new GameObject("BarBg");
            barBg.transform.SetParent(_bossBarRoot.transform, false);
            RectTransform bgRect = barBg.AddComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0f, 0f);
            bgRect.anchorMax = new Vector2(1f, 0f);
            bgRect.pivot = new Vector2(0.5f, 0f);
            bgRect.anchoredPosition = Vector2.zero;
            bgRect.sizeDelta = new Vector2(0f, 22f);
            Image bgImg = barBg.AddComponent<Image>();
            bgImg.color = new Color(0.84f, 0.87f, 0.9f, 1f);

            GameObject fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(barBg.transform, false);
            RectTransform fillRect = fillObj.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            _bossFillImage = fillObj.AddComponent<Image>();
            _bossFillImage.color = DefeatColor;

            _bossHpText = CreateTmp(_bossBarRoot.transform, "BossLabel", "BOSS", 22f, FontStyles.Bold, TextDark, TextAlignmentOptions.Center);
            RectTransform bTextRect = _bossHpText.rectTransform;
            bTextRect.anchorMin = new Vector2(0f, 1f);
            bTextRect.anchorMax = new Vector2(1f, 1f);
            bTextRect.pivot = new Vector2(0.5f, 1f);
            bTextRect.anchoredPosition = Vector2.zero;
            bTextRect.sizeDelta = new Vector2(0f, 26f);

            // End screen overlay
            _endOverlay = new GameObject("RunEndOverlay");
            _endOverlay.transform.SetParent(transform, false);
            RectTransform ovRect = _endOverlay.AddComponent<RectTransform>();
            ovRect.anchorMin = Vector2.zero;
            ovRect.anchorMax = Vector2.one;
            ovRect.offsetMin = Vector2.zero;
            ovRect.offsetMax = Vector2.zero;
            Image ovImg = _endOverlay.AddComponent<Image>();
            ovImg.color = new Color(0.95f, 0.96f, 0.98f, 0.92f);

            _endTitleText = CreateTmp(_endOverlay.transform, "Title", "GAME OVER", 64f, FontStyles.Bold, DefeatColor, TextAlignmentOptions.Center);
            RectTransform tRect = _endTitleText.rectTransform;
            tRect.anchorMin = new Vector2(0.5f, 0.5f);
            tRect.anchorMax = new Vector2(0.5f, 0.5f);
            tRect.anchoredPosition = new Vector2(0f, 80f);
            tRect.sizeDelta = new Vector2(700f, 90f);

            _endSummaryText = CreateTmp(_endOverlay.transform, "Summary", "", 26f, FontStyles.Normal, TextMuted, TextAlignmentOptions.Center);
            RectTransform sRect = _endSummaryText.rectTransform;
            sRect.anchorMin = new Vector2(0.5f, 0.5f);
            sRect.anchorMax = new Vector2(0.5f, 0.5f);
            sRect.anchoredPosition = new Vector2(0f, 0f);
            sRect.sizeDelta = new Vector2(800f, 44f);

            GameObject retryObj = new GameObject("RetryButton");
            retryObj.transform.SetParent(_endOverlay.transform, false);
            RectTransform rRect = retryObj.AddComponent<RectTransform>();
            rRect.anchorMin = new Vector2(0.5f, 0.5f);
            rRect.anchorMax = new Vector2(0.5f, 0.5f);
            rRect.anchoredPosition = new Vector2(-148f, -96f);
            rRect.sizeDelta = new Vector2(260f, 64f);

            Image rImg = retryObj.AddComponent<Image>();
            rImg.color = TextDark;
            Button btn = retryObj.AddComponent<Button>();
            btn.targetGraphic = rImg;
            btn.onClick.AddListener(RetryRun);

            TextMeshProUGUI retryLabel = CreateTmp(retryObj.transform, "Label", "RETRY", 24f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);
            RectTransform rlRect = retryLabel.rectTransform;
            rlRect.anchorMin = Vector2.zero;
            rlRect.anchorMax = Vector2.one;
            rlRect.offsetMin = Vector2.zero;
            rlRect.offsetMax = Vector2.zero;

            GameObject menuObj = new GameObject("MainMenuButton");
            menuObj.transform.SetParent(_endOverlay.transform, false);
            RectTransform mRect = menuObj.AddComponent<RectTransform>();
            mRect.anchorMin = new Vector2(0.5f, 0.5f);
            mRect.anchorMax = new Vector2(0.5f, 0.5f);
            mRect.anchoredPosition = new Vector2(148f, -96f);
            mRect.sizeDelta = new Vector2(260f, 64f);

            Image mImg = menuObj.AddComponent<Image>();
            mImg.color = new Color(0.84f, 0.87f, 0.91f, 1f);
            Button mBtn = menuObj.AddComponent<Button>();
            mBtn.targetGraphic = mImg;
            mBtn.onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene("MainMenu");
            });

            TextMeshProUGUI menuLabel = CreateTmp(menuObj.transform, "Label", "MAIN MENU", 24f, FontStyles.Bold, TextDark, TextAlignmentOptions.Center);
            RectTransform mlRect = menuLabel.rectTransform;
            mlRect.anchorMin = Vector2.zero;
            mlRect.anchorMax = Vector2.one;
            mlRect.offsetMin = Vector2.zero;
            mlRect.offsetMax = Vector2.zero;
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
