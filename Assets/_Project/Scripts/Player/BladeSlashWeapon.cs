using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ShapeNSlash.Core;
using ShapeNSlash.Enemies;

namespace ShapeNSlash.Player
{
    /// <summary>
    /// Starter Blade weapon: auto-slashes in the dash direction when the player releases a slingshot dash.
    /// </summary>
    [RequireComponent(typeof(SlingshotController))]
    public class BladeSlashWeapon : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private WeaponConfig config;
        [SerializeField] private LayerMask enemyLayerMask = ~0;

        [Header("Slash VFX")]
        [SerializeField] private LineRenderer slashArcRenderer;
        [SerializeField] private Color slashColor = new Color(0.08f, 0.45f, 0.9f, 0.92f);

        private SlingshotController _slingshot;
        private CameraFollow2D _cameraFollow;
        private Coroutine _vfxRoutine;
        private readonly HashSet<IDamageable> _hitTargetsThisSwing = new HashSet<IDamageable>();

        public WeaponConfig RuntimeConfig => config;

        public void SetSlashColor(Color color)
        {
            slashColor = color;
        }

        public void SetConfig(WeaponConfig newConfig)
        {
            config = newConfig != null ? Instantiate(newConfig) : ScriptableObject.CreateInstance<WeaponConfig>();
        }

        private void Awake()
        {
            _slingshot = GetComponent<SlingshotController>();
            config = config != null ? Instantiate(config) : ScriptableObject.CreateInstance<WeaponConfig>();

            if (Camera.main != null)
                _cameraFollow = Camera.main.GetComponent<CameraFollow2D>();

            SetupSlashArcRenderer();
        }

        private void OnEnable()
        {
            if (_slingshot != null)
                _slingshot.OnDashStarted += HandleDashStarted;
        }

        private void OnDisable()
        {
            if (_slingshot != null)
                _slingshot.OnDashStarted -= HandleDashStarted;
        }

        private void HandleDashStarted(Vector2 dashDir, float dashDistance)
        {
            _hitTargetsThisSwing.Clear();
            CheckSlashHits(dashDir);
            PlaySlashVfx(dashDir);
        }

        private void FixedUpdate()
        {
            if (_slingshot != null && _slingshot.IsDashing)
            {
                CheckSlashHits(_slingshot.LastDashDirection);
            }
        }

        private void CheckSlashHits(Vector2 direction)
        {
            // Offset check slightly forward along the dash so slashes feel generous and responsive
            Vector2 origin = (Vector2)transform.position + direction * (config.swingRange * 0.25f);
            Collider2D[] hits = Physics2D.OverlapCircleAll(origin, config.swingRange, enemyLayerMask);

            float halfAngle = config.swingAngle * 0.5f;
            bool landedHit = false;

            foreach (Collider2D col in hits)
            {
                if (col.gameObject == gameObject) continue;

                IDamageable damageable = col.GetComponentInParent<IDamageable>();
                if (damageable == null || !damageable.IsAlive) continue;

                if (_hitTargetsThisSwing.Contains(damageable)) continue;

                Vector2 toTarget = ((Vector2)col.transform.position - (Vector2)transform.position);
                float angle = toTarget.sqrMagnitude > 0.001f ? Vector2.Angle(direction, toTarget.normalized) : 0f;

                if (angle <= halfAngle || toTarget.magnitude <= 0.9f)
                {
                    _hitTargetsThisSwing.Add(damageable);
                    Vector2 hitDir = toTarget.sqrMagnitude > 0.001f ? toTarget.normalized : direction;
                    damageable.TakeDamage(config.damage, hitDir, config.knockbackForce);
                    landedHit = true;
                }
            }

            if (landedHit)
            {
                HitstopHelper.Trigger(config.hitstopDuration);
                if (_cameraFollow != null)
                    _cameraFollow.AddShake(0.25f);
            }
        }

        private void SetupSlashArcRenderer()
        {
            if (slashArcRenderer == null)
            {
                GameObject vfxObj = new GameObject("SlashArcVFX");
                vfxObj.transform.SetParent(transform, false);
                slashArcRenderer = vfxObj.AddComponent<LineRenderer>();
            }

            slashArcRenderer.useWorldSpace = true;
            slashArcRenderer.startWidth = 0.22f;
            slashArcRenderer.endWidth = 0.08f;
            slashArcRenderer.numCapVertices = 4;
            slashArcRenderer.sortingOrder = 15;

            if (slashArcRenderer.sharedMaterial == null)
                slashArcRenderer.material = new Material(Shader.Find("Sprites/Default"));

            slashArcRenderer.enabled = false;
        }

        private void PlaySlashVfx(Vector2 direction)
        {
            if (_vfxRoutine != null)
                StopCoroutine(_vfxRoutine);

            _vfxRoutine = StartCoroutine(SlashVfxRoutine(direction));
        }

        private IEnumerator SlashVfxRoutine(Vector2 direction)
        {
            const int segments = 18;
            slashArcRenderer.enabled = true;
            slashArcRenderer.positionCount = segments + 1;

            float baseAngle = Mathf.Atan2(direction.y, direction.x);
            float halfRad = config.swingAngle * 0.5f * Mathf.Deg2Rad;
            float radius = config.swingRange * 0.85f;

            Vector3[] localOffsets = new Vector3[segments + 1];
            for (int i = 0; i <= segments; i++)
            {
                float t = i / (float)segments;
                float a = Mathf.Lerp(baseAngle - halfRad, baseAngle + halfRad, t);
                localOffsets[i] = new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0f);
            }

            float elapsed = 0f;
            while (elapsed < config.slashVfxDuration)
            {
                Vector3 center = transform.position;
                for (int i = 0; i <= segments; i++)
                {
                    slashArcRenderer.SetPosition(i, center + localOffsets[i]);
                }

                elapsed += Time.deltaTime;
                float alpha = 1f - Mathf.Clamp01(elapsed / config.slashVfxDuration);
                Color c = new Color(slashColor.r, slashColor.g, slashColor.b, slashColor.a * alpha);
                slashArcRenderer.startColor = c;
                slashArcRenderer.endColor = c;
                yield return null;
            }

            slashArcRenderer.enabled = false;
            _vfxRoutine = null;
        }
    }
}
