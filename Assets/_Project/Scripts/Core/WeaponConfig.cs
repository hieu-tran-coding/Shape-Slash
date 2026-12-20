using UnityEngine;

namespace ShapeNSlash.Core
{
    /// <summary>
    /// Tunable parameters for melee/blade weapon attacks.
    /// </summary>
    [CreateAssetMenu(fileName = "Config_Weapon", menuName = "ShapeNSlash/Configs/Weapon Config")]
    public class WeaponConfig : ScriptableObject
    {
        [Header("Combat Stats")]
        [Tooltip("Base damage per slash (GDD baseline: 1).")]
        [Min(1)]
        public int damage = 1;

        [Tooltip("Slash reach radius in world units (GDD baseline: 5).")]
        [Min(0.5f)]
        public float swingRange = 3.2f;

        [Tooltip("Total cone angle of the slash arc in degrees.")]
        [Range(30f, 360f)]
        public float swingAngle = 140f;

        [Tooltip("Impulse knockback applied to hit targets.")]
        [Min(0f)]
        public float knockbackForce = 7f;

        [Header("Game Feel")]
        [Tooltip("Brief freeze-frame duration on hit (seconds). 0 disables hitstop.")]
        [Range(0f, 0.1f)]
        public float hitstopDuration = 0.025f;

        [Tooltip("Duration of the visual slash arc trail (seconds).")]
        [Min(0.04f)]
        public float slashVfxDuration = 0.14f;
    }
}
