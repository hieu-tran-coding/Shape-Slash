using System.Collections;
using UnityEngine;
using ShapeNSlash.Core;
using ShapeNSlash.Player;

namespace ShapeNSlash.Enemies
{
    /// <summary>
    /// Telegraphed radial explosion hazard spawned when a Pentagon (5 HP) dies.
    /// Gives the player a brief warning before detonating.
    /// </summary>
    public class ExplosionHazard : MonoBehaviour
    {
        private float _radius;
        private float _delay;
        private int _damage;
        private LineRenderer _ring;
        private SpriteRenderer _fill;

        public static void Spawn(Vector2 position, float radius, float delay, int damage = 1)
        {
            GameObject obj = new GameObject("PF_ExplosionHazard");
            obj.transform.position = new Vector3(position.x, position.y, 0f);
            ExplosionHazard hazard = obj.AddComponent<ExplosionHazard>();
            hazard.StartHazard(radius, delay, damage);
        }

        private void StartHazard(float radius, float delay, int damage)
        {
            _radius = Mathf.Max(0.8f, radius);
            _delay = Mathf.Max(0.15f, delay);
            _damage = Mathf.Max(1, damage);

            _fill = gameObject.AddComponent<SpriteRenderer>();
            _fill.sprite = GeometricSpriteFactory.GetCircle(256);
            _fill.color = new Color(0.75f, 0.16f, 0.45f, 0.14f);
            _fill.sortingOrder = 1;
            transform.localScale = Vector3.one * (_radius * 2f);

            _ring = gameObject.AddComponent<LineRenderer>();
            _ring.useWorldSpace = false;
            _ring.loop = true;
            _ring.startWidth = 0.08f;
            _ring.endWidth = 0.08f;
            _ring.sortingOrder = 2;
            _ring.material = new Material(Shader.Find("Sprites/Default"));
            DrawRing(1f);

            StartCoroutine(DetonateRoutine());
        }

        private void DrawRing(float normalizedRadius)
        {
            const int segments = 32;
            _ring.positionCount = segments;
            // Compensate for transform.localScale so local ring aligns with world _radius
            float localR = 0.5f * normalizedRadius;
            for (int i = 0; i < segments; i++)
            {
                float a = (i / (float)segments) * Mathf.PI * 2f;
                _ring.SetPosition(i, new Vector3(Mathf.Cos(a) * localR, Mathf.Sin(a) * localR, 0f));
            }
        }

        private IEnumerator DetonateRoutine()
        {
            float elapsed = 0f;
            Color ringColor = new Color(0.82f, 0.15f, 0.35f, 0.9f);
            while (elapsed < _delay)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / _delay);
                float fillAlpha = Mathf.Lerp(0.10f, 0.38f, t);
                _fill.color = new Color(0.82f, 0.15f, 0.35f, fillAlpha);
                _ring.startColor = ringColor;
                _ring.endColor = ringColor;
                DrawRing(Mathf.Lerp(0.35f, 1f, t));
                yield return null;
            }

            // Damage check at detonation
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _radius);
            foreach (Collider2D col in hits)
            {
                PlayerHealth health = col.GetComponentInParent<PlayerHealth>();
                if (health != null)
                {
                    health.TryTakeDamage(_damage);
                    break;
                }
            }

            // Brief pop flash then cleanup
            _fill.color = new Color(0.88f, 0.15f, 0.25f, 0.7f);
            yield return new WaitForSeconds(0.12f);
            Destroy(gameObject);
        }
    }
}
