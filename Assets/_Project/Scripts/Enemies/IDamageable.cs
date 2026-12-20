using UnityEngine;

namespace ShapeNSlash.Enemies
{
    /// <summary>
    /// Contract for any entity that can receive damage and knockback from player attacks.
    /// </summary>
    public interface IDamageable
    {
        bool IsAlive { get; }
        void TakeDamage(int amount, Vector2 hitDirection, float knockbackForce);
    }
}
