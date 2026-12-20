using UnityEngine;

namespace ShapeNSlash.Core
{
    /// <summary>
    /// Tunable parameters for the drag-and-release slingshot movement (MEC-01).
    /// </summary>
    [CreateAssetMenu(fileName = "Config_Slingshot", menuName = "ShapeNSlash/Configs/Slingshot Config")]
    public class SlingshotConfig : ScriptableObject
    {
        [Header("Drag Input")]
        [Tooltip("Minimum drag distance in screen pixels before aiming activates.")]
        [Min(0f)]
        public float dragDeadzonePixels = 18f;

        [Tooltip("Drag distance in screen pixels that maps to maximum dash distance.")]
        [Min(10f)]
        public float maxDragPixels = 220f;

        [Tooltip("If true, pulling backward launches forward (classic slingshot). If false, drags directly toward target.")]
        public bool invertPullDirection = true;

        [Header("Dash Physics")]
        [Tooltip("Minimum world-unit dash distance when just past the deadzone.")]
        [Min(0.1f)]
        public float minDashDistance = 1.5f;

        [Tooltip("Maximum world-unit dash distance at full pull (GDD baseline: 5 units).")]
        [Min(0.5f)]
        public float maxDashDistance = 5f;

        [Tooltip("Duration of a full dash in seconds.")]
        [Min(0.05f)]
        public float dashDuration = 0.16f;

        [Tooltip("Normalized progress curve over dashDuration (fast start, smooth settle).")]
        public AnimationCurve dashEaseCurve = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 2.5f),
            new Keyframe(0.6f, 0.88f, 0.6f, 0.6f),
            new Keyframe(1f, 1f, 0f, 0f)
        );

        [Header("Invulnerability")]
        [Tooltip("Extra grace invulnerability seconds after dash ends.")]
        [Min(0f)]
        public float postDashGraceSeconds = 0.05f;
    }
}
