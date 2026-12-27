using System;
using System.Collections.Generic;
using UnityEngine;
using ShapeNSlash.Core;
using ShapeNSlash.Player;

namespace ShapeNSlash.Progression
{
    /// <summary>
    /// Orchestrates level-up pauses, rolls 3 random upgrade choices (with optional rerolls),
    /// and applies chosen modifiers to runtime player stats without mutating ScriptableObject assets.
    /// </summary>
    public class UpgradeManager : MonoBehaviour
    {
        [Header("Pool & Rerolls")]
        [SerializeField] private List<UpgradeDefinition> upgradePool = new List<UpgradeDefinition>();
        [SerializeField] [Min(0)] private int startingRerolls = 2;
        [SerializeField] [Range(2, 4)] private int choicesPerLevelUp = 3;

        [Header("References")]
        [SerializeField] private ExpManager expManager;
        [SerializeField] private SlingshotController slingshot;
        [SerializeField] private BladeSlashWeapon weapon;
        [SerializeField] private PlayerHealth playerHealth;

        public event Action<IReadOnlyList<UpgradeDefinition>, int> OnChoicesPresented; // (choices, rerollsLeft)
        public event Action OnSelectionClosed;

        public bool IsSelectionOpen { get; private set; }
        public int RerollsRemaining { get; private set; }

        public void AddBonusRerolls(int bonus)
        {
            if (bonus <= 0) return;
            RerollsRemaining += bonus;
        }

        private int _pendingLevelUps;
        private readonly List<UpgradeDefinition> _currentChoices = new List<UpgradeDefinition>();

        private void Awake()
        {
            if (expManager == null) expManager = GetComponent<ExpManager>();
            if (slingshot == null) slingshot = GetComponent<SlingshotController>();
            if (weapon == null) weapon = GetComponent<BladeSlashWeapon>();
            if (playerHealth == null) playerHealth = GetComponent<PlayerHealth>();

            RerollsRemaining = startingRerolls;

            if (upgradePool == null || upgradePool.Count == 0)
                upgradePool = BuildDefaultPool();
        }

        private void OnEnable()
        {
            if (expManager != null)
                expManager.OnLevelUp += HandleLevelUp;
        }

        private void OnDisable()
        {
            if (expManager != null)
                expManager.OnLevelUp -= HandleLevelUp;

            if (IsSelectionOpen)
                Time.timeScale = 1f;
        }

        private void HandleLevelUp(int newLevel)
        {
            _pendingLevelUps++;
            if (!IsSelectionOpen)
                OpenNextLevelUp();
        }

        public void SelectUpgrade(int index)
        {
            if (!IsSelectionOpen) return;
            if (index < 0 || index >= _currentChoices.Count) return;

            ApplyUpgrade(_currentChoices[index]);
            _pendingLevelUps = Mathf.Max(0, _pendingLevelUps - 1);

            if (_pendingLevelUps > 0)
            {
                RollAndPresentChoices();
            }
            else
            {
                IsSelectionOpen = false;
                Time.timeScale = 1f;
                OnSelectionClosed?.Invoke();
            }
        }

        public void RerollChoices()
        {
            if (!IsSelectionOpen || RerollsRemaining <= 0) return;

            RerollsRemaining--;
            RollAndPresentChoices();
        }

        private void OpenNextLevelUp()
        {
            IsSelectionOpen = true;
            Time.timeScale = 0f;
            RollAndPresentChoices();
        }

        private void RollAndPresentChoices()
        {
            _currentChoices.Clear();

            List<UpgradeDefinition> candidates = new List<UpgradeDefinition>(upgradePool);
            int targetCount = Mathf.Min(choicesPerLevelUp, candidates.Count);

            for (int i = 0; i < targetCount; i++)
            {
                int pick = UnityEngine.Random.Range(0, candidates.Count);
                _currentChoices.Add(candidates[pick]);
                candidates.RemoveAt(pick);
            }

            OnChoicesPresented?.Invoke(_currentChoices, RerollsRemaining);
        }

        private void ApplyUpgrade(UpgradeDefinition upgrade)
        {
            if (upgrade == null || upgrade.modifiers == null) return;

            foreach (StatModifier mod in upgrade.modifiers)
            {
                ApplyModifier(mod);
            }
        }

