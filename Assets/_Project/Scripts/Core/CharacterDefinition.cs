using System.Collections.Generic;
using UnityEngine;

namespace ShapeNSlash.Core
{
    /// <summary>
    /// Defines a playable geometric character (body shape, starting HP, dash profile, and weapon arc).
    /// </summary>
    [CreateAssetMenu(fileName = "Char_New", menuName = "ShapeNSlash/Configs/Character Definition")]
    public class CharacterDefinition : ScriptableObject
    {
        public string id = "circle_blade";
        public string displayName = "Circle — Blade";
        [TextArea(1, 2)] public string summary = "Balanced dash & wide forward slash.";
        [Range(0, 8)] public int shapeSides = 0; // 0 = Circle
        public Color bodyColor = new Color(0.08f, 0.58f, 0.95f, 1f);
        public Color slashColor = new Color(0.08f, 0.45f, 0.9f, 0.92f);
        public int unlockCost = 0;

        [Header("Base Stats")]
        public int maxHp = 3;
        public float minDashDistance = 1.5f;
        public float maxDashDistance = 5.0f;
        public float dashDuration = 0.16f;
        public int damage = 1;
        public float swingRange = 3.2f;
        public float swingAngle = 140f;
        public float knockbackForce = 7f;

        public static List<CharacterDefinition> CreateDefaultRoster()
        {
            return new List<CharacterDefinition>
            {
                Create("circle_blade", "Circle • Blade", "Balanced dash & 140° slash arc.",
                    0, new Color(0.118f, 0.910f, 0.961f, 1f), new Color(0.06f, 0.72f, 0.88f, 0.95f),
                    0, 3, 1.5f, 5.0f, 0.16f, 1, 3.2f, 140f, 7f),

                Create("triangle_spear", "Triangle • Spear", "Long piercing dash & narrow 55° lunge (+2 DMG).",
                    3, new Color(0.06f, 0.76f, 0.62f, 1f), new Color(0.04f, 0.60f, 0.48f, 0.95f),
                    10, 3, 2.0f, 6.6f, 0.15f, 2, 4.2f, 55f, 8.5f),

                Create("square_hammer", "Square • Hammer", "Heavy hull (4 HP) & 360° shockwave slam (+2 DMG).",
                    4, new Color(0.608f, 0.318f, 1.00f, 1f), new Color(0.45f, 0.22f, 0.85f, 0.94f),
                    15, 4, 1.2f, 3.8f, 0.18f, 2, 3.4f, 360f, 12f)
            };
        }

        public static CharacterDefinition FindById(string id)
        {
            List<CharacterDefinition> roster = CreateDefaultRoster();
            foreach (CharacterDefinition c in roster)
            {
                if (c.id == id) return c;
            }
            return roster[0];
        }

        private static CharacterDefinition Create(
            string id, string name, string summary, int sides,
            Color body, Color slash, int cost, int hp,
            float minDash, float maxDash, float dashDur,
            int dmg, float range, float angle, float kb)
        {
            CharacterDefinition def = CreateInstance<CharacterDefinition>();
            def.id = id;
            def.displayName = name;
            def.summary = summary;
            def.shapeSides = sides;
            def.bodyColor = body;
            def.slashColor = slash;
            def.unlockCost = cost;
            def.maxHp = hp;
            def.minDashDistance = minDash;
            def.maxDashDistance = maxDash;
            def.dashDuration = dashDur;
            def.damage = dmg;
            def.swingRange = range;
            def.swingAngle = angle;
            def.knockbackForce = kb;
            return def;
        }
    }
}
