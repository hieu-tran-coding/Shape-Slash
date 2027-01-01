using System.Collections;
using TMPro;
using UnityEngine;
using ShapeNSlash.Core;
using ShapeNSlash.Player;
using ShapeNSlash.Progression;

namespace ShapeNSlash.Enemies
{
    /// <summary>
    /// Live gameplay enemy supporting all 6 GDD geometric behaviors (Sides = HP).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(SpriteRenderer))]
    public class EnemyController : MonoBehaviour, IDamageable
    {
        private EnemyDefinition _def;
        private Transform _player;
        private Rigidbody2D _rb;
        private SpriteRenderer _sr;
        private TextMeshPro _hpLabel;

        private int _currentHp;
        private bool _isAlive;
        private float _fireCooldown;
        private float _lastHitTime;
        private float _regenTimer;
        private Coroutine _flashRoutine;

        private static readonly Color HitFlashColor = new Color(0.18f, 0.2f, 0.26f, 1f);
        private static readonly Color RegenPulseColor = new Color(0.14f, 0.78f, 0.42f, 1f);

        public bool IsAlive => _isAlive;
        public EnemyDefinition Definition => _def;

        public static EnemyController Spawn(EnemyDefinition def, Vector2 position, Transform playerTarget)
        {
            GameObject obj = new GameObject($"Enemy_{def.id}");
            obj.transform.position = new Vector3(position.x, position.y, 0f);
            obj.transform.localScale = Vector3.one * def.scale;

            obj.AddComponent<SpriteRenderer>();
            CircleCollider2D col = obj.AddComponent<CircleCollider2D>();
            col.radius = 0.44f;
            col.isTrigger = false;

            Rigidbody2D rb = obj.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.linearDamping = 6f;

            EnemyController enemy = obj.AddComponent<EnemyController>();
            enemy.Initialize(def, playerTarget);
            return enemy;
        }

        public void Initialize(EnemyDefinition def, Transform playerTarget)
        {
            _def = def;
            _player = playerTarget;
            _currentHp = def.maxHp;
            _isAlive = true;
            _lastHitTime = Time.time;
            _fireCooldown = Random.Range(0.8f, def.fireInterval);

            _rb = GetComponent<Rigidbody2D>();
            _sr = GetComponent<SpriteRenderer>();
            float polyRot = def.shapeSides == 4 ? 45f : 90f;
            _sr.sprite = def.shapeSides >= 3
                ? GeometricSpriteFactory.GetStyledPolygon(def.shapeSides, def.color, 512, polyRot)
                : GeometricSpriteFactory.GetStyledCircle(def.color, 512);
            _sr.color = Color.white;
            _sr.sortingOrder = 2;

            CombatVfxSpawner.AttachDropShadow(transform, def.shapeSides, polyRot, 0.08f);

            EnsureHpLabel();
            UpdateHpLabel();
        }

        private void Update()
        {
            if (!_isAlive || _def == null || _player == null) return;

            if (_def.behaviorType == EnemyBehaviorType.RangedShooter)
            {
                _fireCooldown -= Time.deltaTime;
                if (_fireCooldown <= 0f)
                {
                    _fireCooldown = _def.fireInterval;
                    Vector2 dir = ((Vector2)_player.position - (Vector2)transform.position).normalized;
                    EnemyProjectile.Spawn(transform.position, dir, _def.projectileSpeed, _def.contactDamage, _def.color);
                }
            }

            if (_def.behaviorType == EnemyBehaviorType.Regenerator && _currentHp < _def.maxHp)
            {
                if (Time.time - _lastHitTime >= _def.regenDelay)
                {
                    _regenTimer += Time.deltaTime;
                    if (_regenTimer >= _def.regenInterval)
                    {
                        _regenTimer = 0f;
                        _currentHp = Mathf.Min(_def.maxHp, _currentHp + 1);
                        UpdateHpLabel();
                        FlashColor(RegenPulseColor, 0.14f);
                    }
                }
            }
        }

        private void FixedUpdate()
        {
            if (!_isAlive || _def == null || _player == null) return;

            Vector2 toPlayer = (Vector2)_player.position - _rb.position;
            float dist = toPlayer.magnitude;
            if (dist < 0.05f) return;

            Vector2 desiredDir = toPlayer / dist;

            if (_def.behaviorType == EnemyBehaviorType.RangedShooter)
            {
                if (dist < _def.preferredRange - 1f)
                    desiredDir = -desiredDir; // back up to keep distance
                else if (dist <= _def.preferredRange + 0.8f)
                    desiredDir = Vector2.Perpendicular(desiredDir) * 0.45f; // gentle strafe
            }

            Vector2 desiredVel = desiredDir * _def.moveSpeed;
            _rb.linearVelocity = Vector2.Lerp(_rb.linearVelocity, desiredVel, Time.fixedDeltaTime * 5f);
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (!_isAlive || _def == null) return;
            PlayerHealth health = collision.collider.GetComponentInParent<PlayerHealth>();
            if (health != null)
                health.TryTakeDamage(_def.contactDamage);
        }

        public void TakeDamage(int amount, Vector2 hitDirection, float knockbackForce)
        {
            if (!_isAlive || _def == null) return;

            _currentHp = Mathf.Max(0, _currentHp - amount);
            _lastHitTime = Time.time;
            _regenTimer = 0f;
            UpdateHpLabel();

            _rb.linearVelocity = Vector2.zero;
            _rb.AddForce(hitDirection.normalized * knockbackForce, ForceMode2D.Impulse);
            FlashColor(HitFlashColor, 0.08f);

            if (_currentHp <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            _isAlive = false;

            CombatVfxSpawner.SpawnDeathShards(transform.position, _def.color, _def.shapeSides, 5);

            if (_def.expValue > 0)
                ExpGem.Spawn(transform.position, _def.expValue);

            if (_def.behaviorType == EnemyBehaviorType.Exploder)
                ExplosionHazard.Spawn(transform.position, _def.explosionRadius, _def.explosionDelay, _def.contactDamage);

            Destroy(gameObject);
        }

        private void FlashColor(Color color, float duration)
        {
            if (_flashRoutine != null)
                StopCoroutine(_flashRoutine);
            _flashRoutine = StartCoroutine(FlashRoutine(color, duration));
        }

        private IEnumerator FlashRoutine(Color color, float duration)
        {
            _sr.color = color;
            transform.localScale = Vector3.one * (_def.scale * 1.15f);
            yield return new WaitForSeconds(duration);
            if (_sr != null && _def != null)
                _sr.color = Color.white;
            transform.localScale = Vector3.one * _def.scale;
            _flashRoutine = null;
        }

        private void EnsureHpLabel()
        {
            GameObject labelObj = new GameObject("HP_Label");
            labelObj.transform.SetParent(transform, false);
            labelObj.transform.localPosition = new Vector3(0f, 0f, -0.1f);

            _hpLabel = labelObj.AddComponent<TextMeshPro>();
            _hpLabel.alignment = TextAlignmentOptions.Center;
            _hpLabel.fontSize = 5.0f;
            _hpLabel.fontStyle = FontStyles.Bold;
            _hpLabel.color = Color.white;
            _hpLabel.sortingOrder = 5;

            RectTransform rect = _hpLabel.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(1.8f, 1.8f);
        }

        private void UpdateHpLabel()
        {
            if (_hpLabel != null)
                _hpLabel.text = _currentHp.ToString();
        }
    }
}
