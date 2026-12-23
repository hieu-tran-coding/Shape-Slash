using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShapeNSlash.Progression
{
    public enum UpgradeRarity
    {
        Common,
        Rare
    }

    public enum UpgradeStatType
    {
        Damage,
        SwingRange,
        SwingAngle,
        DashDistance,
        KnockbackForce,
        PickupRadius,
        Heal,
        MaxHp,
        ExpGainMultiplier
    }

    [Serializable]
    public struct StatModifier
    {
        public UpgradeStatType statType;
        public float delta;
    }

    /// <summary>
    /// Data-driven upgrade definition supporting pure buffs (Common) and stronger trade-off upgrades (Rare).
    /// </summary>
    [CreateAssetMenu(fileName = "Upg_New", menuName = "ShapeNSlash/Configs/Upgrade Definition")]
    public class UpgradeDefinition : ScriptableObject
    {
        public string id;
        public string title;
        [TextArea(1, 2)] public string description;
        public UpgradeRarity rarity = UpgradeRarity.Common;
        public bool isTradeOff;
        public List<StatModifier> modifiers = new List<StatModifier>();

        public static UpgradeDefinition CreateRuntime(
            string id,
            string title,
            UpgradeRarity rarity,
            bool isTradeOff,
            string description,
            params StatModifier[] mods)
        {
            UpgradeDefinition def = CreateInstance<UpgradeDefinition>();
            def.id = id;
            def.title = title;
            def.rarity = rarity;
            def.isTradeOff = isTradeOff;
            def.description = description;
            def.modifiers = new List<StatModifier>(mods);
            return def;
        }
    }
}