        private void ApplyModifier(StatModifier mod)
        {
            WeaponConfig wpnCfg = weapon != null ? weapon.RuntimeConfig : null;
            SlingshotConfig dashCfg = slingshot != null ? slingshot.RuntimeConfig : null;

            switch (mod.statType)
            {
                case UpgradeStatType.Damage:
                    if (wpnCfg != null)
                        wpnCfg.damage = Mathf.Max(1, wpnCfg.damage + Mathf.RoundToInt(mod.delta));
                    break;
                case UpgradeStatType.SwingRange:
                    if (wpnCfg != null)
                        wpnCfg.swingRange = Mathf.Max(1.2f, wpnCfg.swingRange + mod.delta);
                    break;
                case UpgradeStatType.SwingAngle:
                    if (wpnCfg != null)
                        wpnCfg.swingAngle = Mathf.Clamp(wpnCfg.swingAngle + mod.delta, 45f, 360f);
                    break;
                case UpgradeStatType.DashDistance:
                    if (dashCfg != null)
                        dashCfg.maxDashDistance = Mathf.Max(2f, dashCfg.maxDashDistance + mod.delta);
                    break;
                case UpgradeStatType.KnockbackForce:
                    if (wpnCfg != null)
                        wpnCfg.knockbackForce = Mathf.Max(0f, wpnCfg.knockbackForce + mod.delta);
                    break;
                case UpgradeStatType.PickupRadius:
                    if (expManager != null)
                        expManager.AddPickupRadius(mod.delta);
                    break;
                case UpgradeStatType.Heal:
                    if (playerHealth != null)
                        playerHealth.Heal(Mathf.RoundToInt(mod.delta));
                    break;
                case UpgradeStatType.MaxHp:
                    if (playerHealth != null)
                        playerHealth.AddMaxHp(Mathf.RoundToInt(mod.delta), mod.delta > 0f);
                    break;
                case UpgradeStatType.ExpGainMultiplier:
                    if (expManager != null)
                        expManager.AddExpGainMultiplier(mod.delta);
                    break;
            }
        }

        private static List<UpgradeDefinition> BuildDefaultPool()
        {
            return new List<UpgradeDefinition>
            {
                UpgradeDefinition.CreateRuntime(
                    "sharp_edge", "Sharp Edge", UpgradeRarity.Common, false,
                    "+1 Slash Damage",
                    new StatModifier { statType = UpgradeStatType.Damage, delta = 1f }),

                UpgradeDefinition.CreateRuntime(
                    "wide_arc", "Wide Arc", UpgradeRarity.Common, false,
                    "+35° Slash Angle\n+0.4 Swing Range",
                    new StatModifier { statType = UpgradeStatType.SwingAngle, delta = 35f },
                    new StatModifier { statType = UpgradeStatType.SwingRange, delta = 0.4f }),

                UpgradeDefinition.CreateRuntime(
                    "long_sling", "Elastic Sling", UpgradeRarity.Common, false,
                    "+1.2 Max Dash Distance",
                    new StatModifier { statType = UpgradeStatType.DashDistance, delta = 1.2f }),

                UpgradeDefinition.CreateRuntime(
                    "exp_magnet", "Shape Magnet", UpgradeRarity.Common, false,
                    "+1.8 Pickup Radius\n+15% EXP Gain",
                    new StatModifier { statType = UpgradeStatType.PickupRadius, delta = 1.8f },
                    new StatModifier { statType = UpgradeStatType.ExpGainMultiplier, delta = 0.15f }),

                UpgradeDefinition.CreateRuntime(
                    "vital_patch", "Vital Repair", UpgradeRarity.Common, false,
                    "Heal 1 HP",
                    new StatModifier { statType = UpgradeStatType.Heal, delta = 1f }),

                UpgradeDefinition.CreateRuntime(
                    "heavy_impact", "Heavy Impact", UpgradeRarity.Common, false,
                    "+3.5 Knockback\n+0.6 Swing Range",
                    new StatModifier { statType = UpgradeStatType.KnockbackForce, delta = 3.5f },
                    new StatModifier { statType = UpgradeStatType.SwingRange, delta = 0.6f }),

                UpgradeDefinition.CreateRuntime(
                    "glass_cannon", "Glass Cannon", UpgradeRarity.Rare, true,
                    "+2 Slash Damage\n-1 Max HP",
                    new StatModifier { statType = UpgradeStatType.Damage, delta = 2f },
                    new StatModifier { statType = UpgradeStatType.MaxHp, delta = -1f }),

                UpgradeDefinition.CreateRuntime(
                    "greatsword", "Colossus Blade", UpgradeRarity.Rare, true,
                    "+1.5 Swing Range\n+60° Slash Angle\n-0.8 Max Dash",
                    new StatModifier { statType = UpgradeStatType.SwingRange, delta = 1.5f },
                    new StatModifier { statType = UpgradeStatType.SwingAngle, delta = 60f },
                    new StatModifier { statType = UpgradeStatType.DashDistance, delta = -0.8f }),

                UpgradeDefinition.CreateRuntime(
                    "iron_hull", "Reinforced Hull", UpgradeRarity.Rare, true,
                    "+1 Max HP & Heal 1\n-20° Slash Angle",
                    new StatModifier { statType = UpgradeStatType.MaxHp, delta = 1f },
                    new StatModifier { statType = UpgradeStatType.SwingAngle, delta = -20f })
            };
        }
    }
}
