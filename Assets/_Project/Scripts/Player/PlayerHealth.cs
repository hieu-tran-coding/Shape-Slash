using System;
using UnityEngine;

namespace ShapeNSlash.Player
{
    /// <summary>
    /// Tracks player HP and respects active slingshot dash invulnerability.
    /// </summary>
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private int maxHp = 3;
        [SerializeField] private float hitInvulnerabilitySeconds = 0.6f;

        public event Action<int, int> OnHealthChanged;
        public event Action OnPlayerDied;

        public int CurrentHp { get; private set; }
        public int MaxHp => maxHp;

        private SlingshotController _slingshot;
        private float _invulnerableUntil;

        private void Awake()
        {
            _slingshot = GetComponent<SlingshotController>();
            CurrentHp = maxHp;
        }

        public bool TryTakeDamage(int amount)
        {
            if (CurrentHp <= 0) return false;
            if (Time.time < _invulnerableUntil) return false;
            if (_slingshot != null && _slingshot.IsInvulnerableFromDash) return false;

            CurrentHp = Mathf.Max(0, CurrentHp - amount);
            _invulnerableUntil = Time.time + hitInvulnerabilitySeconds;
            OnHealthChanged?.Invoke(CurrentHp, maxHp);

            if (CurrentHp <= 0)
                OnPlayerDied?.Invoke();

            return true;
        }

        public void Heal(int amount)
        {
            if (amount <= 0) return;
            CurrentHp = Mathf.Min(maxHp, CurrentHp + amount);
            OnHealthChanged?.Invoke(CurrentHp, maxHp);
        }

        public void SetMaxHp(int newMaxHp)
        {
            maxHp = Mathf.Max(1, newMaxHp);
            CurrentHp = maxHp;
            OnHealthChanged?.Invoke(CurrentHp, maxHp);
        }

        public void AddMaxHp(int delta, bool healAdded)
        {
            maxHp = Mathf.Max(1, maxHp + delta);
            if (delta > 0 && healAdded)
                CurrentHp = Mathf.Min(maxHp, CurrentHp + delta);
            else
                CurrentHp = Mathf.Clamp(CurrentHp, 1, maxHp);

            OnHealthChanged?.Invoke(CurrentHp, maxHp);
        }
    }
}
