using UnityEngine;

namespace ShapeNSlash.Core
{
    /// <summary>
    /// Smoothly keeps the target centered in the orthographic 2D camera, with optional screen shake (off by default per GDD §9.4).
    /// </summary>
    public class CameraFollow2D : MonoBehaviour
    {
        [Header("Follow")]
        [SerializeField] private Transform target;
        [SerializeField] private float smoothTime = 0.1f;

        [Header("Screen Shake (Optional)")]
        [SerializeField] private bool enableScreenShake = false;
        [SerializeField] private float shakeDecay = 3f;

        private Vector3 _velocity;
        private float _shakeTrauma;
        private float _initialZ = -10f;

        public bool EnableScreenShake
        {
            get => enableScreenShake;
            set => enableScreenShake = value;
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        public void AddShake(float trauma)
        {
            if (!enableScreenShake) return;
            _shakeTrauma = Mathf.Clamp01(_shakeTrauma + trauma);
        }

        private void Awake()
        {
            _initialZ = transform.position.z;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desired = new Vector3(target.position.x, target.position.y, _initialZ);
            Vector3 smoothed = Vector3.SmoothDamp(transform.position, desired, ref _velocity, smoothTime);

            if (enableScreenShake && _shakeTrauma > 0f)
            {
                float shakeAmount = _shakeTrauma * _shakeTrauma * 0.35f;
                Vector2 offset = Random.insideUnitCircle * shakeAmount;
                smoothed.x += offset.x;
                smoothed.y += offset.y;
                _shakeTrauma = Mathf.Max(0f, _shakeTrauma - shakeDecay * Time.unscaledDeltaTime);
            }

            transform.position = smoothed;
        }
    }
}
