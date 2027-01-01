using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ShapeNSlash.Core;
using ShapeNSlash.Progression;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// Small anchoring helpers so the meta-progression modals stay compact and share one layout language.
    /// </summary>
    internal static class ArcadeLayout
    {
        public static void TopLeft(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
        }

        public static void TopRight(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-x, -y);
            rt.sizeDelta = new Vector2(w, h);
        }

        public static void TopStretch(RectTransform rt, float y, float h, float sidePad)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -y);
            rt.sizeDelta = new Vector2(-2f * sidePad, h);
        }

        public static void Center(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
        }

        public static void BottomLeft(RectTransform rt, float x, float y)
        {
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 0f);
            rt.pivot = new Vector2(0f, 0f);
            rt.anchoredPosition = new Vector2(x, y);
        }

        public static void BottomRight(RectTransform rt, float x, float y)
        {
            rt.anchorMin = new Vector2(1f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(1f, 0f);
            rt.anchoredPosition = new Vector2(-x, y);
        }

        public static void Fill(RectTransform rt, float left, float bottom, float right, float top)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        public static ChamferedPanelGraphic AddCardBackground(RectTransform rt, Color border, float accentWidth = 0f, Color? accent = null)
        {
            ChamferedPanelGraphic bg = rt.gameObject.AddComponent<ChamferedPanelGraphic>();
            bg.SetChamfer(5f, 14f, 5f, 14f);
            bg.fillColor = MenuTheme.PanelCardFill;
            bg.borderColor = border;
            bg.borderThickness = 1.5f;
            bg.drawShadow = false;
            if (accentWidth > 0f)
            {
                bg.drawLeftAccent = true;
                bg.leftAccentWidth = accentWidth;
                bg.leftAccentColor = accent ?? MenuTheme.Aqua;
            }
            bg.raycastTarget = false;
            return bg;
        }

        public static void SetEnabled(ArcadeButton button, bool enabled)
        {
            if (button == null) return;
            button.Button.interactable = enabled;
            CanvasGroup group = button.GetComponent<CanvasGroup>();
            if (group == null)
                group = button.gameObject.AddComponent<CanvasGroup>();
            group.alpha = enabled ? 1f : 0.45f;
        }

        public static string FormatTime(float seconds)
        {
            int total = Mathf.FloorToInt(Mathf.Max(0f, seconds));
            return $"{total / 60:00}:{total % 60:00}";
        }
    }

    /// <summary>
    /// Crisp vector geometric shape (circle / regular polygon) with a bright outline, used by the character carousel.
    /// </summary>
    public sealed class ShapePreviewGraphic : MaskableGraphic
    {
        private int _sides;
        private Color _outline = Color.white;

        public void SetShape(int sides, Color fill, Color outline)
        {
            _sides = sides;
            _outline = outline;
            color = fill;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            float radius = Mathf.Min(r.width, r.height) * 0.5f;
            if (radius <= 0f) return;

            Draw(vh, r.center, radius, _outline);
            Draw(vh, r.center, radius * 0.86f, color);
        }

        private void Draw(VertexHelper vh, Vector2 center, float radius, Color c)
        {
            if (_sides >= 3)
                VectorMeshBuilder.AddRegularPolygon(vh, center, radius, _sides, _sides == 4 ? 45f : 90f, c);
            else
                VectorMeshBuilder.AddCircle(vh, center, radius, 56, c);
        }
    }

    /// <summary>
    /// PLAY screen: carousel of playable shapes (prev / current / next previews + arrows), live stats from the
    /// CharacterDefinition, and a START RUN / UNLOCK button driven by the persistent save (points, unlocks, selection).
    /// </summary>
    public class CharacterSelectModalView
    {
        public GameObject Root { get; }
        public UnityEngine.UI.Selectable DefaultSelectable => _startButton.Button;

        private readonly List<CharacterDefinition> _roster;
        private readonly Action _onClose;
        private readonly Action _onStartRun;
        private int _index;

        private readonly ShapePreviewGraphic _prevShape;
        private readonly ShapePreviewGraphic _centerShape;
        private readonly ShapePreviewGraphic _nextShape;
        private readonly TextMeshProUGUI _nameText;
        private readonly TextMeshProUGUI _summaryText;
        private readonly TextMeshProUGUI _pointsText;
        private readonly TextMeshProUGUI _indexText;
        private readonly TextMeshProUGUI _hintText;
        private readonly TextMeshProUGUI[] _statValues = new TextMeshProUGUI[6];
        private readonly ArcadeButton _startButton;
        private readonly ArcadeButton _unlockButton;

        public CharacterSelectModalView(Transform parent, Action onClose, Action onStartRun)
        {
            _onClose = onClose;
            _onStartRun = onStartRun;
            _roster = CharacterDefinition.CreateDefaultRoster();

            RectTransform overlay = SettingsModalView.CreateModalOverlay(
                "CharacterSelectModal", parent, new Vector2(1000f, 690f), MenuTheme.Aqua, out RectTransform card);
            Root = overlay.gameObject;

            SettingsModalView.CreateModalHeader(card, "CHOOSE YOUR SHAPE", "SELECT A FIGHTER AND START A RUN", MenuTheme.Aqua);

            _pointsText = MenuTheme.CreateTmp("CharacterSelectPoints", card, "POINTS 0", 22f, MenuTheme.Orange, TextAlignmentOptions.Right);
            ArcadeLayout.TopRight(_pointsText.rectTransform, 44f, 40f, 260f, 34f);

            // Carousel row: [<]  prev  CURRENT  next  [>]
            RectTransform row = MenuTheme.CreateRect("CarouselRow", card);
            ArcadeLayout.TopStretch(row, 122f, 214f, 40f);

            ArcadeButton prevButton = ArcadeButton.Create(row, "CarouselPrevButton", "<",
                ArcadeButtonStyle.SecondaryOutlined, new Vector2(72f, 72f), null, () => Cycle(-1));
            ArcadeLayout.Center(prevButton.GetComponent<RectTransform>(), -410f, 0f, 72f, 72f);

            _prevShape = CreateShapeSlot(row, "PrevShape", -245f, 108f);
            _centerShape = CreateShapeSlot(row, "CurrentShape", 0f, 196f);
            _nextShape = CreateShapeSlot(row, "NextShape", 245f, 108f);

            ArcadeButton nextButton = ArcadeButton.Create(row, "CarouselNextButton", ">",
                ArcadeButtonStyle.SecondaryOutlined, new Vector2(72f, 72f), null, () => Cycle(1));
            ArcadeLayout.Center(nextButton.GetComponent<RectTransform>(), 410f, 0f, 72f, 72f);

            _indexText = MenuTheme.CreateTmp("CarouselIndex", row, "1 / 3", 15f, MenuTheme.TextMuted, TextAlignmentOptions.Center);
            _indexText.rectTransform.anchorMin = new Vector2(0.5f, 0f);
            _indexText.rectTransform.anchorMax = new Vector2(0.5f, 0f);
            _indexText.rectTransform.pivot = new Vector2(0.5f, 0f);
            _indexText.rectTransform.anchoredPosition = new Vector2(0f, -4f);
            _indexText.rectTransform.sizeDelta = new Vector2(120f, 22f);

            _nameText = MenuTheme.CreateTmp("CharacterName", card, "", 34f, MenuTheme.TextPrimary, TextAlignmentOptions.Center);
            ArcadeLayout.TopStretch(_nameText.rectTransform, 346f, 44f, 44f);

            _summaryText = MenuTheme.CreateTmp("CharacterSummary", card, "", 18f, MenuTheme.TextSecondary,
                TextAlignmentOptions.Center, TMPro.FontStyles.Normal);
            ArcadeLayout.TopStretch(_summaryText.rectTransform, 392f, 28f, 44f);

            // 3 x 2 stat grid (values come straight from the CharacterDefinition)
            string[] labels = { "HP", "DAMAGE", "DASH", "RANGE", "ARC", "KNOCKBACK" };
            const float cellW = 296f;
            const float cellH = 54f;
            for (int i = 0; i < labels.Length; i++)
            {
                int col = i % 3;
                int rowIdx = i / 3;
                RectTransform cell = MenuTheme.CreateRect("Stat" + labels[i], card);
                ArcadeLayout.TopLeft(cell, 44f + col * (cellW + 12f), 434f + rowIdx * (cellH + 10f), cellW, cellH);
                ArcadeLayout.AddCardBackground(cell, MenuTheme.PanelBorder, 4f, MenuTheme.WithAlpha(MenuTheme.Aqua, 0.6f));

                TextMeshProUGUI label = MenuTheme.CreateTmp("Label", cell, labels[i], 13f, MenuTheme.TextSecondary, TextAlignmentOptions.Left);
                label.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                label.rectTransform.anchorMax = new Vector2(0.55f, 0.5f);
                label.rectTransform.offsetMin = new Vector2(20f, -14f);
                label.rectTransform.offsetMax = new Vector2(0f, 14f);

                _statValues[i] = MenuTheme.CreateTmp("Value", cell, "-", 24f, MenuTheme.TextPrimary, TextAlignmentOptions.Right);
                _statValues[i].rectTransform.anchorMin = new Vector2(0.4f, 0f);
                _statValues[i].rectTransform.anchorMax = new Vector2(1f, 1f);
                _statValues[i].rectTransform.offsetMin = Vector2.zero;
                _statValues[i].rectTransform.offsetMax = new Vector2(-16f, 0f);
            }

            ArcadeButton backButton = ArcadeButton.Create(card, "CharacterSelectBackButton", "BACK",
                ArcadeButtonStyle.SecondaryOutlined, new Vector2(200f, 56f), VectorIconType.Back, () => _onClose?.Invoke());
            ArcadeLayout.BottomLeft(backButton.GetComponent<RectTransform>(), 44f, 32f);

            _startButton = ArcadeButton.Create(card, "StartRunButton", "START RUN",
                ArcadeButtonStyle.PrimaryPlay, new Vector2(320f, 64f), VectorIconType.Play, HandleStartRun);
            ArcadeLayout.BottomRight(_startButton.GetComponent<RectTransform>(), 44f, 30f);

            _unlockButton = ArcadeButton.Create(card, "UnlockButton", "UNLOCK",
                ArcadeButtonStyle.SecondaryOutlined, new Vector2(320f, 64f), VectorIconType.ChevronRight, HandleUnlock);
            ArcadeLayout.BottomRight(_unlockButton.GetComponent<RectTransform>(), 44f, 30f);

            _hintText = MenuTheme.CreateTmp("UnlockHint", card, "", 16f, MenuTheme.Orange, TextAlignmentOptions.Center);
            _hintText.rectTransform.anchorMin = new Vector2(0.5f, 0f);
            _hintText.rectTransform.anchorMax = new Vector2(0.5f, 0f);
            _hintText.rectTransform.pivot = new Vector2(0.5f, 0f);
            _hintText.rectTransform.anchoredPosition = new Vector2(-10f, 48f);
            _hintText.rectTransform.sizeDelta = new Vector2(330f, 28f);

            WireNavigation(prevButton, nextButton, backButton);

            SyncToSavedSelection();
            Refresh();
            Root.SetActive(false);
        }

        public void Show()
        {
            SyncToSavedSelection();
            Refresh();
            Root.SetActive(true);
            if (EventSystem.current != null)
            {
                GameObject target = _startButton.gameObject.activeSelf ? _startButton.gameObject : _unlockButton.gameObject;
                EventSystem.current.SetSelectedGameObject(target);
            }
        }

        public void Hide()
        {
            Root.SetActive(false);
        }

        public bool IsOpen => Root != null && Root.activeSelf;

        public void SyncToSavedSelection()
        {
            string selectedId = SaveSystem.Data.selectedCharacterId;
            _index = 0;
            for (int i = 0; i < _roster.Count; i++)
            {
                if (_roster[i].id == selectedId)
                {
                    _index = i;
                    break;
                }
            }
        }

        public void Cycle(int delta)
        {
            if (_roster.Count == 0) return;
            _index = (_index + delta + _roster.Count) % _roster.Count;
            MenuTheme.EmitSoundCue("ui_click");
            Refresh();
        }

        public void Refresh()
        {
            if (_roster.Count == 0) return;
            SaveData save = SaveSystem.Data;
            int prevIdx = (_index - 1 + _roster.Count) % _roster.Count;
            int nextIdx = (_index + 1) % _roster.Count;

            ApplyShape(_prevShape, _roster[prevIdx], save, 0.40f);
            ApplyShape(_centerShape, _roster[_index], save, 1f);
            ApplyShape(_nextShape, _roster[nextIdx], save, 0.40f);

            CharacterDefinition c = _roster[_index];
            bool unlocked = save.IsCharacterUnlocked(c.id);
            bool affordable = save.upgradePoints >= c.unlockCost;

            _pointsText.text = $"POINTS  {save.upgradePoints}";
            _indexText.text = $"{_index + 1} / {_roster.Count}";
            _nameText.text = unlocked ? c.displayName.ToUpperInvariant() : $"{c.displayName.ToUpperInvariant()}  (LOCKED)";
            _nameText.color = unlocked ? MenuTheme.TextPrimary : MenuTheme.TextSecondary;
            _summaryText.text = c.summary;

            _statValues[0].text = c.maxHp.ToString();
            _statValues[1].text = c.damage.ToString();
            _statValues[2].text = c.maxDashDistance.ToString("0.#");
            _statValues[3].text = c.swingRange.ToString("0.#");
            _statValues[4].text = c.swingAngle.ToString("0") + "\u00B0";
            _statValues[5].text = c.knockbackForce.ToString("0.#");

            _startButton.gameObject.SetActive(unlocked);
            _unlockButton.gameObject.SetActive(!unlocked);
            if (!unlocked)
            {
                _unlockButton.Label.text = affordable ? $"UNLOCK  -  {c.unlockCost} PTS" : $"LOCKED  -  {c.unlockCost} PTS";
                ArcadeLayout.SetEnabled(_unlockButton, affordable);
            }

            _hintText.text = unlocked
                ? (save.selectedCharacterId == c.id ? "SELECTED" : "")
                : (affordable ? "" : $"NEED {c.unlockCost - save.upgradePoints} MORE POINTS");
        }

        private void HandleStartRun()
        {
            CharacterDefinition c = _roster[_index];
            SaveData save = SaveSystem.Data;
            if (!save.IsCharacterUnlocked(c.id)) return;

            save.selectedCharacterId = c.id;
            SaveSystem.Save();
            _onStartRun?.Invoke();
        }

        private void HandleUnlock()
        {
            CharacterDefinition c = _roster[_index];
            SaveData save = SaveSystem.Data;
            if (save.IsCharacterUnlocked(c.id) || save.upgradePoints < c.unlockCost) return;

            save.upgradePoints -= c.unlockCost;
            save.UnlockCharacter(c.id);
            save.selectedCharacterId = c.id;
            SaveSystem.Save(); // raises OnSaveChanged -> every open menu refreshes
            Refresh();

            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(_startButton.gameObject);
        }

        private void WireNavigation(ArcadeButton prev, ArcadeButton next, ArcadeButton back)
        {
            UnityEngine.UI.Navigation Nav(UnityEngine.UI.Selectable left, UnityEngine.UI.Selectable right,
                UnityEngine.UI.Selectable up, UnityEngine.UI.Selectable down)
            {
                return new UnityEngine.UI.Navigation
                {
                    mode = UnityEngine.UI.Navigation.Mode.Explicit,
                    selectOnLeft = left,
                    selectOnRight = right,
                    selectOnUp = up,
                    selectOnDown = down
                };
            }

            prev.Button.navigation = Nav(next.Button, next.Button, back.Button, _startButton.Button);
            next.Button.navigation = Nav(prev.Button, prev.Button, _startButton.Button, _startButton.Button);
            back.Button.navigation = Nav(_startButton.Button, _startButton.Button, prev.Button, prev.Button);
            _startButton.Button.navigation = Nav(back.Button, back.Button, next.Button, back.Button);
            _unlockButton.Button.navigation = Nav(back.Button, back.Button, next.Button, back.Button);
        }

        private static ShapePreviewGraphic CreateShapeSlot(RectTransform row, string name, float x, float size)
        {
            RectTransform rt = MenuTheme.CreateRect(name, row);
            ArcadeLayout.Center(rt, x, 6f, size, size);
            ShapePreviewGraphic g = rt.gameObject.AddComponent<ShapePreviewGraphic>();
            g.raycastTarget = false;
            return g;
        }

        private static void ApplyShape(ShapePreviewGraphic g, CharacterDefinition def, SaveData save, float alpha)
        {
            bool unlocked = save.IsCharacterUnlocked(def.id);
            Color fill = unlocked ? def.bodyColor : MenuTheme.TextMuted;
            Color outline = unlocked ? MenuTheme.TextPrimary : MenuTheme.PanelBorder;
            fill.a = alpha;
            outline.a = alpha;
            g.SetShape(def.shapeSides, fill, outline);
        }
    }

    /// <summary>
    /// UPGRADES screen: persistent EXP Boost and Extra Rerolls purchases (costs/caps unchanged from the save design).
    /// </summary>
    public class UpgradesModalView
    {
        public const int MaxExpBonusLevel = 5;
        public const int MaxRerollLevel = 3;

        public GameObject Root { get; }
        public UnityEngine.UI.Selectable DefaultSelectable => _expBuy.Button;

        private readonly TextMeshProUGUI _pointsText;
        private readonly TextMeshProUGUI _expLevelText;
        private readonly TextMeshProUGUI _expEffectText;
        private readonly TextMeshProUGUI _rerollLevelText;
        private readonly TextMeshProUGUI _rerollEffectText;
        private readonly ArcadeButton _expBuy;
        private readonly ArcadeButton _rerollBuy;

        public static int ExpCost(int level) => 5 + level * 5;
        public static int RerollCost(int level) => 8 + level * 6;

        public UpgradesModalView(Transform parent, Action onClose)
        {
            RectTransform overlay = SettingsModalView.CreateModalOverlay(
                "UpgradesModal", parent, new Vector2(780f, 590f), MenuTheme.Orange, out RectTransform card);
            Root = overlay.gameObject;

            SettingsModalView.CreateModalHeader(card, "UPGRADES", "PERMANENT BONUSES FOR EVERY RUN", MenuTheme.Orange);

            _pointsText = MenuTheme.CreateTmp("UpgradesPoints", card, "POINTS 0", 22f, MenuTheme.Orange, TextAlignmentOptions.Right);
            ArcadeLayout.TopRight(_pointsText.rectTransform, 44f, 40f, 260f, 34f);

            _expBuy = CreateRow(card, "ExpBoostRow", "EXP BOOST", "+10% EXP gained per level", 128f,
                MenuTheme.Aqua, "ExpBoostBuyButton", BuyExp, out _expLevelText, out _expEffectText);
            _rerollBuy = CreateRow(card, "ExtraRerollsRow", "EXTRA REROLLS", "+1 level-up reroll per level", 276f,
                MenuTheme.Orange, "RerollBuyButton", BuyReroll, out _rerollLevelText, out _rerollEffectText);

            ArcadeButton back = ArcadeButton.Create(card, "UpgradesBackButton", "BACK",
                ArcadeButtonStyle.PrimaryPlay, new Vector2(204f, 56f), VectorIconType.Back, () => onClose?.Invoke());
            ArcadeLayout.BottomRight(back.GetComponent<RectTransform>(), 44f, 32f);

            _expBuy.Button.navigation = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnDown = _rerollBuy.Button,
                selectOnUp = back.Button
            };
            _rerollBuy.Button.navigation = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnUp = _expBuy.Button,
                selectOnDown = back.Button
            };
            back.Button.navigation = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnUp = _rerollBuy.Button,
                selectOnDown = _expBuy.Button
            };

            Refresh();
            Root.SetActive(false);
        }

        public void Show()
        {
            Refresh();
            Root.SetActive(true);
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(DefaultSelectable.gameObject);
        }

        public void Hide()
        {
            Root.SetActive(false);
        }

        public void Refresh()
        {
            SaveData save = SaveSystem.Data;
            _pointsText.text = $"POINTS  {save.upgradePoints}";

            bool expMax = save.expBonusLevel >= MaxExpBonusLevel;
            _expLevelText.text = $"LEVEL {save.expBonusLevel} / {MaxExpBonusLevel}";
            _expEffectText.text = $"CURRENT: +{save.expBonusLevel * 10}% EXP";
            ApplyBuyState(_expBuy, expMax, ExpCost(save.expBonusLevel), save.upgradePoints);

            bool rerollMax = save.extraRerollLevel >= MaxRerollLevel;
            _rerollLevelText.text = $"LEVEL {save.extraRerollLevel} / {MaxRerollLevel}";
            _rerollEffectText.text = $"CURRENT: +{save.extraRerollLevel} REROLL{(save.extraRerollLevel == 1 ? "" : "S")}";
            ApplyBuyState(_rerollBuy, rerollMax, RerollCost(save.extraRerollLevel), save.upgradePoints);
        }

        private static void ApplyBuyState(ArcadeButton button, bool maxed, int cost, int points)
        {
            button.Label.text = maxed ? "MAX LEVEL" : $"BUY  -  {cost} PTS";
            ArcadeLayout.SetEnabled(button, !maxed && points >= cost);
        }

        private void BuyExp()
        {
            SaveData save = SaveSystem.Data;
            int cost = ExpCost(save.expBonusLevel);
            if (save.expBonusLevel >= MaxExpBonusLevel || save.upgradePoints < cost) return;
            save.upgradePoints -= cost;
            save.expBonusLevel++;
            SaveSystem.Save();
            Refresh();
        }

        private void BuyReroll()
        {
            SaveData save = SaveSystem.Data;
            int cost = RerollCost(save.extraRerollLevel);
            if (save.extraRerollLevel >= MaxRerollLevel || save.upgradePoints < cost) return;
            save.upgradePoints -= cost;
            save.extraRerollLevel++;
            SaveSystem.Save();
            Refresh();
        }

        private static ArcadeButton CreateRow(
            RectTransform card, string rowName, string title, string description, float top, Color accent,
            string buyButtonName, UnityEngine.Events.UnityAction onBuy,
            out TextMeshProUGUI levelText, out TextMeshProUGUI effectText)
        {
            RectTransform row = MenuTheme.CreateRect(rowName, card);
            ArcadeLayout.TopStretch(row, top, 132f, 44f);
            ArcadeLayout.AddCardBackground(row, MenuTheme.PanelBorder, 5f, accent);

            TextMeshProUGUI titleTmp = MenuTheme.CreateTmp("Title", row, title, 26f, MenuTheme.TextPrimary, TextAlignmentOptions.Left);
            ArcadeLayout.TopLeft(titleTmp.rectTransform, 26f, 14f, 330f, 34f);

            TextMeshProUGUI descTmp = MenuTheme.CreateTmp("Description", row, description, 16f, MenuTheme.TextSecondary,
                TextAlignmentOptions.Left, TMPro.FontStyles.Normal);
            ArcadeLayout.TopLeft(descTmp.rectTransform, 26f, 50f, 330f, 24f);

            levelText = MenuTheme.CreateTmp("Level", row, "", 17f, accent, TextAlignmentOptions.Left);
            ArcadeLayout.TopLeft(levelText.rectTransform, 26f, 78f, 170f, 24f);

            effectText = MenuTheme.CreateTmp("Effect", row, "", 15f, MenuTheme.TextMuted, TextAlignmentOptions.Left);
            ArcadeLayout.TopLeft(effectText.rectTransform, 26f, 100f, 330f, 22f);

            ArcadeButton buy = ArcadeButton.Create(row, buyButtonName, "BUY", ArcadeButtonStyle.SecondaryOutlined,
                new Vector2(230f, 56f), null, onBuy);
            RectTransform buyRt = buy.GetComponent<RectTransform>();
            buyRt.anchorMin = new Vector2(1f, 0.5f);
            buyRt.anchorMax = new Vector2(1f, 0.5f);
            buyRt.pivot = new Vector2(1f, 0.5f);
            buyRt.anchoredPosition = new Vector2(-24f, 0f);
            return buy;
        }
    }

    /// <summary>
    /// Generic two-button confirmation dialog (used for the destructive RESET SAVE confirmation).
    /// </summary>
    public class ConfirmModalView
    {
        public GameObject Root { get; }
        public UnityEngine.UI.Selectable DefaultSelectable { get; }

        public ConfirmModalView(
            Transform parent, string modalName, string title, string subtitle, string body,
            string confirmLabel, string cancelButtonName, string confirmButtonName,
            Action onCancel, Action onConfirm)
        {
            RectTransform overlay = SettingsModalView.CreateModalOverlay(modalName, parent, new Vector2(600f, 340f), MenuTheme.Coral, out RectTransform card);
            Root = overlay.gameObject;

            SettingsModalView.CreateModalHeader(card, title, subtitle, MenuTheme.Coral);

            TextMeshProUGUI bodyTmp = MenuTheme.CreateTmp("Prompt", card, body, 19f, MenuTheme.TextSecondary,
                TextAlignmentOptions.TopLeft, TMPro.FontStyles.Normal, wrap: true);
            ArcadeLayout.Fill(bodyTmp.rectTransform, 44f, 110f, 44f, 124f);

            ArcadeButton cancel = ArcadeButton.Create(card, cancelButtonName, "CANCEL",
                ArcadeButtonStyle.SecondaryOutlined, new Vector2(210f, 54f), null, () => onCancel?.Invoke());
            ArcadeLayout.BottomLeft(cancel.GetComponent<RectTransform>(), 44f, 34f);

            ArcadeButton confirm = ArcadeButton.Create(card, confirmButtonName, confirmLabel,
                ArcadeButtonStyle.Danger, new Vector2(240f, 54f), VectorIconType.Restart, () => onConfirm?.Invoke());
            ArcadeLayout.BottomRight(confirm.GetComponent<RectTransform>(), 44f, 34f);

            cancel.Button.navigation = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnLeft = confirm.Button,
                selectOnRight = confirm.Button
            };
            confirm.Button.navigation = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnLeft = cancel.Button,
                selectOnRight = cancel.Button
            };

            DefaultSelectable = cancel.Button; // safe default: never preselect the destructive action
            Root.SetActive(false);
        }

        public void Show()
        {
            Root.SetActive(true);
            if (EventSystem.current != null && DefaultSelectable != null)
                EventSystem.current.SetSelectedGameObject(DefaultSelectable.gameObject);
        }

        public void Hide()
        {
            Root.SetActive(false);
        }
    }
}
