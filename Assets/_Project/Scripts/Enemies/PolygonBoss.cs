using System;
using System.Collections;
using TMPro;
using UnityEngine;
using ShapeNSlash.Core;
using ShapeNSlash.Player;

namespace ShapeNSlash.Enemies
{
    /// <summary>
    /// Giant multi-phase Decagon Final Boss (10 sides).
    /// Alternates radial projectile volleys, telegraphed dashes, and minion spawns.
    /// Phase 2 triggers below 50% HP with faster attacks and denser volleys.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(SpriteRenderer))]
    public class PolygonBoss : MonoBehaviour, IDamageable
    {
        [SerializeField] private int maxHp = 60;
        [SerializeField] private float baseScale = 3.0f;
        [SerializeField] private float driftSpeed = 1.6f;

        public event Action<int, int> OnBossHealthChanged;
        public event Action OnBossDefeated;

        public bool IsAlive { get; private set; }
        public int CurrentHp { get; private set; }
        public int MaxHp => maxHp;

        private Transform _player;
        private EnemyDefinition _circleMinionDef;
        private EnemyDefinition _triangleMinionDef;
        private Rigidbody2D _rb;
        private SpriteRenderer _sr;
        private TextMeshPro _hpLabel;
        private LineRenderer _telegraphLine;
        private Color _phase1Color = new Color(0.18f, 0.2f, 0.28f, 1f);
        private Color _phase2Color = new Color(0.75f, 0.12f, 0.22f, 1f);
        private bool _isPhase2;
        private bool _isPerformingAttack;
        private Coroutine _aiRoutine;

        public static PolygonBoss Spawn(Vector2 pos, Transform player, EnemyDefinition circleDef, EnemyDefinition triangleDef, int hp = 60)
        {
            GameObject obj = new GameObject("BOSS_Decagon");
            obj.transform.position = new Vector3(pos.x, pos.y, 0f);

            obj.AddComponent<SpriteRenderer>();
            CircleCollider2D col = obj.AddComponent<CircleCollider2D>();
            col.radius = 0.45f;

            Rigidbody2D rb = obj.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.linearDamping = 6f;

            PolygonBoss boss = obj.AddComponent<PolygonBoss>();
            boss.Initialize(player, circleDef, triangleDef, hp);
            return boss;
        }

        private void Initialize(Transform player, EnemyDefinition circleDef, EnemyDefinition triangleDef, int hp)
        {
            _player = player;
            _circleMinionDef = circleDef;
            _triangleMinionDef = triangleDef;
            maxHp = Mathf.Max(10, hp);
            CurrentHp = maxHp;
            IsAlive = true;

            transform.localScale = Vector3.one * baseScale;
            _rb = GetComponent<Rigidbody2D>();
            _sr = GetComponent<SpriteRenderer>();
            _sr.sprite = GeometricSpriteFactory.GetStyledPolygon(10, _phase1Color, 512, 90f);
            _sr.color = Color.white;
            _sr.sortingOrder = 3;

            CombatVfxSpawner.AttachDropShadow(transform, 10, 90f, 0.06f);
            CombatVfxSpawner.AttachArcadeEyes(transform, new Vector2(0f, 0.14f), 0.48f);

            SetupHpLabel();
            SetupTelegraphLine();
            UpdateHpLabel();
            OnBossHealthChanged?.Invoke(CurrentHp, maxHp);

            _aiRoutine = StartCoroutine(BossAiLoop());
        }

        private void FixedUpdate()
        {
            if (!IsAlive || _isPerformingAttack || _player == null) return;

            Vector2 toPlayer = (Vector2)_player.position - _rb.position;
            if (toPlayer.sqrMagnitude > 0.25f)
            {
                Vector2 targetVel = toPlayer.normalized * (_isPhase2 ? driftSpeed * 1.35f : driftSpeed);
                _rb.linearVelocity = Vector2.Lerp(_rb.linearVelocity, targetVel, Time.fixedDeltaTime * 3f);
            }
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (!IsAlive) return;
            PlayerHealth health = collision.collider.GetComponentInParent<PlayerHealth>();
            if (health != null)
                health.TryTakeDamage(1);
        }

        public void TakeDamage(int amount, Vector2 hitDirection, float knockbackForce)
        {
            if (!IsAlive) return;

            CurrentHp = Mathf.Max(0, CurrentHp - amount);
            UpdateHpLabel();
            OnBossHealthChanged?.Invoke(CurrentHp, maxHp);

            _rb.AddForce(hitDirection.normalized * (knockbackForce * 0.25f), ForceMode2D.Impulse);
            StartCoroutine(HitFlash());

            if (!_isPhase2 && CurrentHp <= maxHp / 2 && CurrentHp > 0)
            {
                _isPhase2 = true;
                _sr.sprite = GeometricSpriteFactory.GetStyledPolygon(10, _phase2Color, 512, 90f);
                _sr.color = Color.white;
            }

            if (CurrentHp <= 0)
            {
                IsAlive = false;
                if (_aiRoutine != null) StopCoroutine(_aiRoutine);
                _telegraphLine.enabled = false;
                CombatVfxSpawner.SpawnDeathShards(transform.position, _isPhase2 ? _phase2Color : _phase1Color, 10, 12);
                OnBossDefeated?.Invoke();
                Destroy(gameObject);
            }
        }

