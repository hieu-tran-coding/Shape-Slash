using System;
using UnityEngine;

namespace ShapeNSlash.Progression
{
    /// <summary>
    /// Tracks player EXP, level, and scaling EXP threshold (+10% per level per GDD §4.4).
    /// </summary>
    public class ExpManager : MonoBehaviour
    {
        [Header("Leveling Curve")]
        [SerializeField] [Min(10)] private int baseExpToLevel = 100;
        [SerializeField] [Range(0.05f, 0.5f)] private float expGrowthPerLevel = 0.10f;

        [Header("Collection")]
        [SerializeField] [Min(0.5f)] private float pickupRadius = 2.8f;
        [SerializeField] [Min(0.1f)] private float expGainMultiplier = 1f;

        public event Action<int, int, int> OnExpChanged; // (currentExp, expToNext, level)
        public event Action<int> OnLevelUp;              // (newLevel)

        public int CurrentLevel { get; private set; } = 1;
        public int CurrentExp { get; private set; } = 0;
        public int ExpToNextLevel { get; private set; }
        public float PickupRadius => pickupRadius;
        public float ExpGainMultiplier => expGainMultiplier;

        private void Awake()
        {
            ExpToNextLevel = baseExpToLevel;
        }

        private void Start()
        {
            OnExpChanged?.Invoke(CurrentExp, ExpToNextLevel, CurrentLevel);
        }

        public void AddExp(int rawAmount)
        {
            if (rawAmount <= 0) return;

            int gained = Mathf.Max(1, Mathf.RoundToInt(rawAmount * expGainMultiplier));
            CurrentExp += gained;

            while (CurrentExp >= ExpToNextLevel)
            {
                CurrentExp -= ExpToNextLevel;
                CurrentLevel++;
                ExpToNextLevel = Mathf.RoundToInt(baseExpToLevel * Mathf.Pow(1f + expGrowthPerLevel, CurrentLevel - 1));
                OnLevelUp?.Invoke(CurrentLevel);
            }

            OnExpChanged?.Invoke(CurrentExp, ExpToNextLevel, CurrentLevel);
        }

        public void AddPickupRadius(float delta)
        {
            pickupRadius = Mathf.Max(1f, pickupRadius + delta);
        }

        public void AddExpGainMultiplier(float delta)
        {
            expGainMultiplier = Mathf.Max(0.2f, expGainMultiplier + delta);
        }
    }
}
