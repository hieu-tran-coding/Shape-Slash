using UnityEngine;
using ShapeNSlash.Core;
using ShapeNSlash.Player;

namespace ShapeNSlash.Enemies
{
    /// <summary>
    /// Simple high-contrast enemy projectile used by Triangle shooters and the Polygon Boss.
    /// Respects player dash invulnerability.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(CircleCollider2D))]
    public class EnemyProjectile : MonoBehaviour
    {
        private Vector2 _direction;
        private float _speed;
        private int _damage;
        private float _lifeRemaining;

        public static EnemyProjectile Spawn(Vector2 position, Vector2 direction, float speed, int damage, Color color, float scale = 0.34f, float lifetime = 4.5f)
        {
            GameObject obj = new GameObject("PF_EnemyProjectile");
            obj.transform.position = new Vector3(position.x, position.y, 0f);
            obj.transform.localScale = Vector3.one * scale;

            SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = GeometricSpriteFactory.GetCircle(256);
            sr.color = color;
            sr.sortingOrder = 6;

            CircleCollider2D col = obj.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.4f;

            EnemyProjectile proj = obj.AddComponent<EnemyProjectile>();
            proj.Init(direction, speed, damage, lifetime);
            return proj;
        }

        private void Init(Vector2 direction, float speed, int damage, float lifetime)
        {
            _direction = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
            _speed = speed;
            _damage = Mathf.Max(1, damage);
            _lifeRemaining = lifetime;
        }

        private void Update()
        {
            transform.position += (Vector3)(_direction * (_speed * Time.deltaTime));
            _lifeRemaining -= Time.deltaTime;
            if (_lifeRemaining <= 0f)
                Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
            if (health == null) return;

            // Only consume projectile if player is actually vulnerable or hit
            if (health.TryTakeDamage(_damage))
            {
                Destroy(gameObject);
            }
        }
    }
}