        private IEnumerator BossAiLoop()
        {
            yield return new WaitForSeconds(1.2f);
            int patternIndex = 0;

            while (IsAlive)
            {
                _isPerformingAttack = true;
                _rb.linearVelocity = Vector2.zero;

                int attack = patternIndex % 3;
                patternIndex++;

                if (attack == 0)
                    yield return StartCoroutine(RadialVolleyAttack());
                else if (attack == 1)
                    yield return StartCoroutine(DashChargeAttack());
                else
                    yield return StartCoroutine(SummonMinionsAttack());

                _isPerformingAttack = false;
                yield return new WaitForSeconds(_isPhase2 ? 1.35f : 2.1f);
            }
        }

        private IEnumerator RadialVolleyAttack()
        {
            int count = _isPhase2 ? 12 : 8;
            float speed = _isPhase2 ? 7.2f : 5.5f;
            float startAngle = UnityEngine.Random.Range(0f, 360f);

            for (int i = 0; i < count; i++)
            {
                float rad = (startAngle + i * (360f / count)) * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                EnemyProjectile.Spawn(transform.position, dir, speed, 1, _isPhase2 ? _phase2Color : _phase1Color, 0.42f, 5f);
            }
            yield return new WaitForSeconds(0.45f);
        }

        private IEnumerator DashChargeAttack()
        {
            if (_player == null) yield break;

            Vector2 dir = ((Vector2)_player.position - _rb.position).normalized;
            float telegraphTime = _isPhase2 ? 0.55f : 0.8f;

            _telegraphLine.enabled = true;
            _telegraphLine.SetPosition(0, transform.position);
            _telegraphLine.SetPosition(1, (Vector2)transform.position + dir * 7.5f);
            yield return new WaitForSeconds(telegraphTime);
            _telegraphLine.enabled = false;

            float dashTime = 0.35f;
            float dashSpeed = _isPhase2 ? 17f : 13.5f;
            float elapsed = 0f;
            while (elapsed < dashTime && IsAlive)
            {
                elapsed += Time.fixedDeltaTime;
                _rb.linearVelocity = dir * dashSpeed;
                yield return new WaitForFixedUpdate();
            }
            _rb.linearVelocity = Vector2.zero;
        }

        private IEnumerator SummonMinionsAttack()
        {
            EnemyDefinition def = _isPhase2 && _triangleMinionDef != null ? _triangleMinionDef : _circleMinionDef;
            if (def == null || _player == null) yield break;

            int count = _isPhase2 ? 3 : 4;
            for (int i = 0; i < count; i++)
            {
                float a = (i / (float)count) * Mathf.PI * 2f;
                Vector2 offset = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 2.4f;
                EnemyController.Spawn(def, (Vector2)transform.position + offset, _player);
            }
            yield return new WaitForSeconds(0.4f);
        }

        private IEnumerator HitFlash()
        {
            _sr.color = new Color(0.95f, 0.55f, 0.25f, 1f);
            yield return new WaitForSeconds(0.07f);
            if (_sr != null && IsAlive)
                _sr.color = Color.white;
        }

        private void SetupHpLabel()
        {
            GameObject labelObj = new GameObject("HP_Label");
            labelObj.transform.SetParent(transform, false);
            labelObj.transform.localPosition = new Vector3(0f, -0.17f, -0.1f);

            _hpLabel = labelObj.AddComponent<TextMeshPro>();
            _hpLabel.alignment = TextAlignmentOptions.Center;
            _hpLabel.fontSize = 3.8f;
            _hpLabel.fontStyle = FontStyles.Bold;
            _hpLabel.color = Color.white;
            _hpLabel.sortingOrder = 6;

            RectTransform rect = _hpLabel.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(2f, 2f);
        }

        private void SetupTelegraphLine()
        {
            GameObject lineObj = new GameObject("DashTelegraph");
            lineObj.transform.SetParent(transform, false);
            _telegraphLine = lineObj.AddComponent<LineRenderer>();
            _telegraphLine.useWorldSpace = true;
            _telegraphLine.positionCount = 2;
            _telegraphLine.startWidth = 0.2f;
            _telegraphLine.endWidth = 0.2f;
            _telegraphLine.sortingOrder = 1;
            _telegraphLine.material = new Material(Shader.Find("Sprites/Default"));
            Color warn = new Color(0.9f, 0.15f, 0.2f, 0.45f);
            _telegraphLine.startColor = warn;
            _telegraphLine.endColor = warn;
            _telegraphLine.enabled = false;
        }

        private void UpdateHpLabel()
        {
            if (_hpLabel != null)
                _hpLabel.text = CurrentHp.ToString();
        }
    }
}
