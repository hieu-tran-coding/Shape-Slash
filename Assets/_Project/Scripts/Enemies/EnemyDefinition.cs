using System.Collections.Generic;
using UnityEngine;

namespace ShapeNSlash.Enemies
{
    public enum EnemyBehaviorType
    {
        FastSwarm,     // 1 HP Circle — fast, spawns in groups of 4
        MediumPair,    // 2 HP Circle — medium speed, spawns in pairs
        RangedShooter, // 3 HP Triangle — keeps distance, shoots projectiles
        Bruiser,       // 4 HP Square — medium speed, sturdy
        Exploder,      // 5 HP Pentagon — explodes after death
        Regenerator    // 6 HP Hexagon — slow, regenerates HP if not hit continuously
    }

    /// <summary>
    /// Data-driven configuration for each geometric enemy type (GDD §4.5: Sides = HP).
    /// </summary>
    [CreateAssetMenu(fileName = "Enemy_New", menuName = "ShapeNSlash/Configs/Enemy Definition")]
    public class EnemyDefinition : ScriptableObject
    {
        [Header("Identity & Visuals")]
        public string id;
        public string displayName;
        [Range(0, 10)] public int shapeSides = 0; // 0 = Circle
        public Color color = new Color(0.9f, 0.25f, 0.25f, 1f);
        [Min(0.4f)] public float scale = 1f;

        [Header("Core Stats")]
        [Min(1)] public int maxHp = 1;
        [Min(0.1f)] public float moveSpeed = 2.5f;
        [Min(1)] public int contactDamage = 1;
        [Min(0)] public int expValue = 15;
        public EnemyBehaviorType behaviorType = EnemyBehaviorType.MediumPair;

        [Header("Ranged (Triangle)")]
        public float preferredRange = 5.5f;
        public float fireInterval = 2.4f;
        public float projectileSpeed = 6f;

        [Header("Exploder (Pentagon)")]
        public float explosionRadius = 2.6f;
        public float explosionDelay = 0.65f;

        [Header("Regenerator (Hexagon)")]
        public float regenDelay = 2.5f;
        public float regenInterval = 1.6f;

        public static List<EnemyDefinition> CreateDefaultRoster()
        {
            return new List<EnemyDefinition>
            {
                Create("circle_1", "Swift Circle", 0, 1, 3.6f, 1, 10, 0.72f,
                    new Color(0.95f, 0.55f, 0.15f, 1f), EnemyBehaviorType.FastSwarm),

                Create("circle_2", "Pair Circle", 0, 2, 2.6f, 1, 16, 0.88f,
                    new Color(0.92f, 0.36f, 0.22f, 1f), EnemyBehaviorType.MediumPair),

                Create("triangle_3", "Ranged Triangle", 3, 3, 2.1f, 1, 24, 1.0f,
                    new Color(0.88f, 0.22f, 0.48f, 1f), EnemyBehaviorType.RangedShooter),

                Create("square_4", "Iron Square", 4, 4, 2.25f, 1, 30, 1.08f,
                    new Color(0.75f, 0.18f, 0.24f, 1f), EnemyBehaviorType.Bruiser),

                Create("pentagon_5", "Blast Pentagon", 5, 5, 2.0f, 1, 40, 1.2f,
                    new Color(0.58f, 0.22f, 0.82f, 1f), EnemyBehaviorType.Exploder),

                Create("hexagon_6", "Regen Hexagon", 6, 6, 1.55f, 1, 55, 1.32f,
                    new Color(0.18f, 0.55f, 0.42f, 1f), EnemyBehaviorType.Regenerator)
            };
        }

        private static EnemyDefinition Create(
            string id,
            string displayName,
            int sides,
            int hp,
            float speed,
            int dmg,
            int exp,
            float scale,
            Color color,
            EnemyBehaviorType behavior)
        {
            EnemyDefinition def = CreateInstance<EnemyDefinition>();
            def.id = id;
            def.displayName = displayName;
            def.shapeSides = sides;
            def.maxHp = hp;
            def.moveSpeed = speed;
            def.contactDamage = dmg;
            def.expValue = exp;
            def.scale = scale;
            def.color = color;
            def.behaviorType = behavior;
            return def;
        }
    }
}
