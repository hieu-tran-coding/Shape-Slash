using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ShapeNSlash.Core;
using ShapeNSlash.Progression;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// Clean white-theme Main Menu featuring a roundabout (carousel) character selector
    /// shown whenever the player presses PLAY, plus permanent Meta-Upgrades, Settings, and Training Room.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        private GameObject _homePanel;
        private GameObject _selectPanel;
        private GameObject _upgradesPanel;
        private GameObject _settingsPanel;

        private TextMeshProUGUI _statsText;
        private TextMeshProUGUI _selectPointsText;
        private TextMeshProUGUI _metaPointsText;
        private TextMeshProUGUI _expBonusText;
        private TextMeshProUGUI _rerollBonusText;
        private TextMeshProUGUI _shakeSettingText;

        // Carousel visuals
        private Image _prevShapeImg;
        private Image _centerShapeImg;
        private Image _nextShapeImg;
        private TextMeshProUGUI _charNameText;
        private TextMeshProUGUI _charSummaryText;
        private TextMeshProUGUI _charStatsText;
        private Button _actionButton;
        private Image _actionButtonImg;
        private TextMeshProUGUI _actionButtonText;

        private List<CharacterDefinition> _roster;
        private int _carouselIndex;

        private static readonly Color TextDark = new Color(0.12f, 0.16f, 0.23f, 1f);
        private static readonly Color TextMuted = new Color(0.32f, 0.37f, 0.45f, 1f);
        private static readonly Color AccentBlue = new Color(0.08f, 0.58f, 0.95f, 1f);
        private static readonly Color AccentGreen = new Color(0.12f, 0.68f, 0.34f, 1f);
        private static readonly Color AccentOrange = new Color(0.92f, 0.45f, 0.08f, 1f);
        private static readonly Color SurfaceGray = new Color(0.86f, 0.89f, 0.93f, 1f);

        private void Awake()
        {
            Time.timeScale = 1f;
            _roster = CharacterDefinition.CreateDefaultRoster();
            SyncCarouselToSavedSelection();
            HudController.EnsureEventSystem();
            BuildUI();
            ShowPanel(_homePanel);
        }

        private void SyncCarouselToSavedSelection()
        {
            string selectedId = SaveSystem.Data.selectedCharacterId;
            _carouselIndex = 0;
            for (int i = 0; i < _roster.Count; i++)
            {
                if (_roster[i].id == selectedId)
                {
                    _carouselIndex = i;
                    break;
                }
            }
        }

        private void ShowPanel(GameObject target)
        {
            _homePanel.SetActive(target == _homePanel);
            _selectPanel.SetActive(target == _selectPanel);
            _upgradesPanel.SetActive(target == _upgradesPanel);
            _settingsPanel.SetActive(target == _settingsPanel);
            RefreshAll();
        }

        private void OpenCharacterSelect()
        {
            SyncCarouselToSavedSelection();
            ShowPanel(_selectPanel);
        }

        private void CycleCharacter(int delta)
        {
            if (_roster == null || _roster.Count == 0) return;
            _carouselIndex = (_carouselIndex + delta + _roster.Count) % _roster.Count;
            RefreshCarousel();
        }

        private void HandleCarouselAction()
        {
            CharacterDefinition current = _roster[_carouselIndex];
            SaveData save = SaveSystem.Data;

            if (save.IsCharacterUnlocked(current.id))
            {
                save.selectedCharacterId = current.id;
                SaveSystem.Save();
                SceneManager.LoadScene("Gameplay");
                return;
            }

            if (save.upgradePoints >= current.unlockCost)
            {
                save.upgradePoints -= current.unlockCost;
                save.UnlockCharacter(current.id);
                save.selectedCharacterId = current.id;
                SaveSystem.Save();
                RefreshAll();
            }
        }

        private void RefreshAll()
        {
            SaveData save = SaveSystem.Data;
            int best = Mathf.FloorToInt(save.bestTimeSeconds);
            if (_statsText != null)
                _statsText.text = $"Points: {save.upgradePoints}   •   Best Time: {best / 60:00}:{best % 60:00}   •   Boss Wins: {save.bossDefeats}";
            if (_selectPointsText != null)
                _selectPointsText.text = $"Upgrade Points: {save.upgradePoints}";
            if (_metaPointsText != null)
                _metaPointsText.text = $"Available Upgrade Points: {save.upgradePoints}";

            if (_expBonusText != null)
            {
                int cost = 5 + save.expBonusLevel * 5;
                _expBonusText.text = save.expBonusLevel >= 5
                    ? $"EXP Boost: +{save.expBonusLevel * 10}% (MAX)"
                    : $"EXP Boost: +{save.expBonusLevel * 10}%   [Upgrade: {cost} pts]";
            }

            if (_rerollBonusText != null)
            {
                int cost = 8 + save.extraRerollLevel * 6;
                _rerollBonusText.text = save.extraRerollLevel >= 3
                    ? $"Extra Rerolls: +{save.extraRerollLevel} (MAX)"
                    : $"Extra Rerolls: +{save.extraRerollLevel}   [Upgrade: {cost} pts]";
            }

            if (_shakeSettingText != null)
                _shakeSettingText.text = save.enableScreenShake ? "SCREEN SHAKE: ON" : "SCREEN SHAKE: OFF";

            RefreshCarousel();
        }

        private void RefreshCarousel()
        {
            if (_centerShapeImg == null || _roster == null || _roster.Count == 0) return;

            SaveData save = SaveSystem.Data;
            int prevIdx = (_carouselIndex - 1 + _roster.Count) % _roster.Count;
            int nextIdx = (_carouselIndex + 1) % _roster.Count;

            ApplyShapePreview(_prevShapeImg, _roster[prevIdx], save.IsCharacterUnlocked(_roster[prevIdx].id), 0.35f);
            ApplyShapePreview(_centerShapeImg, _roster[_carouselIndex], save.IsCharacterUnlocked(_roster[_carouselIndex].id), 1f);
            ApplyShapePreview(_nextShapeImg, _roster[nextIdx], save.IsCharacterUnlocked(_roster[nextIdx].id), 0.35f);

            CharacterDefinition c = _roster[_carouselIndex];
            bool unlocked = save.IsCharacterUnlocked(c.id);

            _charNameText.text = unlocked ? c.displayName : $"{c.displayName}  (LOCKED)";
            _charSummaryText.text = c.summary;
            _charStatsText.text =
                $"HP: {c.maxHp}    •    DMG: {c.damage}    •    DASH: {c.maxDashDistance:0.#}\n" +
                $"RANGE: {c.swingRange:0.#}    •    ARC: {c.swingAngle:0}°    •    KNOCKBACK: {c.knockbackForce:0.#}";

            if (unlocked)
            {
                _actionButtonImg.color = AccentBlue;
                _actionButtonText.color = Color.white;
                _actionButtonText.text = "START RUN";
                _actionButton.interactable = true;
            }
            else if (save.upgradePoints >= c.unlockCost)
            {
                _actionButtonImg.color = AccentGreen;
                _actionButtonText.color = Color.white;
                _actionButtonText.text = $"UNLOCK  ({c.unlockCost} PTS)";
                _actionButton.interactable = true;
            }
            else
            {
                _actionButtonImg.color = SurfaceGray;
                _actionButtonText.color = TextMuted;
                _actionButtonText.text = $"LOCKED  ({c.unlockCost} PTS)";
                _actionButton.interactable = false;
            }
        }

        private static void ApplyShapePreview(Image img, CharacterDefinition def, bool unlocked, float alpha)
        {
            img.sprite = def.shapeSides >= 3
                ? GeometricSpriteFactory.GetPolygon(def.shapeSides, 512, def.shapeSides == 4 ? 45f : 90f)
                : GeometricSpriteFactory.GetCircle(512);
            Color baseCol = unlocked ? def.bodyColor : TextMuted;
            img.color = new Color(baseCol.r, baseCol.g, baseCol.b, alpha);
            img.preserveAspect = true;
        }

        private void BuyExpBoost()
        {
            SaveData save = SaveSystem.Data;
            int cost = 5 + save.expBonusLevel * 5;
            if (save.expBonusLevel >= 5 || save.upgradePoints < cost) return;
            save.upgradePoints -= cost;
            save.expBonusLevel++;
            SaveSystem.Save();
            RefreshAll();
        }

        private void BuyRerollBoost()
        {
            SaveData save = SaveSystem.Data;
            int cost = 8 + save.extraRerollLevel * 6;
            if (save.extraRerollLevel >= 3 || save.upgradePoints < cost) return;
            save.upgradePoints -= cost;
            save.extraRerollLevel++;
            SaveSystem.Save();
            RefreshAll();
        }

        private void ToggleScreenShake()
        {
            SaveData save = SaveSystem.Data;
            save.enableScreenShake = !save.enableScreenShake;
            SaveSystem.Save();
            RefreshAll();
        }

        private void BuildUI()
        {
            Canvas canvas = GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 50;

                CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;

                gameObject.AddComponent<GraphicRaycaster>();
            }

            BuildHomePanel();
            BuildCharacterSelectPanel();
            BuildUpgradesPanel();
            BuildSettingsPanel();
        }

        private void BuildHomePanel()
        {
            _homePanel = CreatePanel("HomePanel", 460f, 560f, 16f);
            CreateTmp(_homePanel.transform, "Title", "SHAPE'N'SLASH", 64f, FontStyles.Bold, TextDark, TextAlignmentOptions.Center, 82f);
            CreateTmp(_homePanel.transform, "Tagline", "Slash the shapes", 24f, FontStyles.Italic, TextMuted, TextAlignmentOptions.Center, 36f);
            _statsText = CreateTmp(_homePanel.transform, "Stats", "", 20f, FontStyles.Bold, AccentBlue, TextAlignmentOptions.Center, 34f);

            CreateButton(_homePanel.transform, "PLAY", AccentBlue, Color.white, OpenCharacterSelect);
            CreateButton(_homePanel.transform, "TRAINING ROOM", TextDark, Color.white, () => SceneManager.LoadScene("Tutorial"));
            CreateButton(_homePanel.transform, "UPGRADES", SurfaceGray, TextDark, () => ShowPanel(_upgradesPanel));
            CreateButton(_homePanel.transform, "SETTINGS", SurfaceGray, TextDark, () => ShowPanel(_settingsPanel));
            CreateButton(_homePanel.transform, "QUIT", SurfaceGray, TextDark, () => Application.Quit());
        }

        private void BuildCharacterSelectPanel()
        {
            _selectPanel = CreatePanel("CharacterSelectPanel", 900f, 680f, 16f);
            CreateTmp(_selectPanel.transform, "Header", "CHOOSE YOUR SHAPE", 46f, FontStyles.Bold, TextDark, TextAlignmentOptions.Center, 60f);
            _selectPointsText = CreateTmp(_selectPanel.transform, "Points", "", 20f, FontStyles.Bold, AccentOrange, TextAlignmentOptions.Center, 30f);

            // Roundabout / Carousel row: [ < ]  (prev)   [ CENTER ]   (next)  [ > ]
            GameObject row = new GameObject("CarouselRow");
            row.transform.SetParent(_selectPanel.transform, false);
            LayoutElement rowLe = row.AddComponent<LayoutElement>();
            rowLe.minHeight = 200f;
            rowLe.preferredHeight = 200f;
            rowLe.minWidth = 780f;
            rowLe.preferredWidth = 780f;

            HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 24f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            CreateArrowButton(row.transform, "<", () => CycleCharacter(-1));
            _prevShapeImg = CreateShapeSlot(row.transform, "PrevShape", 96f);
            _centerShapeImg = CreateShapeSlot(row.transform, "CenterShape", 176f);
            _nextShapeImg = CreateShapeSlot(row.transform, "NextShape", 96f);
            CreateArrowButton(row.transform, ">", () => CycleCharacter(1));

            // Character attributes below carousel
            _charNameText = CreateTmp(_selectPanel.transform, "CharName", "", 34f, FontStyles.Bold, TextDark, TextAlignmentOptions.Center, 46f);
            _charSummaryText = CreateTmp(_selectPanel.transform, "CharSummary", "", 21f, FontStyles.Italic, TextMuted, TextAlignmentOptions.Center, 34f);

            GameObject statsBox = new GameObject("StatsBox");
            statsBox.transform.SetParent(_selectPanel.transform, false);
            Image boxImg = statsBox.AddComponent<Image>();
            boxImg.color = new Color(0.93f, 0.95f, 0.97f, 1f);
            LayoutElement boxLe = statsBox.AddComponent<LayoutElement>();
            boxLe.minWidth = 640f;
            boxLe.preferredWidth = 640f;
            boxLe.minHeight = 84f;
            boxLe.preferredHeight = 84f;

            _charStatsText = CreateTmp(statsBox.transform, "CharStats", "", 21f, FontStyles.Bold, TextDark, TextAlignmentOptions.Center, 84f);
            RectTransform csRect = _charStatsText.rectTransform;
            csRect.anchorMin = Vector2.zero;
            csRect.anchorMax = Vector2.one;
            csRect.offsetMin = new Vector2(18f, 8f);
            csRect.offsetMax = new Vector2(-18f, -8f);
            _charStatsText.lineSpacing = 10f;

            _actionButtonText = CreateButton(_selectPanel.transform, "START RUN", AccentBlue, Color.white, HandleCarouselAction, 340f);
            _actionButton = _actionButtonText.GetComponentInParent<Button>();
            _actionButtonImg = _actionButton.GetComponent<Image>();

            CreateButton(_selectPanel.transform, "BACK", SurfaceGray, TextDark, () => ShowPanel(_homePanel), 220f);
        }

        private void BuildUpgradesPanel()
        {
            _upgradesPanel = CreatePanel("UpgradesPanel", 600f, 420f, 18f);
            CreateTmp(_upgradesPanel.transform, "Header", "PERMANENT UPGRADES", 42f, FontStyles.Bold, TextDark, TextAlignmentOptions.Center, 56f);
            _metaPointsText = CreateTmp(_upgradesPanel.transform, "Points", "", 22f, FontStyles.Bold, AccentGreen, TextAlignmentOptions.Center, 32f);
            _expBonusText = CreateButton(_upgradesPanel.transform, "EXP Boost", SurfaceGray, TextDark, BuyExpBoost, 520f);
            _rerollBonusText = CreateButton(_upgradesPanel.transform, "Extra Rerolls", SurfaceGray, TextDark, BuyRerollBoost, 520f);
            CreateButton(_upgradesPanel.transform, "BACK", TextDark, Color.white, () => ShowPanel(_homePanel), 260f);
        }

        private void BuildSettingsPanel()
        {
            _settingsPanel = CreatePanel("SettingsPanel", 460f, 340f, 18f);
            CreateTmp(_settingsPanel.transform, "Header", "SETTINGS", 46f, FontStyles.Bold, TextDark, TextAlignmentOptions.Center, 64f);
            _shakeSettingText = CreateButton(_settingsPanel.transform, "SCREEN SHAKE: OFF", SurfaceGray, TextDark, ToggleScreenShake);
            CreateButton(_settingsPanel.transform, "RESET SAVE DATA", new Color(0.92f, 0.3f, 0.3f, 1f), Color.white, () =>
            {
                SaveSystem.ResetSave();
                SyncCarouselToSavedSelection();
                RefreshAll();
            });
            CreateButton(_settingsPanel.transform, "BACK", TextDark, Color.white, () => ShowPanel(_homePanel));
        }

        private static Image CreateShapeSlot(Transform parent, string name, float size)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            Image img = obj.AddComponent<Image>();
            img.raycastTarget = false;
            LayoutElement le = obj.AddComponent<LayoutElement>();
            le.minWidth = size;
            le.preferredWidth = size;
            le.minHeight = size;
            le.preferredHeight = size;
            return img;
        }

        private static void CreateArrowButton(Transform parent, string symbol, UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnObj = new GameObject($"Arrow_{symbol}");
            btnObj.transform.SetParent(parent, false);
            Image img = btnObj.AddComponent<Image>();
            img.color = SurfaceGray;
            Button btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);

            LayoutElement le = btnObj.AddComponent<LayoutElement>();
            le.minWidth = 68f;
            le.preferredWidth = 68f;
            le.minHeight = 68f;
            le.preferredHeight = 68f;

            GameObject txtObj = new GameObject("Label");
            txtObj.transform.SetParent(btnObj.transform, false);
            RectTransform tRect = txtObj.AddComponent<RectTransform>();
            tRect.anchorMin = Vector2.zero;
            tRect.anchorMax = Vector2.one;
            tRect.offsetMin = Vector2.zero;
            tRect.offsetMax = Vector2.zero;

            TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
            tmp.text = symbol;
            tmp.fontSize = 36f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = TextDark;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
        }

        private GameObject CreatePanel(string name, float width, float height, float spacing)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(transform, false);
            RectTransform rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(width, height);

            VerticalLayoutGroup vlg = obj.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = false;
            vlg.childForceExpandHeight = false;
            return obj;
        }

        private static TextMeshProUGUI CreateButton(Transform parent, string label, Color bg, Color fg, UnityEngine.Events.UnityAction onClick, float width = 380f)
        {
            GameObject btnObj = new GameObject($"Btn_{label}");
            btnObj.transform.SetParent(parent, false);
            Image img = btnObj.AddComponent<Image>();
            img.color = bg;

            Button btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);

            LayoutElement le = btnObj.AddComponent<LayoutElement>();
            le.minWidth = width;
            le.preferredWidth = width;
            le.minHeight = 56f;
            le.preferredHeight = 56f;

            GameObject txtObj = new GameObject("Label");
            txtObj.transform.SetParent(btnObj.transform, false);
            RectTransform tRect = txtObj.AddComponent<RectTransform>();
            tRect.anchorMin = Vector2.zero;
            tRect.anchorMax = Vector2.one;
            tRect.offsetMin = Vector2.zero;
            tRect.offsetMax = Vector2.zero;

            TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 21f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = fg;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static TextMeshProUGUI CreateTmp(Transform parent, string name, string text, float size, FontStyles style, Color color, TextAlignmentOptions align, float height)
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
            LayoutElement le = obj.AddComponent<LayoutElement>();
            le.minHeight = height;
            le.preferredHeight = height;
            return tmp;
        }
    }
}
