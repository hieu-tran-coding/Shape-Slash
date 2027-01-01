using System.Collections;
using TMPro;
using UnityEngine;
using ShapeNSlash.Core;
using ShapeNSlash.Progression;

namespace ShapeNSlash.Enemies
{
    /// <summary>
    /// Punching-bag target dummy for the Training Room MVP: displays center HP, reacts to hits, and auto-resets.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
    public class EnemyDummy : MonoBehaviour, IDamageable
    {
        [Header("Dummy Stats")]
        [SerializeField] private int maxHp = 5;
        [SerializeField] [Range(0, 8)] private int shapeSides = 4;
        [SerializeField] private float respawnDelay = 1.1f;
        [SerializeField] [Min(0)] private int expDropValue = 40;

        [Header("Feedback & Physics")]
        [SerializeField] private Color baseColor = new Color(0.9f, 0.25f, 0.25f, 1f);
        [SerializeField] private Color hitFlashColor = new Color(0.22f, 0.22f, 0.28f, 1f);
        [SerializeField] private float anchorReturnSpeed = 4f;

        [Header("References")]
        [SerializeField] private TextMeshPro hpLabel;

        public bool IsAlive { get; private set; }
        public int CurrentHp { get; private set; }

        private Rigidbody2D _rb;
        private Collider2D _col;
        private SpriteRenderer _sr;
        private Vector2 _anchorPos;
        private Coroutine _hitRoutine;
        private Coroutine _respawnRoutine;

        public void Configure(int hp, int sides, Color color)
        {
            maxHp = Mathf.Max(1, hp);
            shapeSides = sides;
            baseColor = color;
            ApplyVisuals();
            ResetDummy();
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _col = GetComponent<Collider2D>();
            _sr = GetComponent<SpriteRenderer>();

            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            _rb.linearDamping = 8f;

            _anchorPos = transform.position;
            ApplyVisuals();
            EnsureHpLabel();
            ResetDummy();
        }

        private void FixedUpdate()
        {
            if (!IsAlive) return;

            // Gently pull the punching bag back toward its anchor position after knockback
            Vector2 toAnchor = _anchorPos - _rb.position;
            if (toAnchor.sqrMagnitude > 0.002f && _rb.linearVelocity.magnitude < 1.5f)
            {
                Vector2 next = Vector2.MoveTowards(_rb.position, _anchorPos, anchorReturnSpeed * Time.fixedDeltaTime);
                _rb.MovePosition(next);
            }
        }

        public void TakeDamage(int amount, Vector2 hitDirection, float knockbackForce)
        {
            if (!IsAlive) return;

            CurrentHp = Mathf.Max(0, CurrentHp - amount);
            UpdateHpLabel();

            _rb.linearVelocity = Vector2.zero;
            _rb.AddForce(hitDirection.normalized * knockbackForce, ForceMode2D.Impulse);

            if (_hitRoutine != null)
                StopCoroutine(_hitRoutine);
            _hitRoutine = StartCoroutine(HitFeedbackRoutine());

            if (CurrentHp <= 0)
            {
                IsAlive = false;
                _col.enabled = false;
                if (expDropValue > 0)
                    ExpGem.Spawn(transform.position, expDropValue);

                if (_respawnRoutine != null)
                    StopCoroutine(_respawnRoutine);
                _respawnRoutine = StartCoroutine(RespawnRoutine());
            }
        }

        private void ResetDummy()
        {
            CurrentHp = maxHp;
            IsAlive = true;
            if (_col != null) _col.enabled = true;
            if (_sr != null)
            {
                _sr.enabled = true;
                _sr.color = Color.white;
            }
            if (hpLabel != null) hpLabel.gameObject.SetActive(true);

            transform.position = _anchorPos;
            transform.localScale = Vector3.one;
            if (_rb != null) _rb.linearVelocity = Vector2.zero;

            UpdateHpLabel();
        }

        private void ApplyVisuals()
        {
            if (_sr == null) _sr = GetComponent<SpriteRenderer>();
            float polyRot = shapeSides == 4 ? 45f : 90f;
            _sr.sprite = shapeSides >= 3
                ? GeometricSpriteFactory.GetStyledPolygon(shapeSides, baseColor, 512, polyRot)
                : GeometricSpriteFactory.GetStyledCircle(baseColor, 512);
            _sr.color = Color.white;
            _sr.sortingOrder = 2;

            CombatVfxSpawner.AttachDropShadow(transform, shapeSides, polyRot, 0.08f);
        }

        private void EnsureHpLabel()
        {
            if (hpLabel != null) return;

            GameObject labelObj = new GameObject("HP_Label");
            labelObj.transform.SetParent(transform, false);
            labelObj.transform.localPosition = new Vector3(0f, 0f, -0.1f);

            hpLabel = labelObj.AddComponent<TextMeshPro>();
            hpLabel.alignment = TextAlignmentOptions.Center;
            hpLabel.fontSize = 5.2f;
            hpLabel.fontStyle = FontStyles.Bold;
            hpLabel.color = Color.white;
            hpLabel.sortingOrder = 5;

            RectTransform rect = hpLabel.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(2f, 2f);
        }

        private void UpdateHpLabel()
        {
            if (hpLabel != null)
                hpLabel.text = CurrentHp.ToString();
        }

        private IEnumerator HitFeedbackRoutine()
        {
            _sr.color = hitFlashColor;
            transform.localScale = new Vector3(1.22f, 0.82f, 1f);
            yield return new WaitForSeconds(0.08f);

            _sr.color = Color.white;
            transform.localScale = Vector3.one;
            _hitRoutine = null;
        }

        private IEnumerator RespawnRoutine()
        {
            CombatVfxSpawner.SpawnDeathShards(transform.position, baseColor, shapeSides, 5);
            yield return new WaitForSeconds(0.08f);
            _sr.enabled = false;
            if (hpLabel != null) hpLabel.gameObject.SetActive(false);

            yield return new WaitForSeconds(respawnDelay);
            ResetDummy();

            // Pop-in scale animation
            float t = 0f;
            while (t < 0.15f)
            {
                t += Time.deltaTime;
                float s = Mathf.Lerp(0.3f, 1f, t / 0.15f);
                transform.localScale = Vector3.one * s;
                yield return null;
            }
            transform.localScale = Vector3.one;
            _respawnRoutine = null;
        }
    }
}
