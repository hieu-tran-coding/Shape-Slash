using System;
using System.Collections.Generic;

namespace ShapeNSlash.Progression
{
    /// <summary>
    /// Serializable local save data stored as JSON in Application.persistentDataPath.
    /// Tracks meta-progression unlocks, permanent upgrades, best run stats, and settings.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public int upgradePoints = 0;
        public float bestTimeSeconds = 0f;
        public int bossDefeats = 0;

        public string selectedCharacterId = "circle_blade";
        public List<string> unlockedCharacterIds = new List<string> { "circle_blade" };

        public int expBonusLevel = 0;      // +10% EXP per level (max 5)
        public int extraRerollLevel = 0;   // +1 reroll per level (max 3)

        public bool enableScreenShake = false;

        public bool IsCharacterUnlocked(string id)
        {
            return unlockedCharacterIds != null && unlockedCharacterIds.Contains(id);
        }

        public void UnlockCharacter(string id)
        {
            if (unlockedCharacterIds == null)
                unlockedCharacterIds = new List<string>();
            if (!unlockedCharacterIds.Contains(id))
                unlockedCharacterIds.Add(id);
        }
    }
}
