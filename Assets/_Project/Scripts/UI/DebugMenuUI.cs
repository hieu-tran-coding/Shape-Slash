#if UNITY_EDITOR || DEVELOPMENT_BUILD
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ShapeNSlash.Enemies;
using ShapeNSlash.Player;
using ShapeNSlash.Progression;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// Lightweight Editor/Development-only debug panel toggled with F1 (or backquote `).
    /// Allows quick testing of characters, upgrade points, level-ups, damage, and the Boss fight.
    /// Automatically excluded from non-development release builds.
    /// </summary>
    public class DebugMenuUI : MonoBehaviour
    {
        private static bool _subscribed;
        private GameObject _panel;
        private GameObject _badge;
        private TextMeshProUGUI _statusText;
        private bool _isOpen;

        private static readonly Color BgDark = new Color(0.11f, 0.14f, 0.2f, 0.94f);
        private static readonly Color BtnColor = new Color(0.2f, 0.26f, 0.36f, 1f);
        private static readonly Color AccentColor = new Color(0.12f, 0.62f, 0.95f, 1f);
        private static readonly Color DangerColor = new Color(0.84f, 0.24f, 0.24f, 1f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegisterHook()
        {
            if (_subscribed) return;
            _subscribed = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (Object.FindAnyObjectByType<DebugMenuUI>() != null) return;
            GameObject host = new GameObject("DebugMenu_Canvas");
            host.AddComponent<DebugMenuUI>();
        }

        private void Awake()
        {
            HudController.EnsureEventSystem();
            BuildUI();
            SetOpen(false);
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            if (kb.f1Key.wasPressedThisFrame || kb.backquoteKey.wasPressedThisFrame)
            {
                SetOpen(!_isOpen);
            }
        }

        private void SetOpen(bool open)
        {
            _isOpen = open;
            if (_panel != null) _panel.SetActive(open);
            if (_badge != null) _badge.SetActive(!open);
            RefreshStatus();
        }

        private void RefreshStatus()
        {
            if (_statusText == null) return;
            SaveData save = SaveSystem.Data;
            string sceneName = SceneManager.GetActiveScene().name;
            _statusText.text = $"Scene: {sceneName}  |  Pts: {save.upgradePoints}  |  Char: {save.selectedCharacterId}";
        }

        private void BuildUI()
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;

            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            gameObject.AddComponent<GraphicRaycaster>();

            // Small right-edge toggle pill (mid-height so it never overlaps the menu footer or gameplay HUD)
            _badge = new GameObject("DebugToggleBadge");
            _badge.transform.SetParent(transform, false);
            RectTransform bRect = _badge.AddComponent<RectTransform>();
            bRect.anchorMin = new Vector2(1f, 0.5f);
            bRect.anchorMax = new Vector2(1f, 0.5f);
            bRect.pivot = new Vector2(1f, 0.5f);
            bRect.anchoredPosition = new Vector2(-18f, 0f);
            bRect.sizeDelta = new Vector2(150f, 36f);
            Image bImg = _badge.AddComponent<Image>();
            bImg.color = new Color(0.11f, 0.14f, 0.2f, 0.72f);
            Button bBtn = _badge.AddComponent<Button>();
            bBtn.targetGraphic = bImg;
            bBtn.onClick.AddListener(() => SetOpen(true));
            CreateLabel(_badge.transform, "[F1] DEBUG", 14f, Color.white, TextAlignmentOptions.Center);

            // Expandable corner panel
            _panel = new GameObject("DebugPanel");
            _panel.transform.SetParent(transform, false);
            RectTransform pRect = _panel.AddComponent<RectTransform>();
            pRect.anchorMin = new Vector2(1f, 0f);
            pRect.anchorMax = new Vector2(1f, 0f);
            pRect.pivot = new Vector2(1f, 0f);
            pRect.anchoredPosition = new Vector2(-18f, 18f);
            pRect.sizeDelta = new Vector2(310f, 490f);
            _panel.AddComponent<Image>().color = BgDark;

            VerticalLayoutGroup vlg = _panel.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(14, 14, 14, 14);
            vlg.spacing = 8f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            CreateTextItem(_panel.transform, "DEBUG MENU  [F1]", 18f, FontStyles.Bold, AccentColor, 26f);
            _statusText = CreateTextItem(_panel.transform, "", 13f, FontStyles.Normal, new Color(0.8f, 0.85f, 0.92f, 1f), 22f);

            // Meta / Save Actions
            CreateButton(_panel.transform, "+50 Upgrade Points", BtnColor, () =>
            {
                SaveSystem.Data.upgradePoints += 50;
                SaveSystem.Save();
                RefreshStatus();
            });

            CreateButton(_panel.transform, "Unlock All Shapes", BtnColor, () =>
            {
                SaveData save = SaveSystem.Data;
                save.UnlockCharacter("circle_blade");
                save.UnlockCharacter("triangle_spear");
                save.UnlockCharacter("square_hammer");
                SaveSystem.Save();
                RefreshStatus();
            });

            // In-Run Actions
            CreateButton(_panel.transform, "+100 EXP (Level Up)", AccentColor, () =>
            {
                ExpManager exp = Object.FindAnyObjectByType<ExpManager>();
                if (exp != null) exp.AddExp(100);
            });

            CreateButton(_panel.transform, "+1 Slash Damage", BtnColor, () =>
            {
                BladeSlashWeapon wpn = Object.FindAnyObjectByType<BladeSlashWeapon>();
                if (wpn != null && wpn.RuntimeConfig != null) wpn.RuntimeConfig.damage += 1;
            });

            CreateButton(_panel.transform, "Heal Full HP", BtnColor, () =>
            {
                PlayerHealth hp = Object.FindAnyObjectByType<PlayerHealth>();
                if (hp != null) hp.Heal(hp.MaxHp);
            });

            CreateButton(_panel.transform, "Spawn Boss Now", DangerColor, () =>
            {
                WaveSpawner spawner = Object.FindAnyObjectByType<WaveSpawner>();
                if (spawner != null) spawner.SpawnBossNow();
            });

            CreateButton(_panel.transform, "Kill Player (Game Over)", DangerColor, () =>
            {
                PlayerHealth hp = Object.FindAnyObjectByType<PlayerHealth>();
                if (hp != null) hp.TryTakeDamage(999);
            });

            CreateButton(_panel.transform, "Reload Current Scene", BtnColor, () =>
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            });

            CreateButton(_panel.transform, "Reset Save Data", new Color(0.55f, 0.2f, 0.2f, 1f), () =>
            {
                SaveSystem.ResetSave();
                RefreshStatus();
            });

            CreateButton(_panel.transform, "CLOSE  [F1]", new Color(0.32f, 0.37f, 0.46f, 1f), () => SetOpen(false));
        }

        private static void CreateButton(Transform parent, string label, Color bg, UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnObj = new GameObject($"Dbg_{label}");
            btnObj.transform.SetParent(parent, false);
            Image img = btnObj.AddComponent<Image>();
            img.color = bg;
            Button btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);
            LayoutElement le = btnObj.AddComponent<LayoutElement>();
            le.minHeight = 34f;
            le.preferredHeight = 34f;
            CreateLabel(btnObj.transform, label, 15f, Color.white, TextAlignmentOptions.Center);
        }

        private static TextMeshProUGUI CreateTextItem(Transform parent, string text, float size, FontStyles style, Color color, float height)
        {
            GameObject obj = new GameObject("Text");
            obj.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.raycastTarget = false;
            LayoutElement le = obj.AddComponent<LayoutElement>();
            le.minHeight = height;
            le.preferredHeight = height;
            return tmp;
        }

        private static void CreateLabel(Transform parent, string text, float size, Color color, TextAlignmentOptions align)
        {
            GameObject obj = new GameObject("Label");
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = color;
            tmp.alignment = align;
            tmp.raycastTarget = false;
        }
    }
}
#endif
